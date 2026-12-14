using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using LJS.Class;

namespace LJS.Business
{
    internal sealed class CardHourCatalog
    {
        // Record timestamps are quantized to milliseconds and may include DMA/stop latency.
        private const long SessionGapTicks = 20 * TimeSpan.TicksPerMillisecond;

        internal static bool StartsNewSession(long? previousEnd, long first) =>
            !previousEnd.HasValue || Math.Abs(first - previousEnd.Value) > SessionGapTicks;

        internal sealed class Hour
        {
            private readonly List<(uint First, uint End)> ranges = new List<(uint, uint)>();
            public int Count { get; private set; }
            public long Samples { get; private set; }
            public DateTime FirstSample { get; private set; } = DateTime.MaxValue;
            public DateTime LastSample { get; private set; } = DateTime.MinValue;
            public uint FirstAddress => ranges[0].First;

            public void Add(uint address, int samples)
            {
                int last = ranges.Count - 1;
                if (last >= 0 && ranges[last].End == address)
                    ranges[last] = (ranges[last].First, address + 1U);
                else
                    ranges.Add((address, address + 1U));
                Count++;
                Samples += samples;
            }

            public void Add(uint address, int samples, long firstTicks, long lastTicks)
            {
                Add(address, samples);
                if (firstTicks < FirstSample.Ticks) FirstSample = new DateTime(firstTicks);
                if (lastTicks > LastSample.Ticks) LastSample = new DateTime(lastTicks);
            }

            public static Hour Combine(IEnumerable<Hour> hours)
            {
                var entries = hours.ToArray();
                var combined = new Hour { Samples = entries.Sum(hour => hour.Samples) };
                foreach (var range in entries.SelectMany(hour => hour.ranges).OrderBy(range => range.First))
                {
                    int last = combined.ranges.Count - 1;
                    if (last < 0 || range.First > combined.ranges[last].End)
                    {
                        combined.ranges.Add(range);
                        combined.Count += checked((int)(range.End - range.First));
                    }
                    else if (range.End > combined.ranges[last].End)
                    {
                        combined.Count += checked((int)(range.End - combined.ranges[last].End));
                        combined.ranges[last] = (combined.ranges[last].First, range.End);
                    }
                }
                return combined;
            }

            public IEnumerable<uint> Addresses()
            {
                foreach (var range in ranges)
                    for (uint address = range.First; address < range.End; address++)
                        yield return address;
            }

            public uint AddressAt(int index)
            {
                foreach (var range in ranges)
                {
                    int count = checked((int)(range.End - range.First));
                    if (index < count) return range.First + (uint)index;
                    index -= count;
                }
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            public bool Contains(uint address)
            {
                int first = 0;
                int end = ranges.Count;
                while (first < end)
                {
                    int index = first + (end - first) / 2;
                    var range = ranges[index];
                    if (address < range.First) end = index;
                    else if (address >= range.End) first = index + 1;
                    else return true;
                }
                return false;
            }
        }

        internal sealed class Session
        {
            public readonly SortedDictionary<DateTime, Hour> Hours = new SortedDictionary<DateTime, Hour>();
            public DateTime FirstSample { get; private set; } = DateTime.MaxValue;
            public DateTime LastSample { get; private set; } = DateTime.MinValue;

            public void Add(DateTime hour, uint address, int samples, long firstTicks, long lastTicks)
            {
                if (!Hours.TryGetValue(hour, out Hour entry))
                {
                    entry = new Hour();
                    Hours.Add(hour, entry);
                }
                entry.Add(address, samples, firstTicks, lastTicks);
                if (firstTicks < FirstSample.Ticks) FirstSample = new DateTime(firstTicks);
                if (lastTicks > LastSample.Ticks) LastSample = new DateTime(lastTicks);
            }
        }

        public readonly List<Session> Sessions = new List<Session>();
        public readonly Hour Filtered = new Hour();
        public int Version { get; private set; }
        public uint Limit { get; private set; }
        public int UntimedRecords { get; private set; }
        public readonly HashSet<uint> CorrectedTimestamps = new HashSet<uint>();
        private long? previousEnd;
        private Session currentSession;

        private readonly struct TimeEntry
        {
            public readonly long End;
            public readonly int Rate;
            public readonly int Samples;
            public bool Valid => Samples > 0;

            public TimeEntry(byte[] payload, int offset)
            {
                uint seconds = TimeHistoryTransfer.ReadUInt(payload, offset);
                uint packed = TimeHistoryTransfer.ReadUInt(payload, offset + 4);
                int samples = (int)(packed & 0x7FFF);
                int milliseconds = (int)(packed >> 17);
                Rate = 128000 >> (int)((packed >> 15) & 3);
                End = TimeHistoryTransfer.Epoch.Ticks + (long)seconds * TimeSpan.TicksPerSecond +
                    milliseconds * TimeSpan.TicksPerMillisecond;
                Samples = samples <= 24000 && milliseconds <= 999 && seconds <= 3155759999U ? samples : 0;
            }

            public long First => End - (long)(Samples - 1) * TimeSpan.TicksPerSecond / Rate;
        }

