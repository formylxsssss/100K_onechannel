#include "pwm.h"

/*
feq=84MHZ/psc/arr
例如psc=84,arr=500,则84M/84=1M,1M/500=2KHZ
占空比：pul/arr,例如pul=200,arr=500,占空比为200/500=40%(高电平占40%，低电平60%)

*/
void TIM4_PWM_Init(u32 psc,u32 arr,u32 pul)
{		 					 
	//此部分需手动修改IO口设置
	
	GPIO_InitTypeDef GPIO_InitStructure;
	TIM_TimeBaseInitTypeDef  TIM_TimeBaseStructure;
	TIM_OCInitTypeDef  TIM_OCInitStructure;
	
	RCC_APB1PeriphClockCmd(RCC_APB1Periph_TIM4,ENABLE);  	//TIM3时钟使能    
	RCC_AHB1PeriphClockCmd(RCC_AHB1Periph_GPIOB, ENABLE); 	//使能PORTC时钟	
	

	GPIO_PinAFConfig(GPIOB,GPIO_PinSource7,GPIO_AF_TIM4); //GF9 复用为 TIM14
	
	GPIO_InitStructure.GPIO_Pin = GPIO_Pin_7;     
	GPIO_InitStructure.GPIO_Mode = GPIO_Mode_AF;        //复用功能
	GPIO_InitStructure.GPIO_Speed = GPIO_Speed_100MHz;	//速度100MHz
	GPIO_InitStructure.GPIO_OType = GPIO_OType_PP;      //推挽复用输出
	GPIO_InitStructure.GPIO_PuPd = GPIO_PuPd_UP;        //上拉
	GPIO_Init(GPIOB,&GPIO_InitStructure);              //初始化
	  
	TIM_TimeBaseStructure.TIM_Prescaler=psc-1;  //定时器分频
	TIM_TimeBaseStructure.TIM_CounterMode=TIM_CounterMode_Up; //向上计数模式
	TIM_TimeBaseStructure.TIM_Period=arr-1;   //自动重装载值
	TIM_TimeBaseStructure.TIM_ClockDivision=TIM_CKD_DIV1; 
	TIM_TimeBaseInit(TIM4,&TIM_TimeBaseStructure);//初始化定时器14
	
	TIM_OCInitStructure.TIM_OCMode = TIM_OCMode_PWM1; //选择定时器模式:TIM脉冲宽度调制模式2
	TIM_OCInitStructure.TIM_Pulse=pul;
	TIM_OCInitStructure.TIM_OCPolarity=TIM_OCPolarity_High; 
 	TIM_OCInitStructure.TIM_OutputState = TIM_OutputState_Enable; //比较输出使能
	TIM_OCInitStructure.TIM_OCIdleState=TIM_OCIdleState_Reset; //输出空闲电平低
	
////PB6	
//	TIM_OC1Init(TIM4, &TIM_OCInitStructure);  //根据T指定的参数初始化外设TIM3OC1
//	TIM_OC1PreloadConfig(TIM4, TIM_OCPreload_Enable);  //使能TIM14在CCR1上的预装载寄存器

//PB7	
	TIM_OC2Init(TIM4,&TIM_OCInitStructure);  //根据T指定的参数初始化外设TIM3OC1
	TIM_OC2PreloadConfig(TIM4,TIM_OCPreload_Enable);  //使能TIM14在CCR1上的预装载寄存器

	//初始化TIM3 Channel2 PWM模式	 
//	TIM_OC2Init(TIM3, &TIM_OCInitStructure);  //根据T指定的参数初始化外设TIM3OC2
//	TIM_OC2PreloadConfig(TIM3, TIM_OCPreload_Enable);  //使能TIM14在CCR2上的预装载寄存器
	
   TIM_ARRPreloadConfig(TIM4,ENABLE);//ARPE使能 
	 TIM_Cmd(TIM4, ENABLE);  //使能TIM4							  
}  



