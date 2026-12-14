#include "sys.h"
#include "delay.h"  
#include "usart.h"  
#include "led.h"
#include "timer.h" 
#include "math.h" 
#include "spi.h"
#include "wizchip_conf.h"
#include "w5500.h"
#include "socket.h"
#include "bsp_W5500.h"
#include "tcp_server.h"
#include "my.h" 
#include "ad7768.h" 
#include "sdio_sd.h"
#include "rtc.h"
#include "pwm.h"
#include "iwdg.h"
#include "EEPROM.h"
#include "dma.h"
#include "history_time.h"
#include "history_index.h"
#include "storage_record.h"

/* 函数声明 */
RTC_TimeTypeDef RTC_TimeStruct;
RTC_DateTypeDef RTC_DateStruct;
RTC_TimeTypeDef RTC_SetTimeStruct;
RTC_DateTypeDef RTC_SetDateStruct;
RTC_DateTime Set_Time;

//u32 MS_correct;
/*设置参数定义*/
SYS_Par Save_Par;	
ADD_Par TF_Par;

/*数组定义*/
//u8 DataTrans_Buf[DATA_LEN*AD_LEN+PAR_LEN];
__align(4) u8 DataTrans_Buf[STORE_LEN*29*STORE_MUL]={0xFF,0xEE,0xEE,0xFF};
volatile u8 LiveBufferReady[LIVE_BUFFER_COUNT]={0};
static u8 LiveReadIndex=0;
volatile u8 LiveWriteIndex=0;
volatile u8 LiveCaptureEnabled=1;
volatile u8 LiveStartOnNextSecond=0;
volatile u32 LiveFrameDropCount=0;

/* Call with the sample producer disabled. */
void ResetLiveBuffers(void)
{
	u8 index;
	for(index=0;index<LIVE_BUFFER_COUNT;index++)
		LiveBufferReady[index]=0;
	LiveReadIndex=0;
	LiveWriteIndex=0;
	LiveCaptureEnabled=0;
}
volatile u8 DeviceStatusPending=0;
volatile u8 ParameterApplyPending=0;
volatile u8 AutoStorageArmed=0;
u8 rec_buf[REC_LEN];/*定义一个2KB的缓存*/
u8 EEbuf[REC_LEN];
u8 Device_Status[REC_LEN]=
{0x0F,0x00,0x00,0x00,0x00,0x53,0x54,0x41,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0xF0};
/* 变量定义2（计数）*/
u32 ConX;
u32 CalCount=0;//6399;
volatile u32 TimCount;
u16 X_Par;
u16 Y_Par;
u16 Z_Par;
uint32_t TF_AddX,TF_AddY;
volatile u32 NetworkSeconds=0;

/* 变量定义3（flag）*/
u8 Run_flag;
u16 TIM3_flag;
u32 TIM7_flag;
u8 SL_Mode;
u8 TF_flag;	
u8 TCP_flag;
/*标志位*/

u8 EE_Status;
u8 ST_Status;
SD_Error TF_Status;
volatile u8 SdCardReady=0;
u8 Store_mul=1;	
/*临时变量*/
u16 falsenum;
u32 False_data[64];
u16 data[NUM_CH*8];//原始数据缓存
u8 Senddata[AD_LEN*NUM_CH];

#define STORAGE_LINK_DOWN_SECONDS 30U

static u8 NetworkCableLinked=0;
static u8 NetworkCableDownTimedOut=0;
static u8 NetworkCableDownTracking=0;
static u32 NetworkCableDownStartedAt=0;
static u32 NetworkLastPhyCheckSecond=0xFFFFFFFFU;
static u8 ApplicationHeartbeatClockStarted=0;
static u32 ApplicationHeartbeatLastAt=0;
static u8 AutoStorageNetworkTimedOut=0;
static u32 SdLastRetrySecond=0xFFFFFFFFU;
static u32 LegacyStorageAddress;

#define SD_STARTUP_RETRY_COUNT 5U
#define SD_BACKGROUND_RETRY_SECONDS 5U

/* Raw TCP history-stream boundary.  The upper computer discards any live
 * frame already in flight until this marker is received. */
static const u8 HistorySyncMarker[16]=
{
	0xA5,0x5A,0x48,0x49,0x53,0x54,0x30,0x31,
	0x01,0x23,0x45,0x67,0x89,0xAB,0xCD,0xEF
};

static u8 TryInitializeSdCard(void)
{
	TF_Status=SD_Init();
	SdCardReady=(TF_Status==SD_OK) ? 1 : 0;
	return SdCardReady;
}

