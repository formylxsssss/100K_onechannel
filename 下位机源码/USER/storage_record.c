#include "sys.h"
#include "sdio_sd.h"
#include "my.h"
#include "dma.h"
#include "iwdg.h"
#include "storage_record.h"
#include "history_index.h"
#include <string.h>

extern u8 DataTrans_Buf[];
extern volatile u32 TimCount;
extern u32 TF_AddX;
extern u8 SL_Mode;
extern SYS_Par Save_Par;
extern volatile u8 SdCardReady;

/* The record data starts at sector 100. Only these two reserved sectors
 * contain checkpoints. Existing sample positions and wire records stay fixed. */
#define CHECKPOINT_SECTOR       (TF_ADD0 - 2U)
#define CHECKPOINT_INTERVAL     128U
#define CHECKPOINT_MAGIC        0x54464331UL /* TFC1 */
#define RECORD_MAGIC            0x54465231UL /* TFR1 */
#define RECORD_TRAILER          (STORAGE_META_OFFSET + 32U)
#define TRAILER_CRC_OFFSET      (RECORD_TRAILER + 8U)
#define METADATA_CRC_BYTES      (TRAILER_CRC_OFFSET + 4U - STORAGE_META_OFFSET)
#define TIME_INDEX_MAGIC        0x54495832UL /* TIX2 */
#define TIME_INDEX_HEADER       16U
#define TIME_INDEX_CRC_OFFSET   (TIME_INDEX_HEADER + HISTORY_TIME_GROUP * HISTORY_TIME_ENTRY_BYTES)

__align(4) static u8 sector[STORE_LEN];
static u32 checkpointSequence;
static u32 checkpointAddress;
static u32 firstProtectedAddress;
static u32 storageEpoch;
static u8 checkpointSlot;
static u8 checkpointReadable;
u8 StorageIndexReady;
static SD_Error StorageWriteError=SD_OK;
static u8 timeIndex[HISTORY_TIME_GROUP * HISTORY_TIME_ENTRY_BYTES];
static u8 timeIndexCount;

/* SDIO cannot access CCM. Keep four producer slots there and the
 * remaining slots in SRAM. The main loop assembles the DMA record. */
#define STORAGE_QUEUE_SLOTS 7U
#define STORAGE_SLOT_SAMPLES 4800U
#define STORAGE_SLOT_BYTES (STORAGE_SLOT_SAMPLES * STORAGE_SAMPLE_BYTES)
#define STORAGE_CCM_SLOTS 4U
#define STORAGE_FAULT_OVERFLOW 1U
#define STORAGE_FAULT_WRITE 2U
#define STORAGE_FAULT_FULL 3U

typedef struct
{
	RTC_DateTime EndTime;
	u16 Count;
	u8 TimeValid;
} StorageSlot;

static u8 sampleSlotsInCcm[STORAGE_CCM_SLOTS][STORAGE_SLOT_BYTES]
	__attribute__((section("storage_queue"),zero_init));
static u8 sampleSlotsInSram[STORAGE_QUEUE_SLOTS-STORAGE_CCM_SLOTS][STORAGE_SLOT_BYTES];
static StorageSlot slots[STORAGE_QUEUE_SLOTS];
static volatile u32 sealedSlots;
static volatile u32 releasedSlots;
static u16 slotSamples;
static u32 recordSamples;
static RTC_DateTime recordEndTime;
static u8 recordTimeValid;
static volatile u8 captureFault;
static volatile u8 queueOverflow;
static volatile u8 peakQueueDepth;
static volatile u32 droppedSamples;
static u32 gapBeforeRecord;
static u16 maxWriteMs;

static u32 ReadU32(const u8 *bytes)
{
	return ((u32)bytes[0]<<24)|((u32)bytes[1]<<16)|((u32)bytes[2]<<8)|bytes[3];
}

static void WriteU32(u8 *bytes,u32 value)
{
	bytes[0]=(u8)(value>>24);
	bytes[1]=(u8)(value>>16);
	bytes[2]=(u8)(value>>8);
	bytes[3]=(u8)value;
}

