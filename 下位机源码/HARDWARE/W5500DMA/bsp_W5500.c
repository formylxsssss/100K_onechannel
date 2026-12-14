//#include "bsp.h"
#include "sys.h"
#include "wizchip_conf.h"
#include "usart.h"
#include "delay.h"

static uint8_t TxRxBufSize[2][8] = {{16,0,0,0,0,0,0,0},{16,0,0,0,0,0,0,0}};

//W5500网络配置
static wiz_NetInfo gW5500INFO = { .mac = {0x00, 0x08, 0xDC,0x11, 0x11, 0x11},
								  .ip  = {192,168,3,222},
								  .sn  = {255,255,255,0},
								  .gw  = {192,168,3,1},
								  .dns = {8,8,8,8},
								  .dhcp = NETINFO_STATIC };

													
							
/*
*********************************************************************************************************
*	函 数 名: bsp_W5500_GPIOInit
*	功能说明: W5500GPIO初始化
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
static void bsp_W5500_GPIOInit(void)
{
 	GPIO_InitTypeDef GPIO_InitStructure;	
	
	/* 打开GPIO时钟 */
	RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_GPIOA | RCC_AHB1Periph_GPIOB, ENABLE);
		
	/*定义CS引脚*/	
	GPIO_InitStructure.GPIO_Mode  = GPIO_Mode_OUT;		/* 设为输出口 */
	GPIO_InitStructure.GPIO_OType = GPIO_OType_PP;		/* 设为推挽输出 */
	GPIO_InitStructure.GPIO_PuPd  = GPIO_PuPd_UP;		/* 上拉 */
	GPIO_InitStructure.GPIO_Speed = GPIO_Speed_50MHz;	/* IO口最大速度 */
	GPIO_InitStructure.GPIO_Pin   = GPIO_Pin_12;
	GPIO_Init(GPIOB, &GPIO_InitStructure);
	GPIO_SetBits(GPIOB, GPIO_Pin_12);	
	
	/*定义RESET引脚*/	
	GPIO_InitStructure.GPIO_Mode  = GPIO_Mode_OUT;		/* 设为输出口 */
	GPIO_InitStructure.GPIO_OType = GPIO_OType_PP;		/* 设为推挽输出 */
	GPIO_InitStructure.GPIO_PuPd  = GPIO_PuPd_UP;		/* 上拉 */
	GPIO_InitStructure.GPIO_Speed = GPIO_Speed_50MHz;	/* IO口最大速度 */
	GPIO_InitStructure.GPIO_Pin   = GPIO_Pin_11;
	GPIO_Init(GPIOA, &GPIO_InitStructure);
	GPIO_SetBits(GPIOA, GPIO_Pin_11);	
	
	/*定义INT引脚*/
	GPIO_InitStructure.GPIO_Mode  = GPIO_Mode_IN;		/* 设为输入口 */
	GPIO_InitStructure.GPIO_PuPd  = GPIO_PuPd_UP;		/* 上拉 */
	GPIO_InitStructure.GPIO_Speed = GPIO_Speed_50MHz;	/* IO口最大速度 */
	GPIO_InitStructure.GPIO_Pin   = GPIO_Pin_12;
	GPIO_Init(GPIOA, &GPIO_InitStructure);

}

