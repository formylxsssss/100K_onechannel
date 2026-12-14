using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LJS.Class;

namespace LJS.Business
{
    public sealed class Form_StorageSettings : Form
    {
        private readonly AcquisitionSettings settings = new AcquisitionSettings(true) { Dock = DockStyle.Fill };

        public Form_StorageSettings()
        {
            Text = "自存储采集";
            Controls.Add(settings);
        }

        public bool IsBusy => settings.IsSaving;
    }

    internal sealed class AcquisitionSettings : UserControl
    {
        private static readonly string[] Rates = { "128K", "64K", "32K", "16K" };
        private static readonly string[] Gains = { "0dB", "10dB", "20dB", "30dB" };
        private readonly DeviceConnectionManager connection = DeviceConnectionManager.Instance;
        private readonly bool offline;
        private readonly FlowLayoutPanel fields = new FlowLayoutPanel();
        private readonly ComboBox rate = Choice(Rates);
        private readonly ComboBox gain = Choice(Gains);
        private readonly TextBox station = new TextBox();
        private readonly TextBox listenIp = new TextBox();
        private readonly TextBox listenPort = new TextBox();
        private readonly TextBox verticalRange = new TextBox();
        private readonly TextBox highAlarm = new TextBox();
        private readonly TextBox lowAlarm = new TextBox();
        private readonly TextBox localPath = new TextBox();
        internal const int AdaptiveWaveformWindow = 0;
        private static readonly int[] WaveformWindows = { AdaptiveWaveformWindow, 2000, 100, 20, 10, 5 };
        private readonly ComboBox waveformWindow = Choice(new[] { "自适应", "2 秒", "100 ms", "20 ms", "10 ms", "5 ms" });
        private readonly ComboBox waveformVerticalMode = Choice(new[] { "自适应", "固定" });
        private readonly ComboBox onlineFilePeriod = Choice(AcquisitionFileName.PeriodChoices);
        private readonly Label status = new Label { AutoSize = true, Margin = new Padding(6, 12, 4, 4) };
        private readonly Label deviceStatus = new Label { Dock = DockStyle.Top, Height = 52,
            Padding = new Padding(12, 0, 12, 0), TextAlign = ContentAlignment.MiddleLeft };
        private readonly Label liveIndicator = new Label { Dock = DockStyle.Bottom, Height = 32,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(6, 0, 0, 0) };
        private int loadedDeviceVersion = -1;
        private bool subscribed;
        private bool saving;

        public bool IsSaving => saving;
        public TimeSpan OnlineFilePeriod { get; private set; } =
            AcquisitionFileName.SavePeriod(AcquisitionFileName.DefaultPeriodIndex);
        public event Action LocalSettingsSaved;
        public int WaveformWindowMilliseconds => WaveformWindows[waveformWindow.SelectedIndex];
        public bool IsWaveformVerticalAdaptive => waveformVerticalMode.SelectedIndex == 0;
        public event Action WaveformDisplayChanged;
        public event Action StartCaptureRequested;
        public event Action StopCaptureRequested;
        public event Action PauseCaptureForSettings;