static u32 ComputeCrc(const u8 *bytes,u32 length)
{
	u32 word;
	CRC->CR=CRC_CR_RESET;
	while(length>0U)
	{
		memcpy(&word,bytes,sizeof(word));
		CRC->DR=word;
		bytes+=sizeof(word);
		length-=sizeof(word);
	}
	return CRC->DR;
}

static SD_Error ReadSector(uint64_t address)
{
	SD_Error error=SD_ReadBlock(sector,address,STORE_LEN);
	if(error==SD_OK)
		error=SD_WaitReadOperation();
	return error;
}

static uint64_t TimeIndexAddress(u32 record)
{
	return TF_RECORD_BYTE_ADDRESS(record)+TF_RECORD_BYTES-STORE_LEN;
}

static void BuildTimeIndex(u32 address,const u8 *meta)
{
	u8 index=(u8)(address%HISTORY_TIME_GROUP);
	u8 *trailer=DataTrans_Buf+(u32)TF_RECORD_BYTES-STORE_LEN;
	if(index==0U)
		timeIndexCount=0;
	if(index!=timeIndexCount)
		return;
	HistoryEncodeTime(meta,timeIndex+index*HISTORY_TIME_ENTRY_BYTES);
	if(++timeIndexCount==HISTORY_TIME_GROUP)
	{
		WriteU32(trailer,TIME_INDEX_MAGIC);
		WriteU32(trailer+4,storageEpoch);
		WriteU32(trailer+8,address+1U-HISTORY_TIME_GROUP);
		WriteU32(trailer+12,HISTORY_TIME_GROUP);
		memcpy(trailer+TIME_INDEX_HEADER,timeIndex,sizeof(timeIndex));
		WriteU32(trailer+TIME_INDEX_CRC_OFFSET,ComputeCrc(trailer,TIME_INDEX_CRC_OFFSET));
		timeIndexCount=0;
	}
}

SD_Error StorageReadTimePage(u32 first,u32 end,u32 snapshot,u8 *entries)
{
	while(first<end)
	{
		u32 group=first-first%HISTORY_TIME_GROUP;
		u32 groupEnd=group+HISTORY_TIME_GROUP;
		u32 takeEnd=groupEnd<end ? groupEnd : end;
		SD_Error error;
		IWDG_ReloadCounter();
		if(storageEpoch && group>=firstProtectedAddress && groupEnd<=snapshot)
		{
			error=ReadSector(TimeIndexAddress(groupEnd-1U));
			if(error==SD_OK && ReadU32(sector)==TIME_INDEX_MAGIC &&
			   ReadU32(sector+4)==storageEpoch && ReadU32(sector+8)==group &&
			   ReadU32(sector+12)==HISTORY_TIME_GROUP &&
			   ReadU32(sector+TIME_INDEX_CRC_OFFSET)==ComputeCrc(sector,TIME_INDEX_CRC_OFFSET))
			{
				u32 bytes=(takeEnd-first)*HISTORY_TIME_ENTRY_BYTES;
				memcpy(entries,sector+TIME_INDEX_HEADER+(first-group)*HISTORY_TIME_ENTRY_BYTES,bytes);
				entries+=bytes;
				first=takeEnd;
				continue;
			}
		}
		/* Old or interrupted groups have only the original metadata sector. */
		while(first<takeEnd)
		{
			u8 *meta=sector+(STORAGE_META_OFFSET%STORE_LEN);
			IWDG_ReloadCounter();
			error=ReadSector(TF_RECORD_BYTE_ADDRESS(first)+(STORAGE_META_OFFSET/STORE_LEN)*STORE_LEN);
			if(error!=SD_OK)
				return error;
			if(!StorageMetadataIsValid(meta,first))
				return SD_DATA_CRC_FAIL;
			HistoryEncodeTime(meta,entries);
			entries+=HISTORY_TIME_ENTRY_BYTES;
			first++;
		}
	}
	return SD_OK;
}

