namespace LJS.Business
{
    partial class Form_Settings3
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
            this.btn_Save = new DevComponents.DotNetBar.ButtonX();
            this.btn_Cancel = new DevComponents.DotNetBar.ButtonX();
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
            this.txtprot = new System.Windows.Forms.TextBox();
            this.labelX8 = new DevComponents.DotNetBar.LabelX();
            this.txtip = new System.Windows.Forms.TextBox();
            this.btn_Clear = new DevComponents.DotNetBar.ButtonX();
            this.lbl监听状态 = new System.Windows.Forms.Label();
            this.lbl读取结束地址 = new DevComponents.DotNetBar.LabelX();
            this.lbl读取起始地址 = new DevComponents.DotNetBar.LabelX();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.txt读取结束地址 = new System.Windows.Forms.TextBox();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.txt当前地址 = new System.Windows.Forms.TextBox();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.txt读取起始地址 = new System.Windows.Forms.TextBox();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.txt上次终止地址 = new System.Windows.Forms.TextBox();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.btnSelectPath = new DevComponents.DotNetBar.ButtonX();
            this.txt存储路径 = new System.Windows.Forms.TextBox();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.panel_Main = new DevComponents.DotNetBar.PanelEx();
            this.lbl_Title = new DevComponents.DotNetBar.Controls.ReflectionLabel();
            this.btn_close = new DevComponents.DotNetBar.ButtonX();
            this.panelEx3 = new DevComponents.DotNetBar.PanelEx();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.panelEx1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panelEx2.SuspendLayout();
            this.panel_Main.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Save
            // 
            this.btn_Save.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(112)))), ((int)(((byte)(249)))));
            this.btn_Save.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_Save.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Save.Location = new System.Drawing.Point(207, 298);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(100, 35);
            this.btn_Save.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_Save.TabIndex = 6;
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
            this.btn_Cancel.Location = new System.Drawing.Point(317, 298);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(100, 35);
            this.btn_Cancel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_Cancel.TabIndex = 7;
            this.btn_Cancel.Text = "取消";
            this.btn_Cancel.TextColor = System.Drawing.Color.White;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panelEx1.Controls.Add(this.panel3);
            this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
            this.panelEx1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEx1.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.panelEx1.Location = new System.Drawing.Point(0, 0);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(624, 440);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panelEx2);
            this.panel3.Controls.Add(this.panel_Main);
            this.panel3.Controls.Add(this.panelEx3);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(624, 440);
            this.panel3.TabIndex = 588;
            // 
            // panelEx2
            // 
            this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panelEx2.Controls.Add(this.txtprot);
            this.panelEx2.Controls.Add(this.labelX8);
            this.panelEx2.Controls.Add(this.txtip);
            this.panelEx2.Controls.Add(this.btn_Clear);
            this.panelEx2.Controls.Add(this.lbl监听状态);
            this.panelEx2.Controls.Add(this.lbl读取结束地址);
            this.panelEx2.Controls.Add(this.lbl读取起始地址);
            this.panelEx2.Controls.Add(this.labelX5);
            this.panelEx2.Controls.Add(this.txt读取结束地址);
            this.panelEx2.Controls.Add(this.labelX3);
            this.panelEx2.Controls.Add(this.txt当前地址);
            this.panelEx2.Controls.Add(this.labelX2);
            this.panelEx2.Controls.Add(this.txt读取起始地址);
            this.panelEx2.Controls.Add(this.labelX4);
            this.panelEx2.Controls.Add(this.txt上次终止地址);
            this.panelEx2.Controls.Add(this.btn_Cancel);
            this.panelEx2.Controls.Add(this.labelX1);
            this.panelEx2.Controls.Add(this.btnSelectPath);
            this.panelEx2.Controls.Add(this.txt存储路径);
            this.panelEx2.Controls.Add(this.btn_Save);
            this.panelEx2.Controls.Add(this.labelX6);
            this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
            this.panelEx2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEx2.Location = new System.Drawing.Point(0, 55);
            this.panelEx2.Name = "panelEx2";
            this.panelEx2.Size = new System.Drawing.Size(624, 355);
            this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx2.Style.GradientAngle = 90;
            this.panelEx2.TabIndex = 73;
            // 
            // txtprot
            // 
            this.txtprot.Location = new System.Drawing.Point(324, 113);
            this.txtprot.Name = "txtprot";
            this.txtprot.ReadOnly = true;
            this.txtprot.Size = new System.Drawing.Size(78, 25);
            this.txtprot.TabIndex = 598;
            // 
            // labelX8
            // 
            this.labelX8.AutoSize = true;
            // 
            // 
            // 
            this.labelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX8.Font = new System.Drawing.Font("微软雅黑", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelX8.Location = new System.Drawing.Point(106, 115);
            this.labelX8.Name = "labelX8";
            this.labelX8.Size = new System.Drawing.Size(60, 21);
            this.labelX8.TabIndex = 599;
            this.labelX8.Text = "设备地址";
            // 
            // txtip
            // 
            this.txtip.Location = new System.Drawing.Point(174, 113);
            this.txtip.Name = "txtip";
            this.txtip.ReadOnly = true;
            this.txtip.Size = new System.Drawing.Size(150, 25);
            this.txtip.TabIndex = 597;
            // 
            // btn_Clear
            // 
            this.btn_Clear.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Clear.BackColor = System.Drawing.Color.Red;
            this.btn_Clear.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_Clear.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Clear.Location = new System.Drawing.Point(524, 3);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(96, 29);
            this.btn_Clear.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_Clear.TabIndex = 596;
            this.btn_Clear.Text = "清TF卡地址";
            this.btn_Clear.TextColor = System.Drawing.Color.White;
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // lbl监听状态
            // 
            this.lbl监听状态.AutoSize = true;
            this.lbl监听状态.BackColor = System.Drawing.Color.Transparent;
            this.lbl监听状态.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lbl监听状态.ForeColor = System.Drawing.Color.Red;
            this.lbl监听状态.Location = new System.Drawing.Point(170, 82);
            this.lbl监听状态.Name = "lbl监听状态";
            this.lbl监听状态.Size = new System.Drawing.Size(84, 19);
            this.lbl监听状态.TabIndex = 595;
            this.lbl监听状态.Text = "开始监听！";
            // 
            // lbl读取结束地址
            // 
            this.lbl读取结束地址.AutoSize = true;
            // 
            // 
            // 
            this.lbl读取结束地址.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl读取结束地址.Font = new System.Drawing.Font("幼圆", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbl读取结束地址.ForeColor = System.Drawing.Color.Crimson;
            this.lbl读取结束地址.Location = new System.Drawing.Point(442, 181);
            this.lbl读取结束地址.Name = "lbl读取结束地址";
            this.lbl读取结束地址.Size = new System.Drawing.Size(62, 17);
            this.lbl读取结束地址.TabIndex = 592;
            this.lbl读取结束地址.Text = "00000000";
            // 
            // lbl读取起始地址
            // 
            this.lbl读取起始地址.AutoSize = true;
            // 
            // 
            // 
            this.lbl读取起始地址.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl读取起始地址.Font = new System.Drawing.Font("幼圆", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbl读取起始地址.ForeColor = System.Drawing.Color.Crimson;
            this.lbl读取起始地址.Location = new System.Drawing.Point(442, 155);
            this.lbl读取起始地址.Name = "lbl读取起始地址";
            this.lbl读取起始地址.Size = new System.Drawing.Size(62, 17);
            this.lbl读取起始地址.TabIndex = 591;
            this.lbl读取起始地址.Text = "00000000";
            // 
            // labelX5
            // 
            this.labelX5.AutoSize = true;
            // 
            // 
            // 
            this.labelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX5.Font = new System.Drawing.Font("微软雅黑", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelX5.Location = new System.Drawing.Point(265, 179);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(87, 21);
            this.labelX5.TabIndex = 590;
            this.labelX5.Text = "读取结束地址";
            // 
            // txt读取结束地址
            // 
            this.txt读取结束地址.Location = new System.Drawing.Point(358, 177);
            this.txt读取结束地址.Name = "txt读取结束地址";
            this.txt读取结束地址.Size = new System.Drawing.Size(78, 25);
            this.txt读取结束地址.TabIndex = 589;
            this.txt读取结束地址.TextChanged += new System.EventHandler(this.txt读取结束地址_TextChanged);
            // 
            // labelX3
            // 
            this.labelX3.AutoSize = true;
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.Font = new System.Drawing.Font("微软雅黑", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelX3.Location = new System.Drawing.Point(81, 179);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(87, 21);
            this.labelX3.TabIndex = 588;
            this.labelX3.Text = "上次终止地址";
            // 
            // txt当前地址
            // 
            this.txt当前地址.Location = new System.Drawing.Point(174, 151);
            this.txt当前地址.Name = "txt当前地址";
            this.txt当前地址.ReadOnly = true;
            this.txt当前地址.Size = new System.Drawing.Size(65, 25);
            this.txt当前地址.TabIndex = 585;
            // 
            // labelX2
            // 
            this.labelX2.AutoSize = true;
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.Font = new System.Drawing.Font("微软雅黑", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelX2.Location = new System.Drawing.Point(265, 153);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(87, 21);
            this.labelX2.TabIndex = 587;
            this.labelX2.Text = "读取起始地址";
            // 
            // txt读取起始地址
            // 
            this.txt读取起始地址.Location = new System.Drawing.Point(358, 151);
            this.txt读取起始地址.Name = "txt读取起始地址";
            this.txt读取起始地址.Size = new System.Drawing.Size(78, 25);
            this.txt读取起始地址.TabIndex = 584;
            this.txt读取起始地址.TextChanged += new System.EventHandler(this.txt读取起始地址_TextChanged);
            // 
            // labelX4
            // 
            this.labelX4.AutoSize = true;
            // 
            // 
            // 
            this.labelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX4.Font = new System.Drawing.Font("微软雅黑", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelX4.Location = new System.Drawing.Point(108, 153);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(60, 21);
            this.labelX4.TabIndex = 586;
            this.labelX4.Text = "当前地址";
            // 
            // txt上次终止地址
            // 
            this.txt上次终止地址.Location = new System.Drawing.Point(174, 177);
            this.txt上次终止地址.Name = "txt上次终止地址";
            this.txt上次终止地址.ReadOnly = true;
            this.txt上次终止地址.Size = new System.Drawing.Size(65, 25);
            this.txt上次终止地址.TabIndex = 583;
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
            this.labelX1.Text = "[ 采集数据设置 ]";
            // 
            // btnSelectPath
            // 
            this.btnSelectPath.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnSelectPath.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.btnSelectPath.Location = new System.Drawing.Point(138, 250);
            this.btnSelectPath.Name = "btnSelectPath";
            this.btnSelectPath.Size = new System.Drawing.Size(30, 23);
            this.btnSelectPath.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnSelectPath.TabIndex = 582;
            this.btnSelectPath.Text = "...";
            this.btnSelectPath.Click += new System.EventHandler(this.btnSelectPath_Click);
            // 
            // txt存储路径
            // 
            this.txt存储路径.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.txt存储路径.Location = new System.Drawing.Point(174, 224);
            this.txt存储路径.Multiline = true;
            this.txt存储路径.Name = "txt存储路径";
            this.txt存储路径.ReadOnly = true;
            this.txt存储路径.Size = new System.Drawing.Size(343, 50);
            this.txt存储路径.TabIndex = 1;
            // 
            // labelX6
            // 
            this.labelX6.AutoSize = true;
            // 
            // 
            // 
            this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX6.Font = new System.Drawing.Font("微软雅黑", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelX6.Location = new System.Drawing.Point(107, 224);
            this.labelX6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(60, 21);
            this.labelX6.TabIndex = 581;
            this.labelX6.Text = "存储路径";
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
            this.btn_close.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // panelEx3
            // 
            this.panelEx3.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx3.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panelEx3.DisabledBackColor = System.Drawing.Color.Empty;
            this.panelEx3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelEx3.Location = new System.Drawing.Point(0, 410);
            this.panelEx3.Name = "panelEx3";
            this.panelEx3.Size = new System.Drawing.Size(624, 30);
            this.panelEx3.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx3.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx3.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx3.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx3.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx3.Style.GradientAngle = 90;
            this.panelEx3.TabIndex = 25;
            this.panelEx3.Text = "Copyright ©  天顿高新  版权所有";
            // 
            // Form_Settings3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 440);
            this.Controls.Add(this.panelEx1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("宋体", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Settings3";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form_GatherSet_Info_Load);
            this.panelEx1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panelEx2.ResumeLayout(false);
            this.panelEx2.PerformLayout();
            this.panel_Main.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private DevComponents.DotNetBar.ButtonX btn_Save;
        private DevComponents.DotNetBar.ButtonX btn_Cancel;
        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.LabelX labelX6;
        private System.Windows.Forms.TextBox txt存储路径;
        private DevComponents.DotNetBar.ButtonX btnSelectPath;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Panel panel3;
        private DevComponents.DotNetBar.PanelEx panelEx2;
        public DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.PanelEx panel_Main;
        private DevComponents.DotNetBar.Controls.ReflectionLabel lbl_Title;
        private DevComponents.DotNetBar.ButtonX btn_close;
        private DevComponents.DotNetBar.PanelEx panelEx3;
        private DevComponents.DotNetBar.LabelX labelX3;
        private System.Windows.Forms.TextBox txt当前地址;
        private DevComponents.DotNetBar.LabelX labelX2;
        private System.Windows.Forms.TextBox txt读取起始地址;
        private DevComponents.DotNetBar.LabelX labelX4;
        private System.Windows.Forms.TextBox txt上次终止地址;
        private DevComponents.DotNetBar.LabelX labelX5;
        private System.Windows.Forms.TextBox txt读取结束地址;
        private DevComponents.DotNetBar.LabelX lbl读取结束地址;
        private DevComponents.DotNetBar.LabelX lbl读取起始地址;
        private System.Windows.Forms.Label lbl监听状态;
        private DevComponents.DotNetBar.ButtonX btn_Clear;
        private System.Windows.Forms.TextBox txtprot;
        private DevComponents.DotNetBar.LabelX labelX8;
        private System.Windows.Forms.TextBox txtip;
    }
}