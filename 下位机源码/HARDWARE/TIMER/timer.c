#include "sys.h"
#include "timer.h"

//通用定时器3中断初始化
//prd：自动重装值。
//psc：时钟预分频数
//定时器溢出时间计算方法:Tout=((prd+1)*(psc+1))/Ft us.
//Ft=定时器工作频率,单位:Mhz


void TIME3_Init(u32 prd,u16 psc)
{
	NVIC_InitTypeDef    NVIC_InitStruct;
	TIM_TimeBaseInitTypeDef   TIM_TimeBaseInitStruct;	 
	RCC_APB1PeriphClockCmd(RCC_APB1Periph_TIM3,ENABLE);
	
	TIM_TimeBaseInitStruct.TIM_Period=prd-1;
	TIM_TimeBaseInitStruct.TIM_Prescaler=psc-1; 
	TIM_TimeBaseInitStruct.TIM_CounterMode=TIM_CounterMode_Up;
	TIM_TimeBaseInitStruct.TIM_ClockDivision=TIM_CKD_DIV1;
	TIM_TimeBaseInit(TIM3,&TIM_TimeBaseInitStruct);	

	NVIC_InitStruct.NVIC_IRQChannel=TIM3_IRQn;
	NVIC_InitStruct.NVIC_IRQChannelPreemptionPriority=0x01;//01
	NVIC_InitStruct.NVIC_IRQChannelSubPriority=0x01;//01
	NVIC_InitStruct.NVIC_IRQChannelCmd=ENABLE;
	NVIC_Init(&NVIC_InitStruct);
  TIM_ClearITPendingBit(TIM3,TIM_IT_Update);	//没有此条，定时器初始化后即置位
	TIM_ITConfig(TIM3,TIM_IT_Update,DISABLE);
	TIM_Cmd(TIM3,DISABLE);
}

void TIME4_Init(u32 prd,u16 psc)
{
	NVIC_InitTypeDef    NVIC_InitStruct;
	TIM_TimeBaseInitTypeDef     TIM_TimeBaseInitStruct;	 

	RCC_APB1PeriphClockCmd(RCC_APB1Periph_TIM4,ENABLE);
	
	TIM_TimeBaseInitStruct.TIM_Period=prd-1;
	TIM_TimeBaseInitStruct.TIM_Prescaler=psc-1; 
	TIM_TimeBaseInitStruct.TIM_CounterMode=TIM_CounterMode_Up;
	TIM_TimeBaseInitStruct.TIM_ClockDivision=TIM_CKD_DIV1;
	TIM_TimeBaseInit(TIM4,&TIM_TimeBaseInitStruct);	

	NVIC_InitStruct.NVIC_IRQChannel=TIM4_IRQn;
	NVIC_InitStruct.NVIC_IRQChannelPreemptionPriority=0x02;
	NVIC_InitStruct.NVIC_IRQChannelSubPriority=0x02;
	NVIC_InitStruct.NVIC_IRQChannelCmd=ENABLE;
	NVIC_Init(&NVIC_InitStruct);
	
  TIM_ClearITPendingBit(TIM4, TIM_IT_Update);	
	TIM_ITConfig(TIM4, TIM_IT_Update, ENABLE);
	TIM_Cmd(TIM4, ENABLE);
		
}

void TIME5_Init(u32 prd,u16 psc)
{
	NVIC_InitTypeDef  NVIC_InitStruct;
	TIM_TimeBaseInitTypeDef  TIM_TimeBaseInitStruct;	 
	
	RCC_APB1PeriphClockCmd(RCC_APB1Periph_TIM5,ENABLE);
	
	TIM_TimeBaseInitStruct.TIM_Period=prd-1;
	TIM_TimeBaseInitStruct.TIM_Prescaler=psc-1; 
	TIM_TimeBaseInitStruct.TIM_CounterMode=TIM_CounterMode_Up;
	TIM_TimeBaseInitStruct.TIM_ClockDivision=TIM_CKD_DIV1;
	TIM_TimeBaseInit(TIM5,&TIM_TimeBaseInitStruct);
	
	NVIC_InitStruct.NVIC_IRQChannel=TIM5_IRQn;
	NVIC_InitStruct.NVIC_IRQChannelPreemptionPriority=0x02;
	NVIC_InitStruct.NVIC_IRQChannelSubPriority=0x03;
	NVIC_InitStruct.NVIC_IRQChannelCmd=ENABLE;
	NVIC_Init(&NVIC_InitStruct);
	
  TIM_ClearITPendingBit(TIM5, TIM_IT_Update);	
	TIM_ITConfig(TIM5, TIM_IT_Update, ENABLE);
	TIM_Cmd(TIM5, ENABLE);
		
}
void TIME6_Init(u32 prd,u16 psc)
{
	NVIC_InitTypeDef    NVIC_InitStruct;
	TIM_TimeBaseInitTypeDef     TIM_TimeBaseInitStruct;	 

	RCC_APB1PeriphClockCmd(RCC_APB1Periph_TIM6,ENABLE);
	
	TIM_TimeBaseInitStruct.TIM_Period=prd-1;
	TIM_TimeBaseInitStruct.TIM_Prescaler=psc-1; 
	TIM_TimeBaseInitStruct.TIM_CounterMode=TIM_CounterMode_Up;
	TIM_TimeBaseInitStruct.TIM_ClockDivision=TIM_CKD_DIV1;
	TIM_TimeBaseInit(TIM6,&TIM_TimeBaseInitStruct);	

	NVIC_InitStruct.NVIC_IRQChannel=TIM6_DAC_IRQn;
	NVIC_InitStruct.NVIC_IRQChannelPreemptionPriority=0x02;
	NVIC_InitStruct.NVIC_IRQChannelSubPriority=0x03;
	NVIC_InitStruct.NVIC_IRQChannelCmd=ENABLE;
	NVIC_Init(&NVIC_InitStruct);
	
  TIM_ClearITPendingBit(TIM6, TIM_IT_Update);	
	TIM_ITConfig(TIM6,TIM_IT_Update,DISABLE);
	TIM_Cmd(TIM6,DISABLE);  //失能TIM4
		
}
void TIME7_Init(u32 prd,u16 psc)
{
	NVIC_InitTypeDef    NVIC_InitStruct;
	TIM_TimeBaseInitTypeDef     TIM_TimeBaseInitStruct;	 
	
	RCC_APB1PeriphClockCmd(RCC_APB1Periph_TIM7,ENABLE);
	
	TIM_TimeBaseInitStruct.TIM_Period=prd-1;
	TIM_TimeBaseInitStruct.TIM_Prescaler=psc-1; 
	TIM_TimeBaseInitStruct.TIM_CounterMode=TIM_CounterMode_Up;
	TIM_TimeBaseInitStruct.TIM_ClockDivision=TIM_CKD_DIV1;
	TIM_TimeBaseInit(TIM7,&TIM_TimeBaseInitStruct);
	
	NVIC_InitStruct.NVIC_IRQChannel=TIM7_IRQn;
	NVIC_InitStruct.NVIC_IRQChannelPreemptionPriority=0x00;//01
	NVIC_InitStruct.NVIC_IRQChannelSubPriority=0x02;//02
	NVIC_InitStruct.NVIC_IRQChannelCmd=ENABLE;
	NVIC_Init(&NVIC_InitStruct);
	
  TIM_ClearITPendingBit(TIM7, TIM_IT_Update);	
	TIM_ITConfig(TIM7, TIM_IT_Update, ENABLE);
	TIM_Cmd(TIM7,ENABLE);
		
}


