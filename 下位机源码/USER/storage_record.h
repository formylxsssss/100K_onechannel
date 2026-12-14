#ifndef STORAGE_RECORD_H
#define STORAGE_RECORD_H

/* The ADC producer fills the queue. The main loop owns the SDIO buffer. */
void StorageStartCapture(void);
void StoragePushSample(u32 raw24);
void StorageService(void);
void StopAcquisition(void);
u8 StorageCardClear(void);
SD_Error StorageCardRecover(u32 legacyAddress);
u8 StorageCardCanAppend(void);
u8 StorageMetadataIsValid(const u8 *meta,u32 address);
u8 StorageRecordIsValid(const u8 *record,u32 address);
extern u8 StorageIndexReady;
u32 StorageCaptureStatus(void);
u8 StorageCaptureBlocked(void);
u8 StorageCaptureActive(void);

#endif
