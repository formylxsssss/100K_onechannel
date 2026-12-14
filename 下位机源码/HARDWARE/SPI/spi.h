#ifndef __SPI_FLASH_H
#define __SPI_FLASH_H
#include "stm32f4xx.h"
#include "sys.h"
//#include "types.h"


//#define SPI_FLASH_SPI                           SPI1
//#define SPI_FLASH_SPI_CLK                       RCC_APB2Periph_SPI1
//#define SPI_FLASH_SPI_SCK_PIN                   GPIO_Pin_5                  /* PA.05 */
//#define SPI_FLASH_SPI_SCK_GPIO_PORT             GPIOA                       /* GPIOA */
//#define SPI_FLASH_SPI_SCK_GPIO_CLK              RCC_APB2Periph_GPIOA
//#define SPI_FLASH_SPI_MISO_PIN                  GPIO_Pin_6                  /* PA.06 */
//#define SPI_FLASH_SPI_MISO_GPIO_PORT            GPIOA                       /* GPIOA */
//#define SPI_FLASH_SPI_MISO_GPIO_CLK             RCC_APB2Periph_GPIOA
//#define SPI_FLASH_SPI_MOSI_PIN                  GPIO_Pin_7                  /* PA.07 */
//#define SPI_FLASH_SPI_MOSI_GPIO_PORT            GPIOA                       /* GPIOA */
//#define SPI_FLASH_SPI_MOSI_GPIO_CLK             RCC_APB2Periph_GPIOA
//#define SPI_FLASH_CS_PIN                        GPIO_Pin_4                  /* PA.04 */
//#define SPI_FLASH_CS_GPIO_PORT                  GPIOA                       /* GPIOA */
//#define SPI_FLASH_CS_GPIO_CLK                   RCC_APB2Periph_GPIOA


//#define SPI_FLASH_CS_LOW()                     GPIO_ResetBits(GPIOA, GPIO_Pin_4)
//#define SPI_FLASH_CS_HIGH()                    GPIO_SetBits(GPIOA, GPIO_Pin_4)

//void SPI_FLASH_Init(void);
//void SPI_FLASH_SectorErase(u32 SectorAddr);
//void SPI_FLASH_BulkErase(void);
//void SPI_FLASH_PageWrite(u8* pBuffer, u32 WriteAddr, u16 NumByteToWrite);
//void SPI_FLASH_BufferWrite(u8* pBuffer, u32 WriteAddr, u16 NumByteToWrite);
//void SPI_FLASH_BufferRead(u8* pBuffer, u32 ReadAddr, u16 NumByteToRead);
//u32 SPI_FLASH_ReadID(void);
//u32 SPI_FLASH_ReadDeviceID(void);
//void SPI_FLASH_StartReadSequence(u32 ReadAddr);
//void SPI_Flash_PowerDown(void);
//void SPI_Flash_WAKEUP(void);


//u8 SPI_FLASH_ReadByte(void);
//u8 SPI_FLASH_SendByte(u8 byte);
//u16 SPI_FLASH_SendHalfWord(u16 HalfWord);
//void SPI_FLASH_WriteEnable(void);
//void SPI_FLASH_WaitForWriteEnd(void);

//void SpiFlash_Test(void);
//uint8_t FLASH_AutoTest(void);

void spi_dma_init(void);
void spi_trans(uint8_t *rx_buf,     
			   uint8_t *tx_buf,    
			   uint16_t length);

void spi_trans_read(uint8_t *rx_buf,
					uint8_t *tx_data,
					uint16_t length);


void SPI1_Init(void);
u8 SPI1_WriteByte(uint8_t TxData);
uint8_t SPI1_ReadByte(void);

void SPI2_Init(void);
u8 SPI2_WriteByte(uint8_t TxData);
uint8_t SPI2_ReadByte(void);

void SPI3_Init(void);
u8 SPI3_WriteByte(uint8_t TxData);
uint8_t SPI3_ReadByte(void);

#endif /* __SPI_H */

