#include "my.h" 
#include "dma.h"
#include "sys.h" 
#include "usart.h" 
#include "math.h" 
#include "EEPROM.h" 
#include "delay.h" 
#include "stdlib.h"
#include "sdio_sd.h"
#include "../../USER/storage_record.h"
extern ADD_Par TF_Par;
extern RTC_TimeTypeDef RTC_SetTimeStruct;
extern RTC_DateTypeDef RTC_SetDateStruct;
extern RTC_TimeTypeDef RTC_TimeStruct;
extern RTC_DateTypeDef RTC_DateStruct;
extern u16 data[NUM_CH*8];//原始数据缓存
extern u8 Senddata[AD_LEN*NUM_CH];
extern u8 DataTrans_Buf[STORE_LEN*29*STORE_MUL];
//extern u8 DataTrans_Buf[DATA_LEN*AD_LEN+PAR_LEN];
extern SYS_Par Save_Par;	
extern uint32_t TF_AddX;
extern uint32_t TF_AddY;
extern u8 EEbuf[REC_LEN];
extern u8 Device_Status[REC_LEN];
extern u16 X_Par;
extern u16 Y_Par;
extern u16 Z_Par;
extern volatile u32 TimCount;
extern u8 Store_mul;
extern u8 SL_Mode;
extern volatile u8 ParameterApplyPending;
extern volatile u8 DeviceStatusPending;

#define SOFTWARE_TIME_EEPROM_START  32U
#define SOFTWARE_TIME_SLOT_SIZE     12U
#define SOFTWARE_TIME_SLOT_COUNT    16U
#define SOFTWARE_TIME_MAGIC         0xA5U

/* Read the legacy address journal only when migrating a card. */
#define STORAGE_ADDRESS_EEPROM_START 224U
#define STORAGE_ADDRESS_SLOT_SIZE     8U
#define STORAGE_ADDRESS_SLOT_COUNT    4U
#define STORAGE_ADDRESS_MAGIC         0xA6U
#define AUTO_STORAGE_EEPROM_ADDRESS   13U
#define AUTO_STORAGE_MAGIC            0xA7U
#define STORAGE_GAIN_EEPROM_ADDRESS   14U
#define STORAGE_GAIN_MAGIC            0xB2U

u8 StorageGain=0;
static u8 StorageGainConfigured=0;

void StorageGain_Load(void)
{
	u8 stored[2];
	StorageGain=Save_Par.Set_db;
	if(ee_ReadBytes(stored,STORAGE_GAIN_EEPROM_ADDRESS,2) &&
	   stored[0]==STORAGE_GAIN_MAGIC && stored[1]<=3U)
	{
		StorageGainConfigured=1;
		StorageGain=stored[1];
	}
	Device_Status[19]=StorageGain;
}

static u8 StorageGain_Save(u8 gain)
{
	u8 stored[2]={STORAGE_GAIN_MAGIC,0};
	u8 verified[2];
	stored[1]=gain;
	if(!ee_WriteBytes(stored,STORAGE_GAIN_EEPROM_ADDRESS,2))
		return 0;
	delay_ms(10);
	if(!ee_ReadBytes(verified,STORAGE_GAIN_EEPROM_ADDRESS,2) || memcmp(verified,stored,2)!=0)
		return 0;
	StorageGainConfigured=1;
	StorageGain=gain;
	return 1;
}

volatile RTC_DateTime SoftwareTime;
volatile u8 SoftwareTimeValid=0;
static volatile u8 SoftwareTimeCheckpointPending=0;
static u32 SoftwareTimeSequence=0;
static u8 SoftwareTimeSlot=SOFTWARE_TIME_SLOT_COUNT-1;

u8 AutoStorage_Load(void)
{
	u8 storedValue=0;
	if(!ee_ReadBytes(&storedValue,AUTO_STORAGE_EEPROM_ADDRESS,1))
	{
		AutoStorageArmed=0;
		return 0;
	}
	AutoStorageArmed=(storedValue==AUTO_STORAGE_MAGIC) ? 1U : 0U;
	Device_Status[20]=AutoStorageArmed ? AUTO_STORAGE_MAGIC : 0U;
	return 1;
}

