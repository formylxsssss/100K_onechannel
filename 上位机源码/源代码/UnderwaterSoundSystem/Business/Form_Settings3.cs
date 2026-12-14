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
    public partial class Form_Settings3 : Office2007Form
    {
        private bool deviceEventsSubscribed;

        public Form_Settings3()
        {
            InitializeComponent();
        }

        private void BindData()
        {
            string sql = "SELECT * FROM bs_settings3";
            DataTable dt_Info = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];
            if (dt_Info.Rows.Count == 1)
            {
                this.txt存储路径.Text = dt_Info.Rows[0]["files"].ToString();
                this.txt上次终止地址.Text = dt_Info.Rows[0]["process"].ToString();
                this.txt读取起始地址.Text = dt_Info.Rows[0]["qsdz"].ToString();
                this.txt读取结束地址.Text = dt_Info.Rows[0]["jsdz"].ToString();
                this.txt当前地址.Text = dt_Info.Rows[0]["dqdz"].ToString();
            }
        }

        private void Form_GatherSet_Info_Load(object sender, EventArgs e)
        {
            try
            {
                GC.Collect();
                BindData();
                InitializeSharedConnection();
            }
            catch { }
        }

        private void InitializeSharedConnection()
        {
            string sql = "SELECT ip, port, switch, rangey FROM bs_settings1";
            DataTable dtInfo = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];
            if (dtInfo.Rows.Count == 1)
            {
                txtip.Text = dtInfo.Rows[0]["ip"].ToString();
                txtprot.Text = dtInfo.Rows[0]["port"].ToString();
            }
            else
            {
                txtip.Text = "";
                txtprot.Text = "";
            }

            IPAddress ip;
            int port;
            if (IPAddress.TryParse(txtip.Text, out ip) && int.TryParse(txtprot.Text, out port))
            {
                DeviceConnectionManager.Instance.EnsureStarted(ip, port);
                SubscribeDeviceConnection();
            }
            else
            {
                MessageBox.Show("IP 地址或端口号无效！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SubscribeDeviceConnection()
        {
            if (deviceEventsSubscribed) return;
            DeviceConnectionManager.Instance.ConnectionChanged += DeviceConnectionChanged;
            DeviceConnectionManager.Instance.StatusFrameReceived += ProcessSharedStatusFrame;
            deviceEventsSubscribed = true;
            DeviceConnectionChanged(
                DeviceConnectionManager.Instance.IsConnected,
                DeviceConnectionManager.Instance.RemoteEndPoint);
            byte[] lastStatus = DeviceConnectionManager.Instance.LastStatusFrame;
            if (lastStatus != null) ProcessSharedStatusFrame(lastStatus);
        }

        private void UnsubscribeDeviceConnection()
        {
            if (!deviceEventsSubscribed) return;
            DeviceConnectionManager.Instance.ConnectionChanged -= DeviceConnectionChanged;
            DeviceConnectionManager.Instance.StatusFrameReceived -= ProcessSharedStatusFrame;
            deviceEventsSubscribed = false;
        }

        private void DeviceConnectionChanged(bool connected, string endpoint)
        {
            Action update = () => lbl监听状态.Text = connected
                ? "连接成功：" + endpoint
                : "等待设备连接！";
            if (IsHandleCreated && InvokeRequired) BeginInvoke(update); else update();
        }

        private void ProcessSharedStatusFrame(byte[] status)
        {
            if (status == null || status.Length != 22 ||
                status[5] != 0x53 || status[6] != 0x54 || status[7] != 0x41)
                return;

            uint currentAddress =
                ((uint)status[13] << 24) |
                ((uint)status[14] << 16) |
                ((uint)status[15] << 8) |
                status[16];

            try
            {
                string sql = @"UPDATE bs_settings3 SET [dqdz] = '" + currentAddress + "'";
                SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);
            }
            catch { }

            Action update = () => txt当前地址.Text = currentAddress.ToString();
            if (IsHandleCreated && InvokeRequired) BeginInvoke(update); else update();
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            UnsubscribeDeviceConnection();
            this.DialogResult = DialogResult.Cancel;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            UnsubscribeDeviceConnection();
            base.OnFormClosed(e);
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

        private void btn_Save_Click(object sender, EventArgs e)
        {
            uint startAddress;
            uint endAddress;
            uint currentAddress;

            if (!uint.TryParse(txt读取起始地址.Text, out startAddress) ||
                !uint.TryParse(txt读取结束地址.Text, out endAddress) ||
                !uint.TryParse(txt当前地址.Text, out currentAddress))
            {
                MessageBoxEx.Show("读取地址必须是非负十进制整数。", "提示");
                return;
            }

            bool emptyCardRange = currentAddress == 0 && startAddress == 0 && endAddress == 0;
            if (!emptyCardRange &&
                (startAddress > endAddress || currentAddress == 0 || endAddress >= currentAddress))
            {
                MessageBoxEx.Show(
                    $"读取范围必须满足：0 <= 起始地址 <= 结束地址 < 当前写入地址({currentAddress})。",
                    "提示");
                return;
            }

            string sql = @" UPDATE bs_settings3
                            SET [files] = '" + this.txt存储路径.Text + @"'
                                    ,qsdz = '" + startAddress + @"'
                                    ,jsdz = '" + endAddress + @"'
                                    ,dqdz = '" + currentAddress + @"'";

            int rowcount = SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);
            if (rowcount != 1)
            {
                MessageBoxEx.Show("保存失败，请联系管理员。", "提示");
                return;
            }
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

        private void txt读取起始地址_TextChanged(object sender, EventArgs e)
        {
            uint inputValue;
            if (uint.TryParse(txt读取起始地址.Text, out inputValue))
            {
                lbl读取起始地址.Text = inputValue.ToString("X8");
            }
            else
            {
                lbl读取起始地址.Text = "输入无效";
            }
        }

        private void txt读取结束地址_TextChanged(object sender, EventArgs e)
        {
            uint inputValue;
            if (uint.TryParse(txt读取结束地址.Text, out inputValue))
            {
                lbl读取结束地址.Text = inputValue.ToString("X8");
            }
            else
            {
                lbl读取结束地址.Text = "输入无效";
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
