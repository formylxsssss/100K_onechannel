using System.Globalization;
using System.Text;

namespace LJS.Business
{
    internal readonly struct DatSamples
    {
        private const string VoltageFormat = "+00.000000;-00.000000";
        internal const string NewLine = "\r\n";
        // Ten ASCII characters for the voltage and two for CRLF.
        internal const int BytesPerSample = 12;
        internal static readonly Encoding TextEncoding = new UTF8Encoding(false);

        private readonly byte[] source;
        private readonly int start;
        private readonly int stride;
        internal int Count { get; }

        internal DatSamples(byte[] source, int start, int stride, int count)
        {
            this.source = source;
            this.start = start;
            this.stride = stride;
            Count = count;
        }

        internal double ReadVoltage(int sample)
        {
            int offset = start + sample * stride;
            int raw = (source[offset] << 16) | (source[offset + 1] << 8) | source[offset + 2];
            if ((raw & 0x800000) != 0) raw |= unchecked((int)0xFF000000);
            return raw * (10.0 / 8388607.0);
        }

        internal string FormatVoltage(int sample) =>
            ReadVoltage(sample).ToString(VoltageFormat, CultureInfo.InvariantCulture);
    }
}