/*
*********************************************************************************************************
*	函 数 名: bsp_SPI2Init
*	功能说明: SPI2初始化
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
static void bsp_SPI2Init(void)
{
	GPIO_InitTypeDef  GPIO_InitStructure;
	SPI_InitTypeDef  SPI_InitStructure;
	
	RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_GPIOB, ENABLE);	//使能GPIOB时钟
	RCC_APB1PeriphClockCmd(RCC_APB1Periph_SPI2, ENABLE);	//使能SPI2时钟
 
	//GPIOFB13,14,15初始化设置
	GPIO_InitStructure.GPIO_Pin = GPIO_Pin_13|GPIO_Pin_14|GPIO_Pin_15;//PB13~15复用功能输出	
	GPIO_InitStructure.GPIO_Mode = GPIO_Mode_AF;			//复用功能
	GPIO_InitStructure.GPIO_OType = GPIO_OType_PP;			//推挽输出
	GPIO_InitStructure.GPIO_Speed = GPIO_Speed_100MHz;		//100MHz
	GPIO_InitStructure.GPIO_PuPd = GPIO_PuPd_UP;  			//上拉
	GPIO_Init(GPIOB, &GPIO_InitStructure);					//初始化
	
	GPIO_PinAFConfig(GPIOB,GPIO_PinSource13,GPIO_AF_SPI2); //PB13复用为 SPI2
	GPIO_PinAFConfig(GPIOB,GPIO_PinSource14,GPIO_AF_SPI2); //PB14复用为 SPI2
	GPIO_PinAFConfig(GPIOB,GPIO_PinSource15,GPIO_AF_SPI2); //PB15复用为 SPI2
 
	//这里只针对SPI2口初始化
	RCC_APB1PeriphResetCmd(RCC_APB1Periph_SPI2,ENABLE);		//复位SPI2 Clock
	RCC_APB1PeriphResetCmd(RCC_APB1Periph_SPI2,DISABLE);	//停止复位SPI2 Clock

	SPI_InitStructure.SPI_Direction = SPI_Direction_2Lines_FullDuplex;  //设置SPI单向或者双向的数据模式:SPI设置为双线双向全双工
	SPI_InitStructure.SPI_Mode = SPI_Mode_Master;		//设置SPI工作模式:设置为主SPI
	SPI_InitStructure.SPI_DataSize = SPI_DataSize_8b;		//设置SPI的数据大小:SPI发送接收8位帧结构
	SPI_InitStructure.SPI_CPOL = SPI_CPOL_High;		//串行同步时钟的空闲状态为高电平
	SPI_InitStructure.SPI_CPHA = SPI_CPHA_2Edge;	//串行同步时钟的第二个跳变沿（上升或下降）数据被采样
	SPI_InitStructure.SPI_NSS = SPI_NSS_Soft;		//NSS信号由硬件（NSS管脚）还是软件（使用SSI位）管理:内部NSS信号有SSI位控制
	SPI_InitStructure.SPI_BaudRatePrescaler = SPI_BaudRatePrescaler_2;		//定义波特率预分频的值:波特率预分频值为64
	SPI_InitStructure.SPI_FirstBit = SPI_FirstBit_MSB;	//指定数据传输从MSB位还是LSB位开始:数据传输从MSB位开始
	SPI_InitStructure.SPI_CRCPolynomial = 7;	//CRC值计算的多项式
	SPI_Init(SPI2, &SPI_InitStructure);  //根据SPI_InitStruct中指定的参数初始化外设SPIx寄存器
 
 #ifdef W5500_SPI_DMA
	SPI_Cmd(SPI2, DISABLE); //失能SPI外设
 #else	 
	SPI_Cmd(SPI2, ENABLE); //使能SPI外设
#endif

}

/*
*********************************************************************************************************
*	函 数 名: SPI_CrisEnter
*	功能说明: 进入临界区
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
void SPI_CrisEnter(void)
{
	/* W5500 SPI is owned by the main loop. ADC DMA must remain interruptible. */
}

/*
*********************************************************************************************************
*	函 数 名: SPI_CrisExit
*	功能说明: 退出临界区
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
void SPI_CrisExit(void)
{
	/* The calling context retains its interrupt state. */
}

/*
*********************************************************************************************************
*	函 数 名: SPI_CS_Select
*	功能说明: 片选信号输出低电平
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
void SPI_CS_Select(void)
{
	GPIO_ResetBits(GPIOB,GPIO_Pin_12);
}

/*
*********************************************************************************************************
*	函 数 名: SPI_CS_Deselect
*	功能说明: 片选信号输出高电平
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
void SPI_CS_Deselect(void)
{
	GPIO_SetBits(GPIOB,GPIO_Pin_12);
}

/*
*********************************************************************************************************
*	函 数 名: SPI_WriteByte
*	功能说明: 写1字节数据到SPI总线
*	形    参：TxData 写到总线的数据
*	返 回 值: 无
*********************************************************************************************************
*/
void SPI_WriteByte(uint8_t TxData)
{	
	while((SPI2->SR&SPI_I2S_FLAG_TXE)==(uint16_t)RESET);	//等待发送区空		  
	SPI2->DR=TxData;	 	  								//发送一个byte 
	while((SPI2->SR&SPI_I2S_FLAG_RXNE)==(uint16_t)RESET); 	//等待接收完一个byte  
	SPI2->DR;	
}

