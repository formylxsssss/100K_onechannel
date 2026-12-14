using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using LJS.Class;
using DevComponents.DotNetBar;
using System.Net;
using Common;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Globalization;

namespace LJS.Business
{
    public partial class Form_DataViewing : Office2007Form
    {
        private bool sharedEventsSubscribed;
        private readonly object sharedHistoryLock = new object();
        private readonly byte[] sharedHistoryBuffer = new byte[HistoryRecordSize];
        private readonly List<byte> sharedHistorySyncBuffer = new List<byte>(4096);
        private int sharedHistoryPosition;
        private bool sharedHistorySynchronized;
        private BlockingCollection<byte[]> sharedHistoryQueue;
        private Task sharedHistoryProcessingTask;

        private string files = "";
        private int countdown = 1;
        private int total = 10;
        private int completed = 0;
        private int start = 0;
        private int currentAddress = 0;

        // ===== 内存卡导出速率监控 =====
        private readonly object _speedLock = new object();
        private long _cardBytesThisSecond = 0;
        private long _cardTotalBytes = 0;
        private int _cardPacketsThisSecond = 0;
        private int _cardTotalPackets = 0;
        private DateTime _cardLastStatTime = DateTime.Now;
        private long _invalidRawSequence = 0;

        private const double CardExportSpeedLimitMB = 80.0; // 指标：不低于 80 MByte/s
        private const int HistoryRecordSize = 72030;
        private const int HistoryDataSize = 72000;
        private const int MaximumStoredSamples = HistoryDataSize / 3;
        private static readonly byte[] HistorySyncMarker =
        {
            0xA5, 0x5A, 0x48, 0x49, 0x53, 0x54, 0x30, 0x31,
            0x01, 0x23, 0x45, 0x67, 0x89, 0xAB, 0xCD, 0xEF
        };

        public Form_DataViewing()
        {
            InitializeComponent();
        }

        private void Form_DataViewing_Load(object sender, EventArgs e)
        {
            try
            {
                btnStart.Enabled = false;
                btnStop.Enabled = false;
                BindData();
                InitializeSharedConnection();
            }
            catch (Exception ex)
            {
                SafeSetStatus("页面初始化异常：" + ex.Message);
            }
        }

