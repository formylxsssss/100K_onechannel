using Common;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.SuperGrid;
using DevComponents.DotNetBar.SuperGrid.Style;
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
    public partial class Form_UserList : Office2007Form
    {
        private Background _SuperiorBackground = new Background(Color.MediumSeaGreen);
        private Background _InferiorBackground = new Background(Color.IndianRed);

        public Form_UserList()
        {
            InitializeComponent();
        }

        private void BindData_List()
        {
            string sql = @" SELECT  UserID ,
                                    UserNameLogin ,
                                    UserName ,
                                    UserState ,
                                    roleName ,UserTel
                            FROM    xhx_BS_User
                                    LEFT JOIN xhx_BS_Role ON xhx_BS_Role.roleId = xhx_BS_User.RoleID
                            WHERE   xhx_BS_User.IsVisible = 1
                            ORDER BY UserOrder ";
            DataTable dt = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sql).Tables[0];

            this.dgv_UserList.PrimaryGrid.DataSource = dt;
            this.dgv_UserList.PrimaryGrid.ShowRowGridIndex = true;
            this.dgv_UserList.PrimaryGrid.RowHeaderIndexOffset = 1;

            this.dgv_UserList.PrimaryGrid.DataSource = dt;
            this.dgv_UserList.PrimaryGrid.ShowRowGridIndex = true;
            this.dgv_UserList.PrimaryGrid.RowHeaderIndexOffset = 1;

            this.dgv_UserList.PrimaryGrid.SelectionGranularity = SelectionGranularity.Row;
            this.dgv_UserList.PrimaryGrid.DefaultRowHeight = 30;
            this.dgv_UserList.PrimaryGrid.ShowRowHeaders = false;
            this.dgv_UserList.PrimaryGrid.AllowEdit = false;
            this.dgv_UserList.DefaultVisualStyles.CellStyles.Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter;
        }

        private void Form_UserList_Load(object sender, EventArgs e)
        {
            #region Grid筛选
            //dgv_UserList.PrimaryGrid.EnableFiltering = true;
            //dgv_UserList.PrimaryGrid.EnableColumnFiltering = true;
            //dgv_UserList.PrimaryGrid.Filter.Visible = true;
            #endregion

            BindData_List();
        }

        private void dgv_UserList_GetCellStyle(object sender, GridGetCellStyleEventArgs e)
        {
            try
            {
                GridCell cr = e.GridCell;
                if (cr.Value.ToString() == "启用")
                {
                    e.Style.Background = _SuperiorBackground;
                    e.Style.TextColor = Color.White;
                }
                if (cr.Value.ToString() == "停用")
                {
                    e.Style.Background = _InferiorBackground;
                }
            }
            catch { }
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            Form_UserAdd frm = new Form_UserAdd(EnumClass.窗体类型.添加);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                BindData_List();
            }
            frm.Dispose();
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            SelectedElementCollection col = this.dgv_UserList.PrimaryGrid.GetSelectedRows();
            if (col.Count == 0)
            {
                MessageBoxEx.Show("请选择要修改的数据。", "提示");
                return;
            }
            GridRow row = col[0] as GridRow;
            if (row["UserState"].Value.ToString() == "停用")
            {
                MessageBoxEx.Show("该用户已停用，无法进行修改操作。", "提示");
                return;
            }

            string str_user_id = row["UserID"].Value.ToString();

            Form_UserAdd frm = new Form_UserAdd(EnumClass.窗体类型.修改, str_user_id);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                BindData_List();
            }
            frm.Dispose();
        }

        private void btn_Del_Click(object sender, EventArgs e)
        {
            SelectedElementCollection col = this.dgv_UserList.PrimaryGrid.GetSelectedRows();
            if (col.Count == 0)
            {
                MessageBoxEx.Show("请选择要修改的数据。", "提示");
                return;
            }
            GridRow row = col[0] as GridRow;
            if (row["UserState"].Value.ToString() == "停用")
            {
                MessageBoxEx.Show("该用户已停用，无法进行修改操作。", "提示");
                return;
            }

            string str_user_id = row["UserID"].Value.ToString();
            string str_user_name = row["UserName"].Value.ToString();

            if (MessageBox.Show("《信息确认》\n\r \n\r" +
                                "====================\n\r \n\r" +
                                "用户姓名  [ " + str_user_name + " ]\n\r \n\r" +
                                "====================\n\r \n\r" +
                                "确定执行删除操作吗？", "提示", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            string sql_del = @"DELETE FROM xhx_BS_User WHERE UserID = '" + str_user_id + @"' ";
            int rowcount = SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql_del);
            MessageBoxEx.Show("删除成功。", "提示");

            BindData_List();
        }

        private void buttonItem4_Click(object sender, EventArgs e)
        {
            SelectedElementCollection col = this.dgv_UserList.PrimaryGrid.GetSelectedRows();
            if (col.Count == 0)
            {
                MessageBoxEx.Show("请选择要修改的数据。", "提示");
                return;
            }
            GridRow row = col[0] as GridRow;

            string str_user_id = row["UserID"].Value.ToString();
            string str_user_name = row["UserName"].Value.ToString();

            string _user_state = row["UserState"].Value.ToString() == "启用" ? "停用" : "启用";

            if (MessageBox.Show("《信息确认》\n\r \n\r" +
                                "====================\n\r \n\r" +
                                "姓名  [ " + str_user_name + " ]\n\r \n\r" +
                                "====================\n\r \n\r" +
                                "确定电脑端(角色)执行[" + _user_state + @"]吗？", "提示", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            string sql = @" UPDATE xhx_BS_User SET UserState = '" + _user_state + "' WHERE UserID = '" + str_user_id + @"' ";
            int rowcount = SqlHelper.ExecuteNonQuery(GlobalClass.sqlConn, CommandType.Text, sql);

            MessageBoxEx.Show("设置成功。", "提示");

            BindData_List();
        }

    }
}