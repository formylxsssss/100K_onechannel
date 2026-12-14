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

namespace LJS.SysSetup.Users
{
    public partial class Form_UserAdd : Office2007Form
    {
        private EnumClass.窗体类型 _type = new EnumClass.窗体类型();
        private string _user_id = "";

        public Form_UserAdd(EnumClass.窗体类型 type)
        {
            InitializeComponent();

            _type = type;
        }
        public Form_UserAdd(EnumClass.窗体类型 type, string user_id)
        {
            InitializeComponent();

            _type = type;
            _user_id = user_id;
        }

        private void Form_UserAdd_Load(object sender, EventArgs e)
        {
            if (_type == EnumClass.窗体类型.修改)
            {
                this.lable1.Visible = false;
                this.lable2.Visible = false;

                this.txt_User_nameLogin.ReadOnly = true;

                this.Text = "修改用户";
                this.lbl_title.Text = "[ 修改用户 ]";

                string sql = @" SELECT UserID ,
                                   UserNameLogin ,
                                   UserName ,
                                   UserTel ,
                                   UserState ,
                                   roleName ,
                                   xhx_BS_User.roleId
                            FROM   xhx_BS_User
                                   LEFT JOIN xhx_BS_Role ON xhx_BS_Role.roleId = xhx_BS_User.RoleID
                            WHERE UserID = '" + _user_id + @"' ";
                DataTable dt_Info = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];
                if (dt_Info.Rows.Count == 1)
                {
                    this.txt_Username.Text = dt_Info.Rows[0]["UserName"].ToString();
                    this.txt_User_nameLogin.Text = dt_Info.Rows[0]["UserNameLogin"].ToString();
                    this.txt_User_tel.Text = dt_Info.Rows[0]["UserTel"].ToString();
                }
                else
                {
                    MessageBoxEx.Show("用户信息加载失败，请重新选择。", "提示");
                    this.DialogResult = DialogResult.Cancel;
                }
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            string str_user_name = this.txt_Username.Text.Trim();
            string str_user_nameLogin = this.txt_User_nameLogin.Text.Trim();
            string str_user_tel = this.txt_User_tel.Text.Trim();

            if (str_user_name == "")
            {
                MessageBoxEx.Show("请填写姓名。", "提示");
                this.txt_Username.Focus();
                return;
            }
            if (str_user_name.Length <= 1)
            {
                MessageBoxEx.Show("姓名长度过小，请重新填写。", "提示");
                this.txt_Username.Focus();
                return;
            }
            if (str_user_nameLogin == "")
            {
                MessageBoxEx.Show("请填写登录账号。", "提示");
                this.txt_User_nameLogin.Focus();
                return;
            }
            if (str_user_tel == "")
            {
                MessageBoxEx.Show("请填写手机。", "提示");
                this.txt_User_tel.Focus();
                return;
            }

            string sql = "";
            if (_type == EnumClass.窗体类型.添加)
            {
                string sql_check = "SELECT count(*) FROM xhx_BS_User WHERE UserName = '" + str_user_name + "'";
                if (SqlHelper.ExecuteScalar(GlobalClass.sqlConn, System.Data.CommandType.Text, sql_check).ToString() != "0")
                {
                    MessageBoxEx.Show("用户名称[" + str_user_name + "]已存在，不可重复添加。", "提示");
                    return;
                }

                string sql_check2 = "SELECT count(*) FROM xhx_BS_User WHERE UserNameLogin = '" + str_user_nameLogin + "'";
                if (SqlHelper.ExecuteScalar(GlobalClass.sqlConn, System.Data.CommandType.Text, sql_check2).ToString() != "0")
                {
                    MessageBoxEx.Show("登录账号[" + str_user_nameLogin + "]已存在，不可重复添加。", "提示");
                    return;
                }

                sql = @"INSERT INTO xhx_BS_User
                                ( UserNameLogin ,
                                  UserName ,
                                  UserPwd ,
                                  UserTel ,
                                  UserOrder ,
                                  UserState ,
                                  RoleID ,
                                  IsVisible
                                )
                        VALUES  ( '" + str_user_nameLogin + @"' , 
                                  '" + str_user_name + @"' , 
                                  '123456' ,
                                  '" + str_user_tel + @"' , 
                                  (SELECT MAX(UserOrder) + 1 FROM xhx_BS_User WHERE IsVisible = 1) , 
                                  '启用' , 
                                  '1' , 
                                  1 
                                )";
                int rowcount = SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);
                if (rowcount != 1)
                {
                    MessageBoxEx.Show("保存失败，请联系管理员。", "提示");
                    return;
                }
            }
            if (_type == EnumClass.窗体类型.修改)
            {
                sql = @"  UPDATE  xhx_BS_User
                          SET     UserName = '" + str_user_name + @"' ,
                                  UserTel = '" + str_user_tel + @"'
                          WHERE   UserID = '" + _user_id + @"'";
                int rowcount = SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);
                if (rowcount != 1)
                {
                    MessageBoxEx.Show("保存失败，请联系管理员。", "提示");
                    return;
                }
            }

            MessageBoxEx.Show("保存成功。", "提示");
            this.DialogResult = DialogResult.OK;
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

    }
}
