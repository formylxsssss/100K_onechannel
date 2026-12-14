#ifndef __SYS_H
#define __SYS_H	 
#include "stm32f4xx.h" 
#include "stdint.h"
#include <stdio.h>
#include <string.h>
#include "wizchip_conf.h"
#include "w5500.h"
#include "socket.h"
#include "bsp_W5500.h"
//////////////////////////////////////////////////////////////////////////////////	 
//STM32F407开发板
//系统时钟初始化	

////////////////////////////////////////////////////////////////////////////////// 
typedef struct
{
  uint8_t AddressID; 
  uint8_t Mode;
  uint8_t Set_rate;
  uint8_t Set_db;
  uint8_t Set_ch;
	
} SYS_Par; 

typedef struct
{
	uint8_t Read_En; 
  uint32_t End_Add; 
  uint32_t Start_Add; 
	uint32_t Add_Len; 
} ADD_Par; 

typedef struct
{
	uint8_t Year;
	uint8_t Month;  
	uint8_t Date; 
  uint8_t Hour; 
  uint8_t Min;
	uint8_t Sec;
	uint16_t mSec;		
}RTC_DateTime;


//宏定义
#define NUM_CH					 1            //4通道还是8通道AD7768，修改这里！！！！！！！！！！！
#define STORE_MUL				 5						//1或5
#define DATA_LEN         3600
#define ARR							 102
#define LOAD_LEN         64//1024*20
#define STORE_LEN        512
#define PAR_LEN				   30
#define REC_LEN    			 22
#define TF_ADD0 				 100        //TF_ADD0*512字节处为起始地址
#define AD_LEN           4
#define LIVE_FRAME_LEN   (DATA_LEN * AD_LEN + PAR_LEN)
#define LIVE_DATA_OFFSET 4
#define LIVE_META_OFFSET (LIVE_DATA_OFFSET + DATA_LEN * AD_LEN)
#define STORAGE_DATA_BYTES       (DATA_LEN * AD_LEN * STORE_MUL)
#define STORAGE_SAMPLE_BYTES     3
#define STORAGE_SAMPLE_CAPACITY  (STORAGE_DATA_BYTES / STORAGE_SAMPLE_BYTES)
#define STORAGE_META_OFFSET      STORAGE_DATA_BYTES
#define TIM_DIF					 50
#define W_TIME					 50	
//#define TFRATE					 0
#define LEN_DIF          200*3

/*
 * One offline record occupies 29 * STORE_MUL 512-byte blocks on the TF card.
 * TF_AddX remains a 32-bit record index, while all byte-address arithmetic is
 * promoted to uint64_t before multiplication so it cannot wrap at 4 GiB.
 */
#define TF_RECORD_BLOCKS              (29U * STORE_MUL)
#define TF_RECORD_BYTES               ((uint64_t)STORE_LEN * (uint64_t)TF_RECORD_BLOCKS)
#define TF_RECORD_BYTE_ADDRESS(index) \
	(((uint64_t)TF_ADD0 + ((uint64_t)(index) * (uint64_t)TF_RECORD_BLOCKS)) * (uint64_t)STORE_LEN)
#define TF_RECORD_FITS(index, capacity) \
	((TF_RECORD_BYTE_ADDRESS(index) + TF_RECORD_BYTES) <= (uint64_t)(capacity))


#define  RESET_H      GPIO_SetBits(GPIOB,GPIO_Pin_12);
#define  RESET_L      GPIO_ResetBits(GPIOB,GPIO_Pin_12);
#define  CS_H         GPIO_SetBits(GPIOC,GPIO_Pin_6);
#define  CS_L         GPIO_ResetBits(GPIOC,GPIO_Pin_6);
#define  START_H      GPIO_SetBits(GPIOC,GPIO_Pin_8);
#define  START_L      GPIO_ResetBits(GPIOC,GPIO_Pin_8);
#define  SCLK_H       GPIO_SetBits(GPIOA,GPIO_Pin_5);
#define  SCLK_L       GPIO_ResetBits(GPIOA,GPIO_Pin_5);
#define  SDI_H        GPIO_SetBits(GPIOA,GPIO_Pin_7);//MOSI
#define  SDI_L        GPIO_ResetBits(GPIOA,GPIO_Pin_7);
#define  SDO          GPIO_ReadInputDataBit(GPIOA, GPIO_Pin_6)//MISO
#define  SYNC_IN_H    GPIO_SetBits(GPIOB,GPIO_Pin_11);
#define  SYNC_IN_L    GPIO_ResetBits(GPIOB,GPIO_Pin_11);


#define PORT_SPI_CS 		GPIOC
#define PORT_SPI_SCK 		GPIOA
#define PORT_SPI_MISO 	GPIOA
#define PORT_SPI_MOSI 	GPIOA

#define PIN_SPI_CS 		GPIO_Pin_6
#define PIN_SPI_SCK 	GPIO_Pin_5
#define PIN_SPI_MISO 	GPIO_Pin_6
#define PIN_SPI_MOSI 	GPIO_Pin_7


#define SPI_CS_ENABLE       (PORT_SPI_CS->BSRRH= PIN_SPI_CS)
#define SPI_CS_DISABLE      (PORT_SPI_CS->BSRRL= PIN_SPI_CS)

