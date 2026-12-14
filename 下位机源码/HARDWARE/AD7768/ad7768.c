#include "ad7768.h" 
#include "sys.h" 
#include "usart.h" 
#include "math.h" 
#include "delay.h" 
#include "timer.h"


//AD7768发送命令
uint8_t AD7768_Send_CMD(uint8_t *TxData)
{
	u8 data;//AD7768寄存器返回值
	u8 retry=0;			
	u16 cmd=0;//发送给AD7768的命令
	
	delay_us(100);		
	GPIO_ResetBits(GPIOB,GPIO_Pin_6);	//CS 拉低
	cmd = (TxData[0]<<8) + TxData[1];//发送的命令,
	while (SPI_I2S_GetFlagStatus(SPI3, SPI_I2S_FLAG_TXE) == RESET) //检查指定的SPI标志位设置与否:发送缓存空标志位
	{
		retry++;
	}			  
	SPI_I2S_SendData(SPI3, cmd); //通过外设SPIx发送第一帧
	while (SPI_I2S_GetFlagStatus(SPI3, SPI_I2S_FLAG_RXNE) == RESET) //检查指定的SPI标志位设置与否:接受缓存非空标志位
	{
		retry++;
	}
	SPI_I2S_ReceiveData(SPI3);	 //第一帧返回值忽略	
	delay_us(100);		
	GPIO_SetBits(GPIOB,GPIO_Pin_6);	//CS拉高

	delay_us(100);		
	GPIO_ResetBits(GPIOB,GPIO_Pin_6);	//CS 拉低
	cmd = 0;//发送的命令,
	while (SPI_I2S_GetFlagStatus(SPI3, SPI_I2S_FLAG_TXE) == RESET) //检查指定的SPI标志位设置与否:发送缓存空标志位
	{
		retry++;
	}			  
	SPI_I2S_SendData(SPI3, cmd); //通过外设SPIx发送第二帧
	while (SPI_I2S_GetFlagStatus(SPI3, SPI_I2S_FLAG_RXNE) == RESET) //检查指定的SPI标志位设置与否:接受缓存非空标志位
	{
		retry++;
	}	  						    	
	data =  SPI_I2S_ReceiveData(SPI3); //返回通过SPIx最近接收的数据
	delay_us(100);		
	GPIO_SetBits(GPIOB,GPIO_Pin_6);	//CS拉高
		
	return data;
}

extern u8 Store_mul;

void AD7768_SetGain(u8 db)
{
	/* Gain selector is one-hot and active low.
	 * Protocol: 00=0dB/PB0, 01=10dB/PB1,
	 *           02=20dB/PB10, 03=30dB/PB11. */
	GPIO_SetBits(GPIOB,GPIO_Pin_0|GPIO_Pin_1|GPIO_Pin_10|GPIO_Pin_11);
	switch(db)
	{
		case 0x00: // 0dB
			GPIO_ResetBits(GPIOB,GPIO_Pin_0);
		break;
		case 0x01: // 10dB
			GPIO_ResetBits(GPIOB,GPIO_Pin_1);
		break;
		case 0x02: // 20dB
			GPIO_ResetBits(GPIOB,GPIO_Pin_10);
		break;
		case 0x03: // 30dB
			GPIO_ResetBits(GPIOB,GPIO_Pin_11);
		break;
		default:   // Invalid protocol value: use the safe 0dB position.
			GPIO_ResetBits(GPIOB,GPIO_Pin_0);
		break;
	}
}

void AD7768_Init(u8 rate,u8 db)   
{
	uint8_t ad_buf[2];//配置数组
	uint8_t ad_reg;		//ad寄存器值
	
	/* AD7768 复位*/
	ad_buf[0] = 0x06;ad_buf[1] = 0x03;//第一复位命令
	ad_reg = AD7768_Send_CMD(ad_buf);//数据控制寄存器
	ad_buf[0] = 0x06;ad_buf[1] = 0x02;//第二复位命令
	ad_reg = AD7768_Send_CMD(ad_buf);//数据控制寄存器
	
	/*更改功耗模式及MCLK分频*/
//	ad_buf[0] = 0x04;ad_buf[1] = 0x00;//生态模式，32分频，默认模式
	ad_buf[0] = 0x04;ad_buf[1] = 0x22;//中速模式，8分频
//	ad_buf[0] = 0x04;ad_buf[1] = 0x33;//快速模式，4分频	////////////////////////////////////////
	ad_reg = AD7768_Send_CMD(ad_buf);//功耗模式选择寄存器	
	
	/*DCLK分频*/
//	ad_buf[0] = 0x07;ad_buf[1] = 0x00;//8分频，默认模式
//	ad_buf[0] = 0x07;ad_buf[1] = 0x01;//4分频
//	ad_buf[0] = 0x07;ad_buf[1] = 0x02;//2分频
	ad_buf[0] = 0x07;ad_buf[1] = 0x03;//无分频；单DOUT串行输出8通道共256位
	ad_reg = AD7768_Send_CMD(ad_buf);//功耗模式选择寄存器	
	
	/* 更改抽取率，调整数据输出速率*/	
//	ad_buf[0] = 0x01;ad_buf[1] = 0x0F;//1024抽取率，默认值
//	ad_buf[0] = 0x01;ad_buf[1] = 0x0C;//512抽取率
	
	
	switch(rate)                   
	{                                 
		case 0x00: //128KHZ (32.768 MHz MCLK, median mode, 32x decimation)
			ad_buf[0] = 0x01;ad_buf[1] = 0x08;//32抽取率	////////////////////////////////////
		break; 
		case 0x01: //64KHZ
			ad_buf[0] = 0x01;ad_buf[1] = 0x09;//64抽取率
		break; 
		case 0x02: //32KHZ
			ad_buf[0] = 0x01;ad_buf[1] = 0x0A;//128抽取率
		break; 
		case 0x03: //16KHZ
			ad_buf[0] = 0x01;ad_buf[1] = 0x0B;//256抽取率
		break;  
		default:
		break;
 }			
	ad_reg = AD7768_Send_CMD(ad_buf);//通道模式寄存器	
//	if(Store_mul==STORE_MUL)
		TIME3_Init(500*pow(2,rate)*Store_mul*48/64,8400);//500*pow(2,rate) ms

	AD7768_SetGain(db);

	/* AD7768 register changes must be followed by a synchronization edge.
	 * Generate SPI_SYNC by first driving bit 7 low, then high.  Without this
	 * sequence the selected decimation/filter settings are not guaranteed to
	 * reach the conversion core and its digital filters. */
	ad_buf[0] = 0x06; ad_buf[1] = 0x00;
	ad_reg = AD7768_Send_CMD(ad_buf);
	ad_buf[0] = 0x06; ad_buf[1] = 0x80;
	ad_reg = AD7768_Send_CMD(ad_buf);
	(void)ad_reg;

}

