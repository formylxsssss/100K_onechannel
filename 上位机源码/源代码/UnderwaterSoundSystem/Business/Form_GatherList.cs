using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using DevComponents.DotNetBar.Charts;
using DevComponents.DotNetBar.Charts.Style;
using LJS.Class;
using DevComponents.DotNetBar;
using System.Windows.Forms.DataVisualization.Charting;
using System.Net.Sockets;
using System.Net;
using Common;
using System.IO;
using System.Globalization;
using System.Xml;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.IO.Ports;
using MathNet.Numerics.IntegralTransforms;
using MathNet.Numerics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using Steema.TeeChart.Styles;
using System.Diagnostics;
using System.Numerics;
using System.Collections.Concurrent;

namespace LJS.Business
{
    public partial class Form_GatherList : Office2007Form
    {
        private readonly AcquisitionSettings settings;
        private readonly System.Windows.Forms.Timer liveHealthTimer;
        public bool IsSavingSettings => settings.IsSaving;

        public Form_GatherList()
        {
            InitializeComponent();
            groupPanel1.ClientSizeChanged += ResizeLiveLog;
            ResizeLiveLog(this, EventArgs.Empty);
            waveformUpperLine = new FastLine(TChart_时域波形.Chart)
            {
                Color = fastLine1.Color,
                DrawAllPoints = true,
                ShowInLegend = false
            };
            TChart_时域波形.BeforeDrawSeries += DrawWaveformBand;
            TChart_时域波形.Resize += (sender, args) =>
                Volatile.Write(ref _waveformBucketLimit, Math.Max(300, Math.Min(2000, TChart_时域波形.ClientSize.Width)));
            settings = new AcquisitionSettings(false) { Dock = DockStyle.Top, Height = 145 };
            _onlineFilePeriodTicks = settings.OnlineFilePeriod.Ticks;
            settings.WaveformDisplayChanged += ChangeWaveformDisplay;
            panel3.Controls.Add(settings);
            panel3.Controls.SetChildIndex(settings, panel3.Controls.GetChildIndex(panel_Main));
            liveHealthTimer = new System.Windows.Forms.Timer(components) { Interval = 200 };
            liveHealthTimer.Tick += UpdateLiveHealth;
            Disposed += (sender, args) => CompleteLiveFrameQueue();
            settings.LocalSettingsSaved += ApplyLocalPreviewSettings;
            settings.StartCaptureRequested += () =>
            {
                var connection = DeviceConnectionManager.Instance;
                long now = DateTime.UtcNow.Ticks;
                if (connection.IsConnected && connection.IsDataReceiver(this) && (_startingCapture ||
                    (_captureRequested && now - Interlocked.Read(ref _lastValidFrameTicks) < TimeSpan.TicksPerSecond) ||
                    now - _startSentTicks < StartGraceTicks))
                {
                    labelState.Text = now - Interlocked.Read(ref _lastValidFrameTicks) < TimeSpan.TicksPerSecond
                        ? "实时采集正在运行" : "正在启动实时采集";
                    return;
                }
                if (!connection.IsConnected)
                {
                    labelState.Text = "请先连接设备，再开始采集";
                    return;
                }
                _captureRequested = true;
                ActivateLiveReceiver();
            };
            settings.StopCaptureRequested += () =>
            {
                if (!_captureRequested)
                {
                    labelState.Text = "实时采集已停止";
                    return;
                }
                _captureRequested = false;
                StopLiveReceiver();
            };
            settings.PauseCaptureForSettings += () =>
            {
                PauseLiveCapture();
                settings.UpdateLiveIndicator("实时采集已暂停，正在等待设备确认", false);
            };
            LoadAvailablePorts();
            VisibleChanged += Form_GatherList_VisibleChanged;
        }

        private void ResizeLiveLog(object sender, EventArgs e)
        {
            groupPanel4.Height = Math.Max(0, groupPanel1.DisplayRectangle.Bottom - groupPanel4.Top - 5);
        }

        internal void AttachWindowDrag(LJS.Mains.Form_Main main)
        {
            main.EnableWindowDrag(panel_Main);
            main.EnableWindowDrag(lbl_Title);
        }

        private void Form_GatherList_Load(object sender, EventArgs e)
        {
            string sql1 = "SELECT ip ,port ,switch ,rangey FROM bs_settings1";
            DataTable dt1 = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql1).Tables[0];

            if (dt1.Rows.Count == 1)
            {
                this.txt服务器IP.Text = dt1.Rows[0]["ip"].ToString();
                this.txt端口.Text = dt1.Rows[0]["port"].ToString();
                this.txt时间.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff");
               
                Range = Convert.ToDouble(dt1.Rows[0]["rangey"].ToString());

               
                    if (dt1.Rows[0]["switch"].ToString() == "关闭")
                    {
                        ucSignalLamp1.LampColor = new Color[] { Color.FromArgb(128, 128, 128) };
                    }
                    else
                    {
                        try
                        {
                            IPAddress ip = IPAddress.Parse(this.txt服务器IP.Text);
                            DeviceConnectionManager.Instance.EnsureStarted(
                                ip,
                                Convert.ToInt32(txt端口.Text.Trim()));
                            _pageLoaded = true;
                            txt输出文本.AppendText(DateTime.Now + "使用全局设备连接！" + "\r\n");
                        }
                        catch
                        {
                            txt输出文本.AppendText("启动设备连接失败！\r\n");
                        }
                    }
                }
            

            string sql2 = "SELECT * FROM bs_settings2";
            DataTable dt2 = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql2).Tables[0];

            this.txt采样率.Text = _currentSamplingRate;
            this.txt增益倍数.Text = _currentGainMultiplier;
            this.txt存储路径.Text = dt2.Rows[0]["files"].ToString();
            _storagePath = this.txt存储路径.Text;
            SetAlarmLimits(dt2.Rows[0]["xiaxian"], dt2.Rows[0]["shangxian"]);

