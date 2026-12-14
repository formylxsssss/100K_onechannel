using FftSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LJS.Class
{
    public class MyFFT
    {
        private double[] _srcdata;
        private int _freq;
        private Complex[] _fftsResult;
        private double[] _xvalue;
        public double[] XValue { get { return _xvalue; } }
        private double[] _yvalue;
        public double[] YValue { get { return _yvalue; } }
        public MyFFT(double[] srcdata, int freq)
        {
            this._srcdata = srcdata;
            this._freq = freq;
        }
        public bool DataRule(out string errinfo)
        {
            errinfo = "";
            int len = this._srcdata.Length;
            if (len <= 0)
            {
                errinfo = "原始数据长度为0";
                return false;
            }
            if (!Is2Pow(len))
            {
                int resetlen = Len2Pow(len);
                if (resetlen == 0)
                {
                    errinfo = "计算数据长度失败";
                    return false;
                }
                if (resetlen < len)
                {
                    errinfo = "计算数据长度异常";
                    return false;
                }
                if (!ArrayResize(resetlen, out errinfo))
                {
                    return false;
                }
            }
            return true;
        }
        private bool Is2Pow(int len)
        {
            return (len > 0) && ((len & (len - 1)) == 0);
        }
        private int Len2Pow(int len)
        {
            for (int i = 1; i < 32; i++)
            {
                if ((len > Math.Pow(2, i - 1)) && (len < Math.Pow(2, i)))
                {
                    return (int)Math.Pow(2, i);
                }
            }
            return 0;
        }
        private bool ArrayResize(int resetlen, out string errinfo)
        {
            try
            {
                errinfo = "";
                double[] tmp = new double[this._srcdata.Length];
                for (int i = 0; i < tmp.Length; i++)
                {
                    tmp[i] = this._srcdata[i];
                }
                this._srcdata = new double[resetlen];
                for (int i = 0; i < tmp.Length; i++)
                {
                    this._srcdata[i] = tmp[i];
                }
                for (int i = tmp.Length; i < resetlen; i++)
                {
                    this._srcdata[i] = 0.0d;
                }
                return true;
            }
            catch (Exception ex)
            {
                errinfo = ex.ToString();
                return false;
            }
        }
        public bool DataFFT(out string errinfo)
        {
            errinfo = string.Empty;
            int len = this._srcdata.Length;
            if (!Is2Pow(len))
            {
                errinfo = "数据长度不是2的N次方";
                return false;
            }

            _fftsResult = FFT.Forward(this._srcdata);

            double[] absfft = new double[len];
            for (int i = 0; i < absfft.Length; i++)
            {
                absfft[i] = _fftsResult[i].Magnitude;
            }

            for (int i = 0; i < absfft.Length; i++)
            {
                absfft[i] = absfft[i] / len;
            }

            double[] halfabsfft = new double[len / 2 + 1];
            for (int i = 0; i < halfabsfft.Length; i++)
            {
                halfabsfft[i] = absfft[i];
            }

            double[] fftpowers = new double[halfabsfft.Length];
            for (int i = 0; i < halfabsfft.Length; i++)
            {
                fftpowers[i] = 20 * Math.Log10(halfabsfft[i]);
            }

            // halfabsfft is the one-sided spectrum.  Generate its bins from the
            // original FFT length; passing the half length to FrequencyScale
            // incorrectly folds negative frequencies into the displayed range.
            double[] fftfreqs = new double[halfabsfft.Length];
            for (int i = 0; i < fftfreqs.Length; i++)
            {
                fftfreqs[i] = (double)i * this._freq / len;
            }

            if (fftpowers.Length != fftfreqs.Length)
            {
                errinfo = "处理结果 x，y的长度不匹配";
                return false;
            }

            int fftlen = fftpowers.Length;
            this._xvalue = new double[fftlen];
            this._yvalue = new double[fftlen];

            for (int i = 0; i < fftlen; i++)
            {
                this._xvalue[i] = fftfreqs[i];
                this._yvalue[i] = fftpowers[i];
            }
            return true;
        }
        public Complex[] GetFFTResult()
        {
            return _fftsResult;
        }
    }
}
