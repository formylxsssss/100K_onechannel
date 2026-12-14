using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace LJS.Class
{
    /// <summary>
    /// Owns the application's single device TCP listener/connection.
    /// Pages send through this object and only the active acquisition page receives raw data.
    /// Device status frames are removed from the raw stream and broadcast separately.
    /// </summary>
    public sealed class DeviceConnectionManager : IDisposable
    {
        private const int StatusFrameSize = 22;
        private const int LiveFrameSize = 14430;
        private static readonly byte[] LiveHeader = { 0xFF, 0xEE, 0xEE, 0xFF };
        private static readonly byte[] ApplicationHeartbeat = { 0x0F, (byte)'H', (byte)'B',
            (byte)'E', (byte)'A', (byte)'T', 1, 0, 0, 0xF0 };
        private static readonly DeviceConnectionManager _instance = new DeviceConnectionManager();

        private readonly object _stateLock = new object();
        private readonly object _sendLock = new object();
        private readonly object _receiverLock = new object();
        private readonly List<byte> _receiveBuffer = new List<byte>(32768);

        private TcpListener _listener;
        private TcpClient _client;
        private NetworkStream _stream;
        private Thread _acceptThread;
        private Timer _heartbeatTimer;
        private volatile bool _running;
        private IPAddress _listenAddress;
        private int _listenPort;
        private object _dataReceiverOwner;
        private Action<byte[], int> _dataReceiver;
        private bool _preserveWireBytes;
        private bool _frameLiveData;
        private byte[] _lastStatusFrame;
        private int _connectionId;
        private int _nextOnlineStopRequest;

        private DeviceConnectionManager()
        {
        }

        public static DeviceConnectionManager Instance
        {
            get { return _instance; }
        }

        public event Action<bool, string> ConnectionChanged;
        public event Action<byte[]> StatusFrameReceived;
        public event Action<string> ListenerError;
        internal event Action OnlineCaptureStopped;

        internal bool HasLiveReceiver
        {
            get { lock (_receiverLock) return _frameLiveData && _dataReceiver != null; }
        }

        internal void NotifyOnlineCaptureStopped() => OnlineCaptureStopped?.Invoke();

        internal Task<bool> ConfirmOnlineStopAsync(int version)
        {
            byte tag = unchecked((byte)Interlocked.Increment(ref _nextOnlineStopRequest));
            var command = new byte[] { 0x0F, 0, 0x02, tag, 0, 0, 0, 0xC2, 0, 0xF0 };
            return WaitForStatusAsync(command, frame => frame[2] == 0x02 &&
                (frame[17] == 0xC2 || frame[17] == 0xC3) && frame[18] == tag, version);
        }

        internal async Task<bool> WaitForStatusAsync(byte[] command, Func<byte[], bool> matches, int version)
        {
            var response = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            Action<byte[]> receive = frame =>
            {
                if (ConnectionVersion != version) return;
                if (frame[2] == TimeHistoryTransfer.StorageActiveMode &&
                    frame[17] == TimeHistoryTransfer.StorageActiveRejection)
                    response.TrySetException(new InvalidOperationException(TimeHistoryTransfer.StopStorageMessage));
                else if (matches(frame))
                    response.TrySetResult(true);
            };
            Action<bool, string> disconnected = (connected, endpoint) =>
            {
                if (!connected || ConnectionVersion != version)
                    response.TrySetResult(false);
            };

            StatusFrameReceived += receive;
            ConnectionChanged += disconnected;
            try
            {
                if (!Send(command, expectedVersion: version)) return false;
                Task completed = await Task.WhenAny(response.Task, Task.Delay(3000)).ConfigureAwait(false);
                return completed == response.Task && await response.Task.ConfigureAwait(false);
            }
            finally
            {
                StatusFrameReceived -= receive;
                ConnectionChanged -= disconnected;
            }
        }

        public bool IsConnected
        {
            get
            {
                lock (_stateLock)
                    return _client != null && _client.Connected && _stream != null;
            }
        }

        public string RemoteEndPoint
        {
            get
            {
                lock (_stateLock)
                    return _client != null && _client.Client.RemoteEndPoint != null
                        ? _client.Client.RemoteEndPoint.ToString()
                        : string.Empty;
            }
        }

        public int Available
        {
            get
            {
                lock (_stateLock)
                {
                    try { return _client != null && _client.Connected ? _client.Available : 0; }
                    catch { return 0; }
                }
            }
        }

        public byte[] LastStatusFrame
        {
            get
            {
                lock (_stateLock)
                    return _lastStatusFrame == null ? null : (byte[])_lastStatusFrame.Clone();
            }
        }

        internal void ConfirmSelfStorageStopped(int connectionVersion)
        {
            lock (_stateLock)
            {
                if (_connectionId == connectionVersion && _lastStatusFrame != null &&
                    _lastStatusFrame[2] == TimeHistoryTransfer.StorageActiveMode)
                {
                    // The tagged stop reply is authoritative even if its following STA
                    // arrives while a history transfer still owns the wire.
                    _lastStatusFrame[2] = 0x02;
                    _lastStatusFrame[17] = 0;
                    _lastStatusFrame[18] = 0;
                }
            }
        }

        public bool EnsureStarted(IPAddress address, int port)
        {
            if (address == null || port < 1 || port > 65535)
                return false;

            lock (_stateLock)
            {
                if (_running && Equals(_listenAddress, address) && _listenPort == port)
                    return true;
            }

            Stop();

            try
            {
                TcpListener listener = new TcpListener(address, port);
                listener.Start();

                lock (_stateLock)
                {
                    _listener = listener;
                    _listenAddress = address;
                    _listenPort = port;
                    _running = true;
                    _heartbeatTimer = new Timer(SendApplicationHeartbeat, null, 0, 2000);
                    _acceptThread = new Thread(AcceptLoop);
                    _acceptThread.IsBackground = true;
                    _acceptThread.Name = "Device TCP accept";
                    _acceptThread.Start();
                }
                return true;
            }
            catch (Exception ex)
            {
                RaiseListenerError("启动设备监听失败：" + ex.Message);
                return false;
            }
        }

        public int ConnectionVersion
        {
            get { lock (_stateLock) return _connectionId; }
        }

        public bool SetDataReceiver(object owner, Action<byte[], int> receiver, bool preserveWireBytes = false,
            bool frameLiveData = false)
        {
            if (owner == null)
                throw new ArgumentNullException("owner");

            bool ownerChanged;
            lock (_receiverLock)
            {
                if (_dataReceiverOwner != null && !ReferenceEquals(_dataReceiverOwner, owner) &&
                    (_preserveWireBytes || preserveWireBytes))
                    return false;
                ownerChanged = !ReferenceEquals(_dataReceiverOwner, owner);
                _dataReceiverOwner = owner;
                _dataReceiver = receiver;
                _preserveWireBytes = preserveWireBytes;
                _frameLiveData = frameLiveData;
            }
            if (ownerChanged)
            {
                lock (_receiveBuffer)
                    _receiveBuffer.Clear();
            }
            return true;
        }

        public void ReleaseDataReceiver(object owner)
        {
            lock (_receiverLock)
            {
                if (!ReferenceEquals(_dataReceiverOwner, owner))
                    return;
                _dataReceiverOwner = null;
                _dataReceiver = null;
                _preserveWireBytes = false;
                _frameLiveData = false;
            }
        }

        public bool IsDataReceiver(object owner)
        {
            lock (_receiverLock)
                return ReferenceEquals(_dataReceiverOwner, owner) && _dataReceiver != null;
        }

        public bool Send(byte[] data, object owner = null, int? expectedVersion = null)
        {
            return SendCore(data, owner, expectedVersion, false);
        }

        private void SendApplicationHeartbeat(object state)
        {
            // Skip a busy write instead of queuing timer callbacks behind a transfer.
            if (!Monitor.TryEnter(_sendLock)) return;
            try
            {
                int version;
                lock (_stateLock)
                {
                    if (!_running || _stream == null) return;
                    version = _connectionId;
                }
                SendCore(ApplicationHeartbeat, null, version, true);
            }
            finally { Monitor.Exit(_sendLock); }
        }

        private bool SendCore(byte[] data, object owner, int? expectedVersion, bool heartbeat)
        {
            if (data == null || data.Length == 0)
                return false;

            lock (_sendLock)
            {
                lock (_receiverLock)
                    if (!heartbeat && _preserveWireBytes && !ReferenceEquals(_dataReceiverOwner, owner))
                        return false;
                NetworkStream stream;
                TcpClient client;
                int connectionId;
                lock (_stateLock)
                {
                    stream = _stream;
                    client = _client;
                    connectionId = _connectionId;
                    if (expectedVersion.HasValue && expectedVersion.Value != connectionId)
                        return false;
                }

                if (stream == null)
                    return false;

                try
                {
                    stream.Write(data, 0, data.Length);
                    stream.Flush();
                    return true;
                }
                catch
                {
                    CloseClientIfCurrent(client, connectionId);
                    return false;
                }
            }
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                TcpClient accepted = null;
                try
                {
                    TcpListener listener;
                    lock (_stateLock)
                        listener = _listener;
                    if (listener == null)
                        break;

                    accepted = listener.AcceptTcpClient();
                    ConfigureClient(accepted);
                    int connectionId = InstallClient(accepted);
                    TcpClient installedClient = accepted;
                    accepted = null;
                    Thread receiveThread = new Thread(delegate() { ReceiveLoop(installedClient, connectionId); });
                    receiveThread.IsBackground = true;
                    receiveThread.Name = "Device TCP receive";
                    receiveThread.Start();
                }
                catch (SocketException ex)
                {
                    if (_running)
                        RaiseListenerError("设备连接异常：" + ex.Message);
                }
                catch (ObjectDisposedException)
                {
                    if (_running)
                        RaiseListenerError("设备监听已意外关闭。");
                }
                catch (Exception ex)
                {
                    if (_running)
                        RaiseListenerError("设备通信异常：" + ex.Message);
                }
                finally
                {
                    if (accepted != null)
                    {
                        try { accepted.Close(); } catch { }
                    }
                }
            }
        }

        private static void ConfigureClient(TcpClient client)
        {
            client.NoDelay = true;
            client.SendTimeout = 1500;
            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
            byte[] keepAlive = new byte[12];
            BitConverter.GetBytes((uint)1).CopyTo(keepAlive, 0);
            BitConverter.GetBytes((uint)5000).CopyTo(keepAlive, 4);
            BitConverter.GetBytes((uint)1000).CopyTo(keepAlive, 8);
            try { client.Client.IOControl(IOControlCode.KeepAliveValues, keepAlive, null); } catch { }
        }

        private int InstallClient(TcpClient client)
        {
            string endpoint = client.Client.RemoteEndPoint != null
                ? client.Client.RemoteEndPoint.ToString()
                : string.Empty;
            NetworkStream newStream = client.GetStream();
            TcpClient oldClient;
            NetworkStream oldStream;
            int connectionId;

            lock (_stateLock)
            {
                oldClient = _client;
                oldStream = _stream;
                _connectionId++;
                connectionId = _connectionId;
                _client = client;
                _stream = newStream;
                _lastStatusFrame = null;
            }
            lock (_receiveBuffer)
                _receiveBuffer.Clear();
            try { if (oldStream != null) oldStream.Close(); } catch { }
            try { if (oldClient != null) oldClient.Close(); } catch { }
            RaiseConnectionChanged(true, endpoint);
            return connectionId;
        }

        private void ReceiveLoop(TcpClient client, int connectionId)
        {
            byte[] buffer = new byte[16384];
            try
            {
                NetworkStream stream = client.GetStream();
                while (_running && IsCurrentClient(client, connectionId))
                {
                    int count = stream.Read(buffer, 0, buffer.Length);
                    if (count <= 0 || !IsCurrentClient(client, connectionId))
                        break;

                    ProcessIncoming(buffer, count, client, connectionId);
                }
            }
            catch (ObjectDisposedException) { }
            catch (System.IO.IOException) { }
            catch (SocketException) { }
            catch (Exception ex)
            {
                if (_running && IsCurrentClient(client, connectionId))
                    RaiseListenerError("设备接收异常：" + ex.Message);
            }
            finally { CloseClientIfCurrent(client, connectionId); }
        }

        private bool IsCurrentClient(TcpClient client, int connectionId)
        {
            lock (_stateLock)
                return ReferenceEquals(_client, client) && _connectionId == connectionId;
        }

        private void ProcessIncoming(byte[] data, int count, TcpClient client, int connectionId)
        {
            Action<byte[], int> framedReceiver;
            bool frameLiveData;
            lock (_receiverLock)
            {
                framedReceiver = _preserveWireBytes ? _dataReceiver : null;
                frameLiveData = _frameLiveData;
            }
            if (framedReceiver != null)
            {
                if (IsCurrentClient(client, connectionId))
                    framedReceiver(data, count);
                return;
            }

            List<byte[]> rawChunks = new List<byte[]>();
            List<byte[]> statusFrames = new List<byte[]>();

            lock (_stateLock)
            {
                if (!ReferenceEquals(_client, client) || _connectionId != connectionId)
                    return;
                lock (_receiveBuffer)
                {
                    for (int i = 0; i < count; i++)
                        _receiveBuffer.Add(data[i]);

                    while (_receiveBuffer.Count > 0)
                    {
                        int liveStart = frameLiveData ? FindLiveStart(_receiveBuffer) : -1;
                        int statusIndex = FindCompleteStatusFrame(_receiveBuffer, liveStart);
                        if (statusIndex >= 0)
                        {
                            if (statusIndex > 0)
                                rawChunks.Add(_receiveBuffer.GetRange(0, statusIndex).ToArray());
                            statusFrames.Add(_receiveBuffer.GetRange(statusIndex, StatusFrameSize).ToArray());
                            _receiveBuffer.RemoveRange(0, statusIndex + StatusFrameSize);
                            continue;
                        }

                        if (liveStart >= 0)
                        {
                            if (liveStart > 0)
                            {
                                _receiveBuffer.RemoveRange(0, liveStart);
                                continue;
                            }
                            if (_receiveBuffer.Count < LiveFrameSize)
                                break;
                            rawChunks.Add(_receiveBuffer.GetRange(0, LiveFrameSize).ToArray());
                            _receiveBuffer.RemoveRange(0, LiveFrameSize);
                            continue;
                        }

                        int keepFrom = FindPossibleStatusTail(_receiveBuffer);
                        int rawCount = keepFrom >= 0 ? keepFrom : _receiveBuffer.Count;
                        if (rawCount > 0)
                        {
                            rawChunks.Add(_receiveBuffer.GetRange(0, rawCount).ToArray());
                            _receiveBuffer.RemoveRange(0, rawCount);
                        }
                        break;
                    }
                }
            }

            foreach (byte[] status in statusFrames)
                RaiseStatusFrame(status, client, connectionId);
            foreach (byte[] raw in rawChunks)
            {
                if (!IsCurrentClient(client, connectionId)) break;
                DispatchRawData(raw);
            }
        }

        private static int FindLiveStart(List<byte> buffer)
        {
            for (int i = 0; i < buffer.Count; i++)
            {
                if (buffer[i] != LiveHeader[0]) continue;
                int available = Math.Min(LiveHeader.Length, buffer.Count - i);
                int matched = 1;
                while (matched < available && buffer[i + matched] == LiveHeader[matched])
                    matched++;
                if (matched == available) return i;
            }
            return -1;
        }

        private static int FindCompleteStatusFrame(List<byte> buffer, int liveStart)
        {
            int end = liveStart < 0 ? buffer.Count : liveStart;
            for (int i = 0; i < end && i <= buffer.Count - StatusFrameSize; i++)
            {
                if (buffer[i] == 0x0F &&
                    buffer[i + 5] == 0x53 &&
                    buffer[i + 6] == 0x54 &&
                    buffer[i + 7] == 0x41 &&
                    buffer[i + StatusFrameSize - 1] == 0xF0)
                    return i;
            }
            return -1;
        }

        private static int FindPossibleStatusTail(List<byte> buffer)
        {
            int firstPossible = Math.Max(0, buffer.Count - (StatusFrameSize - 1));
            for (int i = firstPossible; i < buffer.Count; i++)
            {
                int available = buffer.Count - i;
                if (buffer[i] != 0x0F)
                    continue;

                /* Retain only a suffix that still matches the known STA frame
                 * prefix.  History metadata often contains 0x0F (for example
                 * hour 15); retaining every trailing 0x0F leaves the final
                 * history record permanently short when no more bytes arrive. */
                if (available > 5 && buffer[i + 5] != 0x53)
                    continue;
                if (available > 6 && buffer[i + 6] != 0x54)
                    continue;
                if (available > 7 && buffer[i + 7] != 0x41)
                    continue;
                if (available > 21 && buffer[i + 21] != 0xF0)
                    continue;

                    return i;
            }
            return -1;
        }

        private void DispatchRawData(byte[] data)
        {
            Action<byte[], int> receiver;
            lock (_receiverLock)
                receiver = _dataReceiver;
            if (receiver == null || data.Length == 0)
                return;
            try { receiver(data, data.Length); } catch (Exception ex) { RaiseListenerError("数据分发异常：" + ex.Message); }
        }

        private void CloseCurrentClient()
        {
            TcpClient client;
            NetworkStream stream;
            bool hadClient;
            lock (_stateLock)
            {
                client = _client;
                stream = _stream;
                hadClient = client != null || stream != null;
                _client = null;
                _stream = null;
                _connectionId++;
            }

            try { if (stream != null) stream.Close(); } catch { }
            try { if (client != null) client.Close(); } catch { }
            if (hadClient)
                RaiseConnectionChanged(false, string.Empty);
        }

        private void CloseClientIfCurrent(TcpClient client, int connectionId)
        {
            NetworkStream stream = null;
            bool wasCurrent = false;
            lock (_stateLock)
            {
                if (ReferenceEquals(_client, client) && _connectionId == connectionId)
                {
                    stream = _stream;
                    _client = null;
                    _stream = null;
                    _lastStatusFrame = null;
                    _connectionId++;
                    wasCurrent = true;
                }
            }
            try { if (stream != null) stream.Close(); } catch { }
            try { if (client != null) client.Close(); } catch { }
            if (wasCurrent)
                RaiseConnectionChanged(false, string.Empty);
        }

        public void Stop()
        {
            TcpListener listener;
            Thread acceptThread;
            Timer heartbeatTimer;
            lock (_stateLock)
            {
                _running = false;
                listener = _listener;
                acceptThread = _acceptThread;
                _listener = null;
                _acceptThread = null;
                heartbeatTimer = _heartbeatTimer;
                _heartbeatTimer = null;
                _listenAddress = null;
                _listenPort = 0;
                _lastStatusFrame = null;
            }

            heartbeatTimer?.Dispose();
            try { if (listener != null) listener.Stop(); } catch { }
            CloseCurrentClient();
            if (acceptThread != null && acceptThread != Thread.CurrentThread)
            {
                try { acceptThread.Join(500); } catch { }
            }
            lock (_receiveBuffer)
                _receiveBuffer.Clear();
        }

        private void RaiseConnectionChanged(bool connected, string endpoint)
        {
            Action<bool, string> handlers = ConnectionChanged;
            if (handlers == null) return;
            foreach (Action<bool, string> handler in handlers.GetInvocationList())
            {
                try { handler(connected, endpoint); } catch { }
            }
        }

        private void RaiseStatusFrame(byte[] status, TcpClient client, int connectionId)
        {
            lock (_stateLock)
            {
                if (!ReferenceEquals(_client, client) || _connectionId != connectionId)
                    return;
                _lastStatusFrame = (byte[])status.Clone();
            }
            Action<byte[]> handlers = StatusFrameReceived;
            if (handlers == null) return;
            foreach (Action<byte[]> handler in handlers.GetInvocationList())
            {
                try { handler(status); } catch { }
            }
        }

        private void RaiseListenerError(string message)
        {
            Action<string> handlers = ListenerError;
            if (handlers == null) return;
            foreach (Action<string> handler in handlers.GetInvocationList())
            {
                try { handler(message); } catch { }
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
