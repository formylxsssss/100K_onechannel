namespace LJS.Mains
{
    partial class Form_Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Main));
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.panel_Main = new DevComponents.DotNetBar.PanelEx();
            this.btn_person = new DevComponents.DotNetBar.ButtonX();
            this.btn_loginRest = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Title = new DevComponents.DotNetBar.Controls.ReflectionLabel();
            this.btn_min = new DevComponents.DotNetBar.ButtonX();
            this.btn_max = new DevComponents.DotNetBar.ButtonX();
            this.btn_close = new DevComponents.DotNetBar.ButtonX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.navPlan_Main = new DevComponents.DotNetBar.NavigationPane();
            this.tab_Main = new DevComponents.DotNetBar.SuperTabControl();
            this.superTabControlPanel1 = new DevComponents.DotNetBar.SuperTabControlPanel();
            this.tab_desk = new DevComponents.DotNetBar.SuperTabItem();
            this.panel_Main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tab_Main)).BeginInit();
            this.tab_Main.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelEx1.Location = new System.Drawing.Point(0, 770);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(1250, 30);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 5;
            this.panelEx1.Text = "Copyright ©  天顿高新  版权所有";
            // 
            // panel_Main
            // 
            this.panel_Main.CanvasColor = System.Drawing.SystemColors.Control;
            this.panel_Main.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panel_Main.Controls.Add(this.btn_person);
            this.panel_Main.Controls.Add(this.btn_loginRest);
            this.panel_Main.Controls.Add(this.lbl_Title);
            this.panel_Main.Controls.Add(this.btn_min);
            this.panel_Main.Controls.Add(this.btn_max);
            this.panel_Main.Controls.Add(this.btn_close);
            this.panel_Main.Controls.Add(this.labelX1);
            this.panel_Main.DisabledBackColor = System.Drawing.Color.Empty;
            this.panel_Main.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_Main.Location = new System.Drawing.Point(0, 0);
            this.panel_Main.Name = "panel_Main";
            this.panel_Main.Size = new System.Drawing.Size(1250, 55);
            this.panel_Main.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panel_Main.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(115)))), ((int)(((byte)(199)))));
            this.panel_Main.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(115)))), ((int)(((byte)(199)))));
            this.panel_Main.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panel_Main.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panel_Main.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panel_Main.Style.GradientAngle = 90;
            this.panel_Main.TabIndex = 16;
            // 
            // btn_person
            // 
            this.btn_person.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_person.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_person.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_person.Image = global::LJS.Properties.Resources._16_头像_白;
            this.btn_person.Location = new System.Drawing.Point(947, 12);
            this.btn_person.Name = "btn_person";
            this.btn_person.Size = new System.Drawing.Size(87, 30);
            this.btn_person.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_person.TabIndex = 27;
            this.btn_person.Text = "个人中心";
            this.btn_person.TextColor = System.Drawing.Color.White;
            this.btn_person.Tooltip = "进入个人中心";
            // 
            // btn_loginRest
            // 
            this.btn_loginRest.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_loginRest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_loginRest.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_loginRest.Image = global::LJS.Properties.Resources._16_退出_白色;
            this.btn_loginRest.Location = new System.Drawing.Point(1040, 12);
            this.btn_loginRest.Name = "btn_loginRest";
            this.btn_loginRest.Size = new System.Drawing.Size(87, 30);
            this.btn_loginRest.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_loginRest.TabIndex = 25;
            this.btn_loginRest.Text = "重新登录";
            this.btn_loginRest.TextColor = System.Drawing.Color.White;
            this.btn_loginRest.Tooltip = "重新登录系统";
            this.btn_loginRest.Click += new System.EventHandler(this.btn_loginRest_Click);
            // 
            // lbl_Title
            // 
            // 
            // 
            // 
            this.lbl_Title.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Title.Location = new System.Drawing.Point(16, 11);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(244, 33);
            this.lbl_Title.TabIndex = 24;
            this.lbl_Title.Text = "<b><font size=\"+3\" color=\"#FFFFFF\">采集器数显平台</font></b>\r\n<b><font color=\"#B22B11\"  " +
    "size=\"+3\" > 1.0</font></b>\r\n<b><font size=\"+3\" color=\"#333333\">企业版</font></b>";
            // 
            // btn_min
            // 
            this.btn_min.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_min.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_min.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_min.Location = new System.Drawing.Point(1142, 12);
            this.btn_min.Name = "btn_min";
            this.btn_min.Size = new System.Drawing.Size(30, 30);
            this.btn_min.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_min.TabIndex = 23;
            this.btn_min.Text = "—";
            this.btn_min.TextColor = System.Drawing.Color.White;
            this.btn_min.Tooltip = "最小化";
            this.btn_min.Click += new System.EventHandler(this.btn_min_Click);
            // 
            // btn_max
            // 
            this.btn_max.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_max.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_max.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_max.Image = global::LJS.Properties.Resources._14_最大化_白;
            this.btn_max.Location = new System.Drawing.Point(1176, 12);
            this.btn_max.Name = "btn_max";
            this.btn_max.Size = new System.Drawing.Size(30, 30);
            this.btn_max.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_max.TabIndex = 2;
            this.btn_max.Tooltip = "向下还原";
            this.btn_max.Click += new System.EventHandler(this.btn_max_Click);
            // 
            // btn_close
            // 
            this.btn_close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_close.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_close.Image = global::LJS.Properties.Resources._20_关闭_白;
            this.btn_close.ImageFixedSize = new System.Drawing.Size(14, 14);
            this.btn_close.Location = new System.Drawing.Point(1210, 12);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(30, 30);
            this.btn_close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_close.TabIndex = 0;
            this.btn_close.Tooltip = "关闭";
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // labelX1
            // 
            this.labelX1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelX1.AutoSize = true;
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.Enabled = false;
            this.labelX1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.labelX1.Location = new System.Drawing.Point(1130, 16);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(10, 20);
            this.labelX1.TabIndex = 26;
            this.labelX1.Text = "|";
            this.labelX1.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // navPlan_Main
            // 
            this.navPlan_Main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.navPlan_Main.Dock = System.Windows.Forms.DockStyle.Left;
            this.navPlan_Main.ForeColor = System.Drawing.Color.Black;
            this.navPlan_Main.ItemPaddingBottom = 2;
            this.navPlan_Main.ItemPaddingTop = 2;
            this.navPlan_Main.Location = new System.Drawing.Point(0, 55);
            this.navPlan_Main.Name = "navPlan_Main";
            this.navPlan_Main.NavigationBarHeight = 39;
            this.navPlan_Main.Padding = new System.Windows.Forms.Padding(1);
            this.navPlan_Main.Size = new System.Drawing.Size(200, 715);
            this.navPlan_Main.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.navPlan_Main.TabIndex = 23;
            // 
            // 
            // 
            this.navPlan_Main.TitlePanel.CanvasColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(115)))), ((int)(((byte)(199)))));
            this.navPlan_Main.TitlePanel.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.navPlan_Main.TitlePanel.DisabledBackColor = System.Drawing.Color.Empty;
            this.navPlan_Main.TitlePanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.navPlan_Main.TitlePanel.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.navPlan_Main.TitlePanel.Location = new System.Drawing.Point(1, 1);
            this.navPlan_Main.TitlePanel.Name = "panelTitle";
            this.navPlan_Main.TitlePanel.Size = new System.Drawing.Size(198, 30);
            this.navPlan_Main.TitlePanel.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(115)))), ((int)(((byte)(199)))));
            this.navPlan_Main.TitlePanel.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(115)))), ((int)(((byte)(199)))));
            this.navPlan_Main.TitlePanel.Style.Border = DevComponents.DotNetBar.eBorderType.RaisedInner;
            this.navPlan_Main.TitlePanel.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.navPlan_Main.TitlePanel.Style.BorderSide = DevComponents.DotNetBar.eBorderSide.Bottom;
            this.navPlan_Main.TitlePanel.Style.ForeColor.Color = System.Drawing.Color.White;
            this.navPlan_Main.TitlePanel.Style.GradientAngle = 90;
            this.navPlan_Main.TitlePanel.Style.MarginLeft = 4;
            this.navPlan_Main.TitlePanel.TabIndex = 0;
            this.navPlan_Main.TitlePanel.Text = "功能菜单";
            // 
            // tab_Main
            // 
            this.tab_Main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tab_Main.CloseButtonOnTabsVisible = true;
            // 
            // 
            // 
            // 
            // 
            // 
            this.tab_Main.ControlBox.CloseBox.Name = "";
            // 
            // 
            // 
            this.tab_Main.ControlBox.MenuBox.Name = "";
            this.tab_Main.ControlBox.Name = "";
            this.tab_Main.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.tab_Main.ControlBox.MenuBox,
            this.tab_Main.ControlBox.CloseBox});
            this.tab_Main.Controls.Add(this.superTabControlPanel1);
            this.tab_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_Main.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tab_Main.ForeColor = System.Drawing.Color.Black;
            this.tab_Main.Location = new System.Drawing.Point(200, 55);
            this.tab_Main.Name = "tab_Main";
            this.tab_Main.ReorderTabsEnabled = true;
            this.tab_Main.SelectedTabFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.tab_Main.SelectedTabIndex = 0;
            this.tab_Main.Size = new System.Drawing.Size(1050, 715);
            this.tab_Main.TabFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tab_Main.TabIndex = 24;
            this.tab_Main.Tabs.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.tab_desk});
            this.tab_Main.TabStyle = DevComponents.DotNetBar.eSuperTabStyle.WinMediaPlayer12;
            this.tab_Main.TabItemClose += new System.EventHandler<DevComponents.DotNetBar.SuperTabStripTabItemCloseEventArgs>(this.tab_Main_TabItemClose);
            // 
            // superTabControlPanel1
            // 
            this.superTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.superTabControlPanel1.Location = new System.Drawing.Point(0, 30);
            this.superTabControlPanel1.Name = "superTabControlPanel1";
            this.superTabControlPanel1.Size = new System.Drawing.Size(1050, 685);
            this.superTabControlPanel1.TabIndex = 1;
            this.superTabControlPanel1.TabItem = this.tab_desk;
            // 
            // tab_desk
            // 
            this.tab_desk.AttachedControl = this.superTabControlPanel1;
            this.tab_desk.GlobalItem = false;
            this.tab_desk.Image = global::LJS.Properties.Resources._16_首页03_蓝;
            this.tab_desk.Name = "tab_desk";
            this.tab_desk.Text = "首页";
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 800);
            this.Controls.Add(this.tab_Main);
            this.Controls.Add(this.navPlan_Main);
            this.Controls.Add(this.panel_Main);
            this.Controls.Add(this.panelEx1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form_Main_Load);
            this.SizeChanged += new System.EventHandler(this.Form_Main_SizeChanged);
            this.panel_Main.ResumeLayout(false);
            this.panel_Main.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tab_Main)).EndInit();
            this.tab_Main.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.ButtonX btn_close;
        private DevComponents.DotNetBar.ButtonX btn_max;
        private DevComponents.DotNetBar.ButtonX btn_min;
        private DevComponents.DotNetBar.PanelEx panel_Main;
        private DevComponents.DotNetBar.Controls.ReflectionLabel lbl_Title;
        private DevComponents.DotNetBar.NavigationPane navPlan_Main;
        private DevComponents.DotNetBar.ButtonX btn_loginRest;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.ButtonX btn_person;
        private DevComponents.DotNetBar.SuperTabControl tab_Main;
        private DevComponents.DotNetBar.SuperTabControlPanel superTabControlPanel1;
        private DevComponents.DotNetBar.SuperTabItem tab_desk;
    }
}