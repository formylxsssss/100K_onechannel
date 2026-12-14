 /**
******************************************************************************
* @file    			tcp_demo.c                                                   *
* @author  			WisIOE Software Team                                         *
* @version 			V1.2																												 *		
* @date    			2017-11-01																								   *
* @brief 			  TCP 演示函数     												                     *					
******************************************************************************
* @company  		深圳炜世科技有限公司                                         *
* @website  		www.wisioe.com																							 *	 				
* @forum        www.w5500.cn																								 *		
* @qqGroup      383035001																										 * 
******************************************************************************
*/ 
#include <stdio.h>
#include <string.h>
#include "tcp_demo.h"
#include "W5500_conf.h"
#include "w5500.h"
#include "socket.h"
#include "sys.h"
#include "usart.h"

extern u8 rec_buf[REC_LEN];/*定义一个2KB的缓存*/
extern u8 ST_Status;

/**
*@brief		TCP Server回环演示函数。
*@param		无
*@return	无

*/

void do_tcp_server(void)
{	
	uint16 len=0;
	u8 buf[18];
	ST_Status=getSn_SR(SOCK_TCPS);
	switch(ST_Status)											            	/*获取socket的状态*/
	{
		case SOCK_CLOSED:													                  /*socket处于关闭状态*/
			socket(SOCK_TCPS ,Sn_MR_TCP,local_port,Sn_MR_ND);	        /*打开socket*/
		  break;     
    
		case SOCK_INIT:														                  /*socket已初始化状态*/
			listen(SOCK_TCPS);												                /*socket建立监听*/
		  break;
		
		case SOCK_ESTABLISHED:												              /*socket处于连接建立状态*/
		
			if(getSn_IR(SOCK_TCPS) & Sn_IR_CON)
			{
				setSn_IR(SOCK_TCPS, Sn_IR_CON);								          /*清除接收中断标志位*/
			}
			len=getSn_RX_RSR(SOCK_TCPS);									            /*定义len为已接收数据的长度*/
			if(len>0)
			{	
				if(len==18)
				{	
					recv(SOCK_TCPS,buf,len);
					USART_SendBuffDat(UART4,buf,len);	
				}					
				else
				{		
					recv(SOCK_TCPS,rec_buf,len);							
//					recv(SOCK_TCPS,&TCP_buf[TCP_Count][304],len);								        /*接收来自Client的数据*/

				}
		  }
		  break;
		case SOCK_CLOSE_WAIT:												                /*socket处于等待关闭状态*/
			close(SOCK_TCPS);
		  break;
	}
}

/**
*@brief		TCP Client回环演示函数。
*@param		无
*@return	无
*/
//void do_tcp_client(void)
//{	
//  uint16 len=0;	
//	ST_Status=getSn_SR(SOCK_TCPC);
//	
//	switch(ST_Status)								  				         /*获取socket的状态*/
//	{
//		case SOCK_CLOSED:											        		         /*socket处于关闭状态*/
//			socket(SOCK_TCPC,Sn_MR_TCP,local_port++,Sn_MR_ND);
//		  break;
//		
//		case SOCK_INIT:													        	         /*socket处于初始化状态*/
//			connect(SOCK_TCPC,remote_ip,remote_port);                /*socket连接服务器*/ 
//		  break;
//		
//		case SOCK_ESTABLISHED: 												             /*socket处于连接建立状态*/
//			if(getSn_IR(SOCK_TCPC) & Sn_IR_CON)
//			{
//				setSn_IR(SOCK_TCPC, Sn_IR_CON); 							         /*清除接收中断标志位*/
//			}
//		
//			len=getSn_RX_RSR(SOCK_TCPC); 								  	         /*定义len为已接收数据的长度*/
//			if(len>0)
//			{
//				recv(SOCK_TCPC,rec_buf,len);					 							   		         /*接收来自Server的数据*/
////				send(SOCK_TCPC,rec_buf,len);								     	         /*向Server发送数据*/
//			}		  
//		  break;
//			
//		case SOCK_CLOSE_WAIT: 											    	         /*socket处于等待关闭状态*/
//			close(SOCK_TCPC);
//		  break;

//	}
//}

void loopback_tcpc(SOCKET s)
{
   uint16 len;
	ST_Status=getSn_SR(s);
   switch(ST_Status)                   // check SOCKET status
   {                                      // ------------
      case SOCK_ESTABLISHED:              // ESTABLISHED?
         if(getSn_IR(s) & Sn_IR_CON)      // check Sn_IR_CON bit
         {
//            printf("%d : Connect OK\r\n",s);
            setSn_IR(s,Sn_IR_CON);        // clear Sn_IR_CON
         }
         if((len=getSn_RX_RSR(s)) > 0)    // check the size of received data
         {
            len = recv(s,rec_buf,len);        // recv					 
//					  rec_data_process(rec_buf,len);
//            send(s,rec_buf,len);    // send
//						printf("%s\r\n",rec_buf);	
//						memset(rec_buf,0,len);	
         }
      break;                                   
			case SOCK_CLOSE_WAIT:                  // PASSIVE CLOSED
					disconnect(s);                   // disconnect 
			break;                           
			case SOCK_CLOSED:                      // CLOSED
					close(s);                           // close the SOCKET
					socket(s,Sn_MR_TCP,local_port++,Sn_MR_ND);// open the SOCKET with TCP mode and any source port number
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

