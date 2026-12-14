#ifndef __LED_H
#define __LED_H
#include "sys.h"

//////////////////////////////////////////////////////////////////////////////////	 

//STM32F407开发板
//LED驱动代码	   
						  
#define	LED0_OFF    GPIO_ResetBits(GPIOA,GPIO_Pin_2)
#define	LED0_ON    	GPIO_SetBits(GPIOA,GPIO_Pin_2)
#define	LED1_OFF    GPIO_SetBits(GPIOA,GPIO_Pin_3)
#define	LED1_ON    	GPIO_ResetBits(GPIOA,GPIO_Pin_3)
////////////////////////////////////////////////////////////////////////////////// 	

void DB_Config(void);
void LED_Config(void); 				    
#endif
