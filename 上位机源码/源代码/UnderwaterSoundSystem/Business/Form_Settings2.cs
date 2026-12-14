using Common;
using DevComponents.DotNetBar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LJS.Class;

namespace LJS.Business
{
    public partial class Form_Settings2 : Office2007Form
    {
        public Form_Settings2()
        {
            InitializeComponent();
        }

        private bool deviceEventsSubscribed;

        private void SubscribeDeviceConnection()
        {
            if (deviceEventsSubscribed) return;
            DeviceConnectionManager.Instance.ConnectionChanged += DeviceConnectionChanged;
            DeviceConnectionManager.Instance.StatusFrameReceived += ProcessDeviceStatus;
            deviceEventsSubscribed = true;
            DeviceConnectionChanged(
                DeviceConnectionManager.Instance.IsConnected,
                DeviceConnectionManager.Instance.RemoteEndPoint);

            byte[] lastStatus = DeviceConnectionManager.Instance.LastStatusFrame;
            if (lastStatus != null)
                ProcessDeviceStatus(lastStatus);
        }

        private void UnsubscribeDeviceConnection()
        {
            if (!deviceEventsSubscribed) return;
            DeviceConnectionManager.Instance.ConnectionChanged -= DeviceConnectionChanged;
            DeviceConnectionManager.Instance.StatusFrameReceived -= ProcessDeviceStatus;
            deviceEventsSubscribed = false;
        }

        private void DeviceConnectionChanged(bool connected, string endpoint)
        {
            Action update = () => labelState.Text = connected ? "已连接" : "等待设备连接";
            if (IsHandleCreated && InvokeRequired) BeginInvoke(update); else update();
        }

        private void ProcessDeviceStatus(byte[] status)
        {
            if (status == null || status.Length != 22 ||
                status[5] != 0x53 || status[6] != 0x54 || status[7] != 0x41)
                return;

            string samplingRate = SamplingRateFromCode(status[3]);
            string gain = GainFromCode(status[4]);
            string storageRate = StorageRateFromCode(status[8]);

            Action update = () =>
            {
                txt站号.Text = status[1].ToString();
                if (samplingRate != null) cbb采样频率.Text = samplingRate;
                if (gain != null) cbb增益倍数.Text = gain;
                if (storageRate != null) cbb存储采样频率.Text = storageRate;
                labelState.Text = "已连接（已读取设备当前配置）";
            };

            if (IsHandleCreated && InvokeRequired) BeginInvoke(update); else update();
        }

        private static string SamplingRateFromCode(byte code)
        {
            switch (code)
            {
                case 0x00: return "128K";
                case 0x01: return "64K";
                case 0x02: return "32K";
                case 0x03: return "16K";
                default: return null;
            }
        }

        private static string StorageRateFromCode(byte code)
        {
            switch (code)
            {
                case 0x20:
                case 0x00: return "128K";
                case 0x21:
                case 0x01: return "64K";
                case 0x22:
                case 0x02: return "32K";
                case 0x23:
                case 0x03: return "16K";
                default: return null;
            }
        }

        private static string GainFromCode(byte code)
        {
            switch (code)
            {
                case 0x00: return "0dB";
                case 0x01: return "10dB";
                case 0x02: return "20dB";
                case 0x03: return "30dB";
                default: return null;
            }
        }

        private void BindData()
        {
            string sql = "SELECT * FROM bs_settings2";
            DataTable dt_Info = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];
            if (dt_Info.Rows.Count == 1)
            {
                this.txt站号.Text = dt_Info.Rows[0]["zh"].ToString();
                this.txt存储路径.Text = dt_Info.Rows[0]["files"].ToString();
                this.cbb采样频率.Text = NormalizeSamplingRateText(dt_Info.Rows[0]["cypl"].ToString());
                this.cbb存储采样频率.Text = NormalizeSamplingRateText(dt_Info.Rows[0]["cccypl"].ToString());
                this.cbb增益倍数.Text = NormalizeGainText(dt_Info.Rows[0]["zybs"].ToString());
                this.txt上限.Text = dt_Info.Rows[0]["shangxian"].ToString();
                this.txt下限.Text = dt_Info.Rows[0]["xiaxian"].ToString();
            }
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

        private static string NormalizeGainText(string value)
        {
            string gain = (value ?? string.Empty).Trim().ToUpperInvariant().Replace(" ", "");
            switch (gain)
            {
                case "DB0":
                case "0DB":
                case "0.25": return "0dB";
                case "DB10":
                case "10DB":
                case "1": return "10dB";
                case "DB20":
                case "20DB":
                case "50": return "20dB";
                case "DB30":
                case "30DB":
                case "500": return "30dB";
                default: return value == null ? string.Empty : value.Trim();
            }
        }