static void RecoverStorageIndex(void)
{
	SD_Error error;
	if(!SdCardReady)
		return;
	error=StorageCardRecover(LegacyStorageAddress);
	if(error!=SD_OK)
	{
		printf("TF index unavailable: status=%u\r\n",(unsigned)error);
		if(error!=SD_ADDR_OUT_OF_RANGE)
			SdCardReady=0;
	}
	UpdateDeviceStorageAddress();
}

static void ApplyAdcConfiguration(u8 rate,u8 gain)
{
	AD7768_Init(rate,gain);
	/* Re-arm on the next DRDY after ADC reset/configuration so each DMA
	 * transfer starts with the status byte followed by the signed 24-bit sample. */
	SPI1_DMA_RequestSync();
}

static void ApplyStorageAdcConfiguration(void)
{
	u8 onlineRate=Save_Par.Set_rate;
	if(Save_Par.Set_ch<0x20 || Save_Par.Set_ch>0x23)
		Save_Par.Set_ch=0x20;
	Save_Par.Set_rate=StorageCodeToRate(Save_Par.Set_ch);
	ApplyAdcConfiguration(Save_Par.Set_rate,StorageGain);
	DataTrans_Buf[STORAGE_META_OFFSET+6]=Save_Par.AddressID;
	DataTrans_Buf[STORAGE_META_OFFSET+7]=Save_Par.Set_rate;
	DataTrans_Buf[STORAGE_META_OFFSET+8]=StorageGain;
	DataTrans_Buf[STORAGE_META_OFFSET+9]=Save_Par.Set_ch;
	Save_Par.Set_rate=onlineRate;
}

/* Only the exact application heartbeat renews the desktop lease. Neither
 * TCP ESTABLISHED nor hardware keepalive ACKs prove the desktop is present. */
void NetworkHeartbeatReceived(void)
{
	ApplicationHeartbeatLastAt=NetworkSeconds;
	ApplicationHeartbeatClockStarted=1;
}

static void UpdateNetworkCableState(void)
{
	int8_t phyLink;
	u32 now=NetworkSeconds;

	if(NetworkLastPhyCheckSecond!=now)
	{
		NetworkLastPhyCheckSecond=now;
		phyLink=wizphy_getphylink();
		if(phyLink==PHY_LINK_OFF)
		{
			if(!NetworkCableDownTracking)
			{
				/* Discard the stale ESTABLISHED socket after a cable loss. */
				close(0);
				ST_Status=SOCK_CLOSED;
				NetworkCableDownTracking=1;
				NetworkCableDownStartedAt=now;
			}
			NetworkCableLinked=0;
		}
		else
		{
			/* An unknown PHY result must still allow TCP reconnect attempts. */
			NetworkCableLinked=1;
			NetworkCableDownTracking=0;
		}
	}
	NetworkCableDownTimedOut=NetworkCableDownTracking &&
		(u32)(now-NetworkCableDownStartedAt)>=STORAGE_LINK_DOWN_SECONDS;

	if(!ApplicationHeartbeatClockStarted)
	{
		ApplicationHeartbeatClockStarted=1;
		ApplicationHeartbeatLastAt=now;
	}
	AutoStorageNetworkTimedOut=NetworkCableDownTimedOut ||
		(u32)(now-ApplicationHeartbeatLastAt)>=STORAGE_LINK_DOWN_SECONDS;
}

static int32_t SendTcpChunkReliable(u8 *buffer,u16 length)
{
	int32_t result;
	u32 busyCount=0;

	while(ST_Status==0x17 && busyCount<5000U)
	{
		result=send(0,buffer,length);
		if(result==(int32_t)length)
			return result;
		if(result<0)
			return result;

		IWDG_ReloadCounter();
		delay_ms(1);
		busyCount++;
	}
	return SOCKERR_TIMEOUT;
}

#define HISTORY_QUERY_PAGE 256U
#define HISTORY_TIME_PAGE (4U*HISTORY_TIME_GROUP)
#define HISTORY_RESPONSE_HEADER 20U
#define HISTORY_RECORD_WIRE_BYTES (STORAGE_DATA_BYTES+PAR_LEN)

static u32 ReadHistoryU32(const u8 *bytes)
{
	return ((u32)bytes[0]<<24)|((u32)bytes[1]<<16)|((u32)bytes[2]<<8)|bytes[3];
}

static void WriteHistoryU32(u8 *bytes,u32 value)
{
	bytes[0]=(u8)(value>>24);
	bytes[1]=(u8)(value>>16);
	bytes[2]=(u8)(value>>8);
	bytes[3]=(u8)value;
}

