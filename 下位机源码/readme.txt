remote_ip=192,168,3,2	/*远端IP地址*/
remote_port=6000		/*远端端口号*/

local_ip=192,168,3,222
local_port=5000
mac=0x00,0x08,0xDC,0x11,0x11,0x11
sn=255,255,255,0
gw=192,168,3,1
dns=8,8,8,8

串口4：
UART4_TX ------>PA0
UART4_RX ------>PA1
串口1：
UART1_TX ------>PA9
UART1_RX ------>PA10

SPI1-读取AD7768:
PA4 ------> SPI1_NSS(DRDY_AD7768+EXTI0)
PA5 ------> SPI1_SCK(DCLK_AD7768)
PA6 ------> SPI1_MISO//NULL
PA7 ------> SPI1_MOSI(DOUT0_AD7768)
PC0 ------> DRDY_AD7768+EXTI0
PC1 ------> RESET(AD7768)
PC2 ------> START(AD7768)

SPI3-配置AD7768:
PB6 ------> CS_AD7768
PB3 ------> SPI3_SCK(SCLK_AD7768)
PB4 ------> SPI3_MISO(SDO_AD7768)
PB5 ------> SPI3_MOSI(SDI_AD7768)

SPI2-W5500:
PB12 ------> CS_W5500
PB13 ------> SPI2_SCK(SCLK_W5500)
PB14 ------> SPI2_MISO(MISO_W5500)
PB15 ------> SPI2_MOSI(MOSI_W5500)
PA11-------> RESET_W5500
PA12-------> INT_W5500

增益：
DB0 ------>PB0
DB1 ------>PB1					
DB2 ------>PB10					
DB3 ------>PB11

采样率输出：
PWM ------>PB7

IIC-EEPROM:
PB8 ------> SCL_AT24C02
PB9 ------> SDA_AT24C02

LED:
PA2 ------> LED0
PA3 ------> LED1	
					
					
					
					
					
					
					
					
					
					
					
					