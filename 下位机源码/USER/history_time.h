#ifndef HISTORY_TIME_H
#define HISTORY_TIME_H

/* TIX1/TIX2 request: op, 3 reserved bytes, id, cursor, snapshot limit,
 * inclusive start second, exclusive end second. Integers are big endian.
 * TIR1 response: op, status, count (16-bit), id, next cursor, snapshot limit.
 * Query payload: count 32-bit addresses. Read payload: one 72030-byte record.
 * For op 3, next cursor contains max write ms (high 16 bits), peak queue
 * depth (next 8 bits), and the capture fault code (low 8 bits).
 * Op 4 returns up to 240 consecutive 8-byte time entries (history_index.h).
 * Read/query ops return status 6 while self-storage is running or starting.
 * TIX2 op 5 stops only self-storage and returns its diagnostics and final
 * write address in next cursor and limit, respectively. Older firmware
 * ignores TIX2, so a new host cannot implicitly stop storage by querying it. */
#define TIME_HISTORY_REQUEST_BYTES 28U
#define HISTORY_STORAGE_ACTIVE 6U
#define HISTORY_CAPACITY_OP 6U
#define HISTORY_IDLE_CHECK_OP 7U
/* Capacity: 24-byte payload with physical, usable and remaining bytes (u64).
 * Idle check: header-only reply, status 6 if self-storage owns the buffer. */
void TimeHistory_Process(const u8 *request);

#endif