void HistoryEncodeTime(const u8 *meta,u8 *entry)
{
	static const u8 monthDays[12]={31,28,31,30,31,30,31,31,30,31,30,31};
	u32 days;
	u32 samples;
	u32 seconds;
	u16 ms;
	u8 month;
	u8 maxDay;
	u8 code=meta[9];
	memset(entry,0,HISTORY_TIME_ENTRY_BYTES);
	if(meta[10]>99 || meta[11]<1 || meta[11]>12 ||
	   meta[13]>23 || meta[14]>59 || meta[15]>59)
		return;
	maxDay=monthDays[meta[11]-1U];
	if(meta[11]==2 && meta[10]%4==0)
		maxDay++;
	if(meta[12]<1 || meta[12]>maxDay)
		return;
	if(code>=0x20 && code<=0x23)
		code-=0x20;
	if(code>3)
		return;
	days=365U*meta[10]+(meta[10]+3U)/4U;
	for(month=1;month<meta[11];month++)
	{
		days+=monthDays[month-1U];
		if(month==2 && meta[10]%4==0)
			days++;
	}
	days+=meta[12]-1U;
	seconds=days*86400U+meta[13]*3600U+meta[14]*60U+meta[15];
	ms=((u16)meta[16]<<8)|meta[17];
	if(ms>999U)
		ms=0;
	samples=ReadHistoryU32(meta+22);
	if(samples==0 || samples>STORAGE_SAMPLE_CAPACITY)
		samples=STORAGE_SAMPLE_CAPACITY;
	WriteHistoryU32(entry,seconds);
	WriteHistoryU32(entry+4,((u32)ms<<17)|((u32)code<<15)|samples);
}

static u8 HistoryMatchesTime(const u8 *meta,uint64_t fromMs,uint64_t toMs)
{
	u8 entry[HISTORY_TIME_ENTRY_BYTES];
	u32 packed;
	u32 samples;
	u32 rate;
	u32 durationMs;
	uint64_t stampMs;
	HistoryEncodeTime(meta,entry);
	packed=ReadHistoryU32(entry+4);
	if(!packed)
		return 0;
	samples=packed&0x7FFFU;
	rate=128000U>>((packed>>15)&3U);
	stampMs=(uint64_t)ReadHistoryU32(entry)*1000U+(packed>>17);
	durationMs=((samples-1U)*1000U+rate-1U)/rate;
	return stampMs>=fromMs && stampMs<toMs+durationMs;
}