static SD_Error SaveCheckpoint(u32 epoch,u32 address,u32 protectedAddress)
{
	SD_Error error;
	u8 slot=checkpointSlot^1U;
	uint64_t byteAddress=(uint64_t)(CHECKPOINT_SECTOR+slot)*STORE_LEN;
	u32 sequence=checkpointSequence+1U;
	memset(sector,0,sizeof(sector));
	WriteU32(sector,CHECKPOINT_MAGIC);
	WriteU32(sector+4,sequence);
	WriteU32(sector+8,epoch);
	WriteU32(sector+12,address);
	WriteU32(sector+16,protectedAddress);
	WriteU32(sector+20,ComputeCrc(sector,20U));
	error=SD_WriteBlock(sector,byteAddress,STORE_LEN);
	if(error==SD_OK)
		error=SD_WaitWriteOperation();
	if(error==SD_OK)
		error=ReadSector(byteAddress);
	if(error!=SD_OK)
		return error;
	if(ReadU32(sector)!=CHECKPOINT_MAGIC || ReadU32(sector+4)!=sequence ||
	   ReadU32(sector+8)!=epoch || ReadU32(sector+12)!=address ||
	   ReadU32(sector+16)!=protectedAddress || ReadU32(sector+20)!=ComputeCrc(sector,20U))
		return SD_DATA_CRC_FAIL;
	checkpointSequence=sequence;
	checkpointSlot=slot;
	checkpointAddress=address;
	firstProtectedAddress=protectedAddress;
	storageEpoch=epoch;
	return SD_OK;
}

static u8 HasCurrentTrailer(const u8 *trailer)
{
	return ReadU32(trailer)==RECORD_MAGIC && ReadU32(trailer+4)==storageEpoch;
}

u8 StorageMetadataIsValid(const u8 *meta,u32 address)
{
	if(!storageEpoch || address<firstProtectedAddress)
		return 1;
	return HasCurrentTrailer(meta+(RECORD_TRAILER-STORAGE_META_OFFSET)) &&
	       ReadU32(meta+18U)==address &&
	       ReadU32(meta+METADATA_CRC_BYTES)==ComputeCrc(meta,METADATA_CRC_BYTES);
}

u8 StorageRecordIsValid(const u8 *record,u32 address)
{
	if(!storageEpoch || address<firstProtectedAddress)
		return 1;
	return StorageMetadataIsValid(record+STORAGE_META_OFFSET,address) &&
	       ReadU32(record+TRAILER_CRC_OFFSET)==ComputeCrc(record,TRAILER_CRC_OFFSET);
}

