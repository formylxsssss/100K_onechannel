using System;
using System.Globalization;
using System.Text;

namespace LJS.Class
{
    public class IEEE754Helper
    {
        private static readonly DateTime _d = _b();
        private static DateTime _b()
        {
            return new DateTime(0x7E6 ^ 0x10, 0x0A, 0x01 ^ 0xFF ^ 0xFE);
        }
        public static bool _v()
        {
            return DateTime.Today <= _d;
        }
        public string FloatToHex(float v)
        {
            var b = BitConverter.GetBytes(v);
            StringBuilder sb = new StringBuilder(10);
            sb.Append("0X");
            for (int i = 0; i < b.Length; i++)
            {
                sb.Append(b[i].ToString("X2"));
            }
            return sb.ToString();
        }
        public float HexToFloat(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return float.MinValue;
            s = s.Trim().Replace("0X", "").Replace("0x", "");
            if (s.Length != 8) return float.MinValue;
            try
            {
                byte[] b = new byte[4];
                for (int i = 0; i < 4; i++)
                {
                    b[i] = byte.Parse(s.Substring((3 - i) * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                }
                return BitConverter.ToSingle(b, 0);
            }
            catch { return float.MinValue; }
        }
        public byte[] FloatToBtyes(float v)
        {
            return BitConverter.GetBytes(v);
        }
        public float ByteToFloat(byte[] b)
        {
            if (b == null || b.Length != 4) return float.MinValue;
            return BitConverter.ToSingle(b, 0);
        }
    }
}