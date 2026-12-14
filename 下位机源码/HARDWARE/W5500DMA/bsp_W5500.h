#ifndef _BSP_W5500_H_
#define _BSP_W5500_H_
#include "stm32f4xx.h"

#define W5500_SPI_DMA

static void bsp_W5500_GPIOInit(void);
static void bsp_SPI2Init(void);
void SPI_CrisEnter(void);
void SPI_CrisExit(void);
void SPI_CS_Select(void);
void SPI_CS_Deselect(void);
void SPI_WriteByte(uint8_t TxData);
void SPI_WriteBurst(uint8_t *pBuf, uint16_t usLen) ;
uint8_t SPI_ReadByte(void);
void SPI_ReadBurst(uint8_t* pBuf, uint16_t usLen);
void bsp_ResetW5500(void);
static void bsp_W5500CallBackConfig(void);
static void bsp_NetConfig(void);
void bsp_InitW5500(void);


#ifdef W5500_SPI_DMA

#define SPI2_DMA_PAYLOAD_SIZE 2048U
#define SPI2_DMA_TXBUF_SIZE  (SPI2_DMA_PAYLOAD_SIZE+4U)
#define SPI2_DMA_RXBUF_SIZE  (SPI2_DMA_PAYLOAD_SIZE+4U)


//DMA初始化数据结构体
typedef struct
{
	SPI_TypeDef  *spi;					/* STM32内部SPI设备指针 */
	
	DMA_Stream_TypeDef *DMA_TxStreamx;  //DMA发送数据流
	uint32_t DMA_TxChannel;             //DMA发送通道
	uint32_t PeripheralTxAddr;          //外设发送地址
	uint8_t  *pTxDMABuf;                //发送缓冲区
	uint32_t usTxDMACount;              //发送缓冲区大小
	
	DMA_Stream_TypeDef *DMA_RxStreamx;  //DMA接收数据流
	uint32_t DMA_RxChannel;				//DMA接收通道
	uint32_t PeripheralRxAddr;          //外设接收地址
	uint8_t  *pRxDMABuf;                //接收缓冲区
	uint32_t usRxDMACount;				//接收缓冲区大小
	
}SPI_DMA_T;

static void SPI2_DMAVarInit(void);
static void SPI2_DMA_RecvConfig(void);
static void SPI2_DMA_SendConfig(void);
void  bsp_InitSPI_DMA(void);
void  SPI2DMA_SendData(uint8_t* Addref, uint8_t* pTxBuf, uint16_t tx_len);
void  SPI2DMA_RecvData(uint8_t* Addref, uint8_t* pRxBuf, uint16_t rx_len);





#endif




#endif