        public AcquisitionSettings(bool offline)
        {
            this.offline = offline;
            Font = new Font("微软雅黑", 9F);
            fields.Dock = DockStyle.Fill;
            fields.AutoScroll = true;
            fields.Padding = new Padding(4);
            fields.BackColor = SystemColors.ControlLightLight;
            Controls.Add(fields);

            if (!offline)
            {
                Controls.Add(liveIndicator);
                liveIndicator.Font = new Font(Font.FontFamily, 12F, FontStyle.Bold);
                AddButton("开始采集", () => StartCaptureRequested?.Invoke());
                AddButton("结束采集", () => StopCaptureRequested?.Invoke());
            }
            if (!offline) AddField("站号", station, 60);
            AddField(offline ? "存储采样率" : "在线采样率", rate, 92);
            AddField(offline ? "存储增益" : "在线增益", gain, 86);
            AddButton(offline ? "保存自存储参数并授时" : "下发在线参数", SaveDeviceAsync);
            AddButton("读取设备参数", ReadDeviceParametersAsync);
            if (offline)
            {
                deviceStatus.Font = new Font(Font.FontFamily, 15F, FontStyle.Bold);
                deviceStatus.BackColor = Color.FromArgb(235, 244, 252);
                deviceStatus.ForeColor = Color.FromArgb(24, 65, 100);
                deviceStatus.Text = "等待设备连接";
                Controls.Add(deviceStatus);
                AddButton("停止自存储", StopStorageAsync);
                AddButton("清除 TF 卡记录地址", ClearCardAsync);
                fields.Controls.Add(new Label
                {
                    AutoSize = true,
                    Margin = new Padding(7, 12, 4, 4),
                    Text = "保存后使用电脑时间授时。拔线或连续 30 秒未收到本上位机心跳后进入自存储。"
                });
            }
            else
            {
                AddField("监听 IP", listenIp, 118);
                AddField("端口", listenPort, 64);
                AddField("时域窗口", waveformWindow, 88);
                AddField("纵轴模式", waveformVerticalMode, 78);
                AddField("固定纵轴 ±", verticalRange, 75);
                waveformWindow.SelectedIndexChanged += (sender, args) => WaveformDisplayChanged?.Invoke();
                waveformVerticalMode.SelectedIndexChanged += (sender, args) => WaveformDisplayChanged?.Invoke();
                AddField("报警上限 (V)", highAlarm, 88);
                AddField("报警下限 (V)", lowAlarm, 88);
                AddField("实时文件路径", localPath, 220);
                AddField("文件分段", onlineFilePeriod, 98);
                onlineFilePeriod.SelectedIndex = AcquisitionFileName.DefaultPeriodIndex;
                try
                {
                    int index = Properties.Settings.Default.OnlineFilePeriodIndex;
                    if (index >= 0 && index < onlineFilePeriod.Items.Count)
                        onlineFilePeriod.SelectedIndex = index;
                    OnlineFilePeriod = AcquisitionFileName.SavePeriod(onlineFilePeriod.SelectedIndex);
                }
                catch (System.Configuration.ConfigurationErrorsException ex)
                {
                    status.Text = "文件分段设置读取失败：" + ex.Message;
                }
                AddButton("选择路径", ChoosePath);
                AddButton("保存本机设置", SaveLocal);
            }
            fields.Controls.Add(status);
        }

        public void UpdateLiveIndicator(string message, bool warning)
        {
            liveIndicator.Text = message;
            liveIndicator.ForeColor = warning ? Color.DarkRed : SystemColors.ControlText;
            liveIndicator.BackColor = warning ? Color.MistyRose : SystemColors.Control;
        }

        private static ComboBox Choice(string[] values)
        {
            var box = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            box.Items.AddRange(values);
            box.SelectedIndex = 0;
            return box;
        }

        private void AddField(string caption, Control editor, int width)
        {
            var field = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown, WrapContents = false,
                Width = width + 8, Height = 51, Margin = new Padding(2)
            };
            editor.Width = width;
            field.Controls.Add(new Label { Text = caption, AutoSize = true });
            field.Controls.Add(editor);
            fields.Controls.Add(field);
        }