u8 AutoStorage_Set(u8 armed)
{
	u8 storedValue=armed ? AUTO_STORAGE_MAGIC : 0U;
	u8 verified=0;
	if(!ee_WriteBytes(&storedValue,AUTO_STORAGE_EEPROM_ADDRESS,1))
		return 0;
	/* I2C ACK acknowledges the transfer, before the EEPROM write cycle ends. */
	delay_ms(10);
	if(!ee_ReadBytes(&verified,AUTO_STORAGE_EEPROM_ADDRESS,1) || verified!=storedValue)
		return 0;
	AutoStorageArmed=armed ? 1U : 0U;
	Device_Status[20]=AutoStorageArmed ? AUTO_STORAGE_MAGIC : 0U;
	return 1;
}

static u8 StorageAddress_Checksum(u8 *record)
{
	u8 i;
	u8 checksum=0xC3;
	for(i=1;i<=5;i++)
		checksum^=record[i];
	return checksum;
}

u8 StorageAddress_Load(void)
{
	u8 record[STORAGE_ADDRESS_SLOT_SIZE];
	u8 slot;
	u8 found=0;
	u8 bestSequence=0;
	u32 addressValue=TF_AddX;

	for(slot=0;slot<STORAGE_ADDRESS_SLOT_COUNT;slot++)
	{
		if(!ee_ReadBytes(record,
			STORAGE_ADDRESS_EEPROM_START+slot*STORAGE_ADDRESS_SLOT_SIZE,
			STORAGE_ADDRESS_SLOT_SIZE))
			continue;
		if(record[0]!=STORAGE_ADDRESS_MAGIC ||
		   record[6]!=StorageAddress_Checksum(record) ||
		   record[7]!=(u8)(~record[6]))
			continue;

		if(!found || (int8_t)(record[1]-bestSequence)>0)
		{
			found=1;
			bestSequence=record[1];
			addressValue=((u32)record[2]<<24)|((u32)record[3]<<16)|
			             ((u32)record[4]<<8)|record[5];
		}
	}

	if(found)
		TF_AddX=addressValue;
	return found;
}

static u8 SoftwareTime_DaysInMonth(u8 year,u8 month)
{
	static const u8 days[12]={31,28,31,30,31,30,31,31,30,31,30,31};
	u8 result;

	if(month<1 || month>12)
		return 0;
	result=days[month-1];
	if(month==2 && (year%4)==0)
		result=29;
	return result;
}

static u8 SoftwareTime_IsValid(u8 year,u8 month,u8 date,u8 hour,u8 minute,u8 second)
{
	u8 days=SoftwareTime_DaysInMonth(year,month);
	return days>0 && date>=1 && date<=days && hour<24 && minute<60 && second<60;
}

static u8 SoftwareTime_Checksum(u8 *record)
{
	u8 i;
	u8 checksum=0x5A;
	for(i=0;i<SOFTWARE_TIME_SLOT_SIZE-1;i++)
		checksum^=record[i];
	return checksum;
}

u8 SoftwareTime_Load(void)
{
	u8 record[SOFTWARE_TIME_SLOT_SIZE];
	u8 slot;
	u8 found=0;
	u32 sequence;
	u32 bestSequence=0;

	for(slot=0;slot<SOFTWARE_TIME_SLOT_COUNT;slot++)
	{
		if(!ee_ReadBytes(record,SOFTWARE_TIME_EEPROM_START+slot*SOFTWARE_TIME_SLOT_SIZE,
		                 SOFTWARE_TIME_SLOT_SIZE))
			continue;
		if(record[0]!=SOFTWARE_TIME_MAGIC ||
		   record[SOFTWARE_TIME_SLOT_SIZE-1]!=SoftwareTime_Checksum(record) ||
		   !SoftwareTime_IsValid(record[5],record[6],record[7],record[8],record[9],record[10]))
			continue;

		sequence=((u32)record[1]<<24)|((u32)record[2]<<16)|
		         ((u32)record[3]<<8)|record[4];
		if(!found || (int32_t)(sequence-bestSequence)>0)
		{
			found=1;
			bestSequence=sequence;
			SoftwareTimeSlot=slot;
			SoftwareTime.Year=record[5];
			SoftwareTime.Month=record[6];
			SoftwareTime.Date=record[7];
			SoftwareTime.Hour=record[8];
			SoftwareTime.Min=record[9];
			SoftwareTime.Sec=record[10];
			SoftwareTime.mSec=0;
		}
	}

	SoftwareTimeSequence=bestSequence;
	SoftwareTimeValid=found;
	SoftwareTimeCheckpointPending=0;
	return found;
}

