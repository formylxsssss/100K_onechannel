#include "exti.h"
#include "delay.h" 
#include "usart.h"
#include <math.h>
#include <sys.h>
#include <dma.h>
#include <my.h>
#include "sdio_sd.h"
#include "tcp_server.h"
//////////////////////////////////////////////////////////////////////////////////	

extern RTC_TimeTypeDef RTC_TimeStruct;
extern RTC_DateTypeDef RTC_DateStruct;
//extern u8 DataTrans_Buf[DATA_LEN*AD_LEN+PAR_LEN];
extern u8 DataTrans_Buf[STORE_LEN*29*STORE_MUL];
extern volatile u8 LiveBufferReady[2];
extern volatile u8 LiveWriteIndex;
extern volatile u8 LiveCaptureEnabled;
extern volatile u32 LiveFrameDropCount;
extern u16 data[NUM_CH*8];//原始数据缓存
extern u8 Senddata[AD_LEN];
extern u16 TIM3_flag;
extern u32 CalCount;
extern volatile u32 TimCount;
extern u16 X_Par;
extern u16 Y_Par;
extern u16 Z_Par;
extern u8 SL_Mode;
extern u8 TF_flag;	
extern u8 Send_Status;
extern uint32_t TF_AddX;
extern SD_Error TF_Status;
extern u8 Store_mul;	
extern u32 False_data[64];
extern u16 falsenum;
extern u8 EE_Status;
extern u8 EEbuf[REC_LEN];
u16 Z_temp1,Z_temp2;

extern SYS_Par Save_Par;	
extern u8 TCP_flag;
////////////////////////////////////////////////////////////////////////////////// 
	
