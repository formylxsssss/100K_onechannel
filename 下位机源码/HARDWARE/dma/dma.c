#include "dma.h"																			  
#include "sdio_sd.h"
#include "../../USER/storage_record.h"
#include "delay.h"		 
//////////////////////////////////////////////////////////////////////////////////	 
//u8 testdata[NUM_CH*16];
extern volatile u32 TimCount;
extern u16 data[NUM_CH*8];//原始数据缓存
#define AD7768_CHANNEL_COUNT       8U
#define AD7768_RESULT_BYTES        4U
#define AD7768_SERIAL_FRAME_BYTES  (AD7768_CHANNEL_COUNT*AD7768_RESULT_BYTES)
#define AD7768_DMA_BATCH_FRAMES    32U
#define AD7768_DMA_BATCH_BYTES     (AD7768_SERIAL_FRAME_BYTES*AD7768_DMA_BATCH_FRAMES)
static volatile u8 SPI1_RxDmaBuffer[AD7768_DMA_BATCH_BYTES*2U];
static u16 SPI1_Channel0BitOffset=0xFFFFU;
static u8 SPI1_PreviousTail[4];
static u8 SPI1_DeferredWord=0;
static u8 SPI1_PhaseSettleBatches=0;
static u8 SPI1_PhaseSearchDelay=0;
static u8 SPI1_InvalidHeaderCount=0;
volatile u32 SPI1_ValidSampleCount=0;
static u16 SPI1_ConversionStride=AD7768_SERIAL_FRAME_BYTES;
static u16 SPI1_ConversionsPerBatch=AD7768_DMA_BATCH_FRAMES;

extern u8 DataTrans_Buf[STORE_LEN*29*STORE_MUL];
extern volatile u8 LiveBufferReady[LIVE_BUFFER_COUNT];
extern volatile u8 LiveWriteIndex;
extern volatile u8 LiveCaptureEnabled;
extern volatile u32 LiveFrameDropCount;
extern u8 Senddata[AD_LEN];
extern u8 SL_Mode;
extern u32 False_data[64];
extern u16 falsenum;
extern SYS_Par Save_Par;

volatile u8 SPI1_AcquisitionEnabled=0;

static void SPI1_StoreChannel0Sample(u8 status,u32 raw24)
{
	u16 i;
	u8 currentLiveBuffer;

	if((status&0xF7U)!=0x10U)
	{
		if(SPI1_InvalidHeaderCount<8U)
			SPI1_InvalidHeaderCount++;
		False_data[falsenum++]=((u32)status<<24)|(raw24&0x00FFFFFFUL);
		if(falsenum>=64U)
			falsenum=0;
		return;
	}
	if(SPI1_InvalidHeaderCount>=8U)
		return;
	SPI1_InvalidHeaderCount=0;
	SPI1_ValidSampleCount++;

	Senddata[0]=status;
	Senddata[1]=(raw24>>16)&0xFFU;
	Senddata[2]=(raw24>>8)&0xFFU;
	Senddata[3]=raw24&0xFFU;

	if(SL_Mode)
	{
		currentLiveBuffer=LiveWriteIndex;
		if(TimCount==0U)
			LiveCaptureEnabled=!LiveBufferReady[currentLiveBuffer];
		if(LiveCaptureEnabled)
		{
			if(TimCount==0U)
			{
				DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+0]=0xFF;
				DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+1]=0xEE;
				DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+2]=0xEE;
				DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+3]=0xFF;
			}
			for(i=0;i<AD_LEN;i++)
				DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+LIVE_DATA_OFFSET+TimCount*AD_LEN+i]=Senddata[i];
		}
	}
	else
	{
		StoragePushSample(raw24);
		return;
	}

	TimCount++;
	if(TimCount>=DATA_LEN)
	{
		TimCount=0;
		if(LiveCaptureEnabled)
		{
			currentLiveBuffer=LiveWriteIndex;
			memcpy(&DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+LIVE_META_OFFSET],
			       &DataTrans_Buf[LIVE_META_OFFSET],
			       LIVE_FRAME_LEN-LIVE_META_OFFSET);
			DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+LIVE_META_OFFSET+21U]=0xD6;
			DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+LIVE_META_OFFSET+22U]=(u8)(LiveFrameDropCount>>24);
			DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+LIVE_META_OFFSET+23U]=(u8)(LiveFrameDropCount>>16);
			DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+LIVE_META_OFFSET+24U]=(u8)(LiveFrameDropCount>>8);
			DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+LIVE_META_OFFSET+25U]=(u8)LiveFrameDropCount;
			LiveBufferReady[currentLiveBuffer]=1;
			LiveWriteIndex=(currentLiveBuffer+1U)%LIVE_BUFFER_COUNT;
		}
		else
		{
			LiveFrameDropCount++;
		}
	}
}