void TimeHistory_Process(const u8 *request)
{
	static u8 smallResponse[HISTORY_RESPONSE_HEADER+4U*HISTORY_QUERY_PAGE];
	u8 op=request[4];
	u8 *response=smallResponse;
	u8 status=0;
	u32 cursor=ReadHistoryU32(request+12);
	u32 limit=ReadHistoryU32(request+16);
	u32 from=ReadHistoryU32(request+20);
	u32 to=ReadHistoryU32(request+24);
	u32 end;
	u16 count=0;
	u32 offset;
	u16 length;
	SD_Error error;
	uint64_t capacity;
	uint64_t recordCount;

	if(request[1]!='I' || request[2]!='X' || (request[3]!='1' && request[3]!='2'))
		return;
	if(op==HISTORY_CAPACITY_OP && request[3]=='2')
	{
		capacity=SDCardInfo.CardCapacity;
		if(!SdCardReady)
			status=2;
		else if(!StorageIndexReady)
			status=4;
		else if(capacity<TF_RECORD_BYTE_ADDRESS(0))
			status=3;
		else
		{
			recordCount=(capacity-TF_RECORD_BYTE_ADDRESS(0))/TF_RECORD_BYTES;
			if(TF_AddX>recordCount)
				status=3;
			else
			{
				uint64_t usable=recordCount*TF_RECORD_BYTES;
				uint64_t remaining=(recordCount-TF_AddX)*TF_RECORD_BYTES;
				u8 *payload=response+HISTORY_RESPONSE_HEADER;
				WriteHistoryU32(payload,(u32)(capacity>>32));
				WriteHistoryU32(payload+4,(u32)capacity);
				WriteHistoryU32(payload+8,(u32)(usable>>32));
				WriteHistoryU32(payload+12,(u32)usable);
				WriteHistoryU32(payload+16,(u32)(remaining>>32));
				WriteHistoryU32(payload+20,(u32)remaining);
				count=1;
				cursor=TF_AddX;
				limit=(u32)recordCount;
			}
		}
		goto respond;
	}
	if(op==HISTORY_IDLE_CHECK_OP && request[3]=='2')
	{
		if(StorageCaptureActive())
			status=HISTORY_STORAGE_ACTIVE;
		goto respond;
	}
	if(op==5 && request[3]=='2')
	{
		if(!SL_Mode)
		{
			StopAcquisition();
			TF_Par.Read_En=0;
			Save_Par.Mode=2;
			SL_Mode=1;
			Store_mul=1;
			Device_Status[2]=Save_Par.Mode;
			DeviceStatusPending=1;
		}
		cursor=StorageCaptureStatus();
		limit=TF_AddX;
		goto respond;
	}
	if(op<1 || op>4)
	{
		status=1;
		goto respond;
	}
	if(StorageCaptureActive())
	{
		/* The storage writer still owns DataTrans_Buf. Leave capture untouched. */
		status=HISTORY_STORAGE_ACTIVE;
		goto respond;
	}
	/* History and live sampling use the same buffer. Stop the producer before
	 * taking the address snapshot or reading sectors. */
	StopAcquisition();
	TF_Par.Read_En=0;
	Save_Par.Mode=2;
	SL_Mode=1;

	if(limit==0xFFFFFFFFU)
		limit=TF_AddX;
	if(!SdCardReady)
		status=2;
	else if(!StorageIndexReady)
		status=4;
	else if(limit>TF_AddX || cursor>limit || (op==2 && cursor==limit) ||
	        (limit>0 && !TF_RECORD_FITS(limit-1U,SDCardInfo.CardCapacity)))
		status=3;
	else if(op==1 && from<to)
	{
		end=limit-cursor>HISTORY_QUERY_PAGE ? cursor+HISTORY_QUERY_PAGE : limit;
		while(cursor<end)
		{
			IWDG_ReloadCounter();
			error=SD_ReadBlock(DataTrans_Buf,TF_RECORD_BYTE_ADDRESS(cursor)+
			                   (STORAGE_META_OFFSET/STORE_LEN)*STORE_LEN,STORE_LEN);
			if(error==SD_OK)
				error=SD_WaitReadOperation();
			if(error!=SD_OK)
			{
				status=2;
				break;
			}
			if(!StorageMetadataIsValid(DataTrans_Buf+(STORAGE_META_OFFSET%STORE_LEN),cursor))
			{
				status=5;
				break;
			}
			if(HistoryMatchesTime(DataTrans_Buf+(STORAGE_META_OFFSET%STORE_LEN),
			                      (uint64_t)from*1000U,(uint64_t)to*1000U))
				WriteHistoryU32(response+HISTORY_RESPONSE_HEADER+4U*count++,cursor);
			cursor++;
		}
	}
	else if(op==4)
	{
		response=DataTrans_Buf;
		end=limit-cursor>HISTORY_TIME_PAGE ? cursor+HISTORY_TIME_PAGE : limit;
		error=StorageReadTimePage(cursor,end,limit,response+HISTORY_RESPONSE_HEADER);
		if(error==SD_OK)
		{
			count=(u16)(end-cursor);
			cursor=end;
		}
		else
			status=error==SD_DATA_CRC_FAIL ? 5 : 2;
	}
	else if(op==2)
	{
		error=SD_ReadMultiBlocks(DataTrans_Buf,TF_RECORD_BYTE_ADDRESS(cursor),STORE_LEN,TF_RECORD_BLOCKS);
		if(error==SD_OK)
			error=SD_WaitReadOperation();
		if(error==SD_OK && !StorageRecordIsValid(DataTrans_Buf,cursor))
			status=5;
		else if(error==SD_OK)
		{
			count=1;
			cursor++;
		}
		else
			status=2;
	}
	else if(op==3)
	{
		/* Return the next write address for address-range queries. */
		cursor=StorageCaptureStatus();
	}
	else
		status=1;

respond:
	if(status)
		count=0;
	response[0]='T';
	response[1]='I';
	response[2]='R';
	response[3]='1';
	response[4]=op;
	response[5]=status;
	response[6]=(u8)(count>>8);
	response[7]=(u8)count;
	WriteHistoryU32(response+8,ReadHistoryU32(request+8));
	WriteHistoryU32(response+12,cursor);
	WriteHistoryU32(response+16,limit);
	length=HISTORY_RESPONSE_HEADER+(op==1 ? 4U*count : op==4 ? HISTORY_TIME_ENTRY_BYTES*count :
	                               op==HISTORY_CAPACITY_OP ? 24U*count : 0U);
	if(SendTcpChunkReliable(response,length)!=length)
	{
		close(0);
		return;
	}
	if(op==2 && count==1)
	{
		for(offset=0;offset<HISTORY_RECORD_WIRE_BYTES;offset+=length)
		{
			/* Clamp the 32-bit remainder before narrowing to the send length. */
			u32 remaining=HISTORY_RECORD_WIRE_BYTES-offset;
			length=(u16)(remaining>DATA_LEN*AD_LEN ? DATA_LEN*AD_LEN : remaining);
			if(SendTcpChunkReliable(DataTrans_Buf+offset,length)!=length)
			{
				close(0);
				break;
			}
			IWDG_ReloadCounter();
		}
	}
}

