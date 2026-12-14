using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace LJS.Business
{
    internal sealed class LiveDatWriter : IDisposable
    {
        private string root;
        private TimeSpan period;
        private DateTime periodStart;
        private int session;
        private string station;
        private string rate;
        private string gain;
        private string pendingPath;
        private DateTime firstSample;
        private DateTime lastSample;
        private DateTime nextSample;
        private FileStream stream;
        private StreamWriter writer;
        private DateTime nextFlush;

        public void Write(string directory, DateTime receivedAt, string stationText, string rateText, string gainText,
            DatSamples samples, int samplingRate, TimeSpan filePeriod, int captureSession)
        {
            if (samples.Count == 0) return;
            if (root != directory || period != filePeriod || session != captureSession)
            {
                CloseFile();
                root = directory;
                period = filePeriod;
                session = captureSession;
                nextSample = DateTime.MinValue;
            }

            long firstTicks = Math.Max(nextSample.Ticks,
                receivedAt.Ticks - (long)(samples.Count - 1) * TimeSpan.TicksPerSecond / samplingRate);
            // Frames received in a burst can have overlapping reception timestamps.
            // Keep their sample order and place each frame at or after the prior one.
            nextSample = new DateTime(firstTicks + (long)samples.Count * TimeSpan.TicksPerSecond / samplingRate);
            int begin = 0;
            while (begin < samples.Count)
            {
                var first = new DateTime(firstTicks + (long)begin * TimeSpan.TicksPerSecond / samplingRate);
                DateTime start = period == TimeSpan.Zero ? DateTime.MinValue : AcquisitionFileName.PeriodStart(first, period);
                int end = period == TimeSpan.Zero ? samples.Count :
                    HistoryExportWriter.BoundaryIndex(start.Add(period).Ticks, firstTicks, samples.Count, samplingRate);

                if (writer != null && start != periodStart) CloseFile();
                if (writer == null) Open(start, first, stationText, rateText, gainText);
                AppendSamples(samples, begin, end);
                station = AcquisitionFileName.Merge(station, stationText);
                rate = AcquisitionFileName.Merge(rate, rateText);
                gain = AcquisitionFileName.Merge(gain, gainText);
                lastSample = new DateTime(firstTicks + (long)(end - 1) * TimeSpan.TicksPerSecond / samplingRate);
                begin = end;
            }
        }

        private void Open(DateTime start, DateTime first, string stationText, string rateText, string gainText)
        {
            string folder = period == TimeSpan.Zero ? root :
                Path.Combine(root, first.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
                    first.ToString("HH", CultureInfo.InvariantCulture));
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, FormattableString.Invariant(
                $"{first:yyyyMMdd_HHmmssfff}_在线采集_写入中_{Guid.NewGuid():N}.dat.partial"));
            stream = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.Read, 65536);
            try { writer = new StreamWriter(stream, DatSamples.TextEncoding, 65536, leaveOpen: true); }
            catch { stream.Dispose(); stream = null; throw; }
            pendingPath = path;
            periodStart = start;
            station = stationText;
            rate = rateText;
            gain = gainText;
            firstSample = first;
            lastSample = DateTime.MinValue;
            nextFlush = DateTime.UtcNow.AddSeconds(2);
        }

        private void AppendSamples(DatSamples samples, int begin, int end)
        {
            var lines = new StringBuilder((end - begin) * DatSamples.BytesPerSample);
            for (int i = begin; i < end; i++)
                lines.Append(samples.FormatVoltage(i)).Append(DatSamples.NewLine);
            long offset = stream.Position;
            try
            {
                writer.Write(lines.ToString());
                writer.Flush();
                if (DateTime.UtcNow >= nextFlush)
                {
                    stream.Flush(true);
                    nextFlush = DateTime.UtcNow.AddSeconds(2);
                }
            }
            catch
            {
                try { writer.Dispose(); }
                catch (IOException) { }
                finally
                {
                    try { stream.SetLength(offset); }
                    finally { stream.Dispose(); writer = null; stream = null; }
                }
                FinalizeFile();
                throw;
            }
        }

        private void CloseFile()
        {
            if (writer == null) return;
            try
            {
                writer.Dispose();
                stream.Flush(true);
            }
            finally
            {
                stream.Dispose();
                writer = null;
                stream = null;
            }
            FinalizeFile();
        }

        private void FinalizeFile()
        {
            if (lastSample == DateTime.MinValue)
            {
                File.Delete(pendingPath);
                return;
            }
            string stem = AcquisitionFileName.Stem(firstSample, lastSample, station, rate, gain) + "_在线采集";
            string folder = Path.GetDirectoryName(pendingPath);
            string target = Path.Combine(folder, stem + ".dat");
            if (File.Exists(target))
                target = Path.Combine(folder, stem + "_" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".dat");
            File.Move(pendingPath, target);
        }

        public void Dispose() => CloseFile();
    }
}
