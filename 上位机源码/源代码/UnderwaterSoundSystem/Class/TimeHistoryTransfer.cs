using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace LJS.Class
{
    internal sealed class TimeHistoryTransfer : IDisposable
    {
        internal const int RecordBytes = 72030;
        internal const int QueryPage = 256;
        internal const int TimePage = 240;
        internal const int TimeEntryBytes = 8;
        internal static readonly DateTime Epoch = new DateTime(2000, 1, 1);
        private const byte FormatOperation = 0;
        private const byte StopStorageOperation = 5;
        private const byte CardCapacityOperation = 6;
        private const byte StorageIdleOperation = 7;
        private const int CapacityBytes = 24;
        internal const byte StorageActiveMode = 0x12;
        internal const byte StorageActiveRejection = 0xC5;
        internal const string StopStorageMessage = "设备正在自存储。请到“自存储采集”点击“停止自存储”，再进行此操作。";
        private const int HeaderBytes = 20;
        private const int StatusFrameBytes = 22;
        private static int lastRequest;
        private readonly DeviceConnectionManager connection = DeviceConnectionManager.Instance;
        private readonly object gate = new object();
        private readonly byte[] header = new byte[StatusFrameBytes];
        private readonly int version;
        private int headerPosition;
        private int payloadPosition;
        private uint requestId;
        private byte operation;
        private Page incoming;
        private TaskCompletionSource<Page> pending;

        internal sealed class Page
        {
            public uint Next;
            public uint Limit;
            public byte[] Payload;
        }

        internal sealed class CardCapacity
        {
            public ulong Physical;
            public ulong Usable;
            public ulong Remaining;
        }

        public TimeHistoryTransfer() : this(null)
        {
        }

        public TimeHistoryTransfer(int? expectedVersion)
        {
            version = connection.ConnectionVersion;
            if (expectedVersion.HasValue && expectedVersion.Value != version)
                throw new IOException("设备连接已变化，请确认设备后重试");
            if (!connection.IsConnected)
                throw new IOException("设备尚未连接");
            if (!connection.SetDataReceiver(this, Receive, preserveWireBytes: true))
                throw new IOException("设备正在执行其他数据传输");
            connection.ConnectionChanged += ConnectionChanged;
        }

        public int ConnectionVersion => version;

        public Page StopStorage()
        {
            return Request(StopStorageOperation, 0, 0, 0, 0, CancellationToken.None);
        }

        public CardCapacity ReadCapacity(CancellationToken cancel)
        {
            var page = Request(CardCapacityOperation, 0, 0, 0, 0, cancel);
            var result = new CardCapacity
            {
                Physical = ReadULong(page.Payload, 0),
                Usable = ReadULong(page.Payload, 8),
                Remaining = ReadULong(page.Payload, 16)
            };
            if (result.Physical == 0 || result.Usable > result.Physical || result.Remaining > result.Usable ||
                page.Next > page.Limit)
                throw new InvalidDataException("设备返回的 SD 卡容量异常");
            return result;
        }

        public void EnsureStorageIdle(CancellationToken cancel)
        {
            Request(StorageIdleOperation, 0, 0, 0, 0, cancel);
        }

        public void FormatCard()
        {
            EnsureStorageIdle(CancellationToken.None);
            var clear = new byte[] { 0x0F, 0, 3, 0, 0, 0, 0, 1, 0, 0xF0 };
            Exchange(FormatOperation, 0, clear, CancellationToken.None,
                "设备未确认格式化，请重新查询 SD 卡状态");

            var page = Request(4, 0, uint.MaxValue, 0, 0, CancellationToken.None);
            if (page.Limit != 0 || page.Next != 0 || page.Payload.Length != 0)
                throw new InvalidDataException("格式化后设备仍返回记录，请检查 SD 卡");
            var address = Request(3, 0, uint.MaxValue, 0, 0, CancellationToken.None);
            if (address.Limit != 0)
                throw new InvalidDataException("格式化后设备写入地址未归零，请检查 SD 卡");
        }

        public Page Request(byte op, uint cursor, uint limit, uint from, uint to, CancellationToken cancel)
        {
            cancel.ThrowIfCancellationRequested();
            uint id = unchecked((uint)Interlocked.Increment(ref lastRequest));
            // The previous firmware ignores TIX2 instead of implicitly stopping capture.
            var request = new byte[28] { 0x54, 0x49, 0x58, 0x32, op, 0, 0, 0,
                0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0 };
            WriteUInt(request, 8, id);
            WriteUInt(request, 12, cursor);
            WriteUInt(request, 16, limit);
            WriteUInt(request, 20, from);
            WriteUInt(request, 24, to);
            return Exchange(op, id, request, cancel, op == StopStorageOperation ?
                "未收到停止自存储确认，请检查连接和配套固件" :
                "设备未完成读卡请求，请检查 TF 卡及配套固件");
        }

        private Page Exchange(byte op, uint id, byte[] request, CancellationToken cancel, string timeoutMessage)
        {
            var completion = new TaskCompletionSource<Page>(TaskCreationOptions.RunContinuationsAsynchronously);
            lock (gate)
            {
                pending = completion;
                requestId = id;
                operation = op;
                headerPosition = 0;
                payloadPosition = 0;
                incoming = null;
            }
            try
            {
                if (!connection.Send(request, this, version))
                    throw new IOException("发送 SD 卡请求失败，设备连接已变化");
                using (var timeout = new CancellationTokenSource(15000))
                using (var registration = timeout.Token.Register(() => completion.TrySetException(
                    new TimeoutException(timeoutMessage))))
                using (cancel.Register(() => completion.TrySetCanceled()))
                    return completion.Task.GetAwaiter().GetResult();
            }
            finally
            {
                lock (gate) pending = null;
            }
        }

        private void ConnectionChanged(bool connected, string endpoint)
        {
            if (connected && connection.ConnectionVersion == version) return;
            lock (gate) pending?.TrySetException(new IOException("设备连接已断开或更换"));
        }

        private void Receive(byte[] bytes, int count)
        {
            lock (gate)
            {
                if (pending == null || pending.Task.IsCompleted) return;
                if (operation == FormatOperation)
                {
                    ReceiveFormatStatus(bytes, count);
                    return;
                }
                for (int offset = 0; offset < count;)
                {
                    if (incoming != null)
                    {
                        int length = Math.Min(count - offset, incoming.Payload.Length - payloadPosition);
                        Buffer.BlockCopy(bytes, offset, incoming.Payload, payloadPosition, length);
                        payloadPosition += length;
                        offset += length;
                        if (payloadPosition == incoming.Payload.Length)
                        {
                            pending.TrySetResult(incoming);
                            return;
                        }
                        continue;
                    }
                    byte value = bytes[offset++];
                    if (headerPosition < 4 && value != "TIR1"[headerPosition])
                    {
                        headerPosition = value == 'T' ? 1 : 0;
                        if (headerPosition == 1) header[0] = value;
                        continue;
                    }
                    header[headerPosition++] = value;
                    if (headerPosition != HeaderBytes) continue;
                    headerPosition = 0;
                    if (header[4] != operation || ReadUInt(header, 8) != requestId)
                        continue;
                    int status = header[5];
                    int records = (header[6] << 8) | header[7];
                    if (status != 0)
                    {
                        string message;
                        switch (status)
                        {
                            case 2 when operation == CardCapacityOperation: message = "设备未识别到可用的 SD 卡，请检查卡是否插好"; break;
                            case 2: message = "下位机读卡失败"; break;
                            case 3: message = "记录地址超出卡范围或索引已失效"; break;
                            case 4: message = "设备无法确认 TF 卡的写入地址"; break;
                            case 5: message = "TF 卡记录校验失败"; break;
                            case 6: message = StopStorageMessage; break;
                            case 1 when operation == 4: message = "当前固件不支持小时列表，请烧录配套固件"; break;
                            case 1 when operation == CardCapacityOperation || operation == StorageIdleOperation:
                                message = "当前固件不支持容量读取或采集状态检查，请更新配套固件"; break;
                            default: message = "下位机拒绝了时间查询请求"; break;
                        }
                        pending.TrySetException(new IOException(message));
                        return;
                    }
                    if ((operation == 1 && records > QueryPage) || (operation == 2 && records != 1) ||
                        ((operation == 3 || operation == StopStorageOperation || operation == StorageIdleOperation) && records != 0) ||
                        (operation == CardCapacityOperation && records != 1) ||
                        (operation == 4 && records > TimePage))
                    {
                        pending.TrySetException(new InvalidDataException("读卡响应记录数异常"));
                        return;
                    }
                    int payloadBytes = operation == 2 ? RecordBytes : operation == CardCapacityOperation ?
                        CapacityBytes : records * (operation == 4 ? TimeEntryBytes : 4);
                    incoming = new Page { Next = ReadUInt(header, 12), Limit = ReadUInt(header, 16),
                        Payload = new byte[payloadBytes] };
                    if (payloadBytes == 0)
                    {
                        if (operation == StopStorageOperation)
                            connection.ConfirmSelfStorageStopped(version);
                        pending.TrySetResult(incoming);
                        return;
                    }
                }
            }
        }

        private void ReceiveFormatStatus(byte[] bytes, int count)
        {
            for (int offset = 0; offset < count; offset++)
            {
                byte value = bytes[offset];
                if ((headerPosition == 0 && value != 0x0F) ||
                    (headerPosition == 2 && value != 3 && value != StorageActiveMode) ||
                    (headerPosition == 5 && value != 0x53) ||
                    (headerPosition == 6 && value != 0x54) ||
                    (headerPosition == 7 && value != 0x41))
                {
                    headerPosition = 0;
                    if (value != 0x0F) continue;
                }
                header[headerPosition++] = value;
                if (headerPosition != StatusFrameBytes) continue;
                headerPosition = 0;
                if (header[21] != 0xF0) continue;
                if (header[2] == StorageActiveMode && header[17] == StorageActiveRejection)
                {
                    pending.TrySetException(new IOException(StopStorageMessage));
                    return;
                }
                if (header[2] != 3) continue;
                if (header[17] == 0xC4)
                {
                    pending.TrySetException(new IOException("设备未能完成格式化，请检查 SD 卡并重新查询"));
                    return;
                }
                if (header[17] == 0xC1 && ReadUInt(header, 9) == 0 && ReadUInt(header, 13) == 0)
                {
                    pending.TrySetResult(null);
                    return;
                }
            }
        }

        internal static uint ReadUInt(byte[] bytes, int offset)
        {
            return ((uint)bytes[offset] << 24) | ((uint)bytes[offset+1] << 16) |
                ((uint)bytes[offset+2] << 8) | bytes[offset+3];
        }

        private static ulong ReadULong(byte[] bytes, int offset) =>
            ((ulong)ReadUInt(bytes, offset) << 32) | ReadUInt(bytes, offset + 4);

        private static void WriteUInt(byte[] bytes, int offset, uint value)
        {
            bytes[offset] = (byte)(value >> 24);
            bytes[offset+1] = (byte)(value >> 16);
            bytes[offset+2] = (byte)(value >> 8);
            bytes[offset+3] = (byte)value;
        }

        public void Dispose()
        {
            connection.ConnectionChanged -= ConnectionChanged;
            connection.ReleaseDataReceiver(this);
        }
    }
}