/*
*********************************************************************************************************
*	函 数 名: SPI_WriteBurst
*	功能说明: 写多个字节数据到SPI总线
*	形    参：*pBuf:数据首地址，usLen：发送数据字节的个数
*	返 回 值: 无
*********************************************************************************************************
*/
void SPI_WriteBurst(uint8_t *pBuf, uint16_t usLen) 
{
	for(; usLen>0; usLen--)
	{
		SPI_WriteByte(*pBuf);
		pBuf++;
	}
}
/*
*********************************************************************************************************
*	函 数 名: SPI_ReadByte
*	功能说明: 从SPI总线读取1字节数据
*	形    参：读到的数据
*	返 回 值: 无
*********************************************************************************************************
*/
uint8_t SPI_ReadByte(void)
{	
	while((SPI2->SR&SPI_I2S_FLAG_TXE)==(uint16_t)RESET);		//等待发送区空			  
	SPI2->DR=0xFF;	 	  										//发送一个空数据产生输入数据的时钟 
	while((SPI2->SR&SPI_I2S_FLAG_RXNE)==(uint16_t)RESET); 		//等待接收完一个byte
	return SPI2->DR;	
}

/*
*********************************************************************************************************
*	函 数 名: SPI_ReadBurst
*	功能说明: 从SPI总线读多个字节数据
*	形    参：*pBuf:数据存储首地址，usLen：读取字节个数
*	返 回 值: 无
*********************************************************************************************************
*/
void SPI_ReadBurst(uint8_t* pBuf, uint16_t usLen) 	
{
	for(; usLen>0; usLen--)
	{
		*pBuf = SPI_ReadByte();
		pBuf++;
	} 
}


/*
*********************************************************************************************************
*	函 数 名: bsp_ResetW5500
*	功能说明: 硬件复位W5500
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
void bsp_ResetW5500(void)
{
	GPIO_ResetBits(GPIOA, GPIO_Pin_11);
	delay_ms(5);  
	GPIO_SetBits(GPIOA, GPIO_Pin_11);
	delay_ms(5); 
}

/*
*********************************************************************************************************
*	函 数 名: bsp_W5500CallBackConfig
*	功能说明: W5500回调函数配置
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
static void bsp_W5500CallBackConfig(void)
{
	// First of all, Should register SPI callback functions implemented by user for accessing WIZCHIP 
	/* Critical section callback */
	reg_wizchip_cris_cbfunc(SPI_CrisEnter, SPI_CrisExit);	//注册临界区函数
	/* Chip selection call back */
	reg_wizchip_cs_cbfunc(SPI_CS_Select, SPI_CS_Deselect);	//注册SPI片选信号函数
	/* SPI Read & Write callback function */
	reg_wizchip_spi_cbfunc(SPI_ReadByte, SPI_WriteByte);	//注册读写函数
	/* SPI ReadBurst & WriteBurst callback function */
	reg_wizchip_spiburst_cbfunc(SPI_ReadBurst, SPI_WriteBurst); //注册SPI爆发读写函数

}