#define SPI_SCK_LOW					(PORT_SPI_SCK->BSRRH= PIN_SPI_SCK)			
#define SPI_SCK_HIGH				(PORT_SPI_SCK->BSRRL= PIN_SPI_SCK)			

#define SPI_MISO_READ 			(PORT_SPI_MISO->IDR & PIN_SPI_MISO)

#define SPI_MOSI_LOW				(PORT_SPI_MOSI->BSRRH= PIN_SPI_MOSI)			
#define SPI_MOSI_HIGH				(PORT_SPI_MOSI->BSRRL= PIN_SPI_MOSI)	

//0,不支持ucos
//1,支持ucos
#define SYSTEM_SUPPORT_OS		0		//定义系统文件夹是否支持UCOS
																	    
	 
//位带操作,实现51类似的GPIO控制功能
//具体实现思想,参考<<CM3权威指南>>第五章(87页~92页).M4同M3类似,只是寄存器地址变了.
//IO口操作宏定义
#define BITBAND(addr, bitnum) ((addr & 0xF0000000)+0x2000000+((addr &0xFFFFF)<<5)+(bitnum<<2)) 
#define MEM_ADDR(addr)  *((volatile unsigned long  *)(addr)) 
#define BIT_ADDR(addr, bitnum)   MEM_ADDR(BITBAND(addr, bitnum)) 
//IO口地址映射
#define GPIOA_ODR_Addr    (GPIOA_BASE+20) //0x40020014
#define GPIOB_ODR_Addr    (GPIOB_BASE+20) //0x40020414 
#define GPIOC_ODR_Addr    (GPIOC_BASE+20) //0x40020814 
#define GPIOD_ODR_Addr    (GPIOD_BASE+20) //0x40020C14 
#define GPIOE_ODR_Addr    (GPIOE_BASE+20) //0x40021014 
#define GPIOF_ODR_Addr    (GPIOF_BASE+20) //0x40021414    
#define GPIOG_ODR_Addr    (GPIOG_BASE+20) //0x40021814   
#define GPIOH_ODR_Addr    (GPIOH_BASE+20) //0x40021C14    
#define GPIOI_ODR_Addr    (GPIOI_BASE+20) //0x40022014     

#define GPIOA_IDR_Addr    (GPIOA_BASE+16) //0x40020010 
#define GPIOB_IDR_Addr    (GPIOB_BASE+16) //0x40020410 
#define GPIOC_IDR_Addr    (GPIOC_BASE+16) //0x40020810 
#define GPIOD_IDR_Addr    (GPIOD_BASE+16) //0x40020C10 
#define GPIOE_IDR_Addr    (GPIOE_BASE+16) //0x40021010 
#define GPIOF_IDR_Addr    (GPIOF_BASE+16) //0x40021410 
#define GPIOG_IDR_Addr    (GPIOG_BASE+16) //0x40021810 
#define GPIOH_IDR_Addr    (GPIOH_BASE+16) //0x40021C10 
#define GPIOI_IDR_Addr    (GPIOI_BASE+16) //0x40022010 
 
//IO口操作,只对单一的IO口!
//确保n的值小于16!
#define PAout(n)   BIT_ADDR(GPIOA_ODR_Addr,n)  //输出 
#define PAin(n)    BIT_ADDR(GPIOA_IDR_Addr,n)  //输入 

#define PBout(n)   BIT_ADDR(GPIOB_ODR_Addr,n)  //输出 
#define PBin(n)    BIT_ADDR(GPIOB_IDR_Addr,n)  //输入 

#define PCout(n)   BIT_ADDR(GPIOC_ODR_Addr,n)  //输出 
#define PCin(n)    BIT_ADDR(GPIOC_IDR_Addr,n)  //输入 

#define PDout(n)   BIT_ADDR(GPIOD_ODR_Addr,n)  //输出 
#define PDin(n)    BIT_ADDR(GPIOD_IDR_Addr,n)  //输入 

#define PEout(n)   BIT_ADDR(GPIOE_ODR_Addr,n)  //输出 
#define PEin(n)    BIT_ADDR(GPIOE_IDR_Addr,n)  //输入

#define PFout(n)   BIT_ADDR(GPIOF_ODR_Addr,n)  //输出 
#define PFin(n)    BIT_ADDR(GPIOF_IDR_Addr,n)  //输入

#define PGout(n)   BIT_ADDR(GPIOG_ODR_Addr,n)  //输出 
#define PGin(n)    BIT_ADDR(GPIOG_IDR_Addr,n)  //输入

#define PHout(n)   BIT_ADDR(GPIOH_ODR_Addr,n)  //输出 
#define PHin(n)    BIT_ADDR(GPIOH_IDR_Addr,n)  //输入

#define PIout(n)   BIT_ADDR(GPIOI_ODR_Addr,n)  //输出 
#define PIin(n)    BIT_ADDR(GPIOI_IDR_Addr,n)  //输入

//以下为汇编函数
void WFI_SET(void);		//执行WFI指令
void INTX_DISABLE(void);//关闭所有中断
void INTX_ENABLE(void);	//开启所有中断
void MSR_MSP(u32 addr);	//设置堆栈地址 
#endif











