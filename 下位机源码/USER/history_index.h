#ifndef HISTORY_INDEX_H
#define HISTORY_INDEX_H

#define HISTORY_TIME_ENTRY_BYTES 8U
#define HISTORY_TIME_GROUP 60U

/* Seconds since 2000, then milliseconds (bits 17..26), rate code (15..16)
 * and valid sample count (0..14), all big endian. A zero count has no time. */
void HistoryEncodeTime(const u8 *meta,u8 *entry);
SD_Error StorageReadTimePage(u32 first,u32 end,u32 snapshot,u8 *entries);

#endif