/*
*********************************************************************************************************
*	函 数 名: bsp_NetConfig
*	功能说明: W5500网络配置
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
extern u32 TIM7_flag;
static void bsp_NetConfig(void)
{
	uint8_t tmp;
	uint8_t tmpstr[6];
	wiz_NetInfo netconf;
	
	/* WIZCHIP SOCKET Buffer initialize */
	if(ctlwizchip(CW_INIT_WIZCHIP,(void*)TxRxBufSize) == -1)
	{
		printf("WIZCHIP Initialized fail.\r\n");
		while(1);
	}

	/*
	 * 网络参数配置不再等待连接超时。物理网线状态及连续断线10秒的判断
	 * 由main状态机统一处理，避免“网线已插但上位机未开”被误判为自存储。
	 */
	if(ctlwizchip(CW_GET_PHYLINK, (void*)&tmp) == -1)
		printf("Unknown PHY Link status.\r\n");
	
	ctlnetwork(CN_SET_NETINFO,(void *)&gW5500INFO); // 配置网络地址
	// 回读
	ctlnetwork(CN_GET_NETINFO,(void *)&netconf);
	if(memcmp(&netconf,&gW5500INFO,sizeof(wiz_NetInfo)) == 0)
	{
		// 配置成功
		// Display Network Information
		ctlwizchip(CW_GET_ID,(void*)tmpstr);
		printf("\r\n=== %s NET CONF ===\r\n",(char*)tmpstr);
		printf("MAC: %02X:%02X:%02X:%02X:%02X:%02X\r\n",gW5500INFO.mac[0],gW5500INFO.mac[1],gW5500INFO.mac[2],
														gW5500INFO.mac[3],gW5500INFO.mac[4],gW5500INFO.mac[5]);
		printf("SIP: %d.%d.%d.%d\r\n", gW5500INFO.ip[0],gW5500INFO.ip[1],gW5500INFO.ip[2],gW5500INFO.ip[3]);
		printf("GAR: %d.%d.%d.%d\r\n", gW5500INFO.gw[0],gW5500INFO.gw[1],gW5500INFO.gw[2],gW5500INFO.gw[3]);
		printf("SUB: %d.%d.%d.%d\r\n", gW5500INFO.sn[0],gW5500INFO.sn[1],gW5500INFO.sn[2],gW5500INFO.sn[3]);
		printf("DNS: %d.%d.%d.%d\r\n", gW5500INFO.dns[0],gW5500INFO.dns[1],gW5500INFO.dns[2],gW5500INFO.dns[3]);
		printf("----------------\r\n");
		
	}
	else
	{
		// 配置失败
		printf("W5500 Config Fause\r\n");
		while(1);
	}
}

/*
*********************************************************************************************************
*	函 数 名: bsp_InitW5500
*	功能说明: W5500初始化
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
void bsp_InitW5500(void)
{
	bsp_W5500_GPIOInit();
	bsp_SPI2Init();
#ifdef W5500_SPI_DMA
	bsp_InitSPI_DMA();
#endif
	bsp_ResetW5500();
	bsp_W5500CallBackConfig();
	bsp_NetConfig();
}



/*
*********************************************************************************************************
*	SPI-DMA相关功能
*	
*********************************************************************************************************
*/
#ifdef W5500_SPI_DMA


SPI_DMA_T  g_tSPI2DMA;
static uint8_t SPI2DMATxBuf[SPI2_DMA_TXBUF_SIZE]={0};
static uint8_t SPI2DMARxBuf[SPI2_DMA_RXBUF_SIZE]={0};
	

/*
*********************************************************************************************************
*	函 数 名: SPI2_DMAVarInit
*	功能说明: SPI DMA结构体变量初始化函数
*	形    参: 
*	返 回 值: 无
*********************************************************************************************************
*/
static void SPI2_DMAVarInit(void)
{	
	g_tSPI2DMA.spi = SPI2;
	g_tSPI2DMA.DMA_TxStreamx = DMA1_Stream4;
	g_tSPI2DMA.DMA_TxChannel = DMA_Channel_0;
	g_tSPI2DMA.PeripheralTxAddr = (uint32_t)(&(SPI2->DR));
	g_tSPI2DMA.pTxDMABuf = SPI2DMATxBuf;
	g_tSPI2DMA.usTxDMACount = SPI2_DMA_TXBUF_SIZE;
	g_tSPI2DMA.DMA_RxStreamx = DMA1_Stream3;
	g_tSPI2DMA.DMA_RxChannel = DMA_Channel_0;
	g_tSPI2DMA.PeripheralRxAddr = (uint32_t)(&(SPI2->DR));
	g_tSPI2DMA.pRxDMABuf = SPI2DMARxBuf;
	g_tSPI2DMA.usRxDMACount = SPI2_DMA_RXBUF_SIZE;		
	
}

