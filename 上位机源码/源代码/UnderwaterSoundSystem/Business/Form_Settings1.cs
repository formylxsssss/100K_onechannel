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
    public partial class Form_Settings1 : Office2007Form
    {
        public Form_Settings1()
        {
            InitializeComponent();
        }

        private int countdownSeconds = 20;
        private bool deviceEventsSubscribed;

        private void SubscribeDeviceConnection()
        {
            if (deviceEventsSubscribed) return;
            DeviceConnectionManager.Instance.ConnectionChanged += DeviceConnectionChanged;
            DeviceConnectionManager.Instance.ListenerError += DeviceListenerError;
            deviceEventsSubscribed = true;
            DeviceConnectionChanged(
                DeviceConnectionManager.Instance.IsConnected,
                DeviceConnectionManager.Instance.RemoteEndPoint);
        }

        private void UnsubscribeDeviceConnection()
        {
            if (!deviceEventsSubscribed) return;
            DeviceConnectionManager.Instance.ConnectionChanged -= DeviceConnectionChanged;
            DeviceConnectionManager.Instance.ListenerError -= DeviceListenerError;
            deviceEventsSubscribed = false;
        }

        private void DeviceConnectionChanged(bool connected, string endpoint)
        {
            Action update = () =>
            {
                lbl_JT.Text = connected ? "连接成功！\r\n" : "等待设备连接！\r\n";
                if (connected) timer_Clock.Start();
            };
            if (IsHandleCreated && InvokeRequired) BeginInvoke(update); else update();
        }

        private void DeviceListenerError(string message)
        {
            Action update = () => lbl_JT.Text = message + "\r\n";
            if (IsHandleCreated && InvokeRequired) BeginInvoke(update); else update();
        }

        public string GetLocalIp()
        {
            string AddressIP = string.Empty;
            foreach (IPAddress _IPAddress in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (_IPAddress.AddressFamily.ToString() == "InterNetwork")
                {
                    AddressIP = _IPAddress.ToString();
                }
            }
            return AddressIP;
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

        private void Form_GatherSet_IP_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            GC.Collect();

            string sql = "SELECT ip ,port ,switch ,rangey FROM bs_settings1";
            DataTable dt_Info = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];

            if (dt_Info.Rows.Count == 1)
            {
                this.txtip.Text = dt_Info.Rows[0]["ip"].ToString();
                this.txtprot.Text = dt_Info.Rows[0]["port"].ToString();
                this.txtrangey.Text = dt_Info.Rows[0]["rangey"].ToString();
            }
            else
            {
                this.txtip.Text = "";
                this.txtprot.Text = "";
                this.txtrangey.Text = "2.5";
            }

            try
            {
                IPAddress ip = IPAddress.Parse(this.txtip.Text);
                DeviceConnectionManager.Instance.EnsureStarted(ip, Convert.ToInt32(this.txtprot.Text));
                SubscribeDeviceConnection();
            }
            catch { }
        }

        private void Form_Settings2_FormClosing(object sender, FormClosingEventArgs e)
        {
            UnsubscribeDeviceConnection();
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            UnsubscribeDeviceConnection();
            this.DialogResult = DialogResult.Cancel;
        }

        private void timer_Clock_Tick(object sender, EventArgs e)
        {
            if (countdownSeconds > 0)
            {
                countdownSeconds--;
                CountdownLabel.Text = $"倒计时: {countdownSeconds}";
            }
            else
            {
                CountdownLabel.Text = ".";
                timer_Clock.Stop();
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

        private void btn_Save_Click(object sender, EventArgs e)
        {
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

            string sql = @" UPDATE bs_settings1
                             SET ip = '" + str_ip + @"' ,
                                     port = '" + str_prot + @"' ,
                                     switch = '开启' ,
                                     rangey = '" + str_rangey + @"'";

            int rowcount = SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);
            if (rowcount != 1)
            {
                MessageBoxEx.Show("保存失败，请联系管理员。", "提示");
                return;
            }
            IPAddress listenAddress;
            int listenPort;
            if (IPAddress.TryParse(str_ip, out listenAddress) && int.TryParse(str_prot, out listenPort))
                DeviceConnectionManager.Instance.EnsureStarted(listenAddress, listenPort);
            MessageBoxEx.Show("保存成功。", "提示");
        }
    }
}