int main(void)
{ 
	int32_t liveSendResult;
	u32 liveHealthSecond=0;
	u32 lastLiveSamples=0;
	u8 liveStallSeconds=0;
	u8 liveRecoveryAttempts=0;
	u8 storageWasActive=0;
	int32_t historySendResult;
	u8 liveSendIndex;
	u8 historySendOk;
	u8 sdInitAttempt;
/*系统配置*/	
	NVIC_PriorityGroupConfig(NVIC_PriorityGroup_2);//设置系统中断优先级分组2
	delay_init(168);  //初始化延时函数
	
/*串口配置*/	
  USART1_Config(256000);	
//	TIME5_Init(8400,100);//10ms
//	USART4_Config(115200);	
	LED_Config();					//初始化LED
	DB_Config();

/*TF卡配置：卡异常时不能阻塞网络和实时采集启动。*/
	for(sdInitAttempt=0;sdInitAttempt<SD_STARTUP_RETRY_COUNT;sdInitAttempt++)
	{
		if(TryInitializeSdCard())
			break;
		printf("TF init failed\r\n");
		PAout(2)=~PAout(2);
		PAout(3)=~PAout(3);
		delay_ms(200);
	}
	if(SdCardReady)
		printf("TF init ok\r\n");
	else
		printf("TF unavailable; live mode continues\r\n");
	delay_ms(500);
/*定义一个2KB的缓存*/	
		//EEPROM读取参数代码
	EE_Status=ee_CheckOk();
	delay_ms(50);
		EE_Status=EEPROM_RW(0,EEbuf);
		/* 优先使用每条成功记录保存的轮换地址；没有新日志时兼容
		 * 旧固件0~7字节中的地址。 */
		if(StorageAddress_Load() || EE_Status)
			LegacyStorageAddress=TF_AddX==0xFFFFFFFFU ? 0U : TF_AddX;
		else
			LegacyStorageAddress=0xFFFFFFFFU;
		RecoverStorageIndex();
		AutoStorage_Load();
		StorageGain_Load();
		/* Apply the stored gain immediately after GPIO/EEPROM setup, even while
		 * the Ethernet link is still waiting for an upper-computer connection. */
		AD7768_SetGain(Save_Par.Set_db);
		SoftwareTime_Load();
		delay_ms(100);
	DataTrans_Buf[15006-LEN_DIF]=DataTrans_Buf[75006-LEN_DIF*STORE_MUL]=Device_Status[1]=EEbuf[8];//站号
	Device_Status[2]=Save_Par.Mode;
//	Device_Status[2]=EEbuf[9];		
	DataTrans_Buf[15007-LEN_DIF]=Device_Status[3]=EEbuf[10];//采样率
	DataTrans_Buf[75007-LEN_DIF*STORE_MUL]=EEbuf[12];//存储模式采样率默认2(25K)
	DataTrans_Buf[15008-LEN_DIF]=DataTrans_Buf[75008-LEN_DIF*STORE_MUL]=Device_Status[4]=EEbuf[11];//增益
	DataTrans_Buf[15009-LEN_DIF]=DataTrans_Buf[75009-LEN_DIF*STORE_MUL]=Device_Status[8]=EEbuf[12];//通道
	Device_Status[8]=Save_Par.Set_ch;
	Device_Status[9]=EEbuf[0];
	Device_Status[10]=EEbuf[1];
	Device_Status[11]=EEbuf[2];
	Device_Status[12]=EEbuf[3];
	Device_Status[13]=EEbuf[4];
	Device_Status[14]=EEbuf[5];
	Device_Status[15]=EEbuf[6];
	Device_Status[16]=EEbuf[7];
	UpdateDeviceStorageAddress();
//发送串口命令，接收压力传感器数据赋值Device_Status[17]~[20]
//	Device_Status[17]=;
//	Device_Status[18]=;
//	Device_Status[19]=;
//	Device_Status[20]=;
//	EE_Status= EEPROM_RW(4,EEbuf);//第一次初始化	

/*AD7768配置*/	
	SPI3_Init();//SPI2初始化，用于配置AD7768
	SPI1_Init();//SPI1初始化，用于读取AD7768	
	SPI1_DMA_Config();	//SPI1_DMA配置
//	AD7768_Init(2);//AD7768初始化	
		TIME7_Init(10000,8400);//1s，驱动授时后的软件时钟

/*W5500配置*/	
	bsp_InitW5500();
	/* Boot into storage after 30 seconds without an application heartbeat,
	 * including a live Ethernet port on an isolated powerline adapter. */
	while(ST_Status!=0x17)
	{	
		UpdateNetworkCableState();
		if(AutoStorageNetworkTimedOut && AutoStorageArmed)
			break;
		if(NetworkCableLinked)
		{
			ConX++;
			loopback_tcpc(0);
		}
		delay_ms(50);
	}
	if(ST_Status==0x17)
	{
		LED0_ON;
		LED1_ON;
		ApplyAdcConfiguration(Save_Par.Set_rate,Save_Par.Set_db);//AD7768初始化	
		if(send(0,Device_Status,REC_LEN)==REC_LEN)
			DeviceStatusPending=0;
		SL_Mode=1;	
		Store_mul=1;	
		DataTrans_Buf[15018-LEN_DIF]=(TF_AddX>>24)&0xFF;
		DataTrans_Buf[15019-LEN_DIF]=(TF_AddX>>16)&0xFF;
		DataTrans_Buf[15020-LEN_DIF]=(TF_AddX>>8)&0xFF;
		DataTrans_Buf[15021-LEN_DIF]=TF_AddX&0xFF;
	}
	else
	{
		Store_mul=STORE_MUL;
		ApplyStorageAdcConfiguration();
		Save_Par.Mode=StorageCardCanAppend() ? 1 : 2;
		SL_Mode=0;
	}
	
/*其他配置*/	
//	TIM4_PWM_Init(psc,arr,pul);
		IWDG_Init(4,1000); //与分频数为64,重载值为1500,溢出时间为3s	
	TIM7->CNT=0;
/*主函数*/	
	 	while(1)
		{	
		/* 自存储期间即使网线仍连接并成功建立TCP，也必须持续喂狗。
		 * 旧条件会在Mode=11、SL_Mode=0且TCP连接成功时故意停止喂狗，
		 * 导致设备每约3秒复位，无法保证上电自动采集。 */
		IWDG_ReloadCounter();//reload
			StorageService();
			SoftwareTime_SavePending();
			UpdateNetworkCableState();
			if(storageWasActive!=StorageCaptureActive())
			{
				storageWasActive=StorageCaptureActive();
				if(!storageWasActive && Device_Status[17]==0xC5U)
					Device_Status[17]=0;
				DeviceStatusPending=1;
			}

			/* 每次TCP重连后先上报带签名的最新写卡地址，再发送实时数据。 */
			if(DeviceStatusPending && NetworkCableLinked && ST_Status==0x17)
			{
				Device_Status[2]=StorageCaptureActive() ? 0x12U : Save_Par.Mode;
				UpdateDeviceStorageAddress();
				if(send(0,Device_Status,REC_LEN)==REC_LEN)
					DeviceStatusPending=0;
			}

			/* 网络发送放在主循环，避免在采样中断中等待 W5500 TX 缓冲。 */
			if(Save_Par.Mode==11 && SL_Mode && NetworkCableLinked && ST_Status==0x17)
			{
				liveSendIndex=LiveReadIndex;
				if(LiveBufferReady[liveSendIndex])
				{
					liveSendResult=send(0,&DataTrans_Buf[liveSendIndex*LIVE_FRAME_LEN],LIVE_FRAME_LEN);
					if(liveSendResult==LIVE_FRAME_LEN)
					{
						LiveBufferReady[liveSendIndex]=0;
						LiveReadIndex=(liveSendIndex+1U)%LIVE_BUFFER_COUNT;
						PAout(2)=~PAout(2);
						PAout(3)=~PAout(3);
					}
					else if(liveSendResult<0)
					{
						/* 连接错误时丢弃待发帧，让现有重连逻辑接管。 */
						LiveBufferReady[liveSendIndex]=0;
						LiveReadIndex=(liveSendIndex+1U)%LIVE_BUFFER_COUNT;
					}
				}
			}
	//////////////////////////////////////////////////////////////////////////////////////  
		/* PHY在线时持续尝试上位机；PHY断开时不做无意义的TCP连接。 */
		if(NetworkCableLinked)
		{
			loopback_tcpc(0);
		}
		/* Re-check a reconnect before acting on this iteration's offline timer. */
		UpdateNetworkCableState();
		if(Save_Par.Mode==11 && SL_Mode && NetworkCableLinked && ST_Status==0x17 &&
		   liveHealthSecond!=NetworkSeconds)
		{
			liveHealthSecond=NetworkSeconds;
			if(lastLiveSamples!=SPI1_ValidSampleCount)
			{
				lastLiveSamples=SPI1_ValidSampleCount;
				liveStallSeconds=0;
				liveRecoveryAttempts=0;
			}
			else if(liveRecoveryAttempts<2U && ++liveStallSeconds>=2U)
			{
				liveRecoveryAttempts++;
				SPI1_AcquisitionEnabled=0;
				TIM_ITConfig(TIM3,TIM_IT_Update,DISABLE);
				TIM_Cmd(TIM3,DISABLE);
				ResetLiveBuffers();
				Save_Par.Mode=1;
				LiveStartOnNextSecond=0;
			}
		}
		if(Save_Par.Mode==2 || Save_Par.Mode==3)
			liveRecoveryAttempts=0;
		/* SD failure must not make the unit disappear from Ethernet. Retry the
		 * card in the background, and enter storage only after it is ready. */
		if(!SdCardReady && !(SL_Mode && Save_Par.Mode==11) &&
		   SdLastRetrySecond!=NetworkSeconds &&
		   (SdLastRetrySecond==0xFFFFFFFFU ||
		    (u32)(NetworkSeconds-SdLastRetrySecond)>=SD_BACKGROUND_RETRY_SECONDS))
		{
			SdLastRetrySecond=NetworkSeconds;
			if(TryInitializeSdCard())
				RecoverStorageIndex();
		}
		if(!SL_Mode && Save_Par.Mode==2 && !StorageCaptureBlocked() && AutoStorageNetworkTimedOut &&
		   AutoStorageArmed && StorageCardCanAppend())
		{
			ApplyStorageAdcConfiguration();
			Save_Par.Mode=1;
			LiveStartOnNextSecond=0;
		}

		/* Switch once after either offline deadline. A reconnect alone never
		 * interrupts active storage; the dedicated storage-stop command does. */
		if(AutoStorageNetworkTimedOut && AutoStorageArmed &&
		   SL_Mode==1 && StorageCardCanAppend())
		{
			StopAcquisition();
			Store_mul=STORE_MUL;
			ApplyStorageAdcConfiguration();
				Save_Par.Mode=1;
				LiveStartOnNextSecond=0;
				SL_Mode=0;
				ResetLiveBuffers();
				TIM7_flag=0;			
		}
//		if(Save_Par.Mode==11 && RTC_TimeStruct.RTC_Minutes%2==0 && SL_Mode==0)
//		{
//			if(TCP_flag==0)
//			{
////				send(0,DataTrans_Buf,1);
//				loopback_tcpc(0);
//				TCP_flag=1;
//			}
//		}
//		else
//			TCP_flag=0;
		
//////////////////////////////////////////////////////////////////////////////////////   			
		
		if(Save_Par.Mode==1)//启动
		{			
			/* TIM7->CNT==0 only exists for one timer tick and can easily be
			 * missed by the main loop after parameters are applied.  TIM7 IRQ
			 * latches the next whole-second boundary until it is consumed here. */
			if(LiveStartOnNextSecond)
			{
				if(SL_Mode)
				{
					SPI1_AcquisitionEnabled=0;
					ApplyAdcConfiguration(Save_Par.Set_rate,Save_Par.Set_db);
					DataTrans_Buf[LIVE_META_OFFSET+2]=Save_Par.AddressID;
					DataTrans_Buf[LIVE_META_OFFSET+3]=Save_Par.Set_rate;
					DataTrans_Buf[LIVE_META_OFFSET+4]=Save_Par.Set_db;
					DataTrans_Buf[LIVE_META_OFFSET+5]=Save_Par.Set_ch;
				}
				LiveStartOnNextSecond=0;
				TIM7_flag=0;
				Save_Par.Mode=11;
				TimCount=0;
				ResetLiveBuffers();
				liveHealthSecond=NetworkSeconds;
				lastLiveSamples=SPI1_ValidSampleCount;
				liveStallSeconds=0;
				if(!SL_Mode)
					StorageStartCapture();
				SPI1_AcquisitionEnabled=1;
			}
		}
		else if(Save_Par.Mode==3 && ParameterApplyPending)//参数设定
		{
			/* The next start command configures the ADC once with the saved parameters. */
			/* 参数和自动采集标志已在命令解析、回复上位机之前保存。 */
			DataTrans_Buf[15006-LEN_DIF]=DataTrans_Buf[75006-LEN_DIF*STORE_MUL]=Save_Par.AddressID;
			DataTrans_Buf[15007-LEN_DIF]=DataTrans_Buf[75007-LEN_DIF*STORE_MUL]=Save_Par.Set_rate;
			DataTrans_Buf[15008-LEN_DIF]=DataTrans_Buf[75008-LEN_DIF*STORE_MUL]=Save_Par.Set_db;
			DataTrans_Buf[15009-LEN_DIF]=DataTrans_Buf[75009-LEN_DIF*STORE_MUL]=Save_Par.Set_ch;
			Device_Status[1]=Save_Par.AddressID;
			Device_Status[3]=Save_Par.Set_rate;
			Device_Status[4]=Save_Par.Set_db;
			Device_Status[8]=Save_Par.Set_ch;
			ParameterApplyPending=0;
			DeviceStatusPending=1;
		}
//////////////////////////////////////////////////////////////////////////////////////	
//		if(TIM7->CNT<10000)
//			RTC_TimeStruct.RTC_SubSec=TIM7->CNT;//毫秒	
//////////////////////////////////////////////////////////////////////////////////////  
		if(TF_Par.Read_En==1)//历史数据读取
		{
			/* Send a boundary before the first record.  This prevents an
			 * already-buffered 14430-byte live frame from shifting all 72030-byte
			 * history records at the upper computer. */
			historySendResult=SendTcpChunkReliable((u8 *)HistorySyncMarker,sizeof(HistorySyncMarker));
			historySendOk=(historySendResult==(int32_t)sizeof(HistorySyncMarker));

			while(historySendOk && TF_AddY<TF_Par.Add_Len)
			{
				uint32_t recordIndex=TF_Par.Start_Add+TF_AddY;
				if(!StorageIndexReady || !TF_RECORD_FITS(recordIndex, SDCardInfo.CardCapacity))
				{
					TF_Status=SD_ADDR_OUT_OF_RANGE;
					break;
				}

				TF_Status=SD_ReadMultiBlocks(DataTrans_Buf,TF_RECORD_BYTE_ADDRESS(recordIndex),STORE_LEN,TF_RECORD_BLOCKS);
				if(TF_Status==SD_OK)
					TF_Status=SD_WaitReadOperation();			
					if(TF_Status==SD_OK && StorageRecordIsValid(DataTrans_Buf,recordIndex))
					{
						historySendOk=1;
						historySendResult=SendTcpChunkReliable(&DataTrans_Buf[0*DATA_LEN*AD_LEN],DATA_LEN*AD_LEN);
						if(historySendResult!=DATA_LEN*AD_LEN) historySendOk=0;
						if(historySendOk)
						{
							historySendResult=SendTcpChunkReliable(&DataTrans_Buf[1*DATA_LEN*AD_LEN],DATA_LEN*AD_LEN);
							if(historySendResult!=DATA_LEN*AD_LEN) historySendOk=0;
						}
						if(historySendOk)
						{
							historySendResult=SendTcpChunkReliable(&DataTrans_Buf[2*DATA_LEN*AD_LEN],DATA_LEN*AD_LEN);
							if(historySendResult!=DATA_LEN*AD_LEN) historySendOk=0;
						}
						if(historySendOk)
						{
							historySendResult=SendTcpChunkReliable(&DataTrans_Buf[3*DATA_LEN*AD_LEN],DATA_LEN*AD_LEN);
							if(historySendResult!=DATA_LEN*AD_LEN) historySendOk=0;
						}
						if(historySendOk)
						{
							historySendResult=SendTcpChunkReliable(&DataTrans_Buf[4*DATA_LEN*AD_LEN],DATA_LEN*AD_LEN+PAR_LEN);
							if(historySendResult!=DATA_LEN*AD_LEN+PAR_LEN) historySendOk=0;
						}
//					delay_ms(5);
//					send(0,&DataTrans_Buf[5*DATA_LEN*AD_LEN],PAR_LEN);//30
						if(historySendOk)
						{
							PAout(2)=~PAout(2);
							PAout(3)=~PAout(3);
							IWDG_ReloadCounter();
							TF_AddY++;
						}
						else
						{
							break;
						}
				}
				else
				{
					break;
				}
			}
			TF_Par.Read_En=0;
			TF_AddY=0;		
		}	

		/* An idle TCP connection has a steady indicator, independent of
		 * the final toggle from live transmission or an SD write. */
		if(NetworkCableLinked && ST_Status==SOCK_ESTABLISHED &&
		   Save_Par.Mode!=11 && !StorageCaptureActive() && !TF_Par.Read_En)
		{
			LED0_ON;
			LED1_ON;
		}
//////////////////////////////////////////////////////////////////////////////////////  		
//		SPI_RECV_FLOAT(NUM_CH);//数据转换及异常数值测试
//////////////////////////////////////////////////////////////////////////////////////  	
//		if(Uart4_dat.Receive_OK)
//		{
//			Clear_Uart_Dat(&Uart4_dat);		
//		}
//////////////////////////////////////////////////////////////////////////////////////  
//		if(TF_flag)
//		{
////			TF_Status=SD_WriteBlock(DataTrans_Buf,STORE_LEN*(TF_AddX*30+TF_ADD0),STORE_LEN);
//			TF_Status=SD_WriteMultiBlocks(testbuf,STORE_LEN*(TF_AddX*30+TF_ADD0),STORE_LEN,30*5);//15030/512=30
//			TF_Status=SD_WaitWriteOperation();
//////		  SDIO_ITConfig(SDIO_IT_DCRCFAIL | SDIO_IT_DTIMEOUT | SDIO_IT_DATAEND | SDIO_IT_TXUNDERR | SDIO_IT_STBITERR,DISABLE);
//////			SDIO_DMACmd(DISABLE);
//			TF_AddX++;	
//			TF_flag=0;
//		}	
////////////////////////////////////////////////////////////////////////////////////  				
	}
}
 


