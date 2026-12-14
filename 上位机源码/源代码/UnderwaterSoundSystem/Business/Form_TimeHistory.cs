using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LJS.Class;

namespace LJS.Business
{
    public sealed class Form_TimeHistory : Form
    {
        private const int RowsPerPage = 30;
        private const int ExportReadBuffer = 4;
        private const string InitialStatus = "点击“查询”查看各连续采集段的起止时间和小时数据。时间以卡内设备时间为准。";

        private sealed class HourListView : ListView
        {
            public HourListView() { DoubleBuffered = true; }
        }

        private readonly struct HourRow
        {
            public readonly int SessionIndex;
            public readonly KeyValuePair<DateTime, CardHourCatalog.Hour> Entry;

            public HourRow(int sessionIndex, KeyValuePair<DateTime, CardHourCatalog.Hour> entry)
            {
                SessionIndex = sessionIndex;
                Entry = entry;
            }
        }

        private readonly ComboBox mode = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 116 };
        private readonly ComboBox exportPeriod = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 104 };
        private readonly DateTimePicker fromTime = CreateTimePicker();
        private readonly DateTimePicker toTime = CreateTimePicker();
        private readonly TextBox exportPath = new TextBox { Width = 420 };
        private readonly Button query = new Button { Text = "查询", AutoSize = true };
        private readonly Button export = new Button { Text = "导出勾选小时", AutoSize = true };
        private readonly Button exportAll = new Button { Text = "全部导出", AutoSize = true };
        private readonly Button capacity = new Button { Text = "读取 SD 卡容量", AutoSize = true };
        private readonly Button format = new Button { Text = "格式化 SD 卡", AutoSize = true };
        private readonly Button cancel = new Button { Text = "取消操作", AutoSize = true };
        private readonly Button previousPage = new Button { Text = "上一页", AutoSize = true };
        private readonly Button nextPage = new Button { Text = "下一页", AutoSize = true };
        private readonly Label pageStatus = Caption("");
        private readonly ProgressBar progress = new ProgressBar { Width = 480 };
        private readonly Label downloadStats = Caption("");
        private readonly Label status = new Label { AutoSize = true, MaximumSize = new Size(760, 0) };
        private readonly FlowLayoutPanel timeFields = Row();
        private readonly FlowLayoutPanel criteria = Row();
        private readonly FlowLayoutPanel destination = Row();
        private readonly ListView hours = new HourListView
        {
            View = View.Details, FullRowSelect = true, CheckBoxes = true, MultiSelect = false, HideSelection = false,
            Width = 690, Height = 280, ShowItemToolTips = true
        };
        private CancellationTokenSource operation;
        private bool formatting;
        private CardHourCatalog catalog;
        private HourRow[] rows = Array.Empty<HourRow>();
        private readonly Dictionary<int, KeyValuePair<DateTime, CardHourCatalog.Hour>> checkedRows =
            new Dictionary<int, KeyValuePair<DateTime, CardHourCatalog.Hour>>();
        private int pageIndex;
        private bool showingPage;
        private bool exportPathEdited;
        private int PageCount => (rows.Length + RowsPerPage - 1) / RowsPerPage;
        private DateTime filterFrom;
        private DateTime filterTo;

        public bool IsBusy => operation != null;

        public Form_TimeHistory()
        {
            Font = new Font("微软雅黑", 10F);
            var layout = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown, WrapContents = false,
                Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16)
            };
            Controls.Add(layout);
            mode.Items.AddRange(new object[] { "全部小时", "按时间范围" });
            criteria.Controls.Add(mode);
            criteria.Controls.Add(timeFields);
            timeFields.Controls.Add(Caption("开始时间（含）"));
            timeFields.Controls.Add(fromTime);
            timeFields.Controls.Add(Caption("结束时间（不含）"));
            timeFields.Controls.Add(toTime);
            layout.Controls.Add(criteria);
            var browse = new Button { Text = "选择目录", AutoSize = true };
            destination.Controls.Add(Caption("导出目录"));
            destination.Controls.Add(exportPath);
            destination.Controls.Add(browse);
            destination.Controls.Add(Caption("文件分段"));
            exportPeriod.Items.AddRange(new object[] { "10 分钟", "30 分钟", "1 小时", "总体导出" });
            exportPeriod.SelectedIndex = AcquisitionFileName.DefaultPeriodIndex;
            destination.Controls.Add(exportPeriod);
            layout.Controls.Add(destination);
            var actions = Row();
            actions.Controls.Add(query);
            actions.Controls.Add(export);
            actions.Controls.Add(exportAll);
            actions.Controls.Add(capacity);
            actions.Controls.Add(cancel);
            actions.Controls.Add(format);
            layout.Controls.Add(actions);
            var progressRow = Row();
            progressRow.Controls.Add(progress);
            progressRow.Controls.Add(downloadStats);
            layout.Controls.Add(progressRow);
            layout.Controls.Add(status);
            hours.Columns.Add("实际开始", 215);
            hours.Columns.Add("实际结束", 215);
            hours.Columns.Add("预计 DAT 大小", 170, HorizontalAlignment.Right);
            layout.Controls.Add(hours);
            var paging = Row();
            paging.Controls.Add(previousPage);
            paging.Controls.Add(nextPage);
            paging.Controls.Add(pageStatus);
            layout.Controls.Add(paging);
            status.Text = InitialStatus;
            exportPath.TextChanged += (sender, args) => exportPathEdited = true;
            var now = DateTime.Now;
            toTime.Value = now;
            fromTime.Value = now.AddHours(-1);
            mode.SelectedIndexChanged += (sender, args) =>
            {
                timeFields.Visible = mode.SelectedIndex == 1;
                InvalidateSelection();
            };
            fromTime.ValueChanged += (sender, args) => InvalidateSelection();
            toTime.ValueChanged += (sender, args) => InvalidateSelection();
            mode.SelectedIndex = 0;
            browse.Click += (sender, args) => ChooseDirectory();
            query.Click += async (sender, args) => await QueryAsync();
            export.Click += async (sender, args) => await ExportAsync();
            exportAll.Click += async (sender, args) => await ExportAsync(allHours: true);
            capacity.Click += async (sender, args) => await ReadCapacityAsync();
            format.Click += async (sender, args) => await FormatCardAsync();
            previousPage.Click += (sender, args) => ShowPage(pageIndex - 1);
            nextPage.Click += (sender, args) => ShowPage(pageIndex + 1);
            hours.ItemChecked += (sender, args) =>
            {
                if (showingPage || args.Item.Index < 0) return;
                int rowIndex = pageIndex * RowsPerPage + args.Item.Index;
                if (args.Item.Checked)
                    checkedRows[rowIndex] = rows[rowIndex].Entry;
                else
                    checkedRows.Remove(rowIndex);
                RefreshSelectionStatus();
            };
            cancel.Click += (sender, args) =>
            {
                operation?.Cancel();
                status.Text = "正在取消，等待当前读卡请求结束…";
            };
            RefreshButtons();
        }

        private static FlowLayoutPanel Row() => new FlowLayoutPanel
        {
            AutoSize = true, WrapContents = false, Margin = new Padding(0, 4, 0, 4)
        };

        private static Label Caption(string text) => new Label
        {
            AutoSize = true, Text = text, Margin = new Padding(3, 6, 3, 3)
        };

        private static DateTimePicker CreateTimePicker() => new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm:ss",
            Width = 178, MinDate = TimeHistoryTransfer.Epoch, MaxDate = new DateTime(2099, 12, 31, 23, 59, 59)
        };

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                string path = await Task.Run(() =>
                {
                    using (var sql = new SqlConnection(GlobalClass.sqlConn))
                    using (var command = sql.CreateCommand())
                    {
                        sql.Open();
                        command.CommandText = "SELECT files FROM bs_settings3";
                        return Convert.ToString(command.ExecuteScalar());
                    }
                });
                if (!IsDisposed && !exportPathEdited)
                    exportPath.Text = path;
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException || ex is ArgumentException)
            {
                if (!IsDisposed && !exportPathEdited && status.Text == InitialStatus)
                    status.Text = "无法读取默认导出目录，可在此页面选择目录。";
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (formatting && e.CloseReason == CloseReason.UserClosing)
                e.Cancel = true;
            else if (IsBusy && e.CloseReason != CloseReason.ApplicationExitCall && e.CloseReason != CloseReason.WindowsShutDown)
            {
                operation.Cancel();
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible && !IsBusy && catalog != null)
                InvalidateSelection();
        }

        private void ChooseDirectory()
        {
            using (var dialog = new FolderBrowserDialog { SelectedPath = exportPath.Text })
                if (dialog.ShowDialog(this) == DialogResult.OK) exportPath.Text = dialog.SelectedPath;
        }

        private void InvalidateSelection()
        {
            catalog = null;
            rows = Array.Empty<HourRow>();
            checkedRows.Clear();
            ShowPage(0);
        }

        private void ShowPage(int index)
        {
            if (index < 0 || index >= Math.Max(1, PageCount)) return;
            showingPage = true;
            hours.BeginUpdate();
            try
            {
                pageIndex = index;
                hours.Items.Clear();
                hours.Groups.Clear();
                int start = index * RowsPerPage;
                int end = Math.Min(start + RowsPerPage, rows.Length);
                var items = new ListViewItem[end - start];
                int sessionIndex = -1;
                ListViewGroup group = null;
                for (int i = start; i < end; i++)
                {
                    HourRow row = rows[i];
                    if (row.SessionIndex != sessionIndex)
                    {
                        sessionIndex = row.SessionIndex;
                        var session = catalog.Sessions[sessionIndex];
                        group = new ListViewGroup(FormattableString.Invariant(
                            $"采集段 {sessionIndex + 1}   {session.FirstSample:yyyy-MM-dd HH:mm:ss.fff} 至 {session.LastSample:yyyy-MM-dd HH:mm:ss.fff}"));
                        hours.Groups.Add(group);
                    }
                    var entry = row.Entry.Value;
                    var item = new ListViewItem(new[]
                    {
                        entry.FirstSample.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
                        entry.LastSample.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
                        ""
                    }, group) { Checked = checkedRows.ContainsKey(i) };
                    ShowRowSize(item, entry.Samples);
                    items[i - start] = item;
                }
                hours.Items.AddRange(items);
            }
            finally
            {
                hours.EndUpdate();
                showingPage = false;
            }
            RefreshButtons();
        }

        private static void ShowRowSize(ListViewItem item, long samples)
        {
            long bytes = samples * DatSamples.BytesPerSample;
            item.SubItems[2].Text = "约 " + HistoryExportWriter.FormatDataSize(bytes);
            item.ToolTipText = $"DAT 大小 {bytes:N0} 字节（含换行）。";
        }

        private void RefreshSelectionStatus()
        {
            export.Enabled = !IsBusy && checkedRows.Count > 0;
            pageStatus.Text = rows.Length == 0 ? "" :
                $"第 {pageIndex + 1:N0} / {PageCount:N0} 页    共 {rows.Length:N0} 行    已勾选 {checkedRows.Count:N0} 行";
        }

        private void RefreshButtons()
        {
            criteria.Enabled = destination.Enabled = query.Enabled = !IsBusy;
            exportAll.Enabled = !IsBusy && rows.Length > 0;
            previousPage.Enabled = !IsBusy && pageIndex > 0;
            nextPage.Enabled = !IsBusy && pageIndex + 1 < PageCount;
            RefreshSelectionStatus();
            hours.Enabled = !IsBusy;
            capacity.Enabled = !IsBusy;
            format.Enabled = !IsBusy;
            cancel.Enabled = IsBusy && !formatting;
        }

        private async Task ReadCapacityAsync()
        {
            await RunOperation("正在读取 SD 卡容量…", async (token, version) =>
            {
                var card = await Task.Run(() =>
                {
                    using (var transfer = new TimeHistoryTransfer(version))
                        return transfer.ReadCapacity(token);
                }, token);
                if (IsDisposed) return;
                progress.Value = 100;
                status.Text = $"SD 卡总容量 {FormatCardBytes(card.Physical)}，采集可用总量 {FormatCardBytes(card.Usable)}，" +
                    $"已用 {FormatCardBytes(card.Usable - card.Remaining)}，剩余可写 {FormatCardBytes(card.Remaining)}。";
            });
        }

        private static string FormatCardBytes(ulong bytes)
        {
            if (bytes >= 1000000000) return (bytes / 1000000000.0).ToString("0.00", CultureInfo.InvariantCulture) + " GB";
            if (bytes >= 1000000) return (bytes / 1000000.0).ToString("0.0", CultureInfo.InvariantCulture) + " MB";
            return bytes.ToString("N0", CultureInfo.InvariantCulture) + " B";
        }

        private async Task FormatCardAsync()
        {
            if (IsBusy) return;
            if (!DeviceConnectionManager.Instance.IsConnected)
            {
                status.Text = "请先连接设备，再格式化 SD 卡。";
                return;
            }
            await RunOperation("正在检查设备采集状态…", async (token, version) =>
            {
                await Task.Run(() =>
                {
                    using (var transfer = new TimeHistoryTransfer(version))
                        transfer.EnsureStorageIdle(token);
                }, token);
                if (IsDisposed) return;
                if (MessageBox.Show(this,
                    "格式化会清空当前设备 SD 卡的采集记录和时间索引。旧记录将无法通过上位机查询或导出，后续采集会从地址 0 写入。确定继续？",
                    "格式化 SD 卡", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    status.Text = "已取消格式化。";
                    return;
                }
                token.ThrowIfCancellationRequested();
                formatting = true;
                InvalidateSelection();
                status.Text = "正在格式化 SD 卡并验证查询结果…";
                try
                {
                    await Task.Run(() =>
                    {
                        using (var transfer = new TimeHistoryTransfer(version))
                            transfer.FormatCard();
                    }, token);
                    if (!IsDisposed)
                    {
                        progress.Value = 100;
                        status.Text = "格式化完成。已确认 SD 卡无采集数据，下一写入地址为 0。";
                    }
                }
                finally { formatting = false; }
            });
        }

        private async Task QueryAsync()
        {
            if (IsBusy) return;
            bool filtered = mode.SelectedIndex == 1;
            DateTime from = filtered ? ToWholeSecond(fromTime.Value) : DateTime.MinValue;
            DateTime to = filtered ? ToWholeSecond(toTime.Value) : DateTime.MaxValue;
            if (from >= to)
            {
                status.Text = "请检查查询的起止范围";
                return;
            }
            await RunOperation("正在查询 TF 卡记录…", async (token, version) =>
            {
                InvalidateSelection();
                IProgress<int> update = new Progress<int>(value =>
                {
                    if (!IsDisposed && operation?.Token == token && !token.IsCancellationRequested)
                        progress.Value = value;
                });
                var result = await Task.Run(() =>
                {
                    var snapshot = CardHourCatalog.Load(from, to, token, update, version);
                    var entries = new List<HourRow>();
                    var distinctHours = new HashSet<DateTime>();
                    for (int i = 0; i < snapshot.Sessions.Count; i++)
                    {
                        token.ThrowIfCancellationRequested();
                        foreach (var entry in snapshot.Sessions[i].Hours)
                        {
                            entries.Add(new HourRow(i, entry));
                            distinctHours.Add(entry.Key);
                        }
                    }
                    return (Catalog: snapshot, Rows: entries.ToArray(), HourCount: distinctHours.Count);
                }, token);
                if (IsDisposed) return;
                token.ThrowIfCancellationRequested();
                catalog = result.Catalog;
                rows = result.Rows;
                filterFrom = from;
                filterTo = to;
                ShowPage(0);
                progress.Value = 100;
                status.Text = $"查询完成，共 {catalog.Sessions.Count} 段采集数据，{result.HourCount} 个小时有数据。";
                if (catalog.CorrectedTimestamps.Count > 0)
                    status.Text += $"已校正 {catalog.CorrectedTimestamps.Count} 条记录的整秒时间戳。";
                if (catalog.UntimedRecords > 0)
                    status.Text += $"另有 {catalog.UntimedRecords} 条记录缺少有效时间，未列入小时列表。";
            });
        }

        private async Task ExportAsync(bool allHours = false)
        {
            var snapshot = catalog;
            if (IsBusy || snapshot == null || (!allHours && checkedRows.Count == 0)) return;
            if (string.IsNullOrWhiteSpace(exportPath.Text))
            {
                status.Text = "请选择导出目录";
                return;
            }
            string output;
            try
            {
                output = Path.Combine(Path.GetFullPath(exportPath.Text.Trim()), "TF导出_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + Guid.NewGuid().ToString("N").Substring(0, 8));
            }
            catch (Exception ex)
            {
                status.Text = "导出目录无效：" + ex.Message;
                return;
            }
            var selectedRows = allHours ? snapshot.Sessions.SelectMany(session => session.Hours) : checkedRows.Values.ToArray();
            DateTime from = filterFrom;
            DateTime to = filterTo;
            TimeSpan period = AcquisitionFileName.SavePeriod(exportPeriod.SelectedIndex);
            await RunOperation("正在读取并导出…", async (token, version) =>
            {
                ShowDownloadProgress(0, 0);
                IProgress<(double Percent, double Speed)> update = new Progress<(double Percent, double Speed)>(value =>
                {
                    if (!IsDisposed && IsBusy && !token.IsCancellationRequested)
                        ShowDownloadProgress(value.Percent, value.Speed);
                });
                var result = await Task.Run(() =>
                {
                    var exportHours = selectedRows.GroupBy(entry => entry.Key).ToDictionary(group => group.Key,
                        group => group.Select(entry => entry.Value).OrderBy(hour => hour.FirstAddress).ToArray());
                    var selected = allHours ? snapshot.Filtered : CardHourCatalog.Hour.Combine(exportHours.Values.SelectMany(group => group));
                    token.ThrowIfCancellationRequested();
                    var elapsed = Stopwatch.StartNew();
                    long bytes = 0;
                    var writer = new HistoryExportWriter(output, period);
                    using (writer)
                    using (var buffer = new BlockingCollection<(uint Address, byte[] Payload)>(ExportReadBuffer))
                    using (var stop = CancellationTokenSource.CreateLinkedTokenSource(token))
                    {
                        var reader = Task.Run(() => ReadExportRecords(snapshot, selected, buffer, stop.Token));
                        try
                        {
                            int i = 0;
                            long lastUpdateBytes = 0;
                            double lastUpdate = 0;
                            foreach (var record in buffer.GetConsumingEnumerable(token))
                            {
                                token.ThrowIfCancellationRequested();
                                writer.Write(record.Payload, record.Address, from, to, exportHours,
                                    snapshot.CorrectedTimestamps.Contains(record.Address));
                                bytes += record.Payload.Length;
                                i++;
                                double now = elapsed.Elapsed.TotalSeconds;
                                if (now - lastUpdate >= 0.4 && i < selected.Count)
                                {
                                    update.Report(
                                        (100.0 * i / selected.Count, (bytes - lastUpdateBytes) / (now - lastUpdate)));
                                    lastUpdate = now;
                                    lastUpdateBytes = bytes;
                                }
                            }
                            reader.GetAwaiter().GetResult();
                        }
                        finally
                        {
                            stop.Cancel();
                            // Wait for any in-flight request before releasing the buffer.
                            // The transfer error has already been propagated on the read path.
                            try { reader.GetAwaiter().GetResult(); }
                            catch when (reader.IsFaulted || reader.IsCanceled) { }
                        }
                    }
                    return (Files: writer.FileCount, Speed: bytes / Math.Max(0.001, elapsed.Elapsed.TotalSeconds));
                }, token);
                if (IsDisposed) return;
                ShowDownloadProgress(100, result.Speed);
                status.Text = $"导出完成，共 {result.Files} 个 DAT 文件。 {output}";
            }, output, expectedVersion: snapshot.Version);
        }

        private static void ReadExportRecords(CardHourCatalog snapshot, CardHourCatalog.Hour selected,
            BlockingCollection<(uint Address, byte[] Payload)> buffer, CancellationToken token)
        {
            try
            {
                using (var transfer = new TimeHistoryTransfer(snapshot.Version))
                {
                    foreach (uint address in selected.Addresses())
                    {
                        token.ThrowIfCancellationRequested();
                        var page = transfer.Request(2, address, snapshot.Limit, 0, 0, CancellationToken.None);
                        if (page.Next != address + 1U || page.Limit != snapshot.Limit)
                            throw new InvalidDataException("回读记录与查询地址不一致");
                        buffer.Add((address, page.Payload), token);
                    }
                }
            }
            finally { buffer.CompleteAdding(); }
        }

        private void ShowDownloadProgress(double percent, double bytesPerSecond)
        {
            progress.Value = (int)percent;
            double megabitsPerSecond = bytesPerSecond * 8 / 1_000_000;
            downloadStats.Text = $"{Math.Floor(percent * 10) / 10:F1}%  |  {megabitsPerSecond:F2} Mb/s";
        }

        private async Task RunOperation(string message, Func<CancellationToken, int, Task> work,
            string output = null, int? expectedVersion = null)
        {
            if (IsBusy) return;
            using (var tokenSource = new CancellationTokenSource())
            {
                operation = tokenSource;
                RefreshButtons();
                try
                {
                    var connection = DeviceConnectionManager.Instance;
                    int version = expectedVersion ?? connection.ConnectionVersion;
                    var token = tokenSource.Token;
                    if (!await OnlineCaptureGuard.EnsureStoppedAsync(this, version, text => status.Text = text, token) || IsDisposed)
                        return;
                    token.ThrowIfCancellationRequested();
                    status.Text = message;
                    progress.Value = 0;
                    downloadStats.Text = "";
                    await work(token, version);
                }
                catch (OperationCanceledException)
                {
                    if (!IsDisposed)
                    {
                        downloadStats.Text = "";
                        status.Text = "操作已取消。" + PartialOutput(output);
                    }
                }
                catch (Exception ex)
                {
                    if (!IsDisposed)
                    {
                        downloadStats.Text = "";
                        status.Text = ex.Message + PartialOutput(output);
                    }
                }
                finally
                {
                    operation = null;
                    if (!IsDisposed) RefreshButtons();
                }
            }
        }

        private static string PartialOutput(string output) => Directory.Exists(output) ? " 已写入的数据在 " + output : "";

        private static DateTime ToWholeSecond(DateTime value) =>
            new DateTime(value.Ticks - value.Ticks % TimeSpan.TicksPerSecond);
    }

    internal sealed class HistoryExportWriter : IDisposable
    {
        private sealed class ExportFile
        {
            public string TemporaryStem;
            public string Station;
            public string Rate;
            public string Gain;
            public long Samples;
            public DateTime FirstSample = DateTime.MaxValue;
            public DateTime LastSample = DateTime.MinValue;
        }

        private readonly string directory;
        private static readonly TimeSpan HourPeriod = TimeSpan.FromHours(1);
        private readonly TimeSpan period;
        private readonly Dictionary<(DateTime Start, uint FirstAddress), ExportFile> files =
            new Dictionary<(DateTime Start, uint FirstAddress), ExportFile>();
        private long? previousEnd;
        private uint sessionFirstAddress;
        private ExportFile active;
        private StreamWriter data;
        private StreamWriter index;

        public int FileCount => files.Count;
        public HistoryExportWriter(string directory, TimeSpan period)
        {
            this.directory = directory;
            this.period = period;
        }

        internal static string FormatDataSize(long bytes)
        {
            if (bytes >= 1000000000) return (bytes / 1000000000.0).ToString("0.00", CultureInfo.InvariantCulture) + " GB";
            if (bytes >= 1000000) return (bytes / 1000000.0).ToString("0.0", CultureInfo.InvariantCulture) + " MB";
            if (bytes >= 1000) return (bytes / 1000.0).ToString("0.0", CultureInfo.InvariantCulture) + " KB";
            return bytes.ToString(CultureInfo.InvariantCulture) + " B";
        }

        public void Write(byte[] record, uint address, DateTime from, DateTime to,
            IReadOnlyDictionary<DateTime, CardHourCatalog.Hour[]> selectedHours = null)
        {
            Write(record, address, from, to, selectedHours, false);
        }

        private static (DateTime Stamp, int Rate, int Count, long FirstTicks) ReadSampleTiming(
            byte[] record, uint address, bool correctTimestamp)
        {
            uint storedAddress = TimeHistoryTransfer.ReadUInt(record, 72018);
            if (storedAddress != 0 && storedAddress != address)
                throw new InvalidDataException("卡内记录地址与请求不一致，请重新查询");
            int code = record[72009];
            if (code >= 0x20 && code <= 0x23) code -= 0x20;
            if (code > 3) throw new InvalidDataException("记录 " + address + " 的采样率代码无效");
            int rate = 128000 >> code;
            uint valid = TimeHistoryTransfer.ReadUInt(record, 72022);
            int count = valid > 0 && valid <= 24000 ? (int)valid : 24000;
            DateTime stamp;
            try
            {
                int ms = (record[72016] << 8) | record[72017];
                stamp = new DateTime(2000 + record[72010], record[72011], record[72012],
                    record[72013], record[72014], record[72015], ms <= 999 ? ms : 0);
                if (correctTimestamp) stamp = stamp.AddSeconds(1);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                throw new InvalidDataException("记录 " + address + " 的时间无效，无法归入小时文件", ex);
            }
            long firstTicks = stamp.Ticks - (long)(count - 1) * TimeSpan.TicksPerSecond / rate;
            return (stamp, rate, count, firstTicks);
        }

        internal void Write(byte[] record, uint address, DateTime from, DateTime to,
            IReadOnlyDictionary<DateTime, CardHourCatalog.Hour[]> selectedHours, bool correctTimestamp)
        {
            var (stamp, rate, count, firstTicks) = ReadSampleTiming(record, address, correctTimestamp);
            var samples = new DatSamples(record, 0, 3, count);
            int gain = record[72008];
            if (selectedHours == null && period != TimeSpan.Zero)
            {
                if (CardHourCatalog.StartsNewSession(previousEnd, firstTicks))
                    sessionFirstAddress = address;
                previousEnd = stamp.Ticks;
            }
            int begin = BoundaryIndex(from.Ticks, firstTicks, count, rate);
            int end = BoundaryIndex(to.Ticks, firstTicks, count, rate);
            while (begin < end)
            {
                long sampleTicks = firstTicks + (long)begin * TimeSpan.TicksPerSecond / rate;
                var sampleTime = new DateTime(sampleTicks);
                var hour = AcquisitionFileName.PeriodStart(sampleTime, HourPeriod);
                var start = period == TimeSpan.Zero ? DateTime.MinValue : AcquisitionFileName.PeriodStart(sampleTime, period);
                // Even a single-file export must honor the selected rows at each hour boundary.
                DateTime boundary = period == TimeSpan.Zero ? hour.Add(HourPeriod) : start.Add(period);
                int stop = Math.Min(end, BoundaryIndex(boundary.Ticks, firstTicks, count, rate));
                uint firstAddress = sessionFirstAddress;
                if (selectedHours != null)
                {
                    var selected = FindSelectedHour(selectedHours, hour, address);
                    if (selected == null)
                    {
                        begin = stop;
                        continue;
                    }
                    firstAddress = selected.FirstAddress;
                }
                SelectFile(start, period == TimeSpan.Zero ? 0U : firstAddress, record[72006], rate, gain);
                for (int i = begin; i < stop; i++)
                    data.WriteLine(samples.FormatVoltage(i));
                int gap = begin == 0 ? (record[72027] << 16) | (record[72028] << 8) | record[72029] : 0;
                index.WriteLine(string.Format(CultureInfo.InvariantCulture,
                    "{0}\t{1:yyyy-MM-dd HH:mm:ss.fffffff}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7:yyyy-MM-dd HH:mm:ss.fff}\t{8}",
                    address, sampleTime, active.Samples, stop - begin,
                    rate, gain <= 3 ? (gain * 10).ToString() : "未知", record[72006], stamp, gap));
                active.Samples += stop - begin;
                var lastSample = new DateTime(firstTicks + (long)(stop - 1) * TimeSpan.TicksPerSecond / rate);
                if (sampleTime < active.FirstSample) active.FirstSample = sampleTime;
                if (lastSample > active.LastSample) active.LastSample = lastSample;
                begin = stop;
            }
        }

        internal static int BoundaryIndex(long target, long first, int count, int rate)
        {
            long difference = target - first;
            if (difference <= 0) return 0;
            if (difference > (long)count * TimeSpan.TicksPerSecond / rate) return count;
            return Math.Min(count, (int)((difference * rate + TimeSpan.TicksPerSecond - 1) / TimeSpan.TicksPerSecond));
        }

        private static CardHourCatalog.Hour FindSelectedHour(
            IReadOnlyDictionary<DateTime, CardHourCatalog.Hour[]> selectedHours, DateTime hour, uint address)
        {
            if (!selectedHours.TryGetValue(hour, out CardHourCatalog.Hour[] entries)) return null;
            int first = 0;
            int end = entries.Length;
            while (first < end)
            {
                int index = first + (end - first) / 2;
                if (entries[index].FirstAddress <= address) first = index + 1;
                else end = index;
            }
            return first > 0 && entries[first - 1].Contains(address) ? entries[first - 1] : null;
        }

        private void SelectFile(DateTime start, uint firstAddress, byte station, int rate, int gain)
        {
            var key = (start, firstAddress);
            bool exists = files.TryGetValue(key, out ExportFile target);
            string stationText = AcquisitionFileName.Station(station);
            string rateText = AcquisitionFileName.Rate(rate);
            string gainText = AcquisitionFileName.Gain(gain);
            if (!exists)
            {
                string folder = period == TimeSpan.Zero ? directory :
                    Path.Combine(directory, start.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
                        start.ToString("HH", CultureInfo.InvariantCulture));
                Directory.CreateDirectory(folder);
                string stem = FormattableString.Invariant($"_导出中_{start:HHmm}_{firstAddress}");
                target = new ExportFile { TemporaryStem = Path.Combine(folder, stem), Station = stationText,
                    Rate = rateText, Gain = gainText };
                files.Add(key, target);
            }
            target.Station = AcquisitionFileName.Merge(target.Station, stationText);
            target.Rate = AcquisitionFileName.Merge(target.Rate, rateText);
            target.Gain = AcquisitionFileName.Merge(target.Gain, gainText);
            if (active == target) return;
            CloseStreams();
            data = new StreamWriter(target.TemporaryStem + ".dat", exists, DatSamples.TextEncoding, 4096)
            {
                NewLine = DatSamples.NewLine
            };
            index = new StreamWriter(target.TemporaryStem + ".idx", exists, DatSamples.TextEncoding, 4096);
            if (!exists)
                index.WriteLine("记录地址\t推算首样本时间\t文件样本偏移(从0起)\t点数\t采样率(Hz)\t增益(dB)\t站号\t记录结束时间\t本记录前缺失点数");
            active = target;
        }

        private void CloseStreams()
        {
            try { data?.Dispose(); }
            finally { index?.Dispose(); }
            data = index = null;
            active = null;
        }

        public void Dispose()
        {
            CloseStreams();
            foreach (var entry in files)
            {
                ExportFile file = entry.Value;
                if (file.Samples == 0) continue;
                string target = Path.Combine(Path.GetDirectoryName(file.TemporaryStem),
                    AcquisitionFileName.Stem(file.FirstSample, file.LastSample, file.Station, file.Rate, file.Gain));
                if (File.Exists(target + ".dat") || File.Exists(target + ".idx"))
                    target += "_地址" + entry.Key.FirstAddress.ToString(CultureInfo.InvariantCulture);
                File.Move(file.TemporaryStem + ".dat", target + ".dat");
                File.Move(file.TemporaryStem + ".idx", target + ".idx");
            }
        }
    }
}