        private void BindData()
        {
            try
            {
                string sql = "SELECT * FROM bs_settings3";
                DataTable dt_Info = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];

                if (dt_Info.Rows.Count == 1)
                {
                    files = dt_Info.Rows[0]["files"].ToString();

                    int process = Convert.ToInt32(dt_Info.Rows[0]["process"]);
                    int _total = Convert.ToInt32(dt_Info.Rows[0]["jsdz"]);
                    int _start = Convert.ToInt32(dt_Info.Rows[0]["qsdz"]);
                    int _currentAddress = Convert.ToInt32(dt_Info.Rows[0]["dqdz"]);

                    if (_total < 0) _total = 0;
                    if (_start < 0) _start = 0;
                    if (_start > _total) _start = _total;
                    if (_currentAddress < 0) _currentAddress = 0;

                    total = _total;
                    start = _start;
                    currentAddress = _currentAddress;
                    completed = _start;

                    lbl地址标识.Text =
                        $"读取起始地址：{_start} 读取截止地址（含）：{_total} 当前写入地址：{_currentAddress}";

                    if (process > _start && process <= _total)
                    {
                        int range = _total - _start + 1;

                        int progressPercentage = (int)(((process - _start) / (double)range) * 100);
                        progressPercentage = Math.Max(0, Math.Min(100, progressPercentage));

                        DialogResult result = MessageBox.Show(
                            $"检测到已有进度【{progressPercentage}%】，是否继续？",
                            "提示",
                            MessageBoxButtons.OKCancel,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.OK)
                        {
                            completed = process;
                            progressBar.Value = progressPercentage;
                            lblProgress.Text = $"{progressPercentage}%";
                        }
                        else
                        {
                            completed = _start;
                            progressBar.Value = 0;
                            lblProgress.Text = "0%";
                            string resetSql = @"UPDATE bs_settings3 SET [process] = '0'";
                            SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, resetSql);
                        }
                    }
                    else
                    {
                        completed = _start;
                        progressBar.Value = 0;
                        lblProgress.Text = "0%";
                    }
                }
            }
            catch (Exception ex)
            {
                SafeSetStatus("读取配置失败：" + ex.Message);
            }
        }

        private void InitializeSharedConnection()
        {
            string sql = "SELECT ip, port, switch, rangey FROM bs_settings1";
            DataTable dtInfo = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];
            IPAddress ip;
            int port;
            if (dtInfo.Rows.Count == 1 &&
                IPAddress.TryParse(dtInfo.Rows[0]["ip"].ToString(), out ip) &&
                int.TryParse(dtInfo.Rows[0]["port"].ToString(), out port))
            {
                DeviceConnectionManager.Instance.EnsureStarted(ip, port);
            }

            if (!sharedEventsSubscribed)
            {
                DeviceConnectionManager.Instance.ConnectionChanged += SharedConnectionChanged;
                DeviceConnectionManager.Instance.StatusFrameReceived += ProcessSharedStatusFrame;
                sharedEventsSubscribed = true;
            }

            SharedConnectionChanged(
                DeviceConnectionManager.Instance.IsConnected,
                DeviceConnectionManager.Instance.RemoteEndPoint);
            byte[] lastStatus = DeviceConnectionManager.Instance.LastStatusFrame;
            if (lastStatus != null) ProcessSharedStatusFrame(lastStatus);
        }

        private void SharedConnectionChanged(bool connected, string endpoint)
        {
            SafeSetStatus(connected ? "连接成功：" + endpoint : "等待设备连接！");
        }

        private void ProcessSharedStatusFrame(byte[] status)
        {
            if (status == null || status.Length != 22 ||
                status[5] != 0x53 || status[6] != 0x54 || status[7] != 0x41)
                return;

            uint reportedAddress =
                ((uint)status[13] << 24) |
                ((uint)status[14] << 16) |
                ((uint)status[15] << 8) |
                status[16];
            if (reportedAddress > int.MaxValue) return;

            currentAddress = (int)reportedAddress;
            try
            {
                string sql = @"UPDATE bs_settings3 SET [dqdz] = '" + currentAddress + "'";
                SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);
            }
            catch { }

            Action update = () => lbl地址标识.Text =
                $"读取起始地址：{start} 读取截止地址（含）：{total} 当前写入地址：{currentAddress}";
            if (IsHandleCreated && InvokeRequired) BeginInvoke(update); else update();
        }

        private void EnsureSharedHistoryProcessor()
        {
            if (sharedHistoryQueue != null && !sharedHistoryQueue.IsAddingCompleted)
                return;

            sharedHistoryQueue = new BlockingCollection<byte[]>(32);
            sharedHistoryProcessingTask = Task.Run(() =>
            {
                foreach (byte[] record in sharedHistoryQueue.GetConsumingEnumerable())
                {
                    ProcessAndSaveData(record);
                    CountCardPacket();
                    UpdateProgress(1);
                }
            });
        }

        private void ReceiveSharedHistoryBytes(byte[] data, int count)
        {
            UpdateCardSpeed(count);
            lock (sharedHistoryLock)
            {
                byte[] source = data;
                int sourceOffset = 0;
                int sourceCount = count;

                /* A live frame may already be in flight when the history command
                 * is sent.  Ignore everything until the firmware's history marker
                 * so a 14430-byte live frame cannot shift every 72030-byte record. */
                if (!sharedHistorySynchronized)
                {
                    for (int i = 0; i < count; i++)
                        sharedHistorySyncBuffer.Add(data[i]);

                    int markerIndex = FindSequence(sharedHistorySyncBuffer, HistorySyncMarker);
                    if (markerIndex < 0)
                    {
                        int keep = HistorySyncMarker.Length - 1;
                        if (sharedHistorySyncBuffer.Count > keep)
                            sharedHistorySyncBuffer.RemoveRange(0, sharedHistorySyncBuffer.Count - keep);
                        return;
                    }

                    source = sharedHistorySyncBuffer.ToArray();
                    sourceOffset = markerIndex + HistorySyncMarker.Length;
                    sourceCount = source.Length;
                    sharedHistorySyncBuffer.Clear();
                    sharedHistorySynchronized = true;
                }

                while (sourceOffset < sourceCount)
                {
                    int copyLength = Math.Min(
                        HistoryRecordSize - sharedHistoryPosition,
                        sourceCount - sourceOffset);
                    Buffer.BlockCopy(source, sourceOffset, sharedHistoryBuffer, sharedHistoryPosition, copyLength);
                    sourceOffset += copyLength;
                    sharedHistoryPosition += copyLength;

                    if (sharedHistoryPosition != HistoryRecordSize)
                        continue;

                    byte[] completedRecord = new byte[HistoryRecordSize];
                    Buffer.BlockCopy(sharedHistoryBuffer, 0, completedRecord, 0, HistoryRecordSize);
                    if (sharedHistoryQueue != null && !sharedHistoryQueue.IsAddingCompleted)
                        sharedHistoryQueue.Add(completedRecord);
                    sharedHistoryPosition = 0;
                    Array.Clear(sharedHistoryBuffer, 0, sharedHistoryBuffer.Length);
                }
            }
        }

        private static int FindSequence(List<byte> buffer, byte[] sequence)
        {
            for (int i = 0; i <= buffer.Count - sequence.Length; i++)
            {
                int j;
                for (j = 0; j < sequence.Length; j++)
                {
                    if (buffer[i + j] != sequence[j])
                        break;
                }
                if (j == sequence.Length)
                    return i;
            }
            return -1;
        }

        private static uint ReadUInt32BigEndian(byte[] data, int offset)
        {
            return ((uint)data[offset] << 24) |
                   ((uint)data[offset + 1] << 16) |
                   ((uint)data[offset + 2] << 8) |
                   data[offset + 3];
        }

        private void SaveInvalidRawRecord(byte[] data, Exception exception)
        {
            try
            {
                string recoveryFolder = Path.Combine(files, "Recovered_Invalid");
                Directory.CreateDirectory(recoveryFolder);

                long sequence = Interlocked.Increment(ref _invalidRawSequence);
                uint embeddedAddress = data != null && data.Length >= 72022
                    ? ReadUInt32BigEndian(data, 72018)
                    : 0;

                string baseName =
                    $"invalid_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{sequence:D8}_addr_{embeddedAddress:D10}";
                File.WriteAllBytes(Path.Combine(recoveryFolder, baseName + ".bin"), data ?? new byte[0]);
                File.AppendAllText(
                    Path.Combine(recoveryFolder, "invalid_records.log"),
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}\t{baseName}\t{exception.Message}{Environment.NewLine}");
            }
            catch (Exception recoveryException)
            {
                SafeSetStatus("保存异常原始记录失败：" + recoveryException.Message);
            }
        }

        private void UpdateCardSpeed(int bytesRead)
        {
            try
            {
                lock (_speedLock)
                {
                    _cardBytesThisSecond += bytesRead;
                    _cardTotalBytes += bytesRead;

                    DateTime now = DateTime.Now;

                    if ((now - _cardLastStatTime).TotalMilliseconds >= 1000)
                    {
                        double speedMByte = _cardBytesThisSecond / 1024.0 / 1024.0;
                        double totalMByte = _cardTotalBytes / 1024.0 / 1024.0;

                        string result = speedMByte >= CardExportSpeedLimitMB ? "合格" : "不合格";

                        int tcpAvailable = DeviceConnectionManager.Instance.Available;

                        string msg =
                            $"[内存卡导出速率] {speedMByte:F2} MByte/s | " +
                            $"指标 ≥ {CardExportSpeedLimitMB:F0} MByte/s | {result} | " +
                            $"完整包 {_cardPacketsThisSecond} 包/s | " +
                            $"总量 {totalMByte:F2} MByte | " +
                            $"TCP缓存 {tcpAvailable} Byte";

                        SafeSetStatus(msg);

                        _cardBytesThisSecond = 0;
                        _cardPacketsThisSecond = 0;
                        _cardLastStatTime = now;
                    }
                }
            }
            catch
            {
            }
        }

        private void CountCardPacket()
        {
            lock (_speedLock)
            {
                _cardPacketsThisSecond++;
                _cardTotalPackets++;
            }
        }

        private void ResetSpeedStat()
        {
            lock (_speedLock)
            {
                _cardBytesThisSecond = 0;
                _cardTotalBytes = 0;
                _cardPacketsThisSecond = 0;
                _cardTotalPackets = 0;
                _cardLastStatTime = DateTime.Now;
            }
        }

        private void UpdateProgress(int currentRead)
        {
            try
            {
                completed += currentRead;
                int endExclusive = total + 1;
                if (completed > endExclusive) completed = endExclusive;

                int range = total - start + 1;

                int progressPercentage = (int)(((completed - start) / (double)range) * 100);
                progressPercentage = Math.Max(0, Math.Min(100, progressPercentage));

                if (progressBar.InvokeRequired)
                {
                    progressBar.Invoke(new Action(() =>
                    {
                        progressBar.Value = progressPercentage;
                        lblProgress.Text = $"{progressPercentage}%";
                    }));
                }
                else
                {
                    progressBar.Value = progressPercentage;
                    lblProgress.Text = $"{progressPercentage}%";
                }

                string sql = @"UPDATE bs_settings3 SET [process] = '" + completed + "'";
                SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);

                if (completed > total)
                {
                    DeviceConnectionManager.Instance.ReleaseDataReceiver(this);
                    string sql2 = @"UPDATE bs_settings3 SET [process] = '0'";
                    SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql2);

                    SafeSetButtonState(false, false);
                    SafeSetStatus("内存卡数据导出完成。");
                }
            }
            catch (Exception ex)
            {
                SafeSetStatus("更新进度异常：" + ex.Message);
            }
        }

        private void ProcessAndSaveData(byte[] data)
        {
            try
            {
                if (data == null || data.Length < HistoryRecordSize) return;

                int year = 2000 + data[72010];
                int month = data[72011];
                int day = data[72012];
                int hour = data[72013];
                int minute = data[72014];
                int second = data[72015];
                int millisecond = (data[72016] << 8) | data[72017];
                if (millisecond > 999) millisecond = 0;

                DateTime dateTime = new DateTime(
                    year, month, day, hour, minute, second, millisecond,
                    DateTimeKind.Local);

                string folderPath = Path.Combine(
                    files,
                    dateTime.ToString("yyyyMMdd"),
                    dateTime.ToString("HH"),
                    dateTime.ToString("mm"));

                Directory.CreateDirectory(folderPath);

                string samplingRate;
                int rawSamplingRate;
                int nominalSamplingRate;
                if (!TryGetStorageSamplingRate(
                        data[72009], out samplingRate, out rawSamplingRate, out nominalSamplingRate))
                    throw new InvalidDataException("存储采样率代码无效：0x" + data[72009].ToString("X2"));

                string gainMultiplier = GetGainMultiplier(data[72008]);

                uint storedSampleCount = ReadUInt32BigEndian(data, 72022);
                int sampleCount = storedSampleCount > 0 && storedSampleCount <= MaximumStoredSamples
                    ? (int)storedSampleCount
                    : MaximumStoredSamples;

                string uniqueId = Guid.NewGuid().ToString("N");
                string fileName =
                    $"{dateTime:yyyyMMdd_HHmm_ssfff}_2_{samplingRate}_{gainMultiplier}_{uniqueId}.dat";

                string fullAssemblyArea = Path.Combine(folderPath, fileName);

                float[] floatArray = new float[sampleCount];

                for (int sample = 0; sample < sampleCount; sample++)
                {
                    int offset = sample * 3;
                    int raw24 = (data[offset] << 16) |
                                (data[offset + 1] << 8) |
                                data[offset + 2];
                    if ((raw24 & 0x00800000) != 0)
                        raw24 |= unchecked((int)0xFF000000);

                    floatArray[sample] = (float)(raw24 * (10.0 / 8388607.0));
                }

                float[] resampledAudio = ResampleLinear(
                    floatArray, rawSamplingRate, nominalSamplingRate);

                File.WriteAllLines(
                    fullAssemblyArea,
                    resampledAudio.Select(value =>
                        value.ToString("R", CultureInfo.InvariantCulture)).ToArray());
            }
            catch (Exception ex)
            {
                // Preserve a complete record even when its timestamp or payload is damaged.
                SaveInvalidRawRecord(data, ex);
                SafeSetStatus("保存数据异常：" + ex.Message);
            }
        }

        private static bool TryGetStorageSamplingRate(
            byte code, out string name, out int rawRate, out int nominalRate)
        {
            // Storage rate codes use the AD7768 native rates at 32.768 MHz MCLK.
            switch (code)
            {
                case 0x20:
                case 0x00:
                    name = "128K"; rawRate = 128000; nominalRate = 128000; return true;
                case 0x21:
                case 0x01:
                    name = "64K"; rawRate = 64000; nominalRate = 64000; return true;
                case 0x22:
                case 0x02:
                    name = "32K"; rawRate = 32000; nominalRate = 32000; return true;
                case 0x23:
                case 0x03:
                    name = "16K"; rawRate = 16000; nominalRate = 16000; return true;
                default:
                    name = ""; rawRate = 0; nominalRate = 0; return false;
            }
        }

        private static string GetGainMultiplier(byte code)
        {
            switch (code)
            {
                case 0: return "0dB";
                case 1: return "10dB";
                case 2: return "20dB";
                case 3: return "30dB";
                default: return "Unknown";
            }
        }

        public static float[] ResampleLinear(float[] inputSamples, int originalSampleRate, int newSampleRate)
        {
            if (inputSamples == null || inputSamples.Length == 0) return new float[0];
            if (originalSampleRate == newSampleRate) return inputSamples;

            List<float> outputSamples = new List<float>();
            double index = 0;

            while ((int)index < inputSamples.Length - 1)
            {
                int sampleIndex = (int)index;
                float sample1 = inputSamples[sampleIndex];
                float sample2 = inputSamples[sampleIndex + 1];

                float interpolatedSample =
                    (float)(sample1 + (sample2 - sample1) * (index - sampleIndex));

                outputSamples.Add(interpolatedSample);

                index += (double)originalSampleRate / newSampleRate;
            }

            return outputSamples.ToArray();
        }

        private static byte[] HexStringToByteArray(string hex)
        {
            hex = hex.Replace(" ", "");
            int numberChars = hex.Length;
            byte[] bytes = new byte[numberChars / 2];

            for (int i = 0; i < numberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }

            return bytes;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            btnStop.Enabled = true;

            try
            {
                ResetSpeedStat();

                if (start < 0 || total < start || currentAddress <= 0 || total >= currentAddress)
                {
                    SafeSetStatus(
                        $"读取地址无效：必须满足 0 <= 起始地址 <= 截止地址 < 当前写入地址({currentAddress})。");
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                    return;
                }

                if (completed < start || completed > total)
                    completed = start;

                EnsureSharedHistoryProcessor();
                lock (sharedHistoryLock)
                {
                    sharedHistoryPosition = 0;
                    sharedHistorySynchronized = false;
                    sharedHistorySyncBuffer.Clear();
                    Array.Clear(sharedHistoryBuffer, 0, sharedHistoryBuffer.Length);
                }
                DeviceConnectionManager.Instance.SetDataReceiver(this, ReceiveSharedHistoryBytes);

                string 起始地址 = "00 00 00 00";
                string 结束地址 = "00 00 00 00";

                string hexString = completed.ToString("X8");
                起始地址 = string.Join(" ",
                    Enumerable.Range(0, hexString.Length / 2)
                    .Select(i => hexString.Substring(i * 2, 2)));

                string hexString2 = total.ToString("X8");
                结束地址 = string.Join(" ",
                    Enumerable.Range(0, hexString2.Length / 2)
                    .Select(i => hexString2.Substring(i * 2, 2)));

                string message =
                    "0F 0A 03 00 00 00 00 00 00 F0 " +
                    起始地址 +
                    " FF " +
                    结束地址 +
                    " F2";

                if (DeviceConnectionManager.Instance.IsConnected)
                {
                    byte[] buffer = HexStringToByteArray(message);
                    if (DeviceConnectionManager.Instance.Send(buffer))
                        SafeSetStatus("已发送内存卡读取命令，开始测速。");
                    else
                        throw new IOException("设备连接已断开。");
                }
                else
                {
                    DeviceConnectionManager.Instance.ReleaseDataReceiver(this);
                    SafeSetStatus("发送读取命令失败：设备未连接。");
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                DeviceConnectionManager.Instance.ReleaseDataReceiver(this);
                SafeSetStatus("启动读取失败：" + ex.Message);
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                DeviceConnectionManager.Instance.ReleaseDataReceiver(this);

                string sql = @"UPDATE bs_settings3 SET [process] = '" + completed + "'";
                SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);

                BindData();

                btnStart.Enabled = false;
                btnStop.Enabled = false;

                string 起始地址 = "00 00 00 00";
                string 结束地址 = "00 00 00 00";

                string hexString = completed.ToString("X8");
                起始地址 = string.Join(" ",
                    Enumerable.Range(0, hexString.Length / 2)
                    .Select(i => hexString.Substring(i * 2, 2)));

                string hexString2 = total.ToString("X8");
                结束地址 = string.Join(" ",
                    Enumerable.Range(0, hexString2.Length / 2)
                    .Select(i => hexString2.Substring(i * 2, 2)));

                string messageZZ =
                    "0F 0A 02 00 00 00 00 00 00 F0 " +
                    起始地址 +
                    " FF " +
                    结束地址 +
                    " F2";

                if (DeviceConnectionManager.Instance.IsConnected)
                {
                    byte[] buffer = HexStringToByteArray(messageZZ);
                    if (DeviceConnectionManager.Instance.Send(buffer))
                        SafeSetStatus("已发送停止读取命令。");
                }
            }
            catch (Exception ex)
            {
                SafeSetStatus("停止读取异常：" + ex.Message);
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            try
            {
                CleanupSharedConnection();
                GC.Collect();
            }
            catch
            {
            }

            this.DialogResult = DialogResult.Cancel;
        }

        private void CleanupSharedConnection()
        {
            DeviceConnectionManager.Instance.ReleaseDataReceiver(this);
            lock (sharedHistoryLock)
            {
                sharedHistoryPosition = 0;
                sharedHistorySynchronized = false;
                sharedHistorySyncBuffer.Clear();
                Array.Clear(sharedHistoryBuffer, 0, sharedHistoryBuffer.Length);
            }
            if (sharedEventsSubscribed)
            {
                DeviceConnectionManager.Instance.ConnectionChanged -= SharedConnectionChanged;
                DeviceConnectionManager.Instance.StatusFrameReceived -= ProcessSharedStatusFrame;
                sharedEventsSubscribed = false;
            }
            if (sharedHistoryQueue != null && !sharedHistoryQueue.IsAddingCompleted)
                sharedHistoryQueue.CompleteAdding();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            CleanupSharedConnection();
            base.OnFormClosed(e);
        }

        private void readOnlyTimer_Tick(object sender, EventArgs e)
        {
            if (countdown > 0)
            {
                countdown--;
            }
            else
            {
                readOnlyTimer.Stop();
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
        }

        private void SafeSetStatus(string text)
        {
            try
            {
                if (lbl监听状态 == null) return;

                if (lbl监听状态.InvokeRequired)
                {
                    lbl监听状态.BeginInvoke(new Action(() =>
                    {
                        lbl监听状态.Text = text;
                    }));
                }
                else
                {
                    lbl监听状态.Text = text;
                }
            }
            catch
            {
            }
        }

        private void SafeSetButtonState(bool startEnabled, bool stopEnabled)
        {
            try
            {
                if (btnStart.InvokeRequired)
                {
                    btnStart.BeginInvoke(new Action(() =>
                    {
                        btnStart.Enabled = startEnabled;
                        btnStop.Enabled = stopEnabled;
                    }));
                }
                else
                {
                    btnStart.Enabled = startEnabled;
                    btnStop.Enabled = stopEnabled;
                }
            }
            catch
            {
            }
        }
    }
}