        private static string NormalizeSamplingRateText(string value)
        {
            string rate = (value ?? string.Empty).Trim().ToUpperInvariant();
            switch (rate)
            {
                case "100K":
                case "128K": return "128K";
                case "50K":
                case "64K": return "64K";
                case "25K":
                case "32K": return "32K";
                case "12.5K":
                case "16K": return "16K";
                default: return value == null ? string.Empty : value.Trim();
            }
        }

        private static bool TryGetGainCode(string value, out byte code)
        {
            switch (NormalizeGainText(value))
            {
                case "0dB": code = 0; return true;
                case "10dB": code = 1; return true;
                case "20dB": code = 2; return true;
                case "30dB": code = 3; return true;
                default: code = 0; return false;
            }
        }

        private void Form_GatherSet_Info_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            GC.Collect();

            this.txtyear.Text = DateTime.Now.Year.ToString().Substring(2, 2);
            this.txtmonth.Text = DateTime.Now.Month.ToString();
            this.txtday.Text = DateTime.Now.Day.ToString();
            this.txthour.Text = DateTime.Now.Hour.ToString();
            this.txtmin.Text = DateTime.Now.Minute.ToString();
            this.txtsecont.Text = DateTime.Now.Second.ToString();

            BindData();
            BindData2();
        }