            InitTeechart();
            liveHealthTimer.Start();
            if (_pageLoaded)
            {
                SubscribeSharedConnection();
                ActivateLiveReceiver();
            }
        }

        private int dataCount = 3600;
        private int iMaximumValue2 = 25000;
        private SerialPort serialPort;
        private readonly object locker = new object();
        double Range = 2;
        private long _bytesThisSecond = 0;
        private int _frameThisSecond = 0;
        private DateTime _lastTime = DateTime.Now;
        private readonly object _logLock = new object();
        private string _logDir = @"D:\Gather\Logs";
        private const int LiveFrameSize = 14430;
        private const int LiveHeaderSize = 4;
        private const int LiveSampleCount = 3600;
        private const int LiveSampleSize = 4;
        private const int DeviceStatusSize = 22;
        private static readonly long WaveformRefreshInterval = Stopwatch.Frequency / 10;
        private const int WaveformWindowSeconds = 2;
        private const int MaxRawWaveformWindowMilliseconds = 20;
        private const int AdaptiveFallbackMilliseconds = 10;
        private const int AdaptiveAnalysisMilliseconds = 300;
        private const int TransientWindowMilliseconds = 20;
        private const int TransientPrePeakMilliseconds = 5;
        private static readonly double[] AdaptiveWindowsMilliseconds = { 0.5, 1, 2, 5, 10, 20, 50, 100, 200, 250 };
        private int _waveformWindowMilliseconds = AcquisitionSettings.AdaptiveWaveformWindow;
        private int _waveformBucketLimit = 1000;
        private float[] _adaptiveWaveformSamples = Array.Empty<float>();
        private double _displayedWaveformWindow;
        private bool _displayedWaveformAdaptive;
        private bool _displayedWaveformEnvelope;
        private bool _displayedWaveformTransient;
        private readonly FastLine waveformUpperLine;
        private double[] waveformX = Array.Empty<double>();
        private double[] waveformY = Array.Empty<double>();
        private double[] waveformUpperY = Array.Empty<double>();
        private PointF[] waveformBand = Array.Empty<PointF>();
        internal const float FullScaleVolts = 10f;
        private const int MaxPendingLiveFiles = 256;
        private const long StartGraceTicks = 2 * TimeSpan.TicksPerSecond;
        private readonly List<byte> _liveReceiveBuffer = new List<byte>(LiveFrameSize * 2);
        private readonly object _liveReceiveLock = new object();
        private readonly object _spectrumLock = new object();
        private readonly object _waveformHistoryLock = new object();
        private float[] _waveformHistory;
        private int _waveformHistoryRate;
        private int _waveformHistoryWriteIndex;
        private int _waveformHistoryCount;
        private int _waveformDrawPending;
        private float[] _latestSpectrumData;
        private float[] _displayedSpectrumData;
        private int _latestSpectrumRate;
        private bool _spectrumComputing;
        private int _spectrumAxisRate;
        private int _waveformSession;
        private long _lastWaveformUpdate;
        private string _currentSamplingRate = "128K";
        private string _currentGainMultiplier = "0dB";
        private volatile string _storagePath = "";
        private long _onlineFilePeriodTicks;
        private bool _pageLoaded;
        private bool _captureRequested = true;
        private bool _openingDefaultsPending = true;
        private bool _startingCapture;
        private bool _startPending;
        private bool _sharedEventsSubscribed;
        private static readonly object LiveWriterGate = new object();
        private static Task previousLiveWriter = Task.CompletedTask;
        private readonly object _sharedFrameProcessorLock = new object();
        private BlockingCollection<ReceivedLiveFrame> _sharedFrameQueue;
        private Task _sharedFrameProcessingTask;
        private long _lastValidFrameTicks;
        private long _startSentTicks;
        private long _lastAmplitudeAlarmTicks;
        private long _lastBacklogTicks;
        private long _failedLiveFiles;
        private int _rateLogPending;
        private string _amplitudeAlarm;
        private volatile float _alarmLow = -FullScaleVolts;
        private volatile float _alarmHigh = FullScaleVolts;

        private sealed class ReceivedLiveFrame
        {
            public byte[] Bytes;
            public DateTime ReceivedAt;
            public int Session;
            public string StoragePath;
            public TimeSpan FilePeriod;
        }

        private sealed class LiveFileFrame
        {
            public string Root;
            public string Station;
            public string Rate;
            public string Gain;
            public DateTime Timestamp;
            public DatSamples Samples;
            public int SamplingRate;
            public TimeSpan FilePeriod;
            public int Session;
        }

        private void SubscribeSharedConnection()
        {
            if (_sharedEventsSubscribed) return;
            DeviceConnectionManager.Instance.ConnectionChanged += SharedConnectionChanged;
            DeviceConnectionManager.Instance.StatusFrameReceived += ProcessDeviceStatus;
            DeviceConnectionManager.Instance.OnlineCaptureStopped += OnOnlineCaptureStopped;
            _sharedEventsSubscribed = true;
            SharedConnectionChanged(
                DeviceConnectionManager.Instance.IsConnected,
                DeviceConnectionManager.Instance.RemoteEndPoint);
            byte[] lastStatus = DeviceConnectionManager.Instance.LastStatusFrame;
            if (lastStatus != null) ProcessDeviceStatus(lastStatus);
        }

        private void UnsubscribeSharedConnection()
        {
            if (!_sharedEventsSubscribed) return;
            DeviceConnectionManager.Instance.ConnectionChanged -= SharedConnectionChanged;
            DeviceConnectionManager.Instance.StatusFrameReceived -= ProcessDeviceStatus;
            DeviceConnectionManager.Instance.OnlineCaptureStopped -= OnOnlineCaptureStopped;
            _sharedEventsSubscribed = false;
        }

        private void StartSharedFrameProcessor()
        {
            lock (_sharedFrameProcessorLock)
            {
                if (_sharedFrameQueue != null && !_sharedFrameQueue.IsAddingCompleted &&
                    _sharedFrameProcessingTask != null && !_sharedFrameProcessingTask.IsCompleted)
                    return;

                var queue = new BlockingCollection<ReceivedLiveFrame>(32);
                var fileQueue = new BlockingCollection<LiveFileFrame>(MaxPendingLiveFiles);
                _sharedFrameQueue = queue;
                _sharedFrameProcessingTask = Task.Run(() =>
                {
                    try
                    {
                        foreach (ReceivedLiveFrame frame in queue.GetConsumingEnumerable())
                            ProcessLiveFrame(frame, fileQueue);
                    }
                    finally { fileQueue.CompleteAdding(); }
                });
                StartLiveWriter(fileQueue);
            }
        }

        private void StartLiveWriter(BlockingCollection<LiveFileFrame> queue)
        {
            lock (LiveWriterGate)
            {
                Task predecessor = previousLiveWriter;
                var finished = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                previousLiveWriter = finished.Task;
                // Finish writing the preceding capture before starting the next writer.
                new Thread(() =>
                {
                    try
                    {
                        predecessor.GetAwaiter().GetResult();
                        SaveLiveFiles(queue);
                    }
                    finally { finished.TrySetResult(true); }
                }) { Name = "实时 DAT 写盘" }.Start();
            }
        }

        private void ActivateLiveReceiver()
        {
            if (!_pageLoaded || !_captureRequested) return;
            StartSharedFrameProcessor();
            if (!DeviceConnectionManager.Instance.SetDataReceiver(this, ReceiveSharedLiveBytes, frameLiveData: true))
                return;
            lock (_liveReceiveLock)
                _liveReceiveBuffer.Clear();
            ResetWaveformHistory();
            Interlocked.Exchange(ref _lastAmplitudeAlarmTicks, 0);
            dataHandleTimer.Start();

            _startPending = true;
            TryStartCapture();
        }

        private async void TryStartCapture()
        {
            var connection = DeviceConnectionManager.Instance;
            if (!_startPending || _startingCapture || !Visible || !_captureRequested || !connection.IsDataReceiver(this))
                return;
            int version = connection.ConnectionVersion;
            byte[] frame = connection.LastStatusFrame;
            if (!connection.IsConnected || frame == null)
            {
                labelState.Text = "等待设备连接并上报参数";
                return;
            }
            if (frame[2] == TimeHistoryTransfer.StorageActiveMode)
            {
                _startPending = false;
                connection.ReleaseDataReceiver(this);
                CompleteLiveFrameQueue();
                labelState.Text = TimeHistoryTransfer.StopStorageMessage;
                return;
            }
            Func<bool> stillStarting = () => !IsDisposed && Visible && _captureRequested &&
                connection.IsDataReceiver(this) && connection.ConnectionVersion == version;
            _startingCapture = true;
            try
            {
                if (_openingDefaultsPending && !await settings.ApplyOpeningDefaults(frame, version, stillStarting))
                {
                    if (stillStarting())
                    {
                        labelState.Text = "默认参数设置失败，请点击开始采集重试";
                        _startPending = false;
                        connection.ReleaseDataReceiver(this);
                        CompleteLiveFrameQueue();
                    }
                    return;
                }
                if (!stillStarting()) return;
                byte[] startCommand = HexStringToByteArray("0F 01 01 00 00 00 00 00 00 F0");
                bool started = connection.Send(startCommand, expectedVersion: version);
                if (started)
                {
                    _openingDefaultsPending = false;
                    _startPending = false;
                    _startSentTicks = DateTime.UtcNow.Ticks;
                }
                labelState.Text = started ? "已发送启动命令" : "设备连接已断开";
            }
            catch (Exception ex)
            {
                if (stillStarting())
                {
                    labelState.Text = "启动采集失败：" + ex.Message;
                    _startPending = false;
                    connection.ReleaseDataReceiver(this);
                    CompleteLiveFrameQueue();
                }
            }
            finally
            {
                _startingCapture = false;
                if (!IsDisposed && connection.ConnectionVersion != version)
                    TryStartCapture();
            }
        }

        private void Form_GatherList_VisibleChanged(object sender, EventArgs e)
        {
            if (!_pageLoaded || !Visible || !_captureRequested) return;
            if (!DeviceConnectionManager.Instance.IsDataReceiver(this) || _sharedFrameQueue == null)
                ActivateLiveReceiver();
            else
                TryStartCapture();
        }

        private void OnOnlineCaptureStopped()
        {
            if (IsDisposed) return;
            PauseLiveCapture();
            labelState.Text = "实时采集已停止";
            settings.UpdateLiveIndicator("实时采集已停止", false);
        }

        private void PauseLiveCapture()
        {
            _captureRequested = false;
            _startPending = false;
            dataHandleTimer.Stop();
            DeviceConnectionManager.Instance.ReleaseDataReceiver(this);
            CompleteLiveFrameQueue();
            ResetWaveformHistory();
        }

        private void StopLiveReceiver()
        {
            _startPending = false;
            dataHandleTimer.Stop();
            var connection = DeviceConnectionManager.Instance;
            bool wasReceiving = connection.IsDataReceiver(this);
            connection.ReleaseDataReceiver(this);
            CompleteLiveFrameQueue();
            if (!wasReceiving) return;
            ResetWaveformHistory();
            if (connection.LastStatusFrame?[2] == TimeHistoryTransfer.StorageActiveMode)
            {
                if (Visible) labelState.Text = TimeHistoryTransfer.StopStorageMessage;
                return;
            }
            bool stopped = connection.Send(HexStringToByteArray("0F 01 02 00 00 00 00 00 00 F0"));
            if (Visible) labelState.Text = stopped ? "已发送停止命令" : "实时接收已停止，设备未连接";
        }

        private void ApplyLocalPreviewSettings()
        {
            var local = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text,
                "SELECT ip, port, rangey FROM bs_settings1").Tables[0].Rows[0];
            txt服务器IP.Text = local["ip"].ToString();
            txt端口.Text = local["port"].ToString();
            Range = Convert.ToDouble(local["rangey"]);
            if (!settings.IsWaveformVerticalAdaptive)
                SetWaveformVerticalAxis(-LiveVerticalLimit, LiveVerticalLimit);
            var capture = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text,
                "SELECT files, xiaxian, shangxian FROM bs_settings2").Tables[0].Rows[0];
            _storagePath = txt存储路径.Text = capture["files"].ToString();
            Interlocked.Exchange(ref _onlineFilePeriodTicks, settings.OnlineFilePeriod.Ticks);
            SetAlarmLimits(capture["xiaxian"], capture["shangxian"]);
            if (!_pageLoaded)
            {
                _pageLoaded = true;
                SubscribeSharedConnection();
                if (Visible) ActivateLiveReceiver();
            }
        }

        private void SharedConnectionChanged(bool connected, string endpoint)
        {
            var connection = DeviceConnectionManager.Instance;
            int version = connection.ConnectionVersion;
            SafeUi(() =>
            {
                if (IsDisposed || connection.ConnectionVersion != version) return;
                labelState.Text = connected ? "已连接" : "未连接";
                ucSignalLamp1.LampColor = connected
                    ? new Color[] { Color.Green }
                    : new Color[] { Color.FromArgb(128, 128, 128) };
                if (connected)
                    txt输出文本.AppendText(DateTime.Now + "--Client:" + endpoint + "连接成功！\r\n");
                else
                    CompleteLiveFrameQueue();
                if (connected && Visible && _captureRequested && connection.IsDataReceiver(this))
                {
                    StartSharedFrameProcessor();
                    lock (_liveReceiveLock)
                        _liveReceiveBuffer.Clear();
                    ResetWaveformHistory();
                    if (connection.ConnectionVersion == version)
                    {
                        _startPending = true;
                        TryStartCapture();
                    }
                }
            });
        }

        private void ReceiveSharedLiveBytes(byte[] data, int count)
        {
            var queue = _sharedFrameQueue;
            if (queue == null || queue.IsAddingCompleted)
                return;

            _bytesThisSecond += count;
            AppendReceivedBytes(data, count, queue, CancellationToken.None);

            DateTime now = DateTime.Now;
            if ((now - _lastTime).TotalMilliseconds >= 1000)
            {
                string message = $"[数据源速率] {_bytesThisSecond / 1024.0:F1} KB/s | {_frameThisSecond:F1} 帧/s";
                if (Interlocked.CompareExchange(ref _rateLogPending, 1, 0) == 0)
                {
                    _ = Task.Run(() =>
                    {
                        try { Log(message); }
                        finally { Interlocked.Exchange(ref _rateLogPending, 0); }
                    });
                }
                _bytesThisSecond = 0;
                _frameThisSecond = 0;
                _lastTime = now;
            }
        }

        private void SetAlarmLimits(object low, object high)
        {
            if (float.TryParse(Convert.ToString(low), out float lower) &&
                float.TryParse(Convert.ToString(high), out float upper) &&
                lower >= -FullScaleVolts && upper <= FullScaleVolts && lower < upper)
            {
                _alarmLow = lower;
                _alarmHigh = upper;
            }
        }

        private void UpdateLiveHealth(object sender, EventArgs e)
        {
            if (!Visible) return;
            var connection = DeviceConnectionManager.Instance;
            long now = DateTime.UtcNow.Ticks;
            long lastFrame = Interlocked.Read(ref _lastValidFrameTicks);
            string message;
            bool warning = false;
            if (IsSavingSettings)
                message = "正在确认停采并保存设置";
            else if (!_captureRequested || !connection.IsDataReceiver(this))
                message = "实时采集已停止";
            else if (!connection.IsConnected || _startPending)
                message = "等待设备连接并上报参数";
            else if (now - Math.Max(_startSentTicks, lastFrame) > 3 * TimeSpan.TicksPerSecond)
            {
                message = "超过 3 秒未收到有效实时帧";
                warning = true;
            }
            else if (lastFrame == 0)
                message = "等待首帧实时数据";
            else if (now - Interlocked.Read(ref _lastAmplitudeAlarmTicks) <= 2 * TimeSpan.TicksPerSecond)
            {
                message = Volatile.Read(ref _amplitudeAlarm);
                warning = true;
            }
            else
                message = "实时采集";

            if (now - Interlocked.Read(ref _lastBacklogTicks) <= 3 * TimeSpan.TicksPerSecond)
            {
                message += " | 写盘队列积压，请检查保存磁盘";
                warning = true;
            }
            long failed = Interlocked.Read(ref _failedLiveFiles);
            if (failed > 0)
            {
                message += " | DAT 写入失败 " + failed + " 帧";
                warning = true;
            }
            settings.UpdateLiveIndicator(message, warning);
        }

        private void SaveLiveFiles(BlockingCollection<LiveFileFrame> queue)
        {
            DateTime lastErrorLog = DateTime.MinValue;
            var writer = new LiveDatWriter();
            foreach (LiveFileFrame frame in queue.GetConsumingEnumerable())
            {
                try
                {
                    writer.Write(frame.Root, frame.Timestamp, frame.Station, frame.Rate, frame.Gain,
                        frame.Samples, frame.SamplingRate, frame.FilePeriod, frame.Session);
                }
                catch (Exception ex)
                {
                    Interlocked.Increment(ref _failedLiveFiles);
                    if ((DateTime.UtcNow - lastErrorLog).TotalSeconds >= 5)
                    {
                        lastErrorLog = DateTime.UtcNow;
                        Log("实时 DAT 写入失败：" + ex.Message);
                    }
                }
            }
            try { writer.Dispose(); }
            catch (IOException ex) { Log("实时 DAT 关闭失败：" + ex.Message); }
        }
        public void InitTeechart()
        {
            this.TChart_时域波形.Panel.Color = Color.White;
            this.TChart_时域波形.Panel.Brush.Gradient.Visible = false;
            this.TChart_时域波形.Axes.Bottom.Automatic = false;
            this.TChart_时域波形.Axes.Bottom.AutomaticMaximum = false;
            this.TChart_时域波形.Axes.Bottom.AutomaticMinimum = false;
            this.TChart_时域波形.Axes.Bottom.Labels.DateTimeFormat = " ";
            this.TChart_时域波形.Axes.Bottom.Labels.Style = Steema.TeeChart.AxisLabelStyle.Value;
            this.TChart_时域波形.Axes.Bottom.Labels.ValueFormat = "0.###";
            this.TChart_时域波形.Axes.Bottom.TickOnLabelsOnly = false;
            ConfigureEmptyWaveformAxis(Volatile.Read(ref _waveformWindowMilliseconds));

            this.TChart_时域波形.Axes.Left.Automatic = false;
            this.TChart_时域波形.Axes.Left.AutomaticMaximum = false;
            this.TChart_时域波形.Axes.Left.AutomaticMinimum = false;
            this.TChart_时域波形.Axes.Left.Grid.Centered = false;
            this.TChart_时域波形.Axes.Left.Title.Text = "电压（V）";

            this.fastLine1.XValues.DateTime = false;
            this.fastLine1.XValues.DataMember = "X";
            this.fastLine1.ShowInLegend = false;
            this.fastLine1.YValues.DataMember = "Y";
            this.fastLine1.DrawAllPoints = true;
            this.fastLine1.Stairs = false;
            SetWaveformVerticalAxis(-LiveVerticalLimit, LiveVerticalLimit);

            chart2.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.Black;
            chart2.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.Black;
            chart2.ChartAreas[0].AxisX.LineColor = Color.Black;
            chart2.ChartAreas[0].AxisY.LineColor = Color.Black;
            chart2.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.Black;
            chart2.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.Black;
            chart2.ChartAreas[0].AxisX.MajorGrid.Enabled = true;
            chart2.ChartAreas[0].AxisY.MajorGrid.Enabled = true;
            chart2.ChartAreas[0].AxisY.LabelStyle.Enabled = true;

            chart2.Series.Clear();
            chart2.Series.Add("频谱图");
            chart2.Series["频谱图"].ChartType = SeriesChartType.FastLine;
            chart2.Series["频谱图"].BorderDashStyle = ChartDashStyle.Solid;
            chart2.Series["频谱图"].Color = System.Drawing.Color.FromArgb(47, 68, 215);
            chart2.ChartAreas[0].Area3DStyle.Enable3D = false;
            chart2.ChartAreas[0].BorderColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);
            chart2.ChartAreas[0].BorderDashStyle = ChartDashStyle.Solid;
            chart2.ChartAreas[0].BackColor = System.Drawing.Color.WhiteSmoke;
            chart2.ChartAreas[0].ShadowColor = System.Drawing.Color.Transparent;

            chart2.MouseWheel += chart2_MouseWheel;
        }

        private List<double> _Zdpins = new List<double>();
        const double minMagnitudeDb = -100;

        private void DataInit(string files, int fftint)
        {
            try
            {
                _Zdpins.Clear();
                double sum = 0;
                double minVal = double.MaxValue;
                double maxVal = double.MinValue;
                List<double> tempData = new List<double>();

                using (StreamReader reader = new StreamReader(files))
                {
                    string line;
                    int lineNumber = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        lineNumber++;
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        if (double.TryParse(line, out double value))
                        {
                            tempData.Add(value);
                            sum += value;
                            minVal = Math.Min(minVal, value);
                            maxVal = Math.Max(maxVal, value);
                        }
                    }
                }

                if (tempData.Count == 0) return;

                double mean = sum / tempData.Count;
                double sumOfSquares = tempData.Sum(v => Math.Pow(v - mean, 2));
                double rmsValue = Math.Sqrt(sumOfSquares / tempData.Count);
                double targetAmplitude = Math.Pow(10, -60 / 20);
                double scalingFactor = targetAmplitude / rmsValue;
                scalingFactor *= 1;

                foreach (double value in tempData)
                {
                    _Zdpins.Add(value * scalingFactor);
                }
            }
            catch { }
        }

        private bool Is2Pow(int len)
        {
            return (len > 0) && ((len & (len - 1)) == 0);
        }

        private int Len2Pow(int len)
        {
            const int MAX_LENGTH = 1048576;
            for (int i = 1; i < 32; i++)
            {
                int power = 1 << i;
                if (power >= len)
                {
                    if (power > MAX_LENGTH) return 0;
                    return power;
                }
            }
            return 0;
        }
        private void Log(string msg)
        {
            try
            {
                string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff");
                string line = $"[{time}] {msg}\r\n";

                // ===== UI显示 =====
                SafeUi(() =>
                {
                    if (txt输出文本.TextLength > 30000)
                    {
                        txt输出文本.Select(0, 10000);
                        txt输出文本.SelectedText = "";
                    }
                    txt输出文本.AppendText(line);
                });

                // ===== 文件保存 =====
                lock (_logLock)
                {
                    if (!Directory.Exists(_logDir))
                        Directory.CreateDirectory(_logDir);

                    string file = Path.Combine(
                        _logDir,
                        DateTime.Now.ToString("yyyyMMdd") + ".log"
                    );

                    File.AppendAllText(file, line, Encoding.UTF8);
                }
            }
            catch
            {
                // 防止日志再炸程序
            }
        }

        private bool SafeUi(Action action)
        {
            try
            {
                if (IsDisposed || Disposing) return false;
                if (InvokeRequired)
                    BeginInvoke(action);
                else
                    action();
                return true;
            }
            catch
            {
                return false;
            }
        }
        private bool ArrayResize(int newlen, out string errinfo)
        {
            errinfo = "";
            try
            {
                double[] tmp = new double[_Zdpins.Count];
                for (int i = 0; i < tmp.Length; i++) tmp[i] = _Zdpins[i];

                _Zdpins = new List<double>(new double[newlen]);
                for (int i = 0; i < tmp.Length; i++) _Zdpins[i] = tmp[i];
                for (int i = tmp.Length; i < newlen; i++) _Zdpins[i] = 0.0d;

                return true;
            }
            catch (Exception ex)
            {
                errinfo = ex.ToString();
                return false;
            }
        }

        private void chart2_MouseWheel(object sender, MouseEventArgs e)
        {
            try
            {
                if (e.Delta < 0)
                {
                    DateTime xMin = DateTime.FromOADate(chart2.ChartAreas[0].AxisX.ScaleView.ViewMinimum);
                    DateTime xMax = DateTime.FromOADate(chart2.ChartAreas[0].AxisX.ScaleView.ViewMaximum);
                    TimeSpan range = xMax - xMin;
                    TimeSpan increment = TimeSpan.FromTicks(range.Ticks / 5);
                    DateTime newMin = xMin.Subtract(increment);
                    DateTime newMax = xMax.Add(increment);

                    if (newMin < DateTime.FromOADate(chart2.ChartAreas[0].AxisX.Minimum)) newMin = DateTime.FromOADate(chart2.ChartAreas[0].AxisX.Minimum);
                    if (newMax > DateTime.FromOADate(chart2.ChartAreas[0].AxisX.Maximum)) newMax = DateTime.FromOADate(chart2.ChartAreas[0].AxisX.Maximum);

                    if (newMin == DateTime.FromOADate(chart2.ChartAreas[0].AxisX.Minimum) &&
                        newMax == DateTime.FromOADate(chart2.ChartAreas[0].AxisX.Maximum))
                    {
                        chart2.ChartAreas[0].AxisX.ScaleView.ZoomReset();
                    }
                    else
                    {
                        chart2.ChartAreas[0].AxisX.ScaleView.Zoom(newMin.ToOADate(), newMax.ToOADate());
                    }
                }
                else if (e.Delta > 0)
                {
                    DateTime xMin = DateTime.FromOADate(chart2.ChartAreas[0].AxisX.ScaleView.ViewMinimum);
                    DateTime xMax = DateTime.FromOADate(chart2.ChartAreas[0].AxisX.ScaleView.ViewMaximum);
                    TimeSpan range = xMax - xMin;
                    DateTime posXStart = DateTime.FromOADate(chart2.ChartAreas[0].AxisX.PixelPositionToValue(e.Location.X)).AddTicks(-range.Ticks / 3);
                    DateTime posXFinish = DateTime.FromOADate(chart2.ChartAreas[0].AxisX.PixelPositionToValue(e.Location.X)).AddTicks(range.Ticks / 3);
                    chart2.ChartAreas[0].AxisX.ScaleView.Zoom(posXStart.ToOADate(), posXFinish.ToOADate());
                }
            }
            catch { }
        }

        private string ToSuperscript(int number)
        {
            var sb = new StringBuilder();
            foreach (char c in number.ToString())
            {
                switch (c)
                {
                    case '0': sb.Append('⁰'); break;
                    case '1': sb.Append('¹'); break;
                    case '2': sb.Append('²'); break;
                    case '3': sb.Append('³'); break;
                    case '4': sb.Append('⁴'); break;
                    case '5': sb.Append('⁵'); break;
                    case '6': sb.Append('⁶'); break;
                    case '7': sb.Append('⁷'); break;
                    case '8': sb.Append('⁸'); break;
                    case '9': sb.Append('⁹'); break;
                    case '-': sb.Append('⁻'); break;
                }
            }
            return sb.ToString();
        }

        private void SetupLogXAxis_ClampAxis(Chart chart, int minLabelExp, int maxLabelExp, bool useLogarithmic = false)
        {
            var area = chart.ChartAreas[0];
            var axis = area.AxisX;
            axis.CustomLabels.Clear();
            minLabelExp = Math.Max(minLabelExp, -6);
            maxLabelExp = Math.Min(maxLabelExp, 6);

            axis.MajorGrid.Enabled = true;
            axis.MajorGrid.LineColor = Color.LightGray;
            axis.MinorGrid.Enabled = false;
            axis.MajorTickMark.Enabled = true;
            axis.MinorTickMark.Enabled = false;
            axis.LabelStyle.Enabled = true;
            axis.LabelStyle.IsEndLabelVisible = true;
            axis.LabelStyle.Angle = -45;

            if (useLogarithmic)
            {
                axis.IsLogarithmic = true;
                axis.LogarithmBase = 10;
                double minVal = Math.Pow(10, minLabelExp);
                double maxVal = Math.Pow(10, maxLabelExp);
                axis.Minimum = Math.Max(minVal, double.Epsilon);
                axis.Maximum = maxVal;
                axis.Interval = 1;
                axis.IntervalType = DateTimeIntervalType.Number;
                axis.LabelStyle.Format = "0.#";

                foreach (var series in chart.Series)
                {
                    foreach (var pt in series.Points)
                    {
                        if (pt.XValue <= 0) pt.XValue = axis.Minimum;
                    }
                }
            }
            else
            {
                axis.IsLogarithmic = false;
                axis.Minimum = 0;
                axis.Maximum = Math.Pow(10, maxLabelExp);
                axis.Interval = 0;
                axis.IntervalType = DateTimeIntervalType.Auto;
                axis.LabelStyle.Format = "F0";

                var fixedLabels = Enumerable.Range(0, maxLabelExp + 1).Select(e => Math.Pow(10, e)).ToArray();
                double span = axis.Maximum - axis.Minimum;
                double delta = span * 0.02;

                foreach (var v in fixedLabels)
                {
                    double from, to;
                    if (v == 0)
                    {
                        double next = fixedLabels.Length > 1 ? fixedLabels[1] : span;
                        from = 0;
                        to = next * 0.5;
                    }
                    else
                    {
                        from = v - delta;
                        to = v + delta;
                    }
                    axis.CustomLabels.Add(new CustomLabel(from, to, v.ToString("F0"), 0, LabelMarkStyle.LineSideMark));
                }
            }
            area.RecalculateAxesScale();
            chart.Invalidate();
        }

        private void ApplyYAxisLimit(double yMin, double yMax)
        {
            var area = chart2.ChartAreas[0];
            area.AxisY.Minimum = yMin;
            area.AxisY.Maximum = yMax;
            chart2.Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        
        }

        private void Repaint(int minX, int maxX, double offset)
        {
            try
            {
                if (_Zdpins == null || _Zdpins.Count == 0) return;

                int dataLength = _Zdpins.Count;
                if (!Is2Pow(dataLength))
                {
                    int newLength = Len2Pow(dataLength);
                    if (newLength <= 0) return;
                    string errinfo1;
                    if (!ArrayResize(newLength, out errinfo1)) return;
                }

                double[] fdataarray = _Zdpins.ToArray();
                Class.MyFFT myfft = new Class.MyFFT(fdataarray, 100000);

                if (!myfft.DataRule(out string errinfo) || !myfft.DataFFT(out errinfo)) return;

                var series = chart2.Series["频谱图"];
                series.Points.Clear();
                series.BorderWidth = 2;

                double[] yValues = new double[myfft.YValue.Length];
                for (int i = 0; i < myfft.YValue.Length; i++)
                {
                    yValues[i] = myfft.YValue[i] - offset;
                    if (double.IsNaN(yValues[i]) || double.IsInfinity(yValues[i]))
                        yValues[i] = -150;
                }

                for (int i = 0; i < myfft.XValue.Length; i++)
                {
                    double x = myfft.XValue[i];
                    double y = yValues[i];
                    y = Math.Max(y, -150);
                    y = Math.Min(y, -50);
                    series.Points.AddXY(x, y);
                }

                chart2.ChartAreas[0].AxisY.Minimum = minY;
                chart2.ChartAreas[0].AxisY.Maximum = maxY;

                SetupLogXAxis_ClampAxis(chart2, minX, maxX, useLogarithmic: true);
                chart2.Update();
            }
            catch { }
        }

        private void LoadAvailablePorts()
        {
            if (serialPort == null || !serialPort.IsOpen)
            {
                try
                {
                    serialPort = new SerialPort("COM4", 9600, Parity.None, 8, StopBits.One);
                    serialPort.DataReceived += SerialPort_DataReceived;
                    serialPort.Open();
                    this.lblGPS.Text = "已读取GPS设备";
                    this.lblGPS.ForeColor = Color.Red;
                }
                catch
                {
                    timer1.Enabled = true;
                    this.lblGPS.Text = "未读取GPS设备";
                }
            }
            else
            {
                serialPort.Close();
                this.lblGPS.Text = "未读取GPS设备";
            }
        }

        private static DateTime ConvertGNZDAtoLocalTime(string gnzda)
        {
            try
            {
                string[] parts = gnzda.Split(',');
                string utcTimeStr = parts[1].Trim();
                int day = int.Parse(parts[2].Trim());
                int month = int.Parse(parts[3].Trim());
                int year = int.Parse(parts[4].Trim());
                int milliseconds = int.Parse(utcTimeStr.Substring(7, 3));

                DateTime utcDateTime = new DateTime(
                    year, month, day,
                    int.Parse(utcTimeStr.Substring(0, 2)),
                    int.Parse(utcTimeStr.Substring(2, 2)),
                    int.Parse(utcTimeStr.Substring(4, 2)),
                    milliseconds,
                    DateTimeKind.Utc);

                return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, TimeZoneInfo.FindSystemTimeZoneById("China Standard Time"));
            }
            catch
            {
                return DateTime.Now;
            }
        }

        public static float[] ResampleLinear(float[] inputSamples, int originalSampleRate, int newSampleRate)
        {
            if (originalSampleRate == newSampleRate) return inputSamples;
            List<float> outputSamples = new List<float>();
            double index = 0;
            while ((int)index < inputSamples.Length - 1)
            {
                int sampleIndex = (int)index;
                float sample1 = inputSamples[sampleIndex];
                float sample2 = inputSamples[sampleIndex + 1];
                float interpolatedSample = (float)((float)sample1 + (float)(sample2 - sample1) * (index - sampleIndex));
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

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            string data = sp.ReadExisting();
            string gnzdaLine = data.Split('\n').FirstOrDefault(line => line.StartsWith("$GNZDA"));
            if (gnzdaLine != null)
            {
                DateTime localTime = ConvertGNZDAtoLocalTime(gnzdaLine);
                SafeUi(() => this.txt时间.Text = localTime.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            if (IsSavingSettings) return;
            LJS.Mains.Form_Main mainForm = Owner as LJS.Mains.Form_Main;
            if (mainForm == null)
                mainForm = Application.OpenForms.OfType<LJS.Mains.Form_Main>().FirstOrDefault();
            if (mainForm != null && mainForm.CloseHostedForm(this))
                return;

            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            FinishLiveCapture();
            if (serialPort != null && serialPort.IsOpen)
                serialPort.Close();
            base.OnFormClosed(e);
        }

        internal void FinishLiveCapture()
        {
            if (IsDisposed) return;
            _captureRequested = false;
            StopLiveReceiver();
            UnsubscribeSharedConnection();
            liveHealthTimer.Stop();
            CompleteLiveFrameQueue();
        }

        private void CompleteLiveFrameQueue()
        {
            BlockingCollection<ReceivedLiveFrame> queue;
            lock (_sharedFrameProcessorLock)
            {
                queue = _sharedFrameQueue;
                _sharedFrameQueue = null;
            }
            if (queue != null)
                Task.Run(() => queue.CompleteAdding());
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (myVariable.Text == "*")
            {
                myVariable.Text = ".";
            }
            this.txt时间.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff");
        }

        private void btn_SetFind_Click(object sender, EventArgs e)
        {
            
            InitTeechart();
        }

        private void AppendReceivedBytes(
            byte[] data,
            int count,
            BlockingCollection<ReceivedLiveFrame> frameQueue,
            CancellationToken cancellationToken)
        {
            var completedFrames = new List<ReceivedLiveFrame>();
            List<byte[]> statusFrames = new List<byte[]>();

            lock (_liveReceiveLock)
            {
                for (int i = 0; i < count; i++)
                    _liveReceiveBuffer.Add(data[i]);

                while (true)
                {
                    if (_liveReceiveBuffer.Count > 0 && _liveReceiveBuffer[0] == 0x0F)
                    {
                        if (_liveReceiveBuffer.Count < DeviceStatusSize)
                            break;

                        if (_liveReceiveBuffer[DeviceStatusSize - 1] == 0xF0 &&
                            _liveReceiveBuffer[5] == 0x53 &&
                            _liveReceiveBuffer[6] == 0x54 &&
                            _liveReceiveBuffer[7] == 0x41)
                        {
                            statusFrames.Add(_liveReceiveBuffer.GetRange(0, DeviceStatusSize).ToArray());
                            _liveReceiveBuffer.RemoveRange(0, DeviceStatusSize);
                            continue;
                        }
                    }

                    int headerIndex = FindLiveHeaderIndex(_liveReceiveBuffer);
                    if (headerIndex < 0)
                    {
                        int keepCount = Math.Min(LiveHeaderSize - 1, _liveReceiveBuffer.Count);
                        if (_liveReceiveBuffer.Count > keepCount)
                            _liveReceiveBuffer.RemoveRange(0, _liveReceiveBuffer.Count - keepCount);
                        break;
                    }

                    if (headerIndex > 0)
                    {
                        _liveReceiveBuffer.RemoveRange(0, headerIndex);
                        continue;
                    }

                    if (_liveReceiveBuffer.Count < LiveFrameSize)
                        break;

                    if (!IsValidLiveFrame(_liveReceiveBuffer))
                    {
                        // A marker-like byte pattern may occur inside ADC payload.
                        // Reject it using the fixed metadata fields and continue resyncing.
                        _liveReceiveBuffer.RemoveAt(0);
                        continue;
                    }

                    completedFrames.Add(new ReceivedLiveFrame
                    {
                        Bytes = _liveReceiveBuffer.GetRange(0, LiveFrameSize).ToArray(),
                        ReceivedAt = DateTime.Now,
                        Session = Volatile.Read(ref _waveformSession),
                        StoragePath = _storagePath,
                        FilePeriod = TimeSpan.FromTicks(Interlocked.Read(ref _onlineFilePeriodTicks))
                    });
                    _liveReceiveBuffer.RemoveRange(0, LiveFrameSize);
                }
            }

            foreach (byte[] status in statusFrames)
                ProcessDeviceStatus(status);

            foreach (ReceivedLiveFrame frame in completedFrames)
            {
                Interlocked.Exchange(ref _lastValidFrameTicks, DateTime.UtcNow.Ticks);
                try { frameQueue.Add(frame, cancellationToken); }
                catch (InvalidOperationException) when (frameQueue.IsAddingCompleted) { break; }
                _frameThisSecond++;
            }
        }

        private static int FindLiveHeaderIndex(List<byte> buffer)
        {
            for (int i = 0; i <= buffer.Count - LiveHeaderSize; i++)
            {
                if (buffer[i] == 0xFF && buffer[i + 1] == 0xEE &&
                    buffer[i + 2] == 0xEE && buffer[i + 3] == 0xFF)
                    return i;
            }
            return -1;
        }

        private static bool IsValidLiveFrame(List<byte> buffer)
        {
            return buffer.Count >= LiveFrameSize &&
                   buffer[0] == 0xFF && buffer[1] == 0xEE &&
                   buffer[2] == 0xEE && buffer[3] == 0xFF &&
                   buffer[14407] <= 3 && buffer[14408] <= 3;
        }

        private void ProcessDeviceStatus(byte[] status)
        {
            if (status == null || status.Length != DeviceStatusSize) return;

            string samplingRate;
            int rawRate;
            int nominalRate;
            if (TryGetSamplingRate(status[3], out samplingRate, out rawRate, out nominalRate))
                _currentSamplingRate = samplingRate;

            _currentGainMultiplier = GetGainMultiplier(status[4]);

            SafeUi(() =>
            {
                txt采样率.Text = _currentSamplingRate;
                txt增益倍数.Text = _currentGainMultiplier;
                if (status[2] == TimeHistoryTransfer.StorageActiveMode)
                {
                    labelState.Text = TimeHistoryTransfer.StopStorageMessage;
                }
                else if (status[2] == 0x02)
                {
                    ucSignalLamp1.LampColor = new Color[] { Color.FromArgb(128, 128, 128) };
                    labelState.Text = "采集已停止";
                }
                if (_startPending) TryStartCapture();
            });
        }

        private static bool TryGetSamplingRate(byte rateCode, out string name, out int rawRate, out int nominalRate)
        {
            // AD7768 native rates with a 32.768 MHz MCLK in median mode.
            switch (rateCode)
            {
                case 0:
                    name = "128K"; rawRate = 128000; nominalRate = 128000; return true;
                case 1:
                    name = "64K"; rawRate = 64000; nominalRate = 64000; return true;
                case 2:
                    name = "32K"; rawRate = 32000; nominalRate = 32000; return true;
                case 3:
                    name = "16K"; rawRate = 16000; nominalRate = 16000; return true;
                default:
                    name = "64K"; rawRate = 64000; nominalRate = 64000; return false;
            }
        }

        private static string GetGainMultiplier(byte gainCode)
        {
            switch (gainCode)
            {
                case 0: return "0dB";
                case 1: return "10dB";
                case 2: return "20dB";
                case 3: return "30dB";
                default: return "未知";
            }
        }

        private void ProcessLiveFrame(ReceivedLiveFrame received, BlockingCollection<LiveFileFrame> fileQueue)
        {
            try
            {
                byte[] frame = received.Bytes;
                if (frame == null || frame.Length != LiveFrameSize ||
                    frame[0] != 0xFF || frame[1] != 0xEE ||
                    frame[2] != 0xEE || frame[3] != 0xFF)
                    return;

                var capturedSamples = new DatSamples(frame, LiveHeaderSize + 1, LiveSampleSize, LiveSampleCount);
                float[] rawSamples = new float[LiveSampleCount];
                float minimum = float.PositiveInfinity;
                float maximum = float.NegativeInfinity;
                bool saturated = false;
                for (int sample = 0; sample < LiveSampleCount; sample++)
                {
                    int offset = LiveHeaderSize + sample * LiveSampleSize;
                    saturated |= (frame[offset] & 0x08) != 0;
                    float volts = (float)capturedSamples.ReadVoltage(sample);
                    rawSamples[sample] = volts;
                    if (volts < minimum) minimum = volts;
                    if (volts > maximum) maximum = volts;
                }
                bool currentSession = received.Session == Volatile.Read(ref _waveformSession);
                if (currentSession && (saturated || minimum <= _alarmLow || maximum >= _alarmHigh))
                {
                    Volatile.Write(ref _amplitudeAlarm, saturated ? "超幅报警（ADC 饱和）" : "超幅报警");
                    Interlocked.Exchange(ref _lastAmplitudeAlarmTicks, DateTime.UtcNow.Ticks);
                }

                string samplingRate;
                int rawRate;
                int nominalRate;
                if (!TryGetSamplingRate(frame[14407], out samplingRate, out rawRate, out nominalRate))
                {
                    byte fallbackRate = _currentSamplingRate == "128K" ? (byte)0 :
                                        _currentSamplingRate == "32K" ? (byte)2 :
                                        _currentSamplingRate == "16K" ? (byte)3 : (byte)1;
                    TryGetSamplingRate(fallbackRate, out samplingRate, out rawRate, out nominalRate);
                }

                string gainMultiplier = GetGainMultiplier(frame[14408]);
                _currentSamplingRate = samplingRate;
                _currentGainMultiplier = gainMultiplier;
                float[] resampledAudio = ResampleLinear(rawSamples, rawRate, nominalRate);


                if (currentSession)
                {
                    lock (_spectrumLock)
                    {
                        if (received.Session == Volatile.Read(ref _waveformSession))
                        {
                            _latestSpectrumData = resampledAudio;
                            _latestSpectrumRate = nominalRate;
                        }
                    }
                    AppendWaveformHistory(resampledAudio, nominalRate, received.Session);
                }

                long now = Stopwatch.GetTimestamp();
                long lastUpdate = Interlocked.Read(ref _lastWaveformUpdate);
                if (currentSession && (lastUpdate == 0 || now - lastUpdate >= WaveformRefreshInterval) &&
                    Interlocked.CompareExchange(ref _waveformDrawPending, 1, 0) == 0)
                {
                    Interlocked.Exchange(ref _lastWaveformUpdate, now);
                    bool queued = false;
                    try
                    {
                        int windowMilliseconds = Volatile.Read(ref _waveformWindowMilliseconds);
                        WaveformSnapshot waveform = SnapshotWaveformHistory(windowMilliseconds);
                        if (waveform != null && IsHandleCreated)
                            queued = SafeUi(() =>
                            {
                                try
                                {
                                    if (Visible && _captureRequested && received.Session == Volatile.Read(ref _waveformSession) &&
                                        windowMilliseconds == Volatile.Read(ref _waveformWindowMilliseconds))
                                        DrawLiveWaveform(waveform);
                                }
                                finally
                                {
                                    Interlocked.Exchange(ref _waveformDrawPending, 0);
                                }
                            });
                    }
                    finally
                    {
                        if (!queued) Interlocked.Exchange(ref _waveformDrawPending, 0);
                    }
                }

                string path = received.StoragePath;
                if (!string.IsNullOrWhiteSpace(path))
                {
                    var file = new LiveFileFrame
                    {
                        Root = path, Station = AcquisitionFileName.Station(frame[14406]),
                        Rate = samplingRate, Gain = gainMultiplier, Timestamp = received.ReceivedAt,
                        Samples = capturedSamples, SamplingRate = rawRate,
                        FilePeriod = received.FilePeriod, Session = received.Session
                    };
                    if (!fileQueue.TryAdd(file))
                    {
                        Interlocked.Exchange(ref _lastBacklogTicks, DateTime.UtcNow.Ticks);
                        fileQueue.Add(file);
                    }
                }
            }
            catch (Exception ex)
            {
                Log("实时帧解析或保存异常：" + ex.Message);
            }
        }

        private void ResetWaveformHistory()
        {
            Interlocked.Increment(ref _waveformSession);
            Interlocked.Exchange(ref _lastValidFrameTicks, 0);
            _startSentTicks = 0;
            lock (_spectrumLock)
            {
                _latestSpectrumData = null;
                _latestSpectrumRate = 0;
            }
            lock (_waveformHistoryLock)
            {
                _waveformHistory = null;
                _waveformHistoryRate = 0;
                _waveformHistoryWriteIndex = 0;
                _waveformHistoryCount = 0;
            }
            Interlocked.Exchange(ref _lastWaveformUpdate, 0);
        }

        private void AppendWaveformHistory(float[] samples, int samplingRate, int session)
        {
            if (samples == null || samples.Length == 0 || samplingRate <= 0) return;

            lock (_waveformHistoryLock)
            {
                if (session != Volatile.Read(ref _waveformSession)) return;
                int capacity = checked(samplingRate * WaveformWindowSeconds);
                if (_waveformHistory == null || _waveformHistory.Length != capacity ||
                    _waveformHistoryRate != samplingRate)
                {
                    _waveformHistory = new float[capacity];
                    _waveformHistoryRate = samplingRate;
                    _waveformHistoryWriteIndex = 0;
                    _waveformHistoryCount = 0;
                }

                int firstPart = Math.Min(samples.Length, capacity - _waveformHistoryWriteIndex);
                Array.Copy(samples, 0, _waveformHistory, _waveformHistoryWriteIndex, firstPart);
                Array.Copy(samples, firstPart, _waveformHistory, 0, samples.Length - firstPart);
                _waveformHistoryWriteIndex = (_waveformHistoryWriteIndex + samples.Length) % capacity;
                _waveformHistoryCount = Math.Min(capacity, _waveformHistoryCount + samples.Length);
            }
        }

        private sealed class WaveformSnapshot
        {
            public int SamplingRate;
            public double WindowMilliseconds;
            public bool IsAdaptive;
            public bool IsTransient;
            public float[] Values;
            public float[] UpperValues;
            public int[] SampleOffsets;
        }

        private void ConfigureWaveformAxis(double windowMilliseconds, bool adaptive, bool envelope, bool transient = false)
        {
            if (windowMilliseconds == _displayedWaveformWindow && adaptive == _displayedWaveformAdaptive &&
                envelope == _displayedWaveformEnvelope && transient == _displayedWaveformTransient)
                return;

            var axis = TChart_时域波形.Axes.Bottom;
            axis.Increment = windowMilliseconds / (windowMilliseconds == 5 ? 5.0 : 10.0);
            axis.SetMinMax(0, windowMilliseconds);
            axis.Title.Text = transient ? "时间（ms，脉冲原始采样）" :
                adaptive ? "时间（ms，自适应）" :
                envelope ? "时间（ms，幅值包络）" : "时间（ms，原始采样波形）";
            _displayedWaveformWindow = windowMilliseconds;
            _displayedWaveformAdaptive = adaptive;
            _displayedWaveformEnvelope = envelope;
            _displayedWaveformTransient = transient;
        }

        private void ConfigureEmptyWaveformAxis(int windowMilliseconds)
        {
            bool adaptive = windowMilliseconds == AcquisitionSettings.AdaptiveWaveformWindow;
            ConfigureWaveformAxis(adaptive ? AdaptiveFallbackMilliseconds : windowMilliseconds,
                adaptive, windowMilliseconds > MaxRawWaveformWindowMilliseconds);
        }

        private void ChangeWaveformDisplay()
        {
            int windowMilliseconds = settings.WaveformWindowMilliseconds;
            Volatile.Write(ref _waveformWindowMilliseconds, windowMilliseconds);

            WaveformSnapshot waveform = SnapshotWaveformHistory(windowMilliseconds);
            if (waveform != null)
                DrawLiveWaveform(waveform);
            else
            {
                ConfigureEmptyWaveformAxis(windowMilliseconds);
                SetWaveformVerticalAxis(-LiveVerticalLimit, LiveVerticalLimit);
                fastLine1.Clear();
                waveformUpperLine.Clear();
            }
        }

        private WaveformSnapshot SnapshotWaveformHistory(int windowMilliseconds)
        {
            lock (_waveformHistoryLock)
            {
                int samplingRate = _waveformHistoryRate;
                if (_waveformHistoryCount == 0) return null;
                if (windowMilliseconds == AcquisitionSettings.AdaptiveWaveformWindow)
                    return SnapshotAdaptiveWaveform(samplingRate);

                int count = Math.Min(_waveformHistoryCount, samplingRate * windowMilliseconds / 1000);
                int oldestIndex = WaveformStartIndex(count);
                var snapshot = new WaveformSnapshot { SamplingRate = samplingRate, WindowMilliseconds = windowMilliseconds };
                if (windowMilliseconds <= MaxRawWaveformWindowMilliseconds)
                {
                    snapshot.Values = new float[count];
                    CopyWaveformTail(snapshot.Values, count);
                    return snapshot;
                }

                int bucketCount = Math.Min(count, Volatile.Read(ref _waveformBucketLimit));
                snapshot.Values = new float[bucketCount];
                snapshot.UpperValues = new float[bucketCount];
                snapshot.SampleOffsets = new int[bucketCount];
                int historyIndex = oldestIndex;
                int startOffset = 0;
                for (int bucket = 0; bucket < bucketCount; bucket++)
                {
                    int endOffset = count * (bucket + 1) / bucketCount;
                    float min = _waveformHistory[historyIndex];
                    float max = min;
                    for (int source = startOffset; source < endOffset; source++)
                    {
                        float value = _waveformHistory[historyIndex];
                        if (value < min) min = value;
                        if (value > max) max = value;
                        if (++historyIndex == _waveformHistory.Length) historyIndex = 0;
                    }
                    // Both extrema occupy the same interval of the rolling envelope.
                    snapshot.SampleOffsets[bucket] = (startOffset + endOffset - 1) / 2;
                    snapshot.Values[bucket] = min;
                    snapshot.UpperValues[bucket] = max;
                    startOffset = endOffset;
                }

                return snapshot;
            }
        }

        private int WaveformStartIndex(int count)
        {
            int start = _waveformHistoryWriteIndex - count;
            return start < 0 ? start + _waveformHistory.Length : start;
        }

        private void CopyWaveformTail(float[] destination, int count)
        {
            int start = WaveformStartIndex(count);
            int firstPart = Math.Min(count, _waveformHistory.Length - start);
            Array.Copy(_waveformHistory, start, destination, 0, firstPart);
            Array.Copy(_waveformHistory, 0, destination, firstPart, count - firstPart);
        }

        private WaveformSnapshot SnapshotAdaptiveWaveform(int samplingRate)
        {
            int analysisCapacity = samplingRate * AdaptiveAnalysisMilliseconds / 1000;
            int available = Math.Min(_waveformHistoryCount, analysisCapacity);
            if (_adaptiveWaveformSamples.Length != analysisCapacity)
                _adaptiveWaveformSamples = new float[analysisCapacity];
            CopyWaveformTail(_adaptiveWaveformSamples, available);

            double windowMilliseconds = AdaptiveFallbackMilliseconds;
            int end = available;
            bool transient = TryFindTransientPeak(_adaptiveWaveformSamples, available, out int peakIndex);
            if (transient)
            {
                windowMilliseconds = TransientWindowMilliseconds;
                int windowSamples = samplingRate * TransientWindowMilliseconds / 1000;
                int prePeakSamples = samplingRate * TransientPrePeakMilliseconds / 1000;
                // Keep samples before the peak and prioritize the decay after it.
                end = Math.Min(available, Math.Max(windowSamples, peakIndex - prePeakSamples + windowSamples));
            }
            else if (TryFindWaveformPeriod(_adaptiveWaveformSamples, available, out double periodSamples, out int trigger))
            {
                double targetMilliseconds = 11.5 * periodSamples * 1000 / samplingRate;
                int index = Array.FindIndex(AdaptiveWindowsMilliseconds, window => window >= targetMilliseconds);
                windowMilliseconds = index < 0
                    ? AdaptiveWindowsMilliseconds[AdaptiveWindowsMilliseconds.Length - 1]
                    : AdaptiveWindowsMilliseconds[index];
                // Ending on a recent rising crossing stabilizes the visible phase.
                if (trigger + 1 >= samplingRate * windowMilliseconds / 1000)
                    end = trigger + 1;
            }

            int count = Math.Min(end, (int)(samplingRate * windowMilliseconds / 1000));
            int plotCount = transient ? count : Math.Min(count, 2 * Volatile.Read(ref _waveformBucketLimit));
            var snapshot = new WaveformSnapshot
            {
                SamplingRate = samplingRate,
                WindowMilliseconds = windowMilliseconds,
                IsAdaptive = true,
                IsTransient = transient,
                Values = new float[plotCount]
            };

            int start = end - count;
            if (plotCount == count)
                Array.Copy(_adaptiveWaveformSamples, start, snapshot.Values, 0, count);
            else
            {
                snapshot.SampleOffsets = new int[plotCount];
                for (int i = 0; i < plotCount; i++)
                {
                    int offset = i * (count - 1) / (plotCount - 1);
                    snapshot.SampleOffsets[i] = offset;
                    snapshot.Values[i] = _adaptiveWaveformSamples[start + offset];
                }
            }
            return snapshot;
        }

        private static bool TryFindTransientPeak(float[] samples, int count, out int peakIndex)
        {
            double sum = 0, sumSquares = 0;
            int min = 0, max = 0;
            for (int i = 0; i < count; i++)
            {
                double value = samples[i];
                sum += value;
                sumSquares += value * value;
                if (value < samples[min]) min = i;
                if (value > samples[max]) max = i;
            }

            double baseline = sum / count;
            double peakBelow = baseline - samples[min];
            double peakAbove = samples[max] - baseline;
            peakIndex = peakAbove >= peakBelow ? max : min;
            double peak = Math.Max(peakAbove, peakBelow);
            double meanSquare = Math.Max(0, sumSquares / count - baseline * baseline);
            // Separate isolated peaks from a continuous waveform and the noise floor.
            return peak >= 0.00001 && peak * peak >= 25 * meanSquare;
        }

        private static bool TryFindWaveformPeriod(float[] samples, int count, out double period, out int trigger)
        {
            period = 0;
            trigger = -1;
            float min = samples[0], max = samples[0];
            for (int i = 1; i < count; i++)
            {
                min = Math.Min(min, samples[i]);
                max = Math.Max(max, samples[i]);
            }

            double span = (double)max - min;
            if (span < 0.000008) return false;
            double lower = min + 0.4 * span;
            double upper = max - 0.4 * span;
            bool armed = false;
            // Compare the latest three periods to reject irregular crossings.
            var intervals = new int[3];
            int intervalCount = 0;
            for (int i = 0; i < count; i++)
            {
                float value = samples[i];
                if (value <= lower)
                    armed = true;
                else if (armed && value >= upper)
                {
                    if (trigger >= 0)
                        intervals[intervalCount++ % intervals.Length] = i - trigger;
                    trigger = i;
                    armed = false;
                }
            }

            int used = Math.Min(intervalCount, intervals.Length);
            if (used < 2) return false;
            int shortest = intervals[0], longest = intervals[0], sum = intervals[0];
            for (int i = 1; i < used; i++)
            {
                shortest = Math.Min(shortest, intervals[i]);
                longest = Math.Max(longest, intervals[i]);
                sum += intervals[i];
            }
            period = (double)sum / used;
            return shortest >= 4 && longest - shortest <= Math.Max(1, period * 0.15) &&
                count - trigger <= 1.5 * period;
        }

        private double LiveVerticalLimit =>
            double.IsNaN(Range) || double.IsInfinity(Range) ? 0.001 : Math.Max(0.001, Math.Abs(Range));

        private void SetWaveformVerticalAxis(double minimum, double maximum, double tolerance = 0)
        {
            var axis = fastLine1.GetVertAxis;
            if (Math.Abs(axis.Minimum - minimum) > tolerance || Math.Abs(axis.Maximum - maximum) > tolerance)
                axis.SetMinMax(minimum, maximum);

            string format = settings.IsWaveformVerticalAdaptive ? "0.######" : "0.###";
            if (axis.Labels.ValueFormat != format)
                axis.Labels.ValueFormat = format;
        }

        private void ScaleWaveformVerticalAxis(WaveformSnapshot waveform)
        {
            if (!settings.IsWaveformVerticalAdaptive)
            {
                SetWaveformVerticalAxis(-LiveVerticalLimit, LiveVerticalLimit);
                return;
            }

            float min = waveform.Values.Min();
            float max = (waveform.UpperValues ?? waveform.Values).Max();
            double center = ((double)min + max) * 0.5;
            double halfRange = Math.Max(0.000025, ((double)max - min) * 0.6);
            // Leave the scale steady for small changes within its existing padding.
            SetWaveformVerticalAxis(center - halfRange, center + halfRange, halfRange * 0.12);
        }

        private void DrawLiveWaveform(WaveformSnapshot waveform)
        {
            ConfigureWaveformAxis(waveform.WindowMilliseconds, waveform.IsAdaptive,
                waveform.UpperValues != null, waveform.IsTransient);
            ScaleWaveformVerticalAxis(waveform);
            double verticalLimit = settings.IsWaveformVerticalAdaptive ? double.PositiveInfinity : LiveVerticalLimit;
            int count = waveform.Values.Length;
            bool isEnvelope = waveform.UpperValues != null;
            if (waveformX.Length != count)
            {
                waveformX = new double[count];
                waveformY = new double[count];
            }
            if (isEnvelope && waveformUpperY.Length != count)
                waveformUpperY = new double[count];

            double sampleIntervalMilliseconds = 1000.0 / waveform.SamplingRate;
            for (int i = 0; i < count; i++)
            {
                int sampleOffset = waveform.SampleOffsets == null ? i : waveform.SampleOffsets[i];
                waveformX[i] = sampleOffset * sampleIntervalMilliseconds;
                waveformY[i] = Math.Max(-verticalLimit, Math.Min(verticalLimit, waveform.Values[i]));
                if (isEnvelope)
                    waveformUpperY[i] = Math.Max(-verticalLimit, Math.Min(verticalLimit, waveform.UpperValues[i]));
            }
            fastLine1.AutoRepaint = false;
            waveformUpperLine.AutoRepaint = false;
            try
            {
                fastLine1.Clear();
                waveformUpperLine.Clear();
                fastLine1.Add(waveformX, waveformY);
                if (isEnvelope) waveformUpperLine.Add(waveformX, waveformUpperY);
                if (txt采样率.Text != _currentSamplingRate) txt采样率.Text = _currentSamplingRate;
                if (txt增益倍数.Text != _currentGainMultiplier) txt增益倍数.Text = _currentGainMultiplier;
                if (myVariable.Text != "*") myVariable.Text = "*";
            }
            finally
            {
                fastLine1.AutoRepaint = true;
                waveformUpperLine.AutoRepaint = true;
                TChart_时域波形.Invalidate();
            }
        }

        private void DrawWaveformBand(object sender, Steema.TeeChart.Drawing.Graphics3D graphics)
        {
            int count = waveformUpperLine.Count;
            if (count < 2 || fastLine1.Count != count) return;

            var xAxis = fastLine1.GetHorizAxis;
            var yAxis = fastLine1.GetVertAxis;
            var plot = Rectangle.FromLTRB(xAxis.CalcPosValue(xAxis.Minimum), yAxis.CalcPosValue(yAxis.Maximum),
                xAxis.CalcPosValue(xAxis.Maximum), yAxis.CalcPosValue(yAxis.Minimum));
            if (plot.Width <= 0 || plot.Height <= 0) return;

            if (waveformBand.Length != count * 2)
                waveformBand = new PointF[count * 2];
            for (int i = 0; i < count; i++)
            {
                int x = xAxis.CalcPosValue(waveformX[i]);
                waveformBand[i] = new PointF(x, yAxis.CalcPosValue(waveformUpperY[i]));
                waveformBand[waveformBand.Length - 1 - i] = new PointF(x, yAxis.CalcPosValue(waveformY[i]));
            }

            graphics.ClipRectangle(plot);
            try
            {
                using (var brush = new SolidBrush(Color.FromArgb(78, fastLine1.Color)))
                    graphics.Polygon(brush, waveformBand);
            }
            finally
            {
                graphics.UnClip();
            }
        }

        private async void dataHandleTimer_Tick(object sender, EventArgs e)
        {
            if (_spectrumComputing || !Visible || !_captureRequested) return;
            float[] input;
            int samplingRate;
            lock (_spectrumLock)
            {
                input = _latestSpectrumData;
                samplingRate = _latestSpectrumRate;
            }
            if (input == null || input == _displayedSpectrumData || samplingRate <= 0) return;
            int session = _waveformSession;
            _spectrumComputing = true;
            try
            {
                var values = await Task.Run(() => ComputeLiveSpectrum(input, samplingRate));
                if (values == null || IsDisposed || !Visible || !_captureRequested || session != _waveformSession)
                    return;
                DrawLiveSpectrum(values, samplingRate);
                _displayedSpectrumData = input;
            }
            catch (Exception ex)
            {
                Log("实时频谱刷新异常：" + ex.Message);
            }
            finally { _spectrumComputing = false; }
        }

        private void DrawLiveSpectrum(Tuple<List<double>, List<double>> spectrum, int samplingRate)
        {
            if (spectrum.Item2.Count == 0) return;
            var series = chart2.Series["频谱图"];
            var area = chart2.ChartAreas[0];
            double lower = Math.Min(-150, Math.Floor((spectrum.Item2.Min() - 5) / 10) * 10);
            double upper = Math.Max(-50, Math.Ceiling((spectrum.Item2.Max() + 5) / 10) * 10);
            if (area.AxisY.Minimum != lower) area.AxisY.Minimum = lower;
            if (area.AxisY.Maximum != upper) area.AxisY.Maximum = upper;

            series.Points.DataBindXY(spectrum.Item1, spectrum.Item2);
            if (_spectrumAxisRate != samplingRate)
            {
                series.BorderWidth = 2;
                area.AxisY.Interval = 0;
                area.AxisY.IsStartedFromZero = false;
                int maxFrequencyExponent = Math.Max(1, (int)Math.Ceiling(Math.Log10(samplingRate / 2.0)));
                SetupLogXAxis_ClampAxis(chart2, 0, maxFrequencyExponent, useLogarithmic: true);
                area.AxisX.Title = "Frequency (Hz)";
                area.AxisY.Title = "dB";
                chart2.Titles.Clear();
                chart2.Titles.Add("Frequency Spectrum");
                _spectrumAxisRate = samplingRate;
            }
            chart2.Invalidate();
        }

        private Tuple<List<double>, List<double>> ComputeLiveSpectrum(float[] input, int samplingRate)
        {
            int length = Is2Pow(input.Length) ? input.Length : Len2Pow(input.Length);
            if (length <= 0) return null;
            var samples = new double[length];
            Array.Copy(input, samples, Math.Min(input.Length, length));
            var fft = new Class.MyFFT(samples, samplingRate);
            if (!fft.DataRule(out string error) || !fft.DataFFT(out error)) return null;
            Complex[] bins = fft.GetFFTResult();
            int count = Math.Min(fft.XValue.Length, bins.Length / 2 + 1);
            var frequencies = new List<double>(count);
            var amplitudes = new List<double>(count);
            for (int i = 1; i < count; i++)
            {
                double x = fft.XValue[i];
                if (x <= 0 || x > samplingRate / 2.0) continue;
                double magnitude = bins[i].Magnitude * 2.0 / bins.Length * 0.025;
                double y = magnitude <= 0 ? -150 : 20 * Math.Log10(magnitude);
                if (double.IsNaN(y) || double.IsInfinity(y)) y = -150;
                frequencies.Add(x);
                amplitudes.Add(y);
            }
            return Tuple.Create(frequencies, amplitudes);
        }

        private double minY;
        private double maxY;
    }
}