u8 SoftwareTime_SavePending(void)
{
	u8 record[SOFTWARE_TIME_SLOT_SIZE];
	u8 invalidMagic=0;
	u8 validMagic=SOFTWARE_TIME_MAGIC;
	u8 nextSlot;
	u16 address;
	u32 nextSequence;
	RTC_DateTime snapshot;

	if(!SoftwareTimeValid || !SoftwareTimeCheckpointPending)
		return 1;

	NVIC_DisableIRQ(TIM7_IRQn);
	snapshot.Year=SoftwareTime.Year;
	snapshot.Month=SoftwareTime.Month;
	snapshot.Date=SoftwareTime.Date;
	snapshot.Hour=SoftwareTime.Hour;
	snapshot.Min=SoftwareTime.Min;
	snapshot.Sec=SoftwareTime.Sec;
	snapshot.mSec=0;
	SoftwareTimeCheckpointPending=0;
	NVIC_EnableIRQ(TIM7_IRQn);

	nextSequence=SoftwareTimeSequence+1U;
	nextSlot=(SoftwareTimeSlot+1U)%SOFTWARE_TIME_SLOT_COUNT;
	address=SOFTWARE_TIME_EEPROM_START+nextSlot*SOFTWARE_TIME_SLOT_SIZE;
	record[0]=SOFTWARE_TIME_MAGIC;
	record[1]=(nextSequence>>24)&0xFF;
	record[2]=(nextSequence>>16)&0xFF;
	record[3]=(nextSequence>>8)&0xFF;
	record[4]=nextSequence&0xFF;
	record[5]=snapshot.Year;
	record[6]=snapshot.Month;
	record[7]=snapshot.Date;
	record[8]=snapshot.Hour;
	record[9]=snapshot.Min;
	record[10]=snapshot.Sec;
	record[11]=SoftwareTime_Checksum(record);

	/* 最后写入有效标记；掉电导致的半条记录不会在下次启动时被采用。 */
	if(!ee_WriteBytes(&invalidMagic,address,1) ||
	   !ee_WriteBytes(&record[1],address+1,SOFTWARE_TIME_SLOT_SIZE-1) ||
	   !ee_WriteBytes(&validMagic,address,1))
	{
		SoftwareTimeCheckpointPending=1;
		return 0;
	}

	SoftwareTimeSequence=nextSequence;
	SoftwareTimeSlot=nextSlot;
	return 1;
}

u8 SoftwareTime_Set(u8 year,u8 month,u8 date,u8 hour,u8 minute,u8 second)
{
	if(!SoftwareTime_IsValid(year,month,date,hour,minute,second))
		return 0;

	NVIC_DisableIRQ(TIM7_IRQn);
	SoftwareTime.Year=year;
	SoftwareTime.Month=month;
	SoftwareTime.Date=date;
	SoftwareTime.Hour=hour;
	SoftwareTime.Min=minute;
	SoftwareTime.Sec=second;
	SoftwareTime.mSec=0;
	SoftwareTimeValid=1;
	SoftwareTimeCheckpointPending=1;
	TIM7->CNT=0;
	NVIC_EnableIRQ(TIM7_IRQn);
	return SoftwareTime_SavePending();
}