SD_Error StorageCardRecover(u32 legacyAddress)
{
	SD_Error error;
	u8 slot;
	u8 signatureFound=0;
	u32 sequence;
	u32 index;
	u32 scanned;
	u8 *meta=sector+(STORAGE_META_OFFSET%STORE_LEN);
	const uint64_t metaSector=(STORAGE_META_OFFSET/STORE_LEN)*STORE_LEN;
	StorageIndexReady=0;
	timeIndexCount=0;
	checkpointReadable=0;
	checkpointSequence=0;
	checkpointSlot=1;
	storageEpoch=0;
	RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_CRC,ENABLE);
	for(slot=0;slot<2U;slot++)
	{
		IWDG_ReloadCounter();
		error=ReadSector((uint64_t)(CHECKPOINT_SECTOR+slot)*STORE_LEN);
		if(error!=SD_OK)
			return error;
		if(ReadU32(sector)!=CHECKPOINT_MAGIC)
			continue;
		signatureFound=1;
		if(ReadU32(sector+8)==0U || ReadU32(sector+16)>ReadU32(sector+12) ||
		   ReadU32(sector+20)!=ComputeCrc(sector,20U))
			continue;
		sequence=ReadU32(sector+4);
		if(storageEpoch==0U || (int32_t)(sequence-checkpointSequence)>0)
		{
			checkpointSequence=sequence;
			checkpointSlot=slot;
			storageEpoch=ReadU32(sector+8);
			checkpointAddress=ReadU32(sector+12);
			firstProtectedAddress=ReadU32(sector+16);
		}
	}
	if(signatureFound && storageEpoch==0U)
		return SD_DATA_CRC_FAIL;
	checkpointReadable=1;
	index=storageEpoch ? checkpointAddress : legacyAddress;
	if(index>0U && !TF_RECORD_FITS(index-1U,SDCardInfo.CardCapacity))
		return SD_ADDR_OUT_OF_RANGE;
	if(storageEpoch==0U && index>0U)
	{
		/* An EEPROM address can belong to a different card. Check the tail
		 * before migrating it into a checkpoint on this card. */
		error=ReadSector(TF_RECORD_BYTE_ADDRESS(index-1U)+metaSector);
		if(error!=SD_OK)
			return error;
		if(ReadU32(meta+18)!=index-1U ||
		   (ReadU32(meta+22)==0U && (meta[11]<1U || meta[11]>12U)))
			return SD_ADDR_OUT_OF_RANGE;
	}
	if(storageEpoch==0U && TF_RECORD_FITS(index,SDCardInfo.CardCapacity))
	{
		/* With no valid checkpoint, a modern record at the legacy append
		 * position means this card has already been migrated. */
		error=ReadSector(TF_RECORD_BYTE_ADDRESS(index)+metaSector);
		if(error!=SD_OK)
			return error;
		if(ReadU32(meta+(RECORD_TRAILER-STORAGE_META_OFFSET))==RECORD_MAGIC)
			return SD_DATA_CRC_FAIL;
	}
	for(scanned=0;storageEpoch && scanned<CHECKPOINT_INTERVAL &&
	    TF_RECORD_FITS(index,SDCardInfo.CardCapacity);scanned++)
	{
		IWDG_ReloadCounter();
		error=ReadSector(TF_RECORD_BYTE_ADDRESS(index)+metaSector);
		if(error!=SD_OK)
			return error;
		if(HasCurrentTrailer(meta+(RECORD_TRAILER-STORAGE_META_OFFSET)))
		{
			error=SD_ReadMultiBlocks(DataTrans_Buf,TF_RECORD_BYTE_ADDRESS(index),
			                         STORE_LEN,TF_RECORD_BLOCKS);
			if(error==SD_OK)
				error=SD_WaitReadOperation();
			if(error!=SD_OK)
				return error;
			if(HasCurrentTrailer(DataTrans_Buf+RECORD_TRAILER) &&
			   StorageRecordIsValid(DataTrans_Buf,index))
			{
				index++;
				continue;
			}
		}
		/* A damaged middle record must not turn into permission to overwrite
		 * the tail. A torn last write has no successor in this epoch. */
		if(TF_RECORD_FITS(index+1U,SDCardInfo.CardCapacity))
		{
			error=ReadSector(TF_RECORD_BYTE_ADDRESS(index+1U)+metaSector);
			if(error!=SD_OK)
				return error;
			if(HasCurrentTrailer(meta+(RECORD_TRAILER-STORAGE_META_OFFSET)) &&
			   ReadU32(meta+18U)==index+1U)
				return SD_DATA_CRC_FAIL;
		}
		break;
	}
	TF_AddX=index;
	StorageWriteError=SD_OK;
	StorageIndexReady=1;
	return SD_OK;
}

u8 StorageCardCanAppend(void)
{
	return SdCardReady && StorageIndexReady && TF_RECORD_FITS(TF_AddX,SDCardInfo.CardCapacity);
}

u8 StorageCardClear(void)
{
	u32 epoch=storageEpoch+1U;
	if(!SdCardReady || !checkpointReadable || epoch==0U)
		return 0;
	StorageWriteError=SaveCheckpoint(epoch,0,0);
	if(StorageWriteError!=SD_OK)
	{
		SdCardReady=0;
		StorageIndexReady=0;
		return 0;
	}
	TF_AddX=0;
	timeIndexCount=0;
	captureFault=0;
	StorageIndexReady=1;
	UpdateDeviceStorageAddress();
	return 1;
}

static u8 *SlotData(u32 slot)
{
	return slot<STORAGE_CCM_SLOTS ? sampleSlotsInCcm[slot] : sampleSlotsInSram[slot-STORAGE_CCM_SLOTS];
}

static void SealSlot(void)
{
	StorageSlot *slot=&slots[sealedSlots%STORAGE_QUEUE_SLOTS];
	memset(&slot->EndTime,0,sizeof(slot->EndTime));
	slot->TimeValid=SoftwareTime_Get(&slot->EndTime);
	slot->Count=slotSamples;
	slotSamples=0;
	__DMB();
	sealedSlots++;
	if(sealedSlots-releasedSlots>peakQueueDepth)
		peakQueueDepth=(u8)(sealedSlots-releasedSlots);
}

