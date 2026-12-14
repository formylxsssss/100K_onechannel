using DevComponents.DotNetBar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LJS.Class;

namespace LJS
{
    public partial class xhx_Messagebox : Form
    {
        [DllImport("user32.dll", EntryPoint = "SendMessageA")]
        private static extern int SendMessage(int hwnd, int wMsg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern int ReleaseCapture();

        private const int WM_NCLBUTTONDOWN = 0XA1;
        private const int HTCAPTION = 2;

        private string _titleText = "提示";
        public string TitleText
        {
            get { return _titleText; }
            set { _titleText = value; }
        }

        private string _contentText = "暂无信息!";
        public string ContentText
        {
            get { return _contentText; }
            set { _contentText = value; }
        }

        public xhx_Messagebox(string text)
        {
            this._contentText = text;

            InitializeComponent();

            this.btnCancel.Visible = false;
            this.btnOK.Location = new Point((this.Width - 70) / 2, (this.Height - 30) - 15);

        }
        public xhx_Messagebox(string text, string title)
        {
            this._titleText = title;
            this._contentText = text;

            InitializeComponent();

            this.btnCancel.Visible = false;
            this.btnOK.Location = new Point((this.Width - this.btnOK.Width) / 2, (this.Height - this.btnOK.Height) - 15);
        }
        public xhx_Messagebox(string text, string title, EnumClass.消息框按钮 enums)
        {
            this._titleText = title;
            this._contentText = text;

            switch (enums)
            {
                case EnumClass.消息框按钮.确定:
                    this.btnCancel.Visible = false;
                    this.btnOK.Location = new Point((this.Width - this.btnOK.Width) / 2, (this.Height - this.btnOK.Height) - 15);
                    break;
                case EnumClass.消息框按钮.确定取消:
                    break;
                default:
                    break;
            }

            InitializeComponent();
        }

        private void Form_Messagebox_Load(object sender, EventArgs e)
        {
            if (this._contentText.Trim() != "")
            {
                this.lblTitalContent.Text = this._titleText;
                this.lblMessage.Text = this._contentText;
            }
        }

        /// <summary>
        /// 鼠标按下标题栏移动窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lblTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            //为当前的应用程序释放鼠标捕获
            ReleaseCapture();
            //发送消息﹐让系統误以为在标题栏上按下鼠标
            SendMessage((int)this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }

        /// <summary>
        /// 关闭按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        /// <summary>
        /// 确定按钮事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        /// <summary>
        /// 取消按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }
        public static DialogResult Show(string text)
        {
            xhx_Messagebox msgbox = new xhx_Messagebox(text);
            return msgbox.ShowDialog();
        }

        public static DialogResult Show(string text, string title)
        {
            xhx_Messagebox msgbox = new xhx_Messagebox(text, title);
            return msgbox.ShowDialog();
        }

        public static DialogResult Show(string text, string title, EnumClass.消息框按钮 enmus)
        {
            xhx_Messagebox msgbox = new xhx_Messagebox(text, title, enmus);
            return msgbox.ShowDialog();
        }

    }
}