//外部中断0服务程序
u32 evalue;
u8 tempdata;
void EXTI0_IRQHandler(void)
{
	u16 i=0;
	u8 currentLiveBuffer;
	u8 nextLiveBuffer;
	
	if(EXTI->PR & EXTI_Line0)//判断中断线
	{			
		if(!SPI1_DMA_RX())
		{
			EXTI->PR = EXTI_Line0;
			return;
		}
		tempdata=(u8)(data[0]>>8);
		
//		if((data[1]!=0x0000) && (data[1]!=0xFFFF))
//		{
		if((tempdata&0xA7)==0)
		{
			evalue=((u32)(data[0]&0x00FF)<<16)|data[1];
			Senddata[0]=tempdata;
			Senddata[1]=(evalue>>16)&0xFF;
			Senddata[2]=(evalue>>8)&0xFF;
			Senddata[3]=evalue&0xFF;
		}
		else
		{
			False_data[falsenum++]=((u32)data[0]<<16)|data[1];
			if(falsenum>=64)
				falsenum=0;
			EXTI->PR = EXTI_Line0;
			return;
		}
//		}
//		else//正常使用时屏蔽
//		{		
//			False_data[falsenum++]=(data[0]<<16)+data[1];
//			if(falsenum==64)
//				falsenum=0;
//		}
		
//		SPI_RECV_FLOAT(NUM_CH);//数据转换及异常数值测试 //算浮点数，实际应用屏蔽
		if(SL_Mode)
		{
			currentLiveBuffer=LiveWriteIndex;
			if(LiveCaptureEnabled)
			{
				if(TimCount==0)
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
			/* 离线记录每点保存低 24 位，达到容量后不覆盖参数区。 */
			if(TimCount<STORAGE_SAMPLE_CAPACITY)
			{
				for(i=0;i<STORAGE_SAMPLE_BYTES;i++)
					DataTrans_Buf[TimCount*STORAGE_SAMPLE_BYTES+i]=Senddata[i+1];
			}
		}
//		Z_Par=calculation_function(CalCount,50,100);		
//		calculation_function2(CalCount,50,100*Store_mul);
		TimCount++;
		if(TimCount>=DATA_LEN && SL_Mode)//网络模式
		{
			TimCount=0;
			if(LiveCaptureEnabled)
			{
				currentLiveBuffer=LiveWriteIndex;
				/* 参数区从 14404 开始，避免覆盖最后一个 4 字节采样点。 */
				memcpy(&DataTrans_Buf[currentLiveBuffer*LIVE_FRAME_LEN+LIVE_META_OFFSET],
				       &DataTrans_Buf[LIVE_META_OFFSET],
				       LIVE_FRAME_LEN-LIVE_META_OFFSET);
				LiveBufferReady[currentLiveBuffer]=1;

				nextLiveBuffer=currentLiveBuffer^1;
				if(!LiveBufferReady[nextLiveBuffer])
				{
					LiveWriteIndex=nextLiveBuffer;
					LiveCaptureEnabled=1;
				}
				else
				{
					LiveCaptureEnabled=0;
				}
			}
			else
			{
				/* 两个缓冲都来不及发送时丢弃完整一帧，而不是发送半帧。 */
				LiveFrameDropCount++;
				if(!LiveBufferReady[0])
				{
					LiveWriteIndex=0;
					LiveCaptureEnabled=1;
				}
				else if(!LiveBufferReady[1])
				{
					LiveWriteIndex=1;
					LiveCaptureEnabled=1;
				}
			}
///////////////////////////////////////////////////////////////////////////////////						
//			if(Z_Par!=DATA_LEN*Store_mul)//实际应用屏蔽
//			{
//				Z_temp1=Z_Par;
//				Z_temp2++;
//			}
///////////////////////////////////////////////////////////////////////////////////					
//			Z_Par=0;		
//			TIM3_flag=0;
		}
		if(TIM3_flag && SL_Mode==0)//存储模式
		{
			TF_flag=1;
//			TimCount=0;
////			RTC_GetTime(RTC_Format_BIN,&RTC_TimeStruct);
//			RTC_GetDate(RTC_Format_BIN,&RTC_DateStruct);
//			DataTrans_Buf[75010-LEN_DIF*STORE_MUL]=RTC_DateStruct.RTC_Year;
//			DataTrans_Buf[75011-LEN_DIF*STORE_MUL]=RTC_DateStruct.RTC_Month;
//			DataTrans_Buf[75012-LEN_DIF*STORE_MUL]=RTC_DateStruct.RTC_Date;
//			DataTrans_Buf[75013-LEN_DIF*STORE_MUL]=RTC_TimeStruct.RTC_Hours;
//			DataTrans_Buf[75014-LEN_DIF*STORE_MUL]=RTC_TimeStruct.RTC_Minutes;
//			DataTrans_Buf[75015-LEN_DIF*STORE_MUL]=RTC_TimeStruct.RTC_Seconds;
//			DataTrans_Buf[75016-LEN_DIF*STORE_MUL]=(TIM7->CNT>>8)&0x00;
//			DataTrans_Buf[75017-LEN_DIF*STORE_MUL]=(TIM7->CNT)&0x00;
////			DataTrans_Buf[75016-LEN_DIF*STORE_MUL]=(RTC_TimeStruct.RTC_SubSec>>8)&0xFF;
////			DataTrans_Buf[75017-LEN_DIF*STORE_MUL]=(RTC_TimeStruct.RTC_SubSec)&0xFF;				
//			DataTrans_Buf[75018-LEN_DIF*STORE_MUL]=(TF_AddX>>24)&0xFF;
//			DataTrans_Buf[75019-LEN_DIF*STORE_MUL]=(TF_AddX>>16)&0xFF;
//			DataTrans_Buf[75020-LEN_DIF*STORE_MUL]=(TF_AddX>>8)&0xFF;
//			DataTrans_Buf[75021-LEN_DIF*STORE_MUL]=TF_AddX&0xFF;	
//			PAout(2)=~PAout(2);
//			PAout(3)=~PAout(3);
//			
//			TF_Status=SD_WriteMultiBlocks(DataTrans_Buf,STORE_LEN*(TF_AddX*29*STORE_MUL+TF_ADD0),STORE_LEN,29*STORE_MUL);//15030/512=30
//			TF_Status=SD_WaitWriteOperation();
//			
////		  SDIO_ITConfig(SDIO_IT_DCRCFAIL | SDIO_IT_DTIMEOUT | SDIO_IT_DATAEND | SDIO_IT_TXUNDERR | SDIO_IT_STBITERR,DISABLE);
////			SDIO_DMACmd(DISABLE);
//			
//			if(TF_AddX%50==0)
//				EE_Status= EEPROM_RW(3,EEbuf);//写入tf_add参数
//			TF_AddX++;
////			TF_flag=0;		
//			
			if(Save_Par.Mode==11 && SoftwareTimeValid && SoftwareTime.Min%2==0 && SL_Mode==0)
			{
				if(TCP_flag==0)
				{
//	  			send(0,DataTrans_Buf,1);
					/* 网络重连已移到主循环，采样中断中不访问W5500。 */
					TCP_flag=1;
				}
			}
			else
			{
				TCP_flag=0;
			}
/////////////////////////////////////////////////////////////////////////////////////					
////			if(Z_Par!=DATA_LEN*Store_mul) //实际应用屏蔽
////			{
////				Z_temp1=Z_Par;
////				Z_temp2++;
////			}
/////////////////////////////////////////////////////////////////////////////////////								
////			Z_Par=0;
			TIM3_flag=0;
////			TimCount=0;
		}	
		
		EXTI->PR = EXTI_Line0;//清除中断
//		SPI1->CR1 &=~SPI_CR1_SPE;  //关闭SPI1
//		SPI1->CR1 |= SPI_CR1_MSTR;//主模式
//		SPI1->CR1 &= ~SPI_CR1_MSTR;//从模式
//		SPI1->CR1 |= SPI_CR1_SPE;  //使能SPI1			
	}	 	
}	

	   
//外部中断初始化程序
//初始化PE2~4,PA0为中断输入.
void EXTIX_Init(void)
{	
	GPIO_InitTypeDef  GPIO_InitStructure;
	NVIC_InitTypeDef   NVIC_InitStructure;
	EXTI_InitTypeDef   EXTI_InitStructure;
	
	RCC_APB2PeriphClockCmd(RCC_APB2Periph_SYSCFG, ENABLE);//使能SYSCFG时钟
	RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_GPIOC,ENABLE);
	SYSCFG_EXTILineConfig(EXTI_PortSourceGPIOC, EXTI_PinSource0);//PC0 连接到中断线0--对应K1按键
	
	GPIO_InitStructure.GPIO_Pin = GPIO_Pin_0;//用作DRDY,用于外部中断使能端
	GPIO_InitStructure.GPIO_Mode = GPIO_Mode_IN;//普通输入模式
  GPIO_InitStructure.GPIO_Speed = GPIO_Speed_100MHz;//100M
  GPIO_InitStructure.GPIO_PuPd = GPIO_PuPd_NOPULL;//
  GPIO_Init(GPIOC, &GPIO_InitStructure);//初始化GPIOA	
	
  /* 配置EXTI_Line0 */
  EXTI_InitStructure.EXTI_Line = EXTI_Line0;//LINE0
  EXTI_InitStructure.EXTI_Mode = EXTI_Mode_Interrupt;//中断事件
  EXTI_InitStructure.EXTI_Trigger = EXTI_Trigger_Falling; //上升沿触发 
  EXTI_InitStructure.EXTI_LineCmd = ENABLE;//使能LINE0
  EXTI_Init(&EXTI_InitStructure);//配置

	NVIC_InitStructure.NVIC_IRQChannel = EXTI0_IRQn;//外部中断0
  NVIC_InitStructure.NVIC_IRQChannelPreemptionPriority = 0x00;//抢占优先级0，0x00
  NVIC_InitStructure.NVIC_IRQChannelSubPriority = 0x02;//子优先级2，0x01
  NVIC_InitStructure.NVIC_IRQChannelCmd = DISABLE;//使能外部中断通道
  NVIC_Init(&NVIC_InitStructure);//配置   
}