static u32 SPI1_ReadSerialWord(volatile u8 *buffer,u32 bitOffset)
{
	u32 byteOffset=bitOffset>>3;
	u8 shift=(u8)(bitOffset&7U);
	u32 word=((u32)buffer[byteOffset]<<24)|
	         ((u32)buffer[byteOffset+1U]<<16)|
	         ((u32)buffer[byteOffset+2U]<<8)|
	         buffer[byteOffset+3U];
	if(shift)
		word=(word<<shift)|((u32)buffer[byteOffset+4U]>>(8U-shift));
	return word;
}

static u8 SPI1_ReadSerialHeader(volatile u8 *buffer,u32 bitOffset)
{
	u32 byteOffset=bitOffset>>3;
	u8 shift=(u8)(bitOffset&7U);
	u8 header=buffer[byteOffset];
	if(shift)
		header=(u8)((header<<shift)|(buffer[byteOffset+1U]>>(8U-shift)));
	return header;
}

static void SPI1_ProcessCompletedBatch(volatile u8 *completedBuffer)
{
	u16 frame;
	u16 bitOffset;
	u16 bestBitOffset=0;
	u16 bestScore=0;
	u16 score;
	u32 word;
	u32 headerOffset;
	u8 channel;
	u8 ties=0;
	u16 singleChannelOffset=0;
	u8 singleChannelMatches=0;
	u16 strideBits=SPI1_ConversionStride*8U;
	u16 tailBits;
	u8 i;
	uint64_t joined;
	u8 startBit;

	/* DCLK is continuous and SPI can restart at any bit phase.  Find the
	 * 32-bit channel-0 word by scanning the complete conversion interval for
	 * the settled sinc5/channel-0 header (0x10). */
	if(SPI1_Channel0BitOffset==0xFFFFU)
	{
		if(SPI1_PhaseSearchDelay)
		{
			SPI1_PhaseSearchDelay--;
			return;
		}
		for(bitOffset=0;bitOffset<strideBits;bitOffset++)
		{
			score=0;
			/* Require repeated channel-0 headers. Bit 3 may indicate saturation. */
			for(frame=0;frame<3U;frame++)
			{
				headerOffset=(u32)frame*strideBits+bitOffset;
				if((SPI1_ReadSerialHeader(completedBuffer,headerOffset)&0xF7U)!=0x10U)
					break;
			}
			if(frame!=3U)
				continue;
			/* A single populated DOUT slot can leave every other slot low.
			 * Require a unique candidate with seven empty adjacent words. */
			for(frame=0;frame<3U;frame++)
			{
				for(channel=1;channel<AD7768_CHANNEL_COUNT;channel++)
				{
					headerOffset=(u32)frame*strideBits+bitOffset+(u32)channel*32U;
					if(SPI1_ReadSerialWord(completedBuffer,headerOffset)!=0U)
						break;
				}
				if(channel!=AD7768_CHANNEL_COUNT)
					break;
			}
			if(frame==3U && singleChannelMatches<2U)
			{
				singleChannelOffset=bitOffset;
				singleChannelMatches++;
			}
			/* Adjacent serialized channel IDs distinguish real headers from
			 * repeated data bits that look like channel 0. */
			for(frame=0;frame<3U;frame++)
				for(channel=1;channel<AD7768_CHANNEL_COUNT;channel++)
				{
					headerOffset=(u32)frame*strideBits+bitOffset+(u32)channel*32U;
					if((SPI1_ReadSerialHeader(completedBuffer,headerOffset)&0x17U)==(0x10U|channel))
						score++;
				}
			if(score>bestScore)
			{
				bestScore=score;
				bestBitOffset=bitOffset;
				ties=0;
			}
			else if(score==bestScore)
				ties=1;
		}
		if(bestScore>=6U && !ties)
			SPI1_Channel0BitOffset=bestBitOffset;
		else if(singleChannelMatches==1U)
			SPI1_Channel0BitOffset=singleChannelOffset;
		else
		{
			SPI1_PhaseSearchDelay=7U;
			return;
		}
		SPI1_InvalidHeaderCount=0;
	}

	/* Complete the previous batch's final word if it crossed the DMA boundary. */
	if(SPI1_DeferredWord)
	{
		joined=0;
		for(i=0;i<4U;i++)
			joined=(joined<<8)|SPI1_PreviousTail[i];
		for(i=0;i<4U;i++)
			joined=(joined<<8)|completedBuffer[i];
		tailBits=strideBits-SPI1_Channel0BitOffset;
		startBit=(u8)(32U-tailBits);
		word=(u32)(joined>>(32U-startBit));
		SPI1_StoreChannel0Sample((u8)(word>>24),word&0x00FFFFFFUL);
	}

	if(SPI1_Channel0BitOffset<=strideBits-32U)
	{
		for(frame=0;frame<SPI1_ConversionsPerBatch;frame++)
		{
			word=SPI1_ReadSerialWord(completedBuffer,
				(u32)frame*strideBits+SPI1_Channel0BitOffset);
			SPI1_StoreChannel0Sample((u8)(word>>24),word&0x00FFFFFFUL);
		}
		SPI1_DeferredWord=0;
	}
	else
	{
		for(frame=0;frame<SPI1_ConversionsPerBatch-1U;frame++)
		{
			word=SPI1_ReadSerialWord(completedBuffer,
				(u32)frame*strideBits+SPI1_Channel0BitOffset);
			SPI1_StoreChannel0Sample((u8)(word>>24),word&0x00FFFFFFUL);
		}
		for(i=0;i<4U;i++)
			SPI1_PreviousTail[i]=completedBuffer[AD7768_DMA_BATCH_BYTES-4U+i];
		SPI1_DeferredWord=1;
	}
	if(SPI1_InvalidHeaderCount>=8U)
	{
		SPI1_Channel0BitOffset=0xFFFFU;
		SPI1_DeferredWord=0;
		if(SL_Mode)
			TimCount=0;
	}
}