/*
*********************************************************************************************************
*	函 数 名: SPI_DMA_RecvConfig
*	功能说明: SPI接收DMA硬件初始化函数
*	形    参: _ucPort : SPI设备
*	返 回 值: 无
*********************************************************************************************************
*/
static void SPI2_DMA_RecvConfig(void)
{
	
	DMA_InitTypeDef  DMA_InitStructure;	
			
	if( (uint32_t)g_tSPI2DMA.DMA_RxStreamx > (uint32_t)DMA2 )//得到当前stream是属于DMA2还是DMA1
	{
		RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_DMA2,ENABLE);//DMA2时钟使能 
		
	}else 
	{
		RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_DMA1,ENABLE);//DMA1时钟使能 
	}
	DMA_DeInit(g_tSPI2DMA.DMA_RxStreamx);
	
	while (DMA_GetCmdStatus(g_tSPI2DMA.DMA_RxStreamx) != DISABLE){}//等待DMA可配置 
	
	/* 配置 DMA Stream */
	DMA_InitStructure.DMA_Channel = g_tSPI2DMA.DMA_RxChannel;  //通道选择
	DMA_InitStructure.DMA_PeripheralBaseAddr = g_tSPI2DMA.PeripheralRxAddr;//DMA外设地址
	DMA_InitStructure.DMA_Memory0BaseAddr = (uint32_t )g_tSPI2DMA.pRxDMABuf;//DMA 存储器0地址
	DMA_InitStructure.DMA_DIR = DMA_DIR_PeripheralToMemory;//外设到存储器模式
	DMA_InitStructure.DMA_BufferSize = g_tSPI2DMA.usRxDMACount;//数据传输量 
	DMA_InitStructure.DMA_PeripheralInc = DMA_PeripheralInc_Disable;//外设非增量模式
	DMA_InitStructure.DMA_MemoryInc = DMA_MemoryInc_Enable;//存储器增量模式
	DMA_InitStructure.DMA_PeripheralDataSize = DMA_PeripheralDataSize_Byte;//外设数据长度:8位
	DMA_InitStructure.DMA_MemoryDataSize = DMA_MemoryDataSize_Byte;//存储器数据长度:8位
	DMA_InitStructure.DMA_Mode = DMA_Mode_Circular;// 使用循环模式 
	DMA_InitStructure.DMA_Priority = DMA_Priority_Medium;//中等优先级
	DMA_InitStructure.DMA_FIFOMode = DMA_FIFOMode_Disable;         
	DMA_InitStructure.DMA_FIFOThreshold = DMA_FIFOThreshold_Full;
	DMA_InitStructure.DMA_MemoryBurst = DMA_MemoryBurst_Single;//存储器突发单次传输
	DMA_InitStructure.DMA_PeripheralBurst = DMA_PeripheralBurst_Single;//外设突发单次传输
	DMA_Init(g_tSPI2DMA.DMA_RxStreamx, &DMA_InitStructure);//初始化DMA Stream
	DMA_Cmd(g_tSPI2DMA.DMA_RxStreamx, ENABLE);                     			
		
	/* Enable the SPI Rx DMA request */
	SPI_I2S_DMACmd(g_tSPI2DMA.spi, SPI_I2S_DMAReq_Rx, ENABLE);		
			

}

/*
*********************************************************************************************************
*	函 数 名: SPI2_DMA_SendConfig
*	功能说明: SPI2发送DMA硬件初始化函数
*	形    参: 
			  
*	返 回 值: 无
*********************************************************************************************************
*/
static void SPI2_DMA_SendConfig(void)
{	
		
	DMA_InitTypeDef  DMA_InitStructure;	

	if((uint32_t)g_tSPI2DMA.DMA_TxStreamx >(uint32_t)DMA2)//得到当前stream是属于DMA2还是DMA1
	{
	  RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_DMA2,ENABLE);//DMA2时钟使能 
		
	}else 
	{
	  RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_DMA1,ENABLE);//DMA1时钟使能 
	}
	DMA_DeInit(g_tSPI2DMA.DMA_TxStreamx);
	
	while (DMA_GetCmdStatus(g_tSPI2DMA.DMA_TxStreamx) != DISABLE){}//等待DMA可配置 
	
	/* 配置 DMA Stream */
	DMA_InitStructure.DMA_Channel = g_tSPI2DMA.DMA_TxChannel;  //通道选择
	DMA_InitStructure.DMA_PeripheralBaseAddr = g_tSPI2DMA.PeripheralTxAddr;//DMA外设地址
	DMA_InitStructure.DMA_Memory0BaseAddr = (uint32_t)g_tSPI2DMA.pTxDMABuf;//DMA 存储器0地址
	DMA_InitStructure.DMA_DIR = DMA_DIR_MemoryToPeripheral;//存储器到外设模式
	DMA_InitStructure.DMA_BufferSize = g_tSPI2DMA.usTxDMACount;//数据传输量 
	DMA_InitStructure.DMA_PeripheralInc = DMA_PeripheralInc_Disable;//外设非增量模式
	DMA_InitStructure.DMA_MemoryInc = DMA_MemoryInc_Enable;//存储器增量模式
	DMA_InitStructure.DMA_PeripheralDataSize = DMA_PeripheralDataSize_Byte;//外设数据长度:8位
	DMA_InitStructure.DMA_MemoryDataSize = DMA_MemoryDataSize_Byte;//存储器数据长度:8位
	DMA_InitStructure.DMA_Mode = DMA_Mode_Normal;// 使用普通模式 
	DMA_InitStructure.DMA_Priority = DMA_Priority_Medium;//中等优先级
	DMA_InitStructure.DMA_FIFOMode = DMA_FIFOMode_Disable;         
	DMA_InitStructure.DMA_FIFOThreshold = DMA_FIFOThreshold_Full;
	DMA_InitStructure.DMA_MemoryBurst = DMA_MemoryBurst_Single;//存储器突发单次传输
	DMA_InitStructure.DMA_PeripheralBurst = DMA_PeripheralBurst_Single;//外设突发单次传输
	DMA_Init(g_tSPI2DMA.DMA_TxStreamx, &DMA_InitStructure);//初始化DMA Stream
	DMA_Cmd(g_tSPI2DMA.DMA_TxStreamx, DISABLE);                      //暂不开启DMA传输 		
		
	/* Enable the SPI Tx DMA request */
	SPI_I2S_DMACmd(g_tSPI2DMA.spi, SPI_I2S_DMAReq_Tx, ENABLE);
	
	
}

