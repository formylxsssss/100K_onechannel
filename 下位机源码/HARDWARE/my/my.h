#ifndef __MY_H
#define __MY_H
#include "sys.h" 

u8 EEPROM_RW(u8 rw,u8 *buf);
void Usart_SendFloatBuf(USART_TypeDef *USARTx , float *BUFF,u16 len);
void Usart_SendFloatDat(USART_TypeDef *USARTx , float data);
u16 calculation_function(u32 count,u16 num,u16 arr);
void calculation_function2(u32 count,u16 num,u16 arr);
void SPI_RECV_FLOAT(u8 ch);
void rec_data_process(u8 *buf,u32 len);
u8 StorageCodeToRate(u8 storageCode);
void UpdateDeviceStorageAddress(void);
u8 StorageAddress_Load(void);
u8 AutoStorage_Load(void);
u8 AutoStorage_Set(u8 armed);
void StorageGain_Load(void);
extern u8 StorageGain;
u8 SoftwareTime_Load(void);
u8 SoftwareTime_Set(u8 year,u8 month,u8 date,u8 hour,u8 minute,u8 second);
void SoftwareTime_Tick(void);
u8 SoftwareTime_Get(RTC_DateTime *timeValue);
u8 SoftwareTime_SavePending(void);
extern volatile RTC_DateTime SoftwareTime;
extern volatile u8 SoftwareTimeValid;
extern volatile u8 LiveStartOnNextSecond;
extern volatile u8 AutoStorageArmed;
#endif


