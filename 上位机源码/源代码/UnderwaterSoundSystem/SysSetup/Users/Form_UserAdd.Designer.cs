namespace LJS.SysSetup.Users
{
    partial class Form_UserAdd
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
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.txt_User_tel = new System.Windows.Forms.TextBox();
            this.lable2 = new DevComponents.DotNetBar.LabelX();
            this.lable1 = new DevComponents.DotNetBar.LabelX();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.txt_User_nameLogin = new System.Windows.Forms.TextBox();
            this.btn_Save = new DevComponents.DotNetBar.ButtonX();
            this.btn_Cancel = new DevComponents.DotNetBar.ButtonX();
            this.line1 = new DevComponents.DotNetBar.Controls.Line();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.txt_Username = new System.Windows.Forms.TextBox();
            this.lbl_title = new DevComponents.DotNetBar.LabelX();
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.panelEx1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelX6
            // 
            this.labelX6.AutoSize = true;
            // 
            // 
            // 
            this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX6.Location = new System.Drawing.Point(109, 195);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(34, 22);
            this.labelX6.TabIndex = 25;
            this.labelX6.Text = "手机";
            // 
            // txt_User_tel
            // 
            this.txt_User_tel.Location = new System.Drawing.Point(148, 193);
            this.txt_User_tel.Name = "txt_User_tel";
            this.txt_User_tel.Size = new System.Drawing.Size(140, 25);
            this.txt_User_tel.TabIndex = 24;
            // 
            // lable2
            // 
            this.lable2.AutoSize = true;
            // 
            // 
            // 
            this.lable2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lable2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lable2.Location = new System.Drawing.Point(210, 162);
            this.lable2.Name = "lable2";
            this.lable2.Size = new System.Drawing.Size(55, 22);
            this.lable2.TabIndex = 23;
            this.lable2.Text = "123456";
            // 
            // lable1
            // 
            this.lable1.AutoSize = true;
            // 
            // 
            // 
            this.lable1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lable1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lable1.Location = new System.Drawing.Point(148, 163);
            this.lable1.Name = "lable1";
            this.lable1.Size = new System.Drawing.Size(62, 22);
            this.lable1.TabIndex = 23;
            this.lable1.Text = "登录密码";
            // 
            // labelX3
            // 
            this.labelX3.AutoSize = true;
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.Location = new System.Drawing.Point(81, 132);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(62, 22);
            this.labelX3.TabIndex = 22;
            this.labelX3.Text = "登录账号";
            // 
            // txt_User_nameLogin
            // 
            this.txt_User_nameLogin.Location = new System.Drawing.Point(148, 129);
            this.txt_User_nameLogin.Name = "txt_User_nameLogin";
            this.txt_User_nameLogin.Size = new System.Drawing.Size(140, 25);
            this.txt_User_nameLogin.TabIndex = 21;
            // 
            // btn_Save
            // 
            this.btn_Save.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(112)))), ((int)(((byte)(249)))));
            this.btn_Save.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_Save.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Save.Location = new System.Drawing.Point(137, 294);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(100, 35);
            this.btn_Save.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_Save.TabIndex = 20;
            this.btn_Save.Text = "保存";
            this.btn_Save.TextColor = System.Drawing.Color.White;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Cancel.BackColor = System.Drawing.Color.IndianRed;
            this.btn_Cancel.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_Cancel.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Cancel.Location = new System.Drawing.Point(247, 294);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(100, 35);
            this.btn_Cancel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_Cancel.TabIndex = 20;
            this.btn_Cancel.Text = "取消";
            this.btn_Cancel.TextColor = System.Drawing.Color.White;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // line1
            // 
            this.line1.AutoSize = true;
            this.line1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.line1.Location = new System.Drawing.Point(12, 275);
            this.line1.Name = "line1";
            this.line1.Size = new System.Drawing.Size(360, 1);
            this.line1.TabIndex = 19;
            this.line1.Text = "line1";
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.Location = new System.Drawing.Point(109, 99);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(34, 22);
            this.labelX2.TabIndex = 18;
            this.labelX2.Text = "姓名";
            // 
            // txt_Username
            // 
            this.txt_Username.Location = new System.Drawing.Point(148, 97);
            this.txt_Username.Name = "txt_Username";
            this.txt_Username.Size = new System.Drawing.Size(140, 25);
            this.txt_Username.TabIndex = 17;
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = true;
            // 
            // 
            // 
            this.lbl_title.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.lbl_title.BackgroundStyle.BorderBottomWidth = 1;
            this.lbl_title.BackgroundStyle.BorderColor = System.Drawing.Color.Black;
            this.lbl_title.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_title.Font = new System.Drawing.Font("微软雅黑", 14F);
            this.lbl_title.FontBold = true;
            this.lbl_title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_title.Location = new System.Drawing.Point(12, 13);
            this.lbl_title.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(112, 31);
            this.lbl_title.TabIndex = 1;
            this.lbl_title.Text = "[ 添加用户 ]";
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panelEx1.Controls.Add(this.labelX6);
            this.panelEx1.Controls.Add(this.txt_User_tel);
            this.panelEx1.Controls.Add(this.lable2);
            this.panelEx1.Controls.Add(this.lable1);
            this.panelEx1.Controls.Add(this.labelX3);
            this.panelEx1.Controls.Add(this.txt_User_nameLogin);
            this.panelEx1.Controls.Add(this.btn_Save);
            this.panelEx1.Controls.Add(this.btn_Cancel);
            this.panelEx1.Controls.Add(this.line1);
            this.panelEx1.Controls.Add(this.labelX2);
            this.panelEx1.Controls.Add(this.txt_Username);
            this.panelEx1.Controls.Add(this.lbl_title);
            this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEx1.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.panelEx1.Location = new System.Drawing.Point(0, 0);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(384, 351);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 10;
            // 
            // Form_UserAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 351);
            this.Controls.Add(this.panelEx1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_UserAdd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "添加用户";
            this.Load += new System.EventHandler(this.Form_UserAdd_Load);
            this.panelEx1.ResumeLayout(false);
            this.panelEx1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private DevComponents.DotNetBar.LabelX labelX6;
        private System.Windows.Forms.TextBox txt_User_tel;
        private DevComponents.DotNetBar.LabelX lable2;
        private DevComponents.DotNetBar.LabelX lable1;
        private DevComponents.DotNetBar.LabelX labelX3;
        private System.Windows.Forms.TextBox txt_User_nameLogin;
        private DevComponents.DotNetBar.ButtonX btn_Save;
        private DevComponents.DotNetBar.ButtonX btn_Cancel;
        private DevComponents.DotNetBar.Controls.Line line1;
        private DevComponents.DotNetBar.LabelX labelX2;
        private System.Windows.Forms.TextBox txt_Username;
        private DevComponents.DotNetBar.LabelX lbl_title;
        private DevComponents.DotNetBar.PanelEx panelEx1;
    }
}