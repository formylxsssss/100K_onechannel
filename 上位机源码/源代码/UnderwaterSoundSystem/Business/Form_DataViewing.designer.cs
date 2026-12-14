namespace LJS.Business
{
    partial class Form_DataViewing
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        /// 
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_DataViewing));
            this.panel3 = new System.Windows.Forms.Panel();
            this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
            this.lbl地址标识 = new System.Windows.Forms.Label();
            this.lbl监听状态 = new System.Windows.Forms.Label();
            this.btnStop = new DevComponents.DotNetBar.ButtonX();
            this.progressBar = new DevComponents.DotNetBar.Controls.ProgressBarX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.btnStart = new DevComponents.DotNetBar.ButtonX();
            this.lblProgress = new DevComponents.DotNetBar.LabelX();
            this.panel_Main = new DevComponents.DotNetBar.PanelEx();
            this.lbl_Title = new DevComponents.DotNetBar.Controls.ReflectionLabel();
            this.btn_close = new DevComponents.DotNetBar.ButtonX();
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.readOnlyTimer = new System.Windows.Forms.Timer(this.components);
            this.panel3.SuspendLayout();
            this.panelEx2.SuspendLayout();
            this.panel_Main.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panelEx2);
            this.panel3.Controls.Add(this.panel_Main);
            this.panel3.Controls.Add(this.panelEx1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(624, 315);
            this.panel3.TabIndex = 49;
            // 
            // panelEx2
            // 
            this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panelEx2.Controls.Add(this.lbl地址标识);
            this.panelEx2.Controls.Add(this.lbl监听状态);
            this.panelEx2.Controls.Add(this.btnStop);
            this.panelEx2.Controls.Add(this.progressBar);
            this.panelEx2.Controls.Add(this.labelX1);
            this.panelEx2.Controls.Add(this.btnStart);
            this.panelEx2.Controls.Add(this.lblProgress);
            this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
            this.panelEx2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEx2.Location = new System.Drawing.Point(0, 55);
            this.panelEx2.Name = "panelEx2";
            this.panelEx2.Size = new System.Drawing.Size(624, 230);
            this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx2.Style.GradientAngle = 90;
            this.panelEx2.TabIndex = 73;
            // 
            // lbl地址标识
            // 
            this.lbl地址标识.BackColor = System.Drawing.Color.Transparent;
            this.lbl地址标识.Font = new System.Drawing.Font("微软雅黑", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbl地址标识.ForeColor = System.Drawing.Color.Red;
            this.lbl地址标识.Location = new System.Drawing.Point(271, 70);
            this.lbl地址标识.Name = "lbl地址标识";
            this.lbl地址标识.Size = new System.Drawing.Size(291, 19);
            this.lbl地址标识.TabIndex = 597;
            this.lbl地址标识.Text = "读取起始地址：000000 读取截止地址：000000";
            this.lbl地址标识.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbl监听状态
            // 
            this.lbl监听状态.AutoSize = true;
            this.lbl监听状态.BackColor = System.Drawing.Color.Transparent;
            this.lbl监听状态.Font = new System.Drawing.Font("微软雅黑", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbl监听状态.ForeColor = System.Drawing.Color.Red;
            this.lbl监听状态.Location = new System.Drawing.Point(61, 70);
            this.lbl监听状态.Name = "lbl监听状态";
            this.lbl监听状态.Size = new System.Drawing.Size(74, 19);
            this.lbl监听状态.TabIndex = 596;
            this.lbl监听状态.Text = "开始监听！";
            // 
            // btnStop
            // 
            this.btnStop.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnStop.BackColor = System.Drawing.Color.IndianRed;
            this.btnStop.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btnStop.Enabled = false;
            this.btnStop.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStop.Location = new System.Drawing.Point(316, 165);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(100, 35);
            this.btnStop.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnStop.TabIndex = 73;
            this.btnStop.Text = "终止读取";
            this.btnStop.TextColor = System.Drawing.Color.White;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // progressBar
            // 
            // 
            // 
            // 
            this.progressBar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.progressBar.Location = new System.Drawing.Point(62, 93);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(500, 23);
            this.progressBar.TabIndex = 72;
            this.progressBar.Text = "progressBarX3";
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
            this.labelX1.Size = new System.Drawing.Size(150, 31);
            this.labelX1.TabIndex = 67;
            this.labelX1.Text = "[ 采集数据读取 ]";
            // 
            // btnStart
            // 
            this.btnStart.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(112)))), ((int)(((byte)(249)))));
            this.btnStart.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btnStart.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStart.Location = new System.Drawing.Point(208, 165);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(100, 35);
            this.btnStart.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnStart.TabIndex = 66;
            this.btnStart.Text = "数据读取";
            this.btnStart.TextColor = System.Drawing.Color.White;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            // 
            // 
            // 
            this.lblProgress.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblProgress.Font = new System.Drawing.Font("微软雅黑", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblProgress.Location = new System.Drawing.Point(298, 118);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(28, 21);
            this.lblProgress.TabIndex = 68;
            this.lblProgress.Text = "0%";
            // 
            // panel_Main
            // 
            this.panel_Main.CanvasColor = System.Drawing.SystemColors.Control;
            this.panel_Main.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panel_Main.Controls.Add(this.lbl_Title);
            this.panel_Main.Controls.Add(this.btn_close);
            this.panel_Main.DisabledBackColor = System.Drawing.Color.Empty;
            this.panel_Main.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_Main.Location = new System.Drawing.Point(0, 0);
            this.panel_Main.Name = "panel_Main";
            this.panel_Main.Size = new System.Drawing.Size(624, 55);
            this.panel_Main.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panel_Main.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(115)))), ((int)(((byte)(199)))));
            this.panel_Main.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(115)))), ((int)(((byte)(199)))));
            this.panel_Main.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panel_Main.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panel_Main.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panel_Main.Style.GradientAngle = 90;
            this.panel_Main.TabIndex = 36;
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
            // btn_close
            // 
            this.btn_close.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_close.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_close.Image = global::LJS.Properties.Resources._20_关闭_白;
            this.btn_close.ImageFixedSize = new System.Drawing.Size(14, 14);
            this.btn_close.Location = new System.Drawing.Point(584, 12);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(30, 30);
            this.btn_close.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_close.TabIndex = 0;
            this.btn_close.Tooltip = "关闭";
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelEx1.Location = new System.Drawing.Point(0, 285);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(624, 30);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 25;
            this.panelEx1.Text = "Copyright ©  天顿高新  版权所有";
            // 
            // readOnlyTimer
            // 
            this.readOnlyTimer.Enabled = true;
            this.readOnlyTimer.Interval = 1000;
            this.readOnlyTimer.Tick += new System.EventHandler(this.readOnlyTimer_Tick);
            // 
            // Form_DataViewing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 315);
            this.Controls.Add(this.panel3);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(0, 81);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form_DataViewing";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "数据读取与查询";
            this.Load += new System.EventHandler(this.Form_DataViewing_Load);
            this.panel3.ResumeLayout(false);
            this.panelEx2.ResumeLayout(false);
            this.panelEx2.PerformLayout();
            this.panel_Main.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private DevComponents.DotNetBar.PanelEx panel_Main;
        private DevComponents.DotNetBar.Controls.ReflectionLabel lbl_Title;
        private DevComponents.DotNetBar.ButtonX btn_close;
        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.ButtonX btnStart;
        public DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.LabelX lblProgress;
        private DevComponents.DotNetBar.Controls.ProgressBarX progressBar;
        private DevComponents.DotNetBar.PanelEx panelEx2;
        private DevComponents.DotNetBar.ButtonX btnStop;
        private System.Windows.Forms.Label lbl监听状态;
        private System.Windows.Forms.Label lbl地址标识;
        private System.Windows.Forms.Timer readOnlyTimer;
    }
}