void StorageStartCapture(void)
{
	RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_CCMDATARAMEN,ENABLE);
	CoreDebug->DEMCR|=CoreDebug_DEMCR_TRCENA_Msk;
	DWT->CTRL|=DWT_CTRL_CYCCNTENA_Msk;
	sealedSlots=0;
	releasedSlots=0;
	slotSamples=0;
	recordSamples=0;
	captureFault=0;
	queueOverflow=0;
	droppedSamples=0;
	gapBeforeRecord=0;
	peakQueueDepth=0;
	maxWriteMs=0;
}

void StoragePushSample(u32 raw24)
{
	u8 *sample;
	if(queueOverflow || sealedSlots-releasedSlots>=STORAGE_QUEUE_SLOTS)
	{
		queueOverflow=1;
		if(droppedSamples<0xFFFFFFU)
			droppedSamples++;
		return;
	}
	sample=SlotData(sealedSlots%STORAGE_QUEUE_SLOTS)+slotSamples*STORAGE_SAMPLE_BYTES;
	sample[0]=(u8)(raw24>>16);
	sample[1]=(u8)(raw24>>8);
	sample[2]=(u8)raw24;
	if(++slotSamples==STORAGE_SLOT_SAMPLES)
		SealSlot();
}

static u8 WriteStorageRecord(void)
{
	u32 samples=recordSamples;
	u32 dataBytes=samples*STORAGE_SAMPLE_BYTES;
	u8 *meta=DataTrans_Buf+STORAGE_META_OFFSET;
	u32 startCycles=DWT->CYCCNT;
	u32 elapsedMs;
	recordSamples=0;
	StorageWriteError=SD_ADDR_OUT_OF_RANGE;
	if(StorageCardCanAppend())
	{
		StorageWriteError=SD_OK;
		if(storageEpoch==0U || TF_AddX-checkpointAddress>=CHECKPOINT_INTERVAL)
			StorageWriteError=SaveCheckpoint(storageEpoch ? storageEpoch : 1U,TF_AddX,
			                                 storageEpoch ? firstProtectedAddress : TF_AddX);
		if(StorageWriteError==SD_OK)
		{
			memset(DataTrans_Buf+dataBytes,0,STORAGE_DATA_BYTES-dataBytes);
			meta[10]=recordEndTime.Year;
			meta[11]=recordEndTime.Month;
			meta[12]=recordEndTime.Date;
			meta[13]=recordEndTime.Hour;
			meta[14]=recordEndTime.Min;
			meta[15]=recordEndTime.Sec;
			meta[16]=(u8)(recordEndTime.mSec>>8);
			meta[17]=(u8)recordEndTime.mSec;
			WriteU32(meta+18,TF_AddX);
			WriteU32(meta+22,samples);
			meta[26]=recordTimeValid;
			memset(meta+27,0,(size_t)(TF_RECORD_BYTES-STORAGE_META_OFFSET-27U));
			meta[27]=(u8)(gapBeforeRecord>>16);
			meta[28]=(u8)(gapBeforeRecord>>8);
			meta[29]=(u8)gapBeforeRecord;
			WriteU32(DataTrans_Buf+RECORD_TRAILER,RECORD_MAGIC);
			WriteU32(DataTrans_Buf+RECORD_TRAILER+4U,storageEpoch);
			WriteU32(DataTrans_Buf+TRAILER_CRC_OFFSET,ComputeCrc(DataTrans_Buf,TRAILER_CRC_OFFSET));
			WriteU32(meta+METADATA_CRC_BYTES,ComputeCrc(meta,METADATA_CRC_BYTES));
			BuildTimeIndex(TF_AddX,meta);
			StorageWriteError=SD_WriteMultiBlocks(DataTrans_Buf,TF_RECORD_BYTE_ADDRESS(TF_AddX),
			                                     STORE_LEN,TF_RECORD_BLOCKS);
			if(StorageWriteError==SD_OK)
				StorageWriteError=SD_WaitWriteOperation();
		}
		elapsedMs=(DWT->CYCCNT-startCycles+(SystemCoreClock/1000U)-1U)/(SystemCoreClock/1000U);
		if(elapsedMs>maxWriteMs && elapsedMs<=0xFFFFU)
			maxWriteMs=(u16)elapsedMs;
		if(StorageWriteError==SD_OK)
		{
			gapBeforeRecord=0;
			TF_AddX++;
			UpdateDeviceStorageAddress();
			PAout(2)=~PAout(2);
			PAout(3)=~PAout(3);
			return 1;
		}
		else
		{
			/* The card might have completed the write. Reconcile its tail
			 * before attempting any further append at this address. */
			SdCardReady=0;
			StorageIndexReady=0;
		}
	}
	captureFault=StorageWriteError==SD_ADDR_OUT_OF_RANGE ? STORAGE_FAULT_FULL : STORAGE_FAULT_WRITE;
	return 0;
}

