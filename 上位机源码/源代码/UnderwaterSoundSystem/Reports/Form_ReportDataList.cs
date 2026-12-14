using DevComponents.DotNetBar;
using LJS.Business;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LJS.Reports
{
    public partial class Form_ReportDataList : Office2007Form
    {
        public Form_ReportDataList()
        {
            InitializeComponent();
        }

        private void Form_ReportDataList_Load(object sender, EventArgs e)
        {
        }

        private async void btnProcessFiles_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                if (folderDialog.ShowDialog() != DialogResult.OK) return;
                string root = folderDialog.SelectedPath;
                btnProcessFiles.Enabled = false;
                progressBar.Value = 0;
                try
                {
                    string[] datFiles = await Task.Run(() => FindDatFiles(root));
                    if (datFiles.Length == 0)
                    {
                        MessageBox.Show("未找到任何 DAT 文件。");
                        return;
                    }

                    var folder = new DirectoryInfo(root);
                    string filename = AcquisitionFileName.TryRead(datFiles[0], out string[] fields)
                        ? fields[0] + "_" + fields[1] + ".csv"
                        : (folder.Parent?.Parent?.Name ?? "") + (folder.Parent?.Name ?? "") + folder.Name + ".csv";
                    using (var dialog = new SaveFileDialog { Filter = "CSV 文件|*.csv", FileName = filename })
                    {
                        if (dialog.ShowDialog() != DialogResult.OK) return;
                        string destination = dialog.FileName;
                        var progress = new Progress<int>(value =>
                        {
                            if (!IsDisposed) progressBar.Value = value;
                        });
                        await Task.Run(() => MergeDatFiles(datFiles, destination, progress));
                        if (!IsDisposed)
                        {
                            progressBar.Value = 100;
                            MessageBox.Show("数据已成功保存到 " + destination);
                        }
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException)
                {
                    if (!IsDisposed)
                    {
                        progressBar.Value = 0;
                        MessageBox.Show("CSV 合并失败：" + ex.Message);
                    }
                }
                finally
                {
                    if (!IsDisposed) btnProcessFiles.Enabled = true;
                }
            }
        }

        private static string[] FindDatFiles(string root) =>
            Directory.GetFiles(root, "*.dat", SearchOption.AllDirectories)
                .Where(path => string.Equals(Path.GetExtension(path), ".dat", StringComparison.OrdinalIgnoreCase))
                .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(path => path, StringComparer.OrdinalIgnoreCase)
                .ToArray();

        private const string IndexTimeFormat = "yyyy-MM-dd HH:mm:ss.fffffff";
        private const string CsvTimePrefixFormat = "yyyy-MM-dd'T'HH:mm:ss.";
        private const string CsvTimeFormat = CsvTimePrefixFormat + "fffffff";
        private const int CsvMetadataBytes = 176;

        private static void MergeDatFiles(string[] paths, string destination, IProgress<int> progress)
        {
            if (!string.Equals(Path.GetExtension(destination), ".csv", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("请选择 .csv 文件作为合并的保存位置。");

            string temporaryPath = Path.Combine(Path.GetDirectoryName(destination), Path.GetRandomFileName());
            bool temporaryFileCreated = false;
            try
            {
                long totalBytes = paths.Sum(path => new FileInfo(path).Length);
                using (var file = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536))
                {
                    temporaryFileCreated = true;
                    byte[] preamble = Encoding.UTF8.GetPreamble();
                    file.Write(preamble, 0, preamble.Length);
                    // Reserve the header so final times can be written after the
                    // streaming merge, without reading the DAT files twice.
                    file.Position += CsvMetadataBytes;
                    SampleCsvWriter csv;
                    using (var writer = new StreamWriter(file, new UTF8Encoding(false), 65536, leaveOpen: true))
                    {
                        writer.WriteLine("时间,电压(V)");
                        csv = new SampleCsvWriter(writer, progress, totalBytes);
                        long completedBytes = 0;
                        long totalSamples = 0;
                        foreach (string path in paths)
                        {
                            using (var reader = new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read,
                                FileShare.Read, 65536)))
                            {
                                totalSamples += WriteDatFile(csv, reader, path, completedBytes);
                                completedBytes += reader.BaseStream.Length;
                                csv.ReportProgress(completedBytes);
                            }
                        }
                        if (totalSamples == 0)
                            throw new InvalidDataException("所选 DAT 文件没有可合并的采样点。");
                    }
                    csv.WriteMetadata(file, preamble.Length);
                }

                if (File.Exists(destination))
                    File.Replace(temporaryPath, destination, null);
                else
                    File.Move(temporaryPath, destination);
                temporaryFileCreated = false;
            }
            finally
            {
                if (temporaryFileCreated) File.Delete(temporaryPath);
            }
        }

        private static long WriteDatFile(SampleCsvWriter csv, StreamReader reader, string path, long completedBytes)
        {
            bool currentFormat = AcquisitionFileName.TryRead(path, out string[] fields);
            string station = FormatStation(currentFormat ? fields[2].Substring(2) : "");
            string gain = FormatGain(currentFormat ? fields[4] : fields.Length >= 7 ? fields[5] : "",
                legacy: !currentFormat);
            string indexPath = Path.ChangeExtension(path, ".idx");
            if (File.Exists(indexPath))
            {
                using (var index = new StreamReader(indexPath))
                {
                    string header = index.ReadLine();
                    if (header == null || !header.StartsWith("记录地址\t", StringComparison.Ordinal))
                        throw InvalidIndex(path);

                    long offset = 0;
                    long nextTicks = 0;
                    string line;
                    while ((line = index.ReadLine()) != null)
                    {
                        string[] columns = line.Split('\t');
                        if (columns.Length < 5 ||
                            !DateTime.TryParseExact(columns[1], IndexTimeFormat, CultureInfo.InvariantCulture,
                                DateTimeStyles.None, out DateTime start) ||
                            !long.TryParse(columns[2], NumberStyles.None, CultureInfo.InvariantCulture, out long firstPoint) ||
                            firstPoint != offset ||
                            !int.TryParse(columns[3], NumberStyles.None, CultureInfo.InvariantCulture, out int count) ||
                            count <= 0 ||
                            !int.TryParse(columns[4], NumberStyles.None, CultureInfo.InvariantCulture, out int rate) ||
                            rate <= 0 || rate > TimeSpan.TicksPerSecond)
                            throw InvalidIndex(path);

                        // TF record time is quantized to milliseconds. Keep adjacent
                        // runs in sample order while preserving forward gaps from the index.
                        long startTicks = Math.Max(start.Ticks, nextTicks);
                        if (WriteDatSamples(csv, reader, path, currentFormat, completedBytes, startTicks, rate, count) != count)
                            throw InvalidIndex(path);
                        string segmentGain = columns.Length > 5 ? FormatGain(columns[5]) : gain;
                        string segmentStation = columns.Length > 6 ? FormatStation(columns[6]) : station;
                        csv.IncludeSegment(startTicks, count, rate, segmentStation, segmentGain);
                        nextTicks = startTicks + (long)count * TimeSpan.TicksPerSecond / rate;
                        offset += count;
                    }

                    if (ReadSample(reader, currentFormat, path) != null) throw InvalidIndex(path);
                    return offset;
                }
            }

            if (!TryReadDatTiming(currentFormat, fields, out DateTime first, out int samplingRate))
                throw new InvalidDataException(Path.GetFileName(path) + " 缺少可识别的开始时间或采样率，无法推算时间。");
            long countInFile = WriteDatSamples(csv, reader, path, currentFormat, completedBytes, first.Ticks, samplingRate, long.MaxValue);
            if (countInFile > 0)
                csv.IncludeSegment(first.Ticks, countInFile, samplingRate, station, gain);
            return countInFile;
        }

        private static InvalidDataException InvalidIndex(string path) =>
            new InvalidDataException(Path.GetFileName(path) + " 的 IDX 时间索引无效或与 DAT 采样点数不一致。");

        private static string FormatStation(string text)
        {
            if (text == AcquisitionFileName.Mixed) return text;
            return byte.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out byte station)
                ? AcquisitionFileName.Station(station) : "未知";
        }

        private static string FormatGain(string text, bool legacy = false)
        {
            if (text == AcquisitionFileName.Mixed) return text;
            string code = text.Trim().ToUpperInvariant().Replace(" ", "");
            if (legacy)
            {
                switch (code)
                {
                    case "0.25": return "0dB";
                    case "1": return "10dB";
                    case "50": return "20dB";
                    case "500": return "30dB";
                }
            }
            if (code.StartsWith("DB", StringComparison.Ordinal)) code = code.Substring(2);
            if (code.EndsWith("DB", StringComparison.Ordinal)) code = code.Substring(0, code.Length - 2);
            return int.TryParse(code, NumberStyles.None, CultureInfo.InvariantCulture, out int db) &&
                db >= 0 && db <= 30 && db % 10 == 0
                ? db.ToString(CultureInfo.InvariantCulture) + "dB" : "未知";
        }

        private static bool TryReadDatTiming(bool currentFormat, string[] fields,
            out DateTime first, out int samplingRate)
        {
            first = default;
            samplingRate = 0;
            string timestamp;
            string rate;
            if (currentFormat)
            {
                timestamp = fields[0] + fields[1].Substring(0, fields[1].IndexOf('-'));
                rate = fields[3];
            }
            else
            {
                if (fields.Length < 7) return false;
                timestamp = fields[0] + fields[1] + fields[2];
                rate = fields[4];
            }

            string timeFormat = timestamp.Length == 12 ? "yyyyMMddHHmm" : "yyyyMMddHHmmssfff";
            if (!DateTime.TryParseExact(timestamp, timeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out first))
                return false;

            // Historical releases also used fractional kHz settings such as 12.5K.
            bool kilohertz = rate.EndsWith("K", StringComparison.OrdinalIgnoreCase);
            string value = kilohertz ? rate.Substring(0, rate.Length - 1) : rate;
            if (!decimal.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal hertz) ||
                hertz > TimeSpan.TicksPerSecond)
                return false;
            if (kilohertz) hertz *= 1000;
            if (hertz < 1 || hertz > TimeSpan.TicksPerSecond || hertz != decimal.Truncate(hertz))
                return false;
            samplingRate = (int)hertz;
            return true;
        }

        private static long WriteDatSamples(SampleCsvWriter csv, StreamReader reader, string path, bool currentFormat,
            long completedBytes, long startTicks, int samplingRate, long count)
        {
            long sample = 0;
            for (; sample < count; sample++)
            {
                string value = ReadSample(reader, currentFormat, path);
                if (value == null) break;
                csv.Write(startTicks + sample * TimeSpan.TicksPerSecond / samplingRate, value);
                if ((sample & 16383) == 16383)
                    csv.ReportProgress(completedBytes + reader.BaseStream.Position);
            }
            return sample;
        }

        private sealed class SampleCsvWriter
        {
            private readonly StreamWriter writer;
            private readonly IProgress<int> progress;
            private readonly long totalBytes;
            private readonly char[] timestamp = new char[28];
            private long previousSecond = -1;
            private int reportedProgress;
            private long firstTicks = long.MaxValue;
            private long lastTicks = long.MinValue;
            private string station;
            private string rate;
            private string gain;

            public SampleCsvWriter(StreamWriter writer, IProgress<int> progress, long totalBytes)
            {
                this.writer = writer;
                this.progress = progress;
                this.totalBytes = totalBytes;
                timestamp[27] = ',';
            }

            public void Write(long ticks, string voltage)
            {
                long second = ticks / TimeSpan.TicksPerSecond;
                if (second != previousSecond)
                {
                    if (ticks < 0 || ticks > DateTime.MaxValue.Ticks)
                        throw new InvalidDataException("推算的采样时间超出有效日期范围。");
                    // Excel treats timestamps containing the ISO T as text and
                    // displays all seven fractional second digits.
                    string prefix = new DateTime(ticks).ToString(CsvTimePrefixFormat, CultureInfo.InvariantCulture);
                    prefix.CopyTo(0, timestamp, 0, 20);
                    previousSecond = second;
                }

                int fraction = (int)(ticks % TimeSpan.TicksPerSecond);
                for (int i = 26; i >= 20; i--)
                {
                    timestamp[i] = (char)('0' + fraction % 10);
                    fraction /= 10;
                }
                writer.Write(timestamp);
                writer.WriteLine(voltage);
            }

            public void IncludeSegment(long startTicks, long count, int samplingRate, string segmentStation, string segmentGain)
            {
                firstTicks = Math.Min(firstTicks, startTicks);
                lastTicks = Math.Max(lastTicks, startTicks + (count - 1) * TimeSpan.TicksPerSecond / samplingRate);
                string segmentRate = (samplingRate / 1000m).ToString(CultureInfo.InvariantCulture) + "K";
                station = station == null ? segmentStation : AcquisitionFileName.Merge(station, segmentStation);
                rate = rate == null ? segmentRate : AcquisitionFileName.Merge(rate, segmentRate);
                gain = gain == null ? segmentGain : AcquisitionFileName.Merge(gain, segmentGain);
            }

            public void WriteMetadata(Stream file, long position)
            {
                string start = new DateTime(firstTicks).ToString(CsvTimeFormat, CultureInfo.InvariantCulture);
                string end = new DateTime(lastTicks).ToString(CsvTimeFormat, CultureInfo.InvariantCulture);
                string summary = $"开始时间：{start},结束时间：{end}\r\n站号：{station},采样率：{rate},增益档位：{gain}\r\n";
                // Keep the seven spacer rows from older CSVs. Padding fits in
                // the last spacer and does not touch any metadata or data cell.
                byte[] metadata = new byte[CsvMetadataBytes];
                string header = summary + "\r\n\r\n\r\n\r\n\r\n\r\n";
                int length = Encoding.UTF8.GetBytes(header, 0, header.Length, metadata, 0);
                for (int i = length; i < metadata.Length - 2; i++)
                    metadata[i] = (byte)' ';
                metadata[metadata.Length - 2] = (byte)'\r';
                metadata[metadata.Length - 1] = (byte)'\n';
                file.Position = position;
                file.Write(metadata, 0, metadata.Length);
            }

            public void ReportProgress(long completedBytes)
            {
                if (progress == null || totalBytes == 0) return;
                int percent = Math.Min(99, (int)(100.0 * completedBytes / totalBytes));
                if (percent <= reportedProgress) return;
                reportedProgress = percent;
                progress.Report(percent);
            }
        }

        private static string ReadSample(StreamReader reader, bool currentFormat, string path)
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (currentFormat)
                {
                    if (!double.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                        double.IsNaN(value) || double.IsInfinity(value))
                        throw new InvalidDataException(Path.GetFileName(path) + " 含有无效的采样值。");
                    return line.Trim();
                }

                if ((double.TryParse(line, NumberStyles.Float, CultureInfo.CurrentCulture, out double legacyValue) ||
                     double.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out legacyValue)) &&
                    !double.IsNaN(legacyValue) && !double.IsInfinity(legacyValue) && legacyValue != -1.333314)
                    return legacyValue.ToString("G17", CultureInfo.InvariantCulture);
            }
            return null;
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