/*
*********************************************************************************************************
*	函 数 名: bsp_InitSPI_DMA
*	功能说明: 初始化SPI DMA
*	形    参：
*	返 回 值: 无
*********************************************************************************************************
*/
void bsp_InitSPI_DMA(void)
{
	SPI2_DMAVarInit();
	SPI2_DMA_RecvConfig();
	SPI2_DMA_SendConfig();	
	
}

/*
*********************************************************************************************************
*	函 数 名: SPI2DMA_SendData
*	功能说明: 将数据存入DMA发送buf用于发送
*	形    参: Addref : W5500地址段+控制段
		      pTxBuf : 待发送的数据缓冲区
			  tx_len ：待发送数据个数
*	返 回 值: 无
*********************************************************************************************************
*/
void  SPI2DMA_SendData(uint8_t* Addref, uint8_t* pTxBuf, uint16_t tx_len)
{
	uint16_t i;

	SPI2DMATxBuf[0] = Addref[0];
	SPI2DMATxBuf[1] = Addref[1];
	SPI2DMATxBuf[2] = Addref[2];

	for(i=0; i<tx_len; i++)
		SPI2DMATxBuf[3 + i] = pTxBuf[i];
	
	
	DMA_Cmd(g_tSPI2DMA.DMA_RxStreamx, DISABLE);         //关闭DMA接收传输 
	DMA_Cmd(g_tSPI2DMA.DMA_TxStreamx, DISABLE);         //关闭DMA发送传输 		
	while (DMA_GetCmdStatus(g_tSPI2DMA.DMA_RxStreamx) != DISABLE){}	//确保DMA接收可以被设置 
	while (DMA_GetCmdStatus(g_tSPI2DMA.DMA_TxStreamx) != DISABLE){}	//确保DMA发送可以被设置 		
	DMA_SetCurrDataCounter(g_tSPI2DMA.DMA_TxStreamx, tx_len+3);     //数据传输量  		
	DMA_Cmd(g_tSPI2DMA.DMA_RxStreamx, ENABLE);                       //开启DMA接收
	DMA_Cmd(g_tSPI2DMA.DMA_TxStreamx, ENABLE);                       //开启DMA发送	
		
	SPI_Cmd(SPI2, ENABLE); //使能SPI2外设
	
	/* Waiting the end of Data transfer */
    while (DMA_GetFlagStatus(g_tSPI2DMA.DMA_TxStreamx, DMA_FLAG_TCIF4)==RESET);
    //while (DMA_GetFlagStatus(g_tSPI2DMA.DMA_RxStreamx, DMA_FLAG_TCIF3)==RESET);
	while( (tx_len+3) != (SPI2_DMA_RXBUF_SIZE - DMA_GetCurrDataCounter(g_tSPI2DMA.DMA_RxStreamx)) );	
		
	DMA_ClearFlag(g_tSPI2DMA.DMA_TxStreamx, DMA_FLAG_TCIF4);
	DMA_ClearFlag(g_tSPI2DMA.DMA_RxStreamx, DMA_FLAG_TCIF3);

	DMA_Cmd(g_tSPI2DMA.DMA_RxStreamx, DISABLE);         //关闭DMA接收传输 
	DMA_Cmd(g_tSPI2DMA.DMA_TxStreamx, DISABLE);         //关闭DMA发送传输 
	while (DMA_GetCmdStatus(g_tSPI2DMA.DMA_RxStreamx) != DISABLE){}	//确保DMA接收可以被设置 		
	DMA_SetCurrDataCounter(g_tSPI2DMA.DMA_RxStreamx, SPI2_DMA_RXBUF_SIZE);      //重置缓冲区  
	SPI_Cmd(SPI2, DISABLE); //失能SPI2外设
		
}

