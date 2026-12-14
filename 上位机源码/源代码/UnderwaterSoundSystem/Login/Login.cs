using Common;
using DevComponents.DotNetBar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LJS.Class;

namespace LJS.Login
{
    public partial class Login : Office2007Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            this.txt_LoginName.Focus();
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            if (txt_LoginName.Text == "")
            {
                MessageBoxEx.Show("请输入账号。");
                this.txt_LoginName.Focus();
                this.txt_LoginName.SelectAll();
                return;
            }
            if (txt_Password.Text == "")
            {
                MessageBoxEx.Show("请输入密码。");
                this.txt_Password.Focus();
                this.txt_Password.SelectAll();
                return;
            }

            string strUsername = this.txt_LoginName.Text.Trim();
            string strPassword = this.txt_Password.Text.Trim();

            string sql = @" SELECT UserID ,
                                    UserNameLogin ,
                                    UserName ,
                                    UserPwd ,
                                    RoleID
                            FROM xhx_BS_User
                            WHERE UserNameLogin = '" + strUsername + @"'
                                    AND UserPwd = '" + strPassword + @"'
                                    AND IsVisible = 1 AND UserState = '启用'";

            try
            {
                DataTable dt = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("账号或密码错误.");
                    this.txt_LoginName.SelectAll();
                    return;
                }
                if (dt.Rows[0]["RoleID"].ToString() == "")
                {
                    MessageBox.Show("用户未设置角色，暂时无法登陆.");
                    this.txt_LoginName.SelectAll();
                    return;
                }

                GlobalClass.userInfo.UserID = dt.Rows[0]["UserID"].ToString();
                GlobalClass.userInfo.UserName = dt.Rows[0]["UserName"].ToString();
                GlobalClass.userInfo.RoleId = dt.Rows[0]["RoleID"].ToString();
                GlobalClass.userInfo.UserNameLogin = dt.Rows[0]["UserNameLogin"].ToString();

                GlobalClass.UpdateAppConfig("LoginUser", this.txt_LoginName.Text, GlobalClass.ExeConfigPath);

                this.DialogResult = DialogResult.OK;
            }
            catch
            {
                MessageBox.Show("访问服务器失败，请检查服务器是否开启。");
            }
            this.DialogResult = DialogResult.OK;
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
            System.Environment.Exit(0);
        }

        private void Login_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Up:
                        this.SelectNextControl(this.ActiveControl, false, true, true, true);
                        break;
                    case Keys.Down:
                        this.SelectNextControl(this.ActiveControl, true, true, true, true);
                        break;
                    case Keys.Enter:
                        this.SelectNextControl(this.ActiveControl, true, true, true, true);
                        break;
                    default:
                        break;
                }
            }
            catch { }
        }
    }
}