/*
 * AD7768 asserts DRDY only one DCLK before the 8-bit header starts.  Starting
 * DMA from the DRDY ISR is therefore too late and leaves the SPI receiver in
 * the middle of a 32-bit result.  DCLK is idle low for most of every sample
 * period, so wait for a quiet interval, reset the SPI receive state there and
 * arm DMA before the next frame begins.
 */
static void SPI1_WaitForDclkIdle(void)
{
	u32 timeout=200000;
	u16 lowCount=0;

	while(timeout--)
	{
		if((GPIOA->IDR & GPIO_Pin_5)==0)
		{
			if(++lowCount>=64)
				break;
		}
		else
		{
			lowCount=0;
		}
	}
}

void SPI1_DMA_RequestSync(void)
{
	volatile u16 discard;
	u16 i;

	DMA_Cmd(DMA2_Stream2, DISABLE);
	while(DMA_GetCmdStatus(DMA2_Stream2)!=DISABLE){}

	SPI1_WaitForDclkIdle();
	/* Ignore the first 64 DMA batches after every ADC reconfiguration.  They
	 * can contain digital-filter settling data and previously caused the phase
	 * search to lock onto an all-zero channel slot.  With a continuous
	 * 32.768 MHz DCLK and 1024-byte batches, the delay is about 16 ms. */
	SPI1_ConversionStride=AD7768_SERIAL_FRAME_BYTES<<Save_Par.Set_rate;
	SPI1_ConversionsPerBatch=AD7768_DMA_BATCH_BYTES/SPI1_ConversionStride;
	SPI1_Channel0BitOffset=0xFFFFU;
	SPI1_PhaseSearchDelay=0;
	SPI1_InvalidHeaderCount=0;
	SPI1_PhaseSettleBatches=64U;
	SPI1_DeferredWord=0;
	SPI_Cmd(SPI1, DISABLE);
	while(SPI_I2S_GetFlagStatus(SPI1, SPI_I2S_FLAG_RXNE)!=RESET)
		discard=SPI_I2S_ReceiveData(SPI1);
	discard=SPI1->SR;
	(void)discard;

	/* Decimation changes the interval between conversions, not the 8-channel
	 * serial payload length.  Every AD7768 result frame is always 32 bytes. */
	for(i=0;i<AD7768_DMA_BATCH_BYTES*2U;i++)
		SPI1_RxDmaBuffer[i]=0;
	DMA2_Stream2->M0AR=(u32)&SPI1_RxDmaBuffer[0];
	DMA2_Stream2->M1AR=(u32)&SPI1_RxDmaBuffer[AD7768_DMA_BATCH_BYTES];
	DMA2_Stream2->NDTR=AD7768_DMA_BATCH_BYTES;
	DMA2_Stream2->CR&=~DMA_SxCR_CT;
	DMA_ClearFlag(DMA2_Stream2, DMA_FLAG_TCIF2 | DMA_FLAG_HTIF2 |
		DMA_FLAG_TEIF2 | DMA_FLAG_DMEIF2 | DMA_FLAG_FEIF2);
	DMA_Cmd(DMA2_Stream2, ENABLE);
	SPI_Cmd(SPI1, ENABLE);
}