        public void BindData2()
        {
            try
            {
                string sql = "SELECT ip ,port ,switch ,rangey FROM bs_settings1";
                DataTable dt_Info = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];
                if (dt_Info.Rows.Count == 1)
                {
                    this.txtip.Text = dt_Info.Rows[0]["ip"].ToString();
                    this.txtprot.Text = dt_Info.Rows[0]["port"].ToString();
                    this.txtrangey.Text = dt_Info.Rows[0]["rangey"].ToString();

                    IPAddress ip = IPAddress.Parse(dt_Info.Rows[0]["ip"].ToString());
                    DeviceConnectionManager.Instance.EnsureStarted(
                        ip,
                        Convert.ToInt32(dt_Info.Rows[0]["port"].ToString()));
                    SubscribeDeviceConnection();
                }
                else
                {
                    this.txtip.Text = "";
                    this.txtprot.Text = "";
                    this.txtrangey.Text = "2.5";
                }
            }
            catch { }
        }

        private void Form_Settings1_FormClosing(object sender, FormClosingEventArgs e)
        {
            UnsubscribeDeviceConnection();
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            UnsubscribeDeviceConnection();
            this.DialogResult = DialogResult.Cancel;
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            // Use the time at the instant the command is sent.  The text boxes
            // were previously populated only when the page opened and could be stale.
            DateTime grantTime = DateTime.Now;
            txtyear.Text = (grantTime.Year % 100).ToString("D2");
            txtmonth.Text = grantTime.Month.ToString("D2");
            txtday.Text = grantTime.Day.ToString("D2");
            txthour.Text = grantTime.Hour.ToString("D2");
            txtmin.Text = grantTime.Minute.ToString("D2");
            txtsecont.Text = grantTime.Second.ToString("D2");

            string strCYPL = "00";
            if (this.cbb采样频率.Text == "128K") strCYPL = "00";
            if (this.cbb采样频率.Text == "64K") strCYPL = "01";
            if (this.cbb采样频率.Text == "32K") strCYPL = "02";
            if (this.cbb采样频率.Text == "16K") strCYPL = "03";

            byte gainCode;
            if (!TryGetGainCode(this.cbb增益倍数.Text, out gainCode))
            {
                MessageBoxEx.Show("请选择有效的增益档位。", "提示");
                this.cbb增益倍数.Focus();
                return;
            }
            this.cbb增益倍数.Text = NormalizeGainText(this.cbb增益倍数.Text);
            string strZYBS = gainCode.ToString("X2");

            string strCCCYPL = "20";
            if (this.cbb存储采样频率.Text == "128K") strCCCYPL = "20";
            // Unified storage-rate protocol: 0x20..0x23 map to rate 0..3.
            if (this.cbb存储采样频率.Text == "64K") strCCCYPL = "21";
            if (this.cbb存储采样频率.Text == "32K") strCCCYPL = "22";
            if (this.cbb存储采样频率.Text == "16K") strCCCYPL = "23";

            string _Year = Convert.ToInt32(this.txtyear.Text.Trim()).ToString("X2");
            string _Month = Convert.ToInt32(this.txtmonth.Text.Trim()).ToString("X2");
            string _Day = Convert.ToInt32(this.txtday.Text.Trim()).ToString("X2");
            string _Hour = Convert.ToInt32(this.txthour.Text.Trim()).ToString("X2");
            string _Minute = Convert.ToInt32(this.txtmin.Text.Trim()).ToString("X2");
            string _Second = Convert.ToInt32(this.txtsecont.Text.Trim()).ToString("X2");
            string ZH = Convert.ToInt32(this.txt站号.Text.Trim()).ToString("X2");

            string message = "0F " + ZH + @" 03 " + strCYPL + @" " + strZYBS + @" 00 00 00 " + strCCCYPL + @" F0 " + _Year + " " + _Month + " " + _Day + " " + _Hour + " " + _Minute + " " + _Second + " F1";

            byte[] parameterCommand = HexStringToByteArray(message);
            using (ManualResetEventSlim parameterConfirmed = new ManualResetEventSlim(false))
            {
                Action<byte[]> statusHandler = status =>
                {
                    if (status != null && status.Length == 22 &&
                        status[5] == 0x53 && status[6] == 0x54 && status[7] == 0x41 &&
                        status[1] == parameterCommand[1] && status[2] == 0x03 &&
                        status[3] == parameterCommand[3] &&
                        status[4] == parameterCommand[4] &&
                        status[8] == parameterCommand[8] &&
                        status[20] == 0xA7)
                        parameterConfirmed.Set();
                };

                DeviceConnectionManager.Instance.StatusFrameReceived += statusHandler;
                try
                {
                    if (!DeviceConnectionManager.Instance.Send(parameterCommand))
                    {
                        MessageBoxEx.Show("参数下发失败：设备尚未连接，请连接后重试。", "提示");
                        return;
                    }

                    if (!parameterConfirmed.Wait(3000))
                    {
                        MessageBoxEx.Show("参数已发送，但设备未确认写入EEPROM，请勿关机并重试。", "提示");
                        return;
                    }
                }
                finally
                {
                    DeviceConnectionManager.Instance.StatusFrameReceived -= statusHandler;
                }
            }

            string sql = @" UPDATE bs_settings2
                            SET [zh] = '" + this.txt站号.Text + @"' ,
                                    [files] = '" + this.txt存储路径.Text + @"' ,
                                    [cypl] = '" + this.cbb采样频率.Text + @"' ,
                                    [cccypl] = '" + this.cbb存储采样频率.Text + @"' ,
                                    [zybs] = '" + this.cbb增益倍数.Text + @"' ,
                                    [shangxian] = '" + this.txt上限.Text + @"' ,
                                    [xiaxian] = '" + this.txt下限.Text + @"'";

            int rowcount = SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);
            if (rowcount != 1)
            {
                MessageBoxEx.Show("保存失败，请联系管理员。", "提示");
                return;
            }

            string str_ip = this.txtip.Text.Trim();
            string str_prot = this.txtprot.Text.Trim();
            string str_rangey = this.txtrangey.Text.Trim();

            if (str_ip == "")
            {
                MessageBoxEx.Show("请填写ip。", "提示");
                this.txtip.Focus();
                return;
            }
            if (str_prot == "")
            {
                MessageBoxEx.Show("请填写端口号。", "提示");
                this.txtprot.Focus();
                return;
            }
            if (str_rangey == "")
            {
                MessageBoxEx.Show("请填写端口号。", "提示");
                this.txtprot.Focus();
                return;
            }

            string sql2 = @" UPDATE bs_settings1
                              SET ip = '" + str_ip + @"' ,
                                      port = '" + str_prot + @"' ,
                                      switch = '开启' ,
                                      rangey = '" + str_rangey + @"'";

            SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql2);

            IPAddress listenAddress;
            int listenPort;
            if (IPAddress.TryParse(str_ip, out listenAddress) && int.TryParse(str_prot, out listenPort))
                DeviceConnectionManager.Instance.EnsureStarted(listenAddress, listenPort);

            MessageBoxEx.Show("保存成功。", "提示");
            BindData();
        }

        private void btnSelectPath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "请选择一个文件夹";
                folderDialog.ShowNewFolderButton = true;
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txt存储路径.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("《信息确认》\n\r \n\r" +
                                "====================\n\r \n\r" +
                                "当前时间 [ " + DateTime.Now.ToString() + " ]\n\r \n\r" +
                                "====================\n\r \n\r" +
                                "确定执行清除操作吗？", "提示", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            string message = "0F 0A 03 00 00 00 00 01 00 F0";
            DeviceConnectionManager.Instance.Send(HexStringToByteArray(message));
            MessageBoxEx.Show("清除成功。", "提示");
        }

        
    }
}
