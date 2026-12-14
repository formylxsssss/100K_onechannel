#ifndef __EEPROM_H__
#define __EEPROM_H__

#include "stm32f4xx.h"

#define I2C_WR	0		/* 写控制bit */
#define I2C_RD	1		/* 读控制bit */
#define EE_DEV_ADDR			0xA0		/* 24xx02的设备地址 */
#define EE_PAGE_SIZE		8			/* 24xx02的页面大小 */
#define EE_SIZE				1024			/* 24xx02总容量 */


void i2c_Start(void);
void i2c_Stop(void);
void i2c_SendByte(uint8_t _ucByte);
uint8_t i2c_ReadByte(void);
uint8_t i2c_WaitAck(void);
void i2c_Ack(void);
void i2c_NAck(void);
uint8_t i2c_CheckDevice(uint8_t _Address);

uint8_t ee_CheckOk(void);
uint8_t ee_ReadBytes(uint8_t *_pReadBuf, uint16_t _usAddress, uint16_t _usSize);
uint8_t ee_WriteBytes(uint8_t *_pWriteBuf, uint16_t _usAddress, uint16_t _usSize);

void ee_DispMenu(void);
void ee_ReadTest(void);
void ee_WriteTest(void);
void ee_Erase(void);
void i2c_Delay(void);

/*********I2C端口初始化函数*********/
void IIC2_Init(void);




#endif /*__EEPROM_H__*/
