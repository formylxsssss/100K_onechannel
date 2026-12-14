#include "tcp_server.h"
#include "wizchip_conf.h"
#include "w5500.h"
#include "socket.h"
#include "bsp_W5500.h"
#include "my.h"
#include "../../USER/history_time.h"
#include <string.h>

extern u8 rec_buf[REC_LEN];/*定义一个2KB的缓存*/
extern u8 ST_Status;
extern volatile u8 DeviceStatusPending;
extern volatile u32 NetworkSeconds;

#define TCP_TRANSIENT_STATE_TIMEOUT_SECONDS 3U
/* Bound transport retry latency. The independent application heartbeat
 * determines the offline storage deadline even if TCP remains established. */
#define TCP_RETRY_INTERVAL 2000U
#define TCP_RETRY_COUNT 3U

static u8 LastSocketStatus=0xFF;
static u32 SocketStatusChangedAt=0;
static u8 CommandBuffer[TIME_HISTORY_REQUEST_BYTES];
static u8 CommandLength=0;
/* Desktop application heartbeat, sent every two seconds. No wire reply is
 * inserted, so history-transfer payloads remain contiguous. */
static const u8 ApplicationHeartbeat[10]={0x0F,'H','B','E','A','T',1,0,0,0xF0};

static void ReceiveDeviceCommands(SOCKET s)
{
	u8 byteValue;
	u8 expected;
	u8 i;
	u16 available=getSn_RX_RSR(s);
	while(available--)
	{
		if(recv(s,&byteValue,1)!=1)
			break;
		if(CommandLength==0 && byteValue!=0x0F && byteValue!='T')
			continue;
		CommandBuffer[CommandLength++]=byteValue;
		if(CommandBuffer[0]=='T')
		{
			if(CommandLength==TIME_HISTORY_REQUEST_BYTES)
			{
				CommandLength=0;
				TimeHistory_Process(CommandBuffer);
				return;
			}
			continue;
		}
		if(CommandLength<10)
			continue;
		if(CommandLength==sizeof(ApplicationHeartbeat) &&
		   CommandBuffer[1]=='H' && CommandBuffer[2]=='B')
		{
			if(memcmp(CommandBuffer,ApplicationHeartbeat,sizeof(ApplicationHeartbeat))==0)
				NetworkHeartbeatReceived();
			CommandLength=0;
			continue;
		}
		if(CommandBuffer[9]!=0xF0)
		{
			CommandLength=0;
			continue;
		}
		expected=10;
		if(CommandBuffer[2]==3 && CommandBuffer[7]!=1)
		{
			if(CommandBuffer[6]==0xB1 || CommandBuffer[6]==0xB2 ||
			   (CommandBuffer[8]>=0x20 && CommandBuffer[8]<=0x23))
				expected=17;
			else if(CommandBuffer[1]==0x0A && CommandBuffer[3]==0 &&
			        CommandBuffer[4]==0 && CommandBuffer[5]==0 &&
			        CommandBuffer[6]==0 && CommandBuffer[7]==0 && CommandBuffer[8]==0)
				expected=20;
		}
		if(CommandLength>=expected)
		{
			for(i=0;i<CommandLength;i++)
				rec_buf[i]=CommandBuffer[i];
			rec_data_process(rec_buf,CommandLength);
			CommandLength=0;
		}
	}
}