/*
*********************************************************************************************************
*	函 数 名: SPI2DMA_SendData
*	功能说明: 将数据存入DMA发送buf用于发送
*	形    参: Addref : W5500地址段+控制段
		      pRxBuf : 待接收数据缓冲区
			  tx_len ：待接收数据个数
*	返 回 值: 无
*********************************************************************************************************
*/
void  SPI2DMA_RecvData(uint8_t* Addref, uint8_t* pRxBuf, uint16_t rx_len)
{	
	uint16_t i=0;
	//uint16_t rxnum;
	
	SPI2DMATxBuf[0] = Addref[0];
	SPI2DMATxBuf[1] = Addref[1];
	SPI2DMATxBuf[2] = Addref[2];
	
	DMA_Cmd(g_tSPI2DMA.DMA_RxStreamx, DISABLE);         //关闭DMA接收传输 
	DMA_Cmd(g_tSPI2DMA.DMA_TxStreamx, DISABLE);         //关闭DMA发送传输 		
	while (DMA_GetCmdStatus(g_tSPI2DMA.DMA_RxStreamx) != DISABLE){}	//确保DMA接收可以被设置 
	while (DMA_GetCmdStatus(g_tSPI2DMA.DMA_TxStreamx) != DISABLE){}	//确保DMA发送可以被设置 		
	DMA_SetCurrDataCounter(g_tSPI2DMA.DMA_TxStreamx, rx_len+3);     //数据传输量  		
	DMA_Cmd(g_tSPI2DMA.DMA_RxStreamx, ENABLE);                       //开启DMA接收
	DMA_Cmd(g_tSPI2DMA.DMA_TxStreamx, ENABLE);                       //开启DMA发送	
		
	SPI_Cmd(SPI2, ENABLE); //使能SPI2外设
	
	/* Waiting the end of Data transfer */
    while (DMA_GetFlagStatus(g_tSPI2DMA.DMA_TxStreamx, DMA_FLAG_TCIF4)==RESET);
    //while (DMA_GetFlagStatus(g_tSPI2DMA.DMA_RxStreamx, DMA_FLAG_TCIF3)==RESET);
	while( (rx_len+3) != (SPI2_DMA_RXBUF_SIZE - DMA_GetCurrDataCounter(g_tSPI2DMA.DMA_RxStreamx)) );	
	//memcpy(pRxBuf, SPI2DMARxBuf+3, rx_len);		
	for(i=0; i<rx_len; i++)
	{
		pRxBuf[i] = SPI2DMARxBuf[i+3];
	
	}	

	DMA_ClearFlag(g_tSPI2DMA.DMA_TxStreamx, DMA_FLAG_TCIF4);
	DMA_ClearFlag(g_tSPI2DMA.DMA_RxStreamx, DMA_FLAG_TCIF3);
	DMA_Cmd(g_tSPI2DMA.DMA_RxStreamx, DISABLE);         //关闭DMA接收传输 
	DMA_Cmd(g_tSPI2DMA.DMA_TxStreamx, DISABLE);         //关闭DMA发送传输 	
	while (DMA_GetCmdStatus(g_tSPI2DMA.DMA_RxStreamx) != DISABLE){}	//确保DMA接收可以被设置 		
	DMA_SetCurrDataCounter(g_tSPI2DMA.DMA_RxStreamx, SPI2_DMA_RXBUF_SIZE);      //重置缓冲区  
	SPI_Cmd(SPI2, DISABLE); //失能SPI2外设		
	
	
}



#endif