void SPI1_DMA_Config(void)
{
	DMA_InitTypeDef DMA_InitStructure;	
	NVIC_InitTypeDef NVIC_InitStructure;
	RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_DMA2, ENABLE);
	
	/* DMA RX config */
	DMA_DeInit(DMA2_Stream2);
  while (DMA_GetCmdStatus(DMA2_Stream2) != DISABLE){}//等待DMA可配置 
		
	DMA_InitStructure.DMA_Channel = DMA_Channel_3;                            // DMA 通道
	DMA_InitStructure.DMA_PeripheralBaseAddr = (u32)&SPI1->DR;                  //  外设地址
	DMA_InitStructure.DMA_Memory0BaseAddr = (u32)&SPI1_RxDmaBuffer[0];
	DMA_InitStructure.DMA_DIR = DMA_DIR_PeripheralToMemory;                   //DMA 传输方向
	DMA_InitStructure.DMA_BufferSize =AD7768_DMA_BATCH_BYTES;              // 1024 continuous DCLK bytes per DMA target
	DMA_InitStructure.DMA_PeripheralInc = DMA_PeripheralInc_Disable;          //  外设地址自增  取消
	DMA_InitStructure.DMA_MemoryInc = DMA_MemoryInc_Enable;                   // 内存地址自增  使能
	DMA_InitStructure.DMA_MemoryDataSize = DMA_MemoryDataSize_Byte;
	DMA_InitStructure.DMA_PeripheralDataSize = DMA_PeripheralDataSize_Byte;
	DMA_InitStructure.DMA_Mode = DMA_Mode_Circular;
	DMA_InitStructure.DMA_Priority = DMA_Priority_High;                     // 优先级 中等
	DMA_InitStructure.DMA_FIFOMode = DMA_FIFOMode_Disable;                    //不使用 FIFO
	DMA_InitStructure.DMA_FIFOThreshold = DMA_FIFOThreshold_Full;             //
	DMA_InitStructure.DMA_MemoryBurst = DMA_MemoryBurst_Single;               //
	DMA_InitStructure.DMA_PeripheralBurst = DMA_PeripheralBurst_Single;       //
	DMA_Init(DMA2_Stream2, &DMA_InitStructure);                               //初始化
	DMA_DoubleBufferModeConfig(DMA2_Stream2, (u32)&SPI1_RxDmaBuffer[AD7768_DMA_BATCH_BYTES], DMA_Memory_0);
	DMA_DoubleBufferModeCmd(DMA2_Stream2, ENABLE);
	DMA_ITConfig(DMA2_Stream2,DMA_IT_TC,ENABLE);
	NVIC_InitStructure.NVIC_IRQChannel=DMA2_Stream2_IRQn;
	NVIC_InitStructure.NVIC_IRQChannelPreemptionPriority=0x00;
	NVIC_InitStructure.NVIC_IRQChannelSubPriority=0x01;
	NVIC_InitStructure.NVIC_IRQChannelCmd=ENABLE;
	NVIC_Init(&NVIC_InitStructure);
	                                                                                                                   
	/* Stream 3 belongs to SDIO. SPI1 is receive-only. */
	SPI_I2S_DMACmd(SPI1,SPI_I2S_DMAReq_Rx,ENABLE);

	/* Arm while DCLK is idle, before the following AD7768 data frame. */
	SPI1_DMA_RequestSync();
}

