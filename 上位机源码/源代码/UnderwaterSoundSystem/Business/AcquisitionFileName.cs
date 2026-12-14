using System;
using System.Globalization;
using System.IO;

namespace LJS.Business
{
    internal static class AcquisitionFileName
    {
        public const string Mixed = "混合";
        internal const int DefaultPeriodIndex = 2;
        internal static readonly string[] PeriodChoices = { "10 分钟", "30 分钟", "1 小时", "总体保存" };
        private static readonly TimeSpan[] Periods =
            { TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(30), TimeSpan.FromHours(1), TimeSpan.Zero };

        internal static TimeSpan SavePeriod(int index) => Periods[index];

        public static DateTime PeriodStart(DateTime stamp, TimeSpan duration)
        {
            return new DateTime(stamp.Ticks - stamp.Ticks % duration.Ticks, stamp.Kind);
        }

        public static string Stem(DateTime first, DateTime last, string station, string rate, string gain)
        {
            return first.ToString("yyyyMMdd_HHmmssfff", CultureInfo.InvariantCulture) + "-" +
                last.ToString(first.Date == last.Date ? "HHmmssfff" : "yyyyMMdd_HHmmssfff", CultureInfo.InvariantCulture) +
                "_站号" + station + "_" + rate + "_" + gain;
        }

        public static bool TryRead(string path, out string[] fields)
        {
            fields = Path.GetFileNameWithoutExtension(path).Split('_');
            if (fields.Length < 5 || fields[0].Length != 8) return false;
            if (fields[2].StartsWith("站号", StringComparison.Ordinal))
            {
                string times = fields[1];
                return (times.Length == 9 && times[4] == '-') || (times.Length == 19 && times[9] == '-');
            }
            if (fields.Length < 6 || fields[1].Length != 18 || fields[1][9] != '-' ||
                fields[2].Length != 9 || !fields[3].StartsWith("站号", StringComparison.Ordinal))
                return false;
            fields = new[] { fields[0], fields[1] + "_" + fields[2], fields[3], fields[4], fields[5] };
            return true;
        }

        public static string Merge(string current, string incoming) => current == incoming ? current : Mixed;

        public static string Station(byte value) => value.ToString("D2", CultureInfo.InvariantCulture);
        public static string Rate(int hertz) => (hertz / 1000).ToString(CultureInfo.InvariantCulture) + "K";
        public static string Gain(int code) => code <= 3
            ? (code * 10).ToString(CultureInfo.InvariantCulture) + "dB" : "未知";
    }
}