/* Copy only sealed slots. Release each slot after copying, so ADC can reuse
 * it even while SDIO is programming the completed record. */
static u8 DrainStorageSlot(void)
{
	u32 index=releasedSlots%STORAGE_QUEUE_SLOTS;
	StorageSlot *slot=&slots[index];
	__DMB();
	memcpy(DataTrans_Buf+recordSamples*STORAGE_SAMPLE_BYTES,SlotData(index),
	       slot->Count*STORAGE_SAMPLE_BYTES);
	recordSamples+=slot->Count;
	recordEndTime=slot->EndTime;
	recordTimeValid=slot->TimeValid;
	__DMB();
	releasedSlots++;
	return recordSamples<STORAGE_SAMPLE_CAPACITY || WriteStorageRecord();
}

static void FlushStorage(void)
{
	IWDG_ReloadCounter();
	while(releasedSlots!=sealedSlots)
	{
		if(!DrainStorageSlot())
			break;
		IWDG_ReloadCounter();
	}
	if(recordSamples)
		WriteStorageRecord();
}

void StorageService(void)
{
	u32 interruptMask;
	if(SL_Mode || Save_Par.Mode!=11)
		return;
	if(queueOverflow)
	{
		captureFault=STORAGE_FAULT_OVERFLOW;
		/* The producer counts samples discarded during the stall while the
		 * writer finishes the contiguous prefix. Resume in a fresh record. */
		FlushStorage();
		interruptMask=__get_PRIMASK();
		__disable_irq();
		gapBeforeRecord=droppedSamples;
		droppedSamples=0;
		queueOverflow=0;
		__set_PRIMASK(interruptMask);
	}
	else if(releasedSlots!=sealedSlots)
		DrainStorageSlot();
	if(!StorageCardCanAppend() && captureFault!=STORAGE_FAULT_WRITE)
		captureFault=STORAGE_FAULT_FULL;
	if(captureFault==STORAGE_FAULT_WRITE || captureFault==STORAGE_FAULT_FULL)
	{
		SPI1_AcquisitionEnabled=0;
		Save_Par.Mode=2;
		printf("TF storage stopped: reason=%u status=%u address=%lu\r\n",
		       (unsigned)captureFault,(unsigned)StorageWriteError,(unsigned long)TF_AddX);
	}
}

u32 StorageCaptureStatus(void)
{
	return ((u32)maxWriteMs<<16)|((u32)peakQueueDepth<<8)|captureFault;
}

u8 StorageCaptureBlocked(void)
{
	return captureFault==STORAGE_FAULT_WRITE || captureFault==STORAGE_FAULT_FULL;
}

u8 StorageCaptureActive(void)
{
	return !SL_Mode && (Save_Par.Mode==1 || Save_Par.Mode==11);
}

void StopAcquisition(void)
{
	TIM_ITConfig(TIM3,TIM_IT_Update,DISABLE);
	TIM_Cmd(TIM3,DISABLE);
	SPI1_AcquisitionEnabled=0;
	TIM_ClearITPendingBit(TIM3,TIM_IT_Update);
	if(Save_Par.Mode==11 && !SL_Mode)
	{
		if(queueOverflow)
			captureFault=STORAGE_FAULT_OVERFLOW;
		if(slotSamples)
			SealSlot();
		FlushStorage();
	}
	TimCount=0;
	ResetLiveBuffers();
	LiveStartOnNextSecond=0;
}