        public static CardHourCatalog Load(DateTime from, DateTime to, CancellationToken token, IProgress<int> progress,
            int? connectionVersion = null)
        {
            using (var transfer = new TimeHistoryTransfer(connectionVersion))
            {
                var catalog = new CardHourCatalog { Version = transfer.ConnectionVersion };
                uint cursor = 0;
                uint limit = uint.MaxValue;
                int lastProgress = -1;
                var progressInterval = Stopwatch.StartNew();
                TimeEntry previous = default;
                TimeEntry pending = default;
                do
                {
                    token.ThrowIfCancellationRequested();
                    var page = transfer.Request(4, cursor, limit, 0, 0, CancellationToken.None);
                    token.ThrowIfCancellationRequested();
                    int count = page.Payload.Length / TimeHistoryTransfer.TimeEntryBytes;
                    if ((limit != uint.MaxValue && page.Limit != limit) || page.Next > page.Limit ||
                        page.Next < cursor || page.Next - cursor != (uint)count ||
                        (count == 0 && page.Next != page.Limit))
                        throw new InvalidDataException("设备返回的时间索引范围异常");
                    limit = page.Limit;
                    for (int index = 0; index < count; index++)
                    {
                        uint address = cursor + (uint)index;
                        var current = new TimeEntry(page.Payload, index * TimeHistoryTransfer.TimeEntryBytes);
                        if (address > 0)
                            catalog.Add(address - 1U, previous, pending, current, from, to);
                        previous = pending;
                        pending = current;
                    }
                    cursor = page.Next;
                    int percent = limit == 0 ? 100 : (int)((ulong)cursor * 100 / limit);
                    if (percent != lastProgress && (lastProgress < 0 || percent == 100 ||
                        progressInterval.ElapsedMilliseconds >= 125))
                    {
                        progress.Report(percent);
                        lastProgress = percent;
                        progressInterval.Restart();
                    }
                } while (cursor < limit);
                if (cursor > 0) catalog.Add(cursor - 1U, previous, pending, default, from, to);
                catalog.Limit = limit;
                return catalog;
            }
        }

        private void Add(uint address, TimeEntry previous, TimeEntry entry, TimeEntry next, DateTime from, DateTime to)
        {
            if (!entry.Valid)
            {
                UntimedRecords++;
                previousEnd = null;
                currentSession = null;
                return;
            }
            int rate = entry.Rate;
            int samples = entry.Samples;
            long end = entry.End;
            long first = entry.First;
            // Old firmware could record the preceding second when TIM7 wrapped.
            // Require both neighboring records to agree before adjusting the time.
            if (previous.Valid && next.Valid && previous.Rate == rate && next.Rate == rate &&
                end % TimeSpan.TicksPerSecond < 2 * TimeSpan.TicksPerMillisecond &&
                !StartsNewSession(previous.End, first + TimeSpan.TicksPerSecond) &&
                !StartsNewSession(end + TimeSpan.TicksPerSecond, next.First))
            {
                first += TimeSpan.TicksPerSecond;
                end += TimeSpan.TicksPerSecond;
                CorrectedTimestamps.Add(address);
            }
            if (StartsNewSession(previousEnd, first))
                currentSession = null;
            previousEnd = end;
            long overlapStart = Math.Max(first, from.Ticks);
            long overlapEnd = Math.Min(end, to.Ticks - 1);
            if (overlapStart > overlapEnd) return;

            long firstHour = overlapStart - overlapStart % TimeSpan.TicksPerHour;
            int matchedSamples = 0;
            for (long ticks = firstHour; ticks <= overlapEnd; ticks += TimeSpan.TicksPerHour)
            {
                long start = Math.Max(ticks, overlapStart);
                long finish = Math.Min(ticks + TimeSpan.TicksPerHour, overlapEnd + 1);
                int begin = HistoryExportWriter.BoundaryIndex(start, first, samples, rate);
                int stop = HistoryExportWriter.BoundaryIndex(finish, first, samples, rate);
                if (begin >= stop) continue;
                if (currentSession == null)
                {
                    currentSession = new Session();
                    Sessions.Add(currentSession);
                }
                long firstSample = first + (long)begin * TimeSpan.TicksPerSecond / rate;
                long lastSample = first + (long)(stop - 1) * TimeSpan.TicksPerSecond / rate;
                currentSession.Add(new DateTime(ticks), address, stop - begin, firstSample, lastSample);
                matchedSamples += stop - begin;
            }
            if (matchedSamples > 0) Filtered.Add(address, matchedSamples);
        }
    }
}