//static uint8_t ucRcvBuff[2048];
//uint8_t ucLedBuff0[]="点亮LED灯\r\n";
//uint8_t ucLedBuff1[]="熄灭LED灯\r\n";
///*
//*********************************************************************************************************
//*	函 数 名: TCP_ServerLookBack
//*	功能说明: TCP Server回环演示函数。
//*	形    参：无
//*	返 回 值: 无
//*********************************************************************************************************
//*/
//void TCP_ServerLoopBack(void)
//{	
//	uint16_t usLen=0;  
//	
//	switch(getSn_SR(SOCK_TCPS))										/*获取socket的状态*/
//	{
//		case SOCK_CLOSED:											/*socket处于关闭状态*/
//			socket(SOCK_TCPS ,Sn_MR_TCP,TCPServerPort,Sn_MR_ND);	/*打开socket*/
//		
//			break;     
//		
//		case SOCK_INIT:												/*socket已初始化状态*/
//			listen(SOCK_TCPS);										/*socket建立监听*/
//		
//			break;
//		
//		case SOCK_ESTABLISHED:										/*socket处于连接建立状态*/	
//			if(getSn_IR(SOCK_TCPS) & Sn_IR_CON)
//			{
//				setSn_IR(SOCK_TCPS, Sn_IR_CON);						/*清除接收中断标志位*/
//				printf("TCP客户端连接成功\r\n");
//			}
//			usLen=getSn_RX_RSR(SOCK_TCPS);							/*定义len为已接收数据的长度*/
//			if(usLen>0)
//			{
//				recv(SOCK_TCPS,ucRcvBuff,usLen);					/*接收来自Client的数据*/
//				printf("接收到数据 %d 个\r\n", usLen);
//				if(ucRcvBuff[0] == 0x00)
//				{
////					bsp_LedOff();
//					send(SOCK_TCPS, ucLedBuff1, sizeof(ucLedBuff1));	/*向Client发送数据*/
//				}
//				else
//				{
////					bsp_LedOn();
//					send(SOCK_TCPS, ucLedBuff0, sizeof(ucLedBuff0));	/*向Client发送数据*/
//				}
//				
//				
//			}
//			
//			break;
//		
//		case SOCK_CLOSE_WAIT:										/*socket处于等待关闭状态*/
//			close(SOCK_TCPS);
//		
//			break;
//		default:
//			break;
//		
//	}
//}

/*定义远端IP信息*/
u8  remote_ip[4]={192,168,3,2};										/*远端IP地址*/
u16 remote_port=6000;																/*远端端口号*/
u16 local_port=5000;	

void loopback_tcpc(SOCKET s)
{
	u8 keepAliveInterval;
	ST_Status=getSn_SR(s);
	if(ST_Status==SOCK_ESTABLISHED && (getSn_IR(s)&Sn_IR_TIMEOUT))
	{
		close(s);
		ST_Status=SOCK_CLOSED;
	}
	if(ST_Status!=LastSocketStatus)
	{
		CommandLength=0;
		LastSocketStatus=ST_Status;
		SocketStatusChangedAt=NetworkSeconds;
	}
	else if(ST_Status!=SOCK_CLOSED && ST_Status!=SOCK_INIT &&
	        ST_Status!=SOCK_ESTABLISHED && ST_Status!=SOCK_CLOSE_WAIT &&
	        (u32)(NetworkSeconds-SocketStatusChangedAt)>=TCP_TRANSIENT_STATE_TIMEOUT_SECONDS)
	{
		/* A peer disappearing or a failed SYN can leave W5500 in a transient
		 * state for a long hardware timeout. Force a clean retry so the desktop
		 * listener is normally rediscovered within a few seconds. */
		close(s);
		ST_Status=SOCK_CLOSED;
		LastSocketStatus=SOCK_CLOSED;
		SocketStatusChangedAt=NetworkSeconds;
		DeviceStatusPending=1;
		return;
	}
   switch(ST_Status)                   // check SOCKET status
   {                                      // ------------
      case SOCK_ESTABLISHED:              // ESTABLISHED?
         if(getSn_IR(s) & Sn_IR_CON)      // check Sn_IR_CON bit
         {
//            printf("%d : Connect OK\r\n",s);
            setSn_IR(s,Sn_IR_CON);        // clear Sn_IR_CON
			keepAliveInterval=1;
			setsockopt(s,SO_KEEPALIVEAUTO,&keepAliveInterval);
			DeviceStatusPending=1;            // 主循环优先发送最新地址状态帧
         }
         ReceiveDeviceCommands(s);
      break;                                   
			case SOCK_CLOSE_WAIT:                  // PASSIVE CLOSED
					disconnect(s);                   // disconnect 
			break;                           
			case SOCK_CLOSED:                      // CLOSED
					close(s);                           // close the SOCKET
					setRTR(TCP_RETRY_INTERVAL);
					setRCR(TCP_RETRY_COUNT);
					if(local_port>=65000)
						local_port=5000;
					socket(s,Sn_MR_TCP,local_port++,Sn_MR_ND|SF_IO_NONBLOCK);// open without blocking acquisition while TCP retries
      break;                       
			case SOCK_INIT:                        // The SOCKET opened with TCP mode
					connect(s,remote_ip, remote_port);             // Try to connect to "TCP SERVER"
//					printf("%d : LOOPBACK_TCPC(%d.%d.%d.%d:%d) Started.\r\n",s,
//					remote_ip[0],remote_ip[1],remote_ip[2],remote_ip[3],remote_port);
			    
      break;
			default:
      break;
   }
}