        private void AddButton(string caption, Action action)
        {
            var button = new Button { Text = caption, AutoSize = true, Height = 30, Margin = new Padding(3, 17, 3, 4) };
            button.Click += (sender, args) => action();
            fields.Controls.Add(button);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (subscribed) return;
            subscribed = true;
            try { LoadLocal(); }
            catch (Exception ex) { status.Text = "本机配置读取失败：" + ex.Message; }
            connection.StatusFrameReceived += DeviceStatusReceived;
            connection.ConnectionChanged += ConnectionChanged;
            ReloadDevice(false);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && subscribed)
            {
                connection.StatusFrameReceived -= DeviceStatusReceived;
                connection.ConnectionChanged -= ConnectionChanged;
                subscribed = false;
            }
            base.Dispose(disposing);
        }

        private void OnUi(Action action)
        {
            if (!IsHandleCreated || IsDisposed || Disposing) return;
            try { BeginInvoke(action); }
            catch (InvalidOperationException) { }
        }

        private void ConnectionChanged(bool connected, string endpoint)
        {
            OnUi(() =>
            {
                if (!connected)
                {
                    loadedDeviceVersion = -1;
                    if (offline)
                        deviceStatus.Text = "等待设备连接";
                    else
                        status.Text = "等待设备连接";
                }
                else if (offline && loadedDeviceVersion != connection.ConnectionVersion)
                    ReloadDevice(false);
            });
        }

        private void DeviceStatusReceived(byte[] frame)
        {
            int version = connection.ConnectionVersion;
            OnUi(() =>
            {
                if (!saving && loadedDeviceVersion != version && version == connection.ConnectionVersion)
                    ReloadDevice(false);
            });
        }

        private async void ReadDeviceParametersAsync()
        {
            if (!offline || !connection.IsConnected)
            {
                ReloadDevice(true);
                return;
            }
            if (saving) return;

            SetSaving(true);
            try
            {
                if (await ConfirmOfflineActionAsync(connection.ConnectionVersion) && !IsDisposed)
                    ReloadDevice(true);
            }
            catch (Exception ex) { if (!IsDisposed) status.Text = ex.Message; }
            finally { SetSaving(false); }
        }

        private Task<bool> ConfirmOfflineActionAsync(int version) =>
            OnlineCaptureGuard.EnsureStoppedAsync(this, version, message => status.Text = message);

        private void ReloadDevice(bool explicitRequest)
        {
            var frame = connection.LastStatusFrame;
            if (!connection.IsConnected || frame == null)
            {
                if (offline)
                    deviceStatus.Text = connection.IsConnected ? "等待设备上报参数" : "等待设备连接";
                else if (explicitRequest || !connection.IsConnected)
                    status.Text = "等待设备上报参数";
                return;
            }
            int rateCode = offline ? frame[8] - 0x20 : frame[3];
            int gainCode = offline ? frame[19] : frame[4];
            if (offline || explicitRequest)
            {
                if (rateCode >= 0 && rateCode < Rates.Length) rate.SelectedIndex = rateCode;
                if (gainCode >= 0 && gainCode < Gains.Length) gain.SelectedIndex = gainCode;
            }
            station.Text = frame[1].ToString(CultureInfo.InvariantCulture);
            loadedDeviceVersion = connection.ConnectionVersion;
            if (offline)
                deviceStatus.Text = "已读取到设备参数";
            else
                status.Text = "已读取设备配置";
        }

        private void LoadLocal()
        {
            using (var sql = new SqlConnection(GlobalClass.sqlConn))
            using (var command = sql.CreateCommand())
            {
                sql.Open();
                command.CommandText = "SELECT zh, cypl, cccypl, zybs, files, shangxian, xiaxian FROM bs_settings2";
                using (var row = command.ExecuteReader())
                {
                    if (row.Read())
                    {
                        station.Text = row["zh"].ToString();
                        if (offline)
                        {
                            SelectChoice(rate, row["cccypl"].ToString(), new[] { "100K", "50K", "25K", "12.5K" });
                            SelectChoice(gain, row["zybs"].ToString(), new[] { "0.25", "1", "50", "500" });
                        }
                        localPath.Text = row["files"].ToString();
                        highAlarm.Text = row["shangxian"].ToString();
                        lowAlarm.Text = row["xiaxian"].ToString();
                    }
                }
                if (offline) return;
                command.CommandText = "SELECT ip, port, rangey FROM bs_settings1";
                using (var row = command.ExecuteReader())
                {
                    if (row.Read())
                    {
                        listenIp.Text = row["ip"].ToString();
                        listenPort.Text = row["port"].ToString();
                        verticalRange.Text = row["rangey"].ToString();
                    }
                }
            }
        }

        private static void SelectChoice(ComboBox choice, string value, string[] legacy)
        {
            int index = choice.FindStringExact(value);
            if (index < 0) index = Array.IndexOf(legacy, value);
            if (index >= 0) choice.SelectedIndex = index;
        }

        private async void SaveDeviceAsync()
        {
            if (saving) return;
            if (!byte.TryParse(station.Text, out byte stationCode) && !offline)
            {
                status.Text = "站号范围为 0–255";
                return;
            }
            byte rateCode = (byte)rate.SelectedIndex;
            byte gainCode = (byte)gain.SelectedIndex;
            SetSaving(true);
            try
            {
                if (!connection.IsConnected)
                {
                    status.Text = "请先连接设备，再下发采集参数。";
                    return;
                }
                int version = connection.ConnectionVersion;
                if (offline && !await ConfirmOfflineActionAsync(version)) return;
                await EnsureStorageIdle(version);
                if (!offline && !await EnsureOnlineCaptureStopped(version, allowDisconnected: false))
                    return;
                if (IsDisposed) return;
                status.Text = "等待 EEPROM 确认";
                bool acknowledged = await SendDeviceSettings(stationCode, rateCode, gainCode, version);
                if (!acknowledged)
                {
                    if (!IsDisposed) status.Text = "未收到匹配的 0xA7 确认，请检查连接和固件";
                    return;
                }
                if (IsDisposed) return;
                string rateText = Rates[rateCode];
                string gainText = Gains[gainCode];
                await Task.Run(() => SaveDevicePreference(stationCode, rateText, gainText));
                if (!IsDisposed) status.Text = "保存成功（0xA7）";
            }
            catch (Exception ex) { if (!IsDisposed) status.Text = "保存结果：" + ex.Message; }
            finally { SetSaving(false); }
        }

        internal async Task<bool> ApplyOpeningDefaults(byte[] frame, int version, Func<bool> stillOpening)
        {
            if (frame[3] == 0 && frame[4] == 0) return true;
            if (saving) return false;
            SetSaving(true);
            try
            {
                status.Text = "正在确认设备已停止采集";
                bool stopped = await connection.ConfirmOnlineStopAsync(version);
                if (!stillOpening()) return false;
                if (!stopped)
                {
                    status.Text = "未收到设备停采确认";
                    return false;
                }
                status.Text = "正在设置 128K / 0 dB";
                bool saved = await SendDeviceSettings(frame[1], 0, 0, version);
                if (!IsDisposed)
                    status.Text = saved ? "已设置 128K / 0 dB" : "默认参数未收到 0xA7 确认";
                return saved;
            }
            finally { SetSaving(false); }
        }

        private Task<bool> SendDeviceSettings(byte stationCode, byte rateCode, byte gainCode, int version)
        {
            byte op = offline ? (byte)0xB2 : (byte)0xB1;
            var now = DateTime.Now;
            var command = new byte[] { 0x0F, stationCode, 3, rateCode, gainCode, gainCode,
                op, 0, (byte)(0x20+rateCode), 0xF0, (byte)(now.Year%100), (byte)now.Month,
                (byte)now.Day, (byte)now.Hour, (byte)now.Minute, (byte)now.Second, 0xF1 };
            return connection.WaitForStatusAsync(command, frame => frame[2] == 3 && frame[17] == op && frame[20] == 0xA7 &&
                (offline ? frame[8] == command[8] && frame[19] == gainCode :
                    frame[1] == stationCode && frame[3] == rateCode && frame[4] == gainCode), version);
        }

        private void SetSaving(bool value)
        {
            saving = value;
            if (!IsDisposed) fields.Enabled = !value;
        }

        private static Task EnsureStorageIdle(int version)
        {
            return Task.Run(() =>
            {
                using (var transfer = new TimeHistoryTransfer(version))
                    transfer.EnsureStorageIdle(CancellationToken.None);
            });
        }

        private async Task<bool> EnsureOnlineCaptureStopped(int version, bool allowDisconnected)
        {
            if (!connection.IsConnected)
            {
                if (allowDisconnected)
                {
                    PauseCaptureForSettings?.Invoke();
                    return true;
                }
                status.Text = "设备未连接，无法下发在线参数";
                return false;
            }

            if (allowDisconnected && connection.LastStatusFrame?[2] == TimeHistoryTransfer.StorageActiveMode)
            {
                PauseCaptureForSettings?.Invoke();
                return true;
            }
            PauseCaptureForSettings?.Invoke();
            status.Text = "正在确认设备已停止采集";
            bool stopped = await connection.ConfirmOnlineStopAsync(version);
            if (!stopped && !IsDisposed)
                status.Text = "未收到设备停采确认，参数未保存。请检查连接和配套固件";
            return stopped;
        }

        private void SaveDevicePreference(byte stationCode, string rateText, string gainText)
        {
            using (var sql = new SqlConnection(GlobalClass.sqlConn))
            using (var command = sql.CreateCommand())
            {
                sql.Open();
                command.CommandText = offline ? "UPDATE bs_settings2 SET cccypl=@rate" :
                    "UPDATE bs_settings2 SET zh=@station, cypl=@rate, zybs=@gain";
                command.Parameters.AddWithValue("@rate", rateText);
                if (!offline)
                {
                    command.Parameters.AddWithValue("@station", stationCode.ToString(CultureInfo.InvariantCulture));
                    command.Parameters.AddWithValue("@gain", gainText);
                }
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("设备已确认写入，本机配置表应包含一条记录");
            }
        }

        private async void SaveLocal()
        {
            if (saving) return;
            if (!IPAddress.TryParse(listenIp.Text, out IPAddress address) ||
                address.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork ||
                !int.TryParse(listenPort.Text, out int port) || port < 1 || port > 65535 ||
                !double.TryParse(verticalRange.Text, out double range) || range <= 0 ||
                double.IsNaN(range) || double.IsInfinity(range))
            {
                status.Text = "请输入有效的 IPv4、端口和大于零的纵轴范围";
                return;
            }
            if (!float.TryParse(highAlarm.Text, out float high) || !float.TryParse(lowAlarm.Text, out float low) ||
                !(low >= -Form_GatherList.FullScaleVolts && high <= Form_GatherList.FullScaleVolts && low < high))
            {
                status.Text = "报警上下限须在 −10 至 +10 V 内，且下限小于上限";
                return;
            }
            SetSaving(true);
            try
            {
                if (!await EnsureOnlineCaptureStopped(connection.ConnectionVersion, allowDisconnected: true) || IsDisposed)
                    return;
                using (var sql = new SqlConnection(GlobalClass.sqlConn))
                {
                    sql.Open();
                    using (var transaction = sql.BeginTransaction())
                    using (var command = sql.CreateCommand())
                    {
                        command.Transaction = transaction;
                        command.CommandText = "UPDATE bs_settings1 SET ip=@ip, port=@port, rangey=@range, [switch]=N'开启'";
                        command.Parameters.AddWithValue("@ip", address.ToString());
                        command.Parameters.AddWithValue("@port", port.ToString());
                        command.Parameters.AddWithValue("@range", range.ToString(CultureInfo.CurrentCulture));
                        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("监听配置表记录数异常");
                        command.Parameters.Clear();
                        command.CommandText = "UPDATE bs_settings2 SET files=@path, shangxian=@high, xiaxian=@low";
                        command.Parameters.AddWithValue("@path", localPath.Text.Trim());
                        command.Parameters.AddWithValue("@high", highAlarm.Text.Trim());
                        command.Parameters.AddWithValue("@low", lowAlarm.Text.Trim());
                        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("采集配置表记录数异常");
                        transaction.Commit();
                    }
                }
                int periodIndex = onlineFilePeriod.SelectedIndex;
                Properties.Settings.Default.OnlineFilePeriodIndex = periodIndex;
                Properties.Settings.Default.Save();
                OnlineFilePeriod = AcquisitionFileName.SavePeriod(periodIndex);
                bool listening = connection.EnsureStarted(address, port);
                LocalSettingsSaved?.Invoke();
                status.Text = listening ? "本机设置已保存" : "本机设置已保存，监听启动失败";
            }
            catch (Exception ex) { status.Text = "本机设置保存失败：" + ex.Message; }
            finally { SetSaving(false); }
        }

        private void ChoosePath()
        {
            using (var dialog = new FolderBrowserDialog { SelectedPath = localPath.Text })
                if (dialog.ShowDialog(this) == DialogResult.OK) localPath.Text = dialog.SelectedPath;
        }

        private async void StopStorageAsync()
        {
            if (saving) return;
            if (!connection.IsConnected)
            {
                status.Text = "请先插回网线并等待设备连接。";
                return;
            }
            int version = connection.ConnectionVersion;
            SetSaving(true);
            try
            {
                if (!await ConfirmOfflineActionAsync(version) || IsDisposed) return;
                status.Text = "正在停止自存储，等待设备写完缓冲区…";
                var result = await Task.Run(() =>
                {
                    using (var transfer = new TimeHistoryTransfer(version))
                        return transfer.StopStorage();
                });
                if (IsDisposed) return;
                status.Text = $"自存储已停止。下一写入地址 {result.Limit}。";
                switch (result.Next & 0xFF)
                {
                    case 1: status.Text += " 本次采集有采样缺口。"; break;
                    case 2: status.Text += " 设备报告写卡失败，请检查已保存数据。"; break;
                    case 3: status.Text += " TF 卡已满，尾部可能有数据未写入。"; break;
                }
            }
            catch (Exception ex) { if (!IsDisposed) status.Text = ex.Message; }
            finally { SetSaving(false); }
        }

        private async void ClearCardAsync()
        {
            if (saving) return;
            SetSaving(true);
            try
            {
                int version = connection.ConnectionVersion;
                if (!await ConfirmOfflineActionAsync(version) || IsDisposed) return;
                await EnsureStorageIdle(version);
                if (IsDisposed || MessageBox.Show(this, "清除地址后，新采集会从卡头覆盖旧记录。确认继续？",
                    "清除 TF 卡记录地址", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;
                bool cleared = false;
                bool acknowledged = await connection.WaitForStatusAsync(new byte[] { 0x0F, 0, 3, 0, 0, 0, 0, 1, 0, 0xF0 },
                    frame =>
                    {
                        if (frame[2] != 3) return false;
                        cleared = frame[17] == 0xC1 &&
                            frame[13] == 0 && frame[14] == 0 && frame[15] == 0 && frame[16] == 0;
                        return cleared || frame[17] == 0xC4;
                    }, version);
                if (!IsDisposed)
                    status.Text = acknowledged ? (cleared ? "TF 卡记录地址已清零" : "设备未能确认清零，请检查 TF 卡并重新查询地址") :
                        "未收到清零确认，请查询当前写入地址";
            }
            catch (Exception ex) { if (!IsDisposed) status.Text = ex.Message; }
            finally { SetSaving(false); }
        }
    }
}