static void SoftwareTime_AdvanceSecond(volatile RTC_DateTime *timeValue)
{
	u8 days;
	timeValue->Sec++;
	if(timeValue->Sec<60)
		return;
	timeValue->Sec=0;
	timeValue->Min++;
	if(timeValue->Min<60)
		return;
	timeValue->Min=0;
	timeValue->Hour++;
	if(timeValue->Hour<24)
		return;
	timeValue->Hour=0;
	timeValue->Date++;
	days=SoftwareTime_DaysInMonth(timeValue->Year,timeValue->Month);
	if(timeValue->Date<=days)
		return;
	timeValue->Date=1;
	timeValue->Month++;
	if(timeValue->Month<=12)
		return;
	timeValue->Month=1;
	timeValue->Year=(timeValue->Year+1U)%100U;
}

void SoftwareTime_Tick(void)
{
	LiveStartOnNextSecond=1;
	if(!SoftwareTimeValid)
		return;
	SoftwareTime_AdvanceSecond(&SoftwareTime);
	if(SoftwareTime.Sec==0)
		SoftwareTimeCheckpointPending=1;
}

u8 SoftwareTime_Get(RTC_DateTime *timeValue)
{
	u32 interruptMask;
	u32 timerCount;
	u8 pending;
	if(!SoftwareTimeValid || timeValue==0)
		return 0;

	/* TIM7 and ADC DMA use the same preemption priority. A DMA interrupt
	 * can run with the timer update pending, after CNT has already wrapped. */
	interruptMask=__get_PRIMASK();
	__disable_irq();
	timeValue->Year=SoftwareTime.Year;
	timeValue->Month=SoftwareTime.Month;
	timeValue->Date=SoftwareTime.Date;
	timeValue->Hour=SoftwareTime.Hour;
	timeValue->Min=SoftwareTime.Min;
	timeValue->Sec=SoftwareTime.Sec;
	pending=(TIM7->SR&TIM_SR_UIF)!=0;
	timerCount=TIM7->CNT;
	if(!pending && (TIM7->SR&TIM_SR_UIF))
	{
		pending=1;
		timerCount=TIM7->CNT;
	}
	__set_PRIMASK(interruptMask);

	if(pending)
		SoftwareTime_AdvanceSecond(timeValue);
	/* TIME7_Init(10000,8400): 10 timer counts per millisecond. */
	timeValue->mSec=(u16)(timerCount/10U);
	return 1;
}

u8 StorageCodeToRate(u8 storageCode)
{
	if(storageCode >= 0x20 && storageCode <= 0x23)
		return storageCode - 0x20;

	return 0;
}

void UpdateDeviceStorageAddress(void)
{
	u32 addressSnapshot=TF_AddX;

	/* Bytes 9..16 are the 64-bit record index field in the status frame. */
	Device_Status[5]=0x53; /* 'S' */
	Device_Status[6]=0x54; /* 'T' */
	Device_Status[7]=0x41; /* 'A' */
	Device_Status[9]=0;
	Device_Status[10]=0;
	Device_Status[11]=0;
	Device_Status[12]=0;
	Device_Status[13]=(addressSnapshot>>24)&0xFF;
	Device_Status[14]=(addressSnapshot>>16)&0xFF;
	Device_Status[15]=(addressSnapshot>>8)&0xFF;
	Device_Status[16]=addressSnapshot&0xFF;
}

void Usart_SendFloatDat(USART_TypeDef *USARTx , float data)
{
	u8 i;
	u8 array[4];
	
	*(float*)array = data;
   
   for (i=0;i<4;i++)
   {   
   	 USART_SendData(USARTx, *(array+i));
     while( USART_GetFlagStatus(USARTx,USART_FLAG_TXE) == RESET);
   }
}

void Usart_SendFloatBuf(USART_TypeDef *USARTx,float *BUFF,u16 len)
{
	while(len--)
	{
		Usart_SendFloatDat(USARTx,*BUFF++);
	}
}