uint8_t SPI1_DMA_RX(void)
{
	/* Samples are consumed in eight-frame batches by DMA2_Stream2_IRQHandler.
	 * Keep this legacy entry point so the old EXTI handler remains harmless. */
	return 0;

#if 0

//	DMA_Cmd(DMA2_Stream2, DISABLE);                                         //  关闭 DMA 
//	DMA_Cmd(DMA2_Stream3, DISABLE);                                         //  关闭 DMA 
                                                                                                                   
//	DMA_SetCurrDataCounter(DMA2_Stream2, (uint16_t)length);                 // 设置 DMA的传输参数 
//	DMA_SetCurrDataCounter(DMA2_Stream3, (uint16_t)length);                 // 设置 DMA的传输参数 
 
//	DMA2_Stream2->CR|=(1<<10);																							//收发数据存储地址自增
//	DMA2_Stream3->CR|=(1<<10);																							//收发数据存储地址自增

//	DMA2_Stream2->M0AR = (uint32_t)DataLoad_Buf+TimCount*AD_LEN;               //  设置 内存的起始地址
//	DMA2_Stream3->M0AR = (uint32_t)tx_buf;                                  //  设置 内存的起始地址
                                                                                                                      
	SPI1->DR;   
	//  读取一次DR清除标志位                                    
//	while(SPI_I2S_GetFlagStatus(SPI1, SPI_I2S_FLAG_RXNE) == RESET);                                                                                                                    
//	while(SPI_I2S_GetFlagStatus(SPI1, SPI_I2S_FLAG_TXE) == RESET);          //   等待发送区为空
	                                                                                                                    
	DMA_Cmd(DMA2_Stream2, ENABLE);                                          //  打开 DMA  开始发送
//	DMA_Cmd(DMA2_Stream3, ENABLE);                                          //  打开 DMA  开始接收
	    
//  SPI_I2S_DMACmd(SPI1,SPI_I2S_DMAReq_Rx,ENABLE);
//  SPI_I2S_DMACmd(SPI1,SPI_I2S_DMAReq_Tx,ENABLE);
	
	while( DMA_GetFlagStatus(DMA2_Stream2, DMA_FLAG_TCIF2) == RESET);       //  传输完成
//	while( DMA_GetFlagStatus(DMA2_Stream3, DMA_FLAG_TCIF3) == RESET);       //  传输完成
	     	 
                                               
	DMA_Cmd(DMA2_Stream2, DISABLE);                                         // 发送完  关闭 DMA
//	DMA_Cmd(DMA2_Stream3, DISABLE);	 
	
	DMA_ClearFlag(DMA2_Stream2, DMA_FLAG_TCIF2);                            //   清楚标志位
//	DMA_ClearFlag(DMA2_Stream3, DMA_FLAG_TCIF3);   
#endif
}

void DMA2_Stream2_IRQHandler(void)
{
	volatile u8 *completedBuffer;

	if(DMA_GetITStatus(DMA2_Stream2,DMA_IT_TCIF2)==RESET)
		return;
	DMA_ClearITPendingBit(DMA2_Stream2,DMA_IT_TCIF2);

	if(!SPI1_AcquisitionEnabled)
	{
		return;
	}

	if(SPI1_PhaseSettleBatches>0U)
	{
		SPI1_PhaseSettleBatches--;
		return;
	}
	if(DMA_GetCurrentMemoryTarget(DMA2_Stream2)==0)
		completedBuffer=&SPI1_RxDmaBuffer[AD7768_DMA_BATCH_BYTES];
	else
		completedBuffer=&SPI1_RxDmaBuffer[0];
	SPI1_ProcessCompletedBatch(completedBuffer);
}





















