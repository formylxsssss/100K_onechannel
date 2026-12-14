#ifndef __DMA_H
#define	__DMA_H	   
#include "sys.h"
//////////////////////////////////////////////////////////////////////////////////	 
//本程序只供学习使用，未经作者许可，不得用于其它任何用途
//ALIENTEK STM32F407开发板
//DMA 驱动代码	   
//正点原子@ALIENTEK
//技术论坛:www.openedv.com
//创建日期:2014/5/6
//版本：V1.0
//版权所有，盗版必究。
//Copyright(C) 广州市星翼电子科技有限公司 2014-2024
//All rights reserved									  
////////////////////////////////////////////////////////////////////////////////// 	 
 

void SPI1_DMA_Config(void);
void SPI1_DMA_RequestSync(void);
extern volatile u32 SPI1_ValidSampleCount;
#define LIVE_BUFFER_COUNT 5U
void ResetLiveBuffers(void);
extern volatile u8 SPI1_AcquisitionEnabled;
uint8_t SPI1_DMA_RX(void);
#endif






