u16 calculation_function(u32 count,u16 num,u16 arr)
{
	u16 i,j,k;
	u16 x,y,z,m;
	
//		for(i=0;i<AD_LEN;i++)	//写在中断函数配合使用
//			DataLoad_Buf[TimCount/X_Par][(TimCount%X_Par)*AD_LEN+i]=data[i];//写在中断函数配合使用
	
	
	X_Par=count/arr;
	Y_Par=(count-DATA_LEN)%arr;
	x=X_Par-num;
	y=ceil((float)X_Par/(float)x);
	m=X_Par<Y_Par?X_Par:Y_Par;
	
	for(i=0;i<arr;i++)
	{
		for(k=0;k<x;k++)
		{
			for(j=1+pow(0,k)*((i/Y_Par)<1);j<y;j++)
			{
				if(j+k*y<X_Par)
				{		
//					DataTrans_Buf[z++]=DataLoad_Buf[i][j+k*y];//
				}
		  }
		}
	}
///////////////////////////////////////////////////////////////////////////////////////////
	for(i=0;i<m;i++)
	{
//		DataTrans_Buf[z++]=DataLoad_Buf[arr][i];//		
	}
	if(X_Par<Y_Par)
	{	
		for(i=0;i<(Y_Par-X_Par);i++)
		{
//			DataTrans_Buf[z++]=DataLoad_Buf[arr+1][i];
		}
	}	
	return z;
}



void calculation_function2(u32 count,u16 num,u16 arr)
{	
	u8 i;
	u8 dif=5;//Y_Par取最小值时，他们之间的误差范围
	u16 element,mindata;
	
	X_Par=count/arr;
	mindata=(count-DATA_LEN*Store_mul)%arr;
	if(mindata==0)
	{	
		mindata=arr;
		X_Par=X_Par-1;
	}
	if(abs((int)mindata-(int)Y_Par)<dif)
		Y_Par=mindata<Y_Par?mindata:Y_Par;//取小，小于号改大于号就是取大
	else
		Y_Par=mindata;
	
	element=ceil((float)X_Par/(float)(X_Par-num));//向上取整
	
	if(Save_Par.Set_rate==0x03)
	{
		if((((TimCount%X_Par)%element!=0 && TimCount<X_Par*arr) && !((TimCount%X_Par)==element/2 && TimCount<X_Par*arr)) 
			|| (TimCount>=X_Par*arr && Z_Par<DATA_LEN*Store_mul))
		{
			for(i=0;i<AD_LEN;i++)	
				DataTrans_Buf[Z_Par*AD_LEN+i]=Senddata[i];
			Z_Par++;
		}
	}	
	else
	{
		if((((TimCount%X_Par)%element!=0 && TimCount<X_Par*arr) && !((TimCount%X_Par)==element/2 && TimCount>=X_Par*arr)) 
			|| (TimCount>=X_Par*arr && Z_Par<DATA_LEN*Store_mul))
		{
			for(i=0;i<AD_LEN;i++)	
				DataTrans_Buf[Z_Par*AD_LEN+i]=Senddata[i];
			Z_Par++;
		}		
	}
	
	
}

/*临时变量*/


int32_t value[NUM_CH];//每个通道数据24位
uint64_t uv_value[NUM_CH];//每个通道uv值缓存
int32_t  my_value[NUM_CH];//最终输出值
float Voltage[NUM_CH];
int32_t tvalue;
float temp0=1.200,temp1=0.900;
float temp2[64];
u16 tempnum;

void SPI_RECV_FLOAT(u8 ch)
{
	u16 i;
	
	for(i=0;i<ch;i++)	//处理每通道数据
	{
		tvalue = (Senddata[(i<<2)+1]<<16) + (Senddata[(i<<2)+2]<<8) + Senddata[(i<<2)+3];//24位数据
		value[i] = tvalue;//24位数据
		
		value[i]&=0x00FFFFFF;
		if(value[i]>0x7FFFFF)   
			value[i]|=0xff000000;
		
		Voltage[i]=(10.0/0x7FFFFF)*value[i];///(83.0/68.0);	
	}
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//	if((Voltage[0]<temp1) || (Voltage[0]>temp0))
//	{
//		temp2[tempnum++]=Voltage[0];
//		if(tempnum==64)
//			tempnum=0;
//	}
}


