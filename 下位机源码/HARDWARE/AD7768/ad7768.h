#ifndef __AD7768_H
#define __AD7768_H
#include "sys.h"

void AD7768_Init(u8 rate,u8 db);
void AD7768_SetGain(u8 db);
uint8_t AD7768_Send_CMD(uint8_t *TxData);

#endif


