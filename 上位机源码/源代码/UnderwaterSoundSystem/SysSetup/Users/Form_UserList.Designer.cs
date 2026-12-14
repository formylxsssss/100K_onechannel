namespace LJS.SysSetup.Users
{
    partial class Form_UserList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgv_UserList = new DevComponents.DotNetBar.SuperGrid.SuperGridControl();
            this.UserID = new DevComponents.DotNetBar.SuperGrid.GridColumn();
            this.UserState = new DevComponents.DotNetBar.SuperGrid.GridColumn();
            this.UserName = new DevComponents.DotNetBar.SuperGrid.GridColumn();
            this.UserNameLogin = new DevComponents.DotNetBar.SuperGrid.GridColumn();
            this.roleName = new DevComponents.DotNetBar.SuperGrid.GridColumn();
            this.UserTel = new DevComponents.DotNetBar.SuperGrid.GridColumn();
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bar2 = new DevComponents.DotNetBar.Bar();
            this.btn_Add = new DevComponents.DotNetBar.ButtonItem();
            this.btn_Edit = new DevComponents.DotNetBar.ButtonItem();
            this.btn_Del = new DevComponents.DotNetBar.ButtonItem();
            this.labelItem1 = new DevComponents.DotNetBar.LabelItem();
            this.buttonItem4 = new DevComponents.DotNetBar.ButtonItem();
            this.line1 = new DevComponents.DotNetBar.Controls.Line();
            this.panelEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bar2)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_UserList
            // 
            this.dgv_UserList.BackColor = System.Drawing.Color.White;
            this.dgv_UserList.DefaultVisualStyles.CellStyles.Default.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgv_UserList.DefaultVisualStyles.ColumnHeaderStyles.Default.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.dgv_UserList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_UserList.FilterExprColors.SysFunction = System.Drawing.Color.DarkRed;
            this.dgv_UserList.ForeColor = System.Drawing.Color.Black;
            this.dgv_UserList.Location = new System.Drawing.Point(0, 115);
            this.dgv_UserList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgv_UserList.Name = "dgv_UserList";
            // 
            // 
            // 
            this.dgv_UserList.PrimaryGrid.AllowEdit = false;
            this.dgv_UserList.PrimaryGrid.Columns.Add(this.UserID);
            this.dgv_UserList.PrimaryGrid.Columns.Add(this.UserState);
            this.dgv_UserList.PrimaryGrid.Columns.Add(this.UserName);
            this.dgv_UserList.PrimaryGrid.Columns.Add(this.UserNameLogin);
            this.dgv_UserList.PrimaryGrid.Columns.Add(this.roleName);
            this.dgv_UserList.PrimaryGrid.Columns.Add(this.UserTel);
            this.dgv_UserList.PrimaryGrid.DefaultRowHeight = 30;
            this.dgv_UserList.PrimaryGrid.MultiSelect = false;
            this.dgv_UserList.PrimaryGrid.RowHeaderWidth = 45;
            this.dgv_UserList.Size = new System.Drawing.Size(984, 566);
            this.dgv_UserList.TabIndex = 0;
            this.dgv_UserList.Text = "用户列表";
            this.dgv_UserList.GetCellStyle += new System.EventHandler<DevComponents.DotNetBar.SuperGrid.GridGetCellStyleEventArgs>(this.dgv_UserList_GetCellStyle);
            // 
            // UserID
            // 
            this.UserID.DataPropertyName = "UserID";
            this.UserID.Name = "UserID";
            this.UserID.Visible = false;
            // 
            // UserState
            // 
            this.UserState.DataPropertyName = "UserState";
            this.UserState.HeaderText = "状态";
            this.UserState.Name = "UserState";
            // 
            // UserName
            // 
            this.UserName.DataPropertyName = "UserName";
            this.UserName.HeaderText = "姓名";
            this.UserName.Name = "UserName";
            // 
            // UserNameLogin
            // 
            this.UserNameLogin.DataPropertyName = "UserNameLogin";
            this.UserNameLogin.HeaderText = "登录账号";
            this.UserNameLogin.Name = "UserNameLogin";
            // 
            // roleName
            // 
            this.roleName.DataPropertyName = "roleName";
            this.roleName.HeaderText = "角色";
            this.roleName.Name = "roleName";
            // 
            // UserTel
            // 
            this.UserTel.DataPropertyName = "UserTel";
            this.UserTel.HeaderText = "手机";
            this.UserTel.Name = "UserTel";
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panelEx1.Controls.Add(this.labelX1);
            this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEx1.Location = new System.Drawing.Point(0, 0);
            this.panelEx1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(984, 81);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.Color = System.Drawing.Color.Silver;
            this.panelEx1.Style.BorderSide = DevComponents.DotNetBar.eBorderSide.Bottom;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 5;
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.labelX1.BackgroundStyle.BorderBottomWidth = 1;
            this.labelX1.BackgroundStyle.BorderColor = System.Drawing.Color.Black;
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.Font = new System.Drawing.Font("微软雅黑", 14F);
            this.labelX1.FontBold = true;
            this.labelX1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.labelX1.Location = new System.Drawing.Point(16, 16);
            this.labelX1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(112, 31);
            this.labelX1.TabIndex = 0;
            this.labelX1.Text = "[ 用户管理 ]";
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 681);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(984, 30);
            this.panel1.TabIndex = 9;
            // 
            // bar2
            // 
            this.bar2.AntiAlias = true;
            this.bar2.Dock = System.Windows.Forms.DockStyle.Top;
            this.bar2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.bar2.IsMaximized = false;
            this.bar2.Items.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.btn_Add,
            this.btn_Edit,
            this.btn_Del,
            this.labelItem1,
            this.buttonItem4});
            this.bar2.Location = new System.Drawing.Point(0, 81);
            this.bar2.Name = "bar2";
            this.bar2.PaddingBottom = 3;
            this.bar2.PaddingLeft = 5;
            this.bar2.PaddingTop = 3;
            this.bar2.Size = new System.Drawing.Size(984, 34);
            this.bar2.Stretch = true;
            this.bar2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bar2.TabIndex = 11;
            this.bar2.TabStop = false;
            this.bar2.Text = "bar2";
            // 
            // btn_Add
            // 
            this.btn_Add.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.btn_Add.Image = global::LJS.Properties.Resources._16_添加;
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Text = "添加";
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // btn_Edit
            // 
            this.btn_Edit.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.btn_Edit.Image = global::LJS.Properties.Resources._16_修改;
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Text = "修改";
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // btn_Del
            // 
            this.btn_Del.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.btn_Del.Image = global::LJS.Properties.Resources._16_删除;
            this.btn_Del.Name = "btn_Del";
            this.btn_Del.Text = "删除";
            this.btn_Del.Click += new System.EventHandler(this.btn_Del_Click);
            // 
            // labelItem1
            // 
            this.labelItem1.Enabled = false;
            this.labelItem1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelItem1.Name = "labelItem1";
            this.labelItem1.Text = "|";
            // 
            // buttonItem4
            // 
            this.buttonItem4.ButtonStyle = DevComponents.DotNetBar.eButtonStyle.ImageAndText;
            this.buttonItem4.Image = global::LJS.Properties.Resources._16_状态_黑;
            this.buttonItem4.Name = "buttonItem4";
            this.buttonItem4.SplitButton = true;
            this.buttonItem4.Text = "启用/停用";
            this.buttonItem4.Click += new System.EventHandler(this.buttonItem4_Click);
            // 
            // line1
            // 
            this.line1.AutoSize = true;
            this.line1.Dock = System.Windows.Forms.DockStyle.Top;
            this.line1.Location = new System.Drawing.Point(0, 115);
            this.line1.Name = "line1";
            this.line1.Size = new System.Drawing.Size(984, 1);
            this.line1.TabIndex = 18;
            this.line1.Text = "line1";
            // 
            // Form_UserList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 711);
            this.Controls.Add(this.line1);
            this.Controls.Add(this.dgv_UserList);
            this.Controls.Add(this.bar2);
            this.Controls.Add(this.panelEx1);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_UserList";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form_UserList_Load);
            this.panelEx1.ResumeLayout(false);
            this.panelEx1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bar2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.SuperGrid.SuperGridControl dgv_UserList;
        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.LabelX labelX1;
        private System.Windows.Forms.Panel panel1;
        private DevComponents.DotNetBar.SuperGrid.GridColumn UserID;
        private DevComponents.DotNetBar.SuperGrid.GridColumn UserState;
        private DevComponents.DotNetBar.SuperGrid.GridColumn UserName;
        private DevComponents.DotNetBar.SuperGrid.GridColumn UserNameLogin;
        private DevComponents.DotNetBar.SuperGrid.GridColumn roleName;
        private DevComponents.DotNetBar.Bar bar2;
        private DevComponents.DotNetBar.ButtonItem btn_Add;
        private DevComponents.DotNetBar.ButtonItem btn_Edit;
        private DevComponents.DotNetBar.Controls.Line line1;
        private DevComponents.DotNetBar.ButtonItem btn_Del;
        private DevComponents.DotNetBar.LabelItem labelItem1;
        private DevComponents.DotNetBar.ButtonItem buttonItem4;
        private DevComponents.DotNetBar.SuperGrid.GridColumn UserTel;
    }
}