void rec_data_process(u8 *buf,u32 len)
{
	u8 alreadyStopped;
	uint32_t temp=0;

	if(len>=10 && StorageCaptureActive() && buf[0]==0x0F && buf[9]==0xF0)
	{
		/* Only the dedicated storage-stop request may end this acquisition. */
		Device_Status[17]=0xC5;
		Device_Status[18]=len==17 ? buf[6] : buf[3];
		DeviceStatusPending=1;
		return;
	}
	
	if(len==10 && buf[0]==0x0F && buf[9]==0xF0)//0F 0A 03 00 00 00 00 00 01 F0
	{
		alreadyStopped=(Save_Par.Mode==0x02 && !(TIM3->CR1 & TIM_CR1_CEN) &&
		                !SPI1_AcquisitionEnabled);
		StopAcquisition();
		Save_Par.Mode=buf[2];
		Device_Status[17]=0;
		Device_Status[18]=0;
		/* 收到上位机控制命令即回到在线模式。修复自存储运行一段
		 * 时间后重新设置参数、再次拔线无法重新进入采集的问题。 */
		SL_Mode=1;
		Store_mul=1;
		if(Save_Par.Mode==0x01)
			LiveStartOnNextSecond=0;
		if(Save_Par.Mode==0x02)
		{
			TF_Par.Read_En=0;
			if(buf[7]==0xC2)
			{
				/* Echo the request tag after sampling and live TX are stopped. */
				Device_Status[17]=alreadyStopped ? 0xC3 : 0xC2;
				Device_Status[18]=buf[3];
			}
		}
		if(Save_Par.Mode==0x03)
		{				
			if(buf[7]==0x01)//内存卡清0
			{	
				Device_Status[17]=StorageCardClear() ? 0xC1 : 0xC4;
				ParameterApplyPending=1;
			}	
			else
			{
				Save_Par.AddressID=buf[1];
				Save_Par.Set_rate=buf[3]<=3U ? buf[3] : 0U;
				Save_Par.Set_db=(buf[4]<=0x03)?buf[4]:0x00;
				Save_Par.Set_ch=buf[8];
				Device_Status[20]=0;
				/* 参数和“下次上电自动采集”标志必须在回复上位机前
				 * 落入EEPROM，避免保存后立即断电仍使用旧参数。 */
				if(EEPROM_RW(1,EEbuf))
					AutoStorage_Set(1);
				ParameterApplyPending=1;
			}		
		}		
		Device_Status[1]=Save_Par.AddressID;
		Device_Status[2]=Save_Par.Mode;		
		Device_Status[3]=Save_Par.Set_rate;
		Device_Status[4]=Save_Par.Set_db;
		Device_Status[8]=Save_Par.Set_ch;	
		
		UpdateDeviceStorageAddress();
		DeviceStatusPending=1;
		
	}
	else if(len==17 && buf[0]==0x0F && buf[9]==0xF0 && buf[16]==0xF1)// parameter and time command
	{
		StopAcquisition();
		Save_Par.Mode=buf[2];
		Device_Status[17]=0;
		SL_Mode=1;
		Store_mul=1;
		if(Save_Par.Mode==0x01)
			LiveStartOnNextSecond=0;
		if(Save_Par.Mode==0x03)
		{				
			if(buf[7]==0x01)
			{	
				Device_Status[17]=StorageCardClear() ? 0xC1 : 0xC4;
				ParameterApplyPending=1;
			}	
			else
			{
				u8 storedOk=1;
				Device_Status[20]=0;
				if(buf[6]!=0xB2)
				{
					Save_Par.AddressID=buf[1];
					Save_Par.Set_rate=(buf[3]<=3U) ? buf[3] : 0U;
					Save_Par.Set_db=(buf[4]<=3U) ? buf[4] : 0U;
					if(!StorageGainConfigured)
						StorageGain=Save_Par.Set_db;
				}
				if(buf[6]!=0xB1)
				{
					Save_Par.Set_ch=buf[8];
					if(buf[6]==0xB2)
						storedOk=StorageGain_Save((buf[5]<=3U) ? buf[5] : 0U);
					if(!SoftwareTime_Set(buf[10],buf[11],buf[12],buf[13],buf[14],buf[15]))
						storedOk=0;
				}
				Device_Status[17]=buf[6];
				Device_Status[19]=StorageGain;
				if(EEPROM_RW(1,EEbuf) && storedOk)
				{
					if(buf[6]==0xB1)
						Device_Status[20]=AUTO_STORAGE_MAGIC;
					else
						AutoStorage_Set(1);
				}
				ParameterApplyPending=1;
			}
		}
		
		Device_Status[1]=Save_Par.AddressID;
		Device_Status[2]=Save_Par.Mode;		
		Device_Status[3]=Save_Par.Set_rate;
		Device_Status[4]=Save_Par.Set_db;		
		Device_Status[8]=Save_Par.Set_ch;		
		UpdateDeviceStorageAddress();
		DeviceStatusPending=1;
	}
	if(len==20 && buf[0]==0x0F && buf[9]==0xF0 && buf[14]==0xFF && buf[19]==0xF2)// history command
	{
		Save_Par.Mode=buf[2];
		if(Save_Par.Mode==0x01)
			LiveStartOnNextSecond=0;
		if(Save_Par.Mode==0x03)
		{
			/* Stop the realtime producer before SD data is read into the shared
			 * transfer buffer.  A frame already in the TCP path is discarded by
			 * the history synchronization marker. */
			StopAcquisition();
			SL_Mode=1;
			Store_mul=1;
			TF_Par.Start_Add=((temp|buf[10])<<24)|((temp|buf[11])<<16)|((temp|buf[12])<<8)|((temp|buf[13]));	
			TF_Par.End_Add=((temp|buf[15])<<24)|((temp|buf[16])<<16)|((temp|buf[17])<<8)|((temp|buf[18]));	
			if(StorageIndexReady && TF_Par.Start_Add <= TF_Par.End_Add &&
				TF_Par.End_Add < TF_AddX &&
				TF_RECORD_FITS(TF_Par.Start_Add, SDCardInfo.CardCapacity) &&
				TF_RECORD_FITS(TF_Par.End_Add, SDCardInfo.CardCapacity))
			{
				TF_Par.Add_Len=TF_Par.End_Add-TF_Par.Start_Add+1;
				TF_Par.Read_En=1;
			}
			else
			{
				TF_Par.Add_Len=0;
				TF_Par.Read_En=0;
			}
		}
		else if(Save_Par.Mode==0x02)//中止命令
		{
			TF_Par.Read_En=0;
			TF_AddY=0;
		}
	}
//EEPROM存储	
}

u8 EEPROM_RW(u8 rw,u8 *buf)
{
	u8 verified[5];
	if(rw==0)
	{
		if(!ee_ReadBytes(buf,0,13))
			return 0;
		TF_AddX=((u32)buf[4]<<24)|((u32)buf[5]<<16)|((u32)buf[6]<<8)|buf[7];
		Save_Par.AddressID=buf[8];
		Save_Par.Mode=2;
		Save_Par.Set_rate=buf[10]=buf[10]<=3U ? buf[10] : 0U;
		Save_Par.Set_db=buf[11]=buf[11]<=3U ? buf[11] : 0U;
		Save_Par.Set_ch=buf[12];
		return 1;
	}
	if(rw!=1)
		return 0;

	buf[8]=Save_Par.AddressID;
	buf[9]=Save_Par.Mode;
	buf[10]=Save_Par.Set_rate;
	buf[11]=Save_Par.Set_db;
	buf[12]=Save_Par.Set_ch;
	if(!ee_WriteBytes(buf+8,8,5))
		return 0;
	delay_ms(10);
	return ee_ReadBytes(verified,8,5) && memcmp(verified,buf+8,5)==0;
}








