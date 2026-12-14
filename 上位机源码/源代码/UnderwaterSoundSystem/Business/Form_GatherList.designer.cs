namespace LJS.Business
{
    partial class Form_GatherList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_GatherList));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panel3 = new System.Windows.Forms.Panel();
            this.chartLayout = new System.Windows.Forms.TableLayoutPanel();
            this.groupPanel2 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.TChart_时域波形 = new Steema.TeeChart.TChart();
            this.fastLine1 = new Steema.TeeChart.Styles.FastLine();
            this.groupPanel3 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupPanel1 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.lblGPS = new System.Windows.Forms.Label();
            this.ucSignalLamp1 = new LJS.Common.UCSignalLamp.UCSignalLamp();
            this.txt服务器IP = new System.Windows.Forms.TextBox();
            this.txt端口 = new System.Windows.Forms.TextBox();
            this.line2 = new DevComponents.DotNetBar.Controls.Line();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupPanel4 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.txt输出文本 = new System.Windows.Forms.TextBox();
            this.labelState = new System.Windows.Forms.Label();
            this.txt存储路径 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.myVariable = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txt时间 = new System.Windows.Forms.TextBox();
            this.txt增益倍数 = new System.Windows.Forms.TextBox();
            this.txt采样率 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel_Main = new DevComponents.DotNetBar.PanelEx();
            this.lbl_Title = new DevComponents.DotNetBar.Controls.ReflectionLabel();
            this.btn_close = new DevComponents.DotNetBar.ButtonX();
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.dataHandleTimer = new System.Windows.Forms.Timer(this.components);
            this.panel3.SuspendLayout();
            this.chartLayout.SuspendLayout();
            this.groupPanel2.SuspendLayout();
            this.groupPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).BeginInit();
            this.groupPanel1.SuspendLayout();
            this.groupPanel4.SuspendLayout();
            this.panel_Main.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.chartLayout);
            this.panel3.Controls.Add(this.groupPanel1);
            this.panel3.Controls.Add(this.panel_Main);
            this.panel3.Controls.Add(this.panelEx1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1250, 800);
            this.panel3.TabIndex = 49;
            // 
            // chartLayout
            // 
            this.chartLayout.ColumnCount = 1;
            this.chartLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.chartLayout.Controls.Add(this.groupPanel2, 0, 0);
            this.chartLayout.Controls.Add(this.groupPanel3, 0, 1);
            this.chartLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLayout.Location = new System.Drawing.Point(0, 55);
            this.chartLayout.Name = "chartLayout";
            this.chartLayout.RowCount = 2;
            this.chartLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 72F));
            this.chartLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.chartLayout.Size = new System.Drawing.Size(850, 715);
            this.chartLayout.TabIndex = 0;
            // 
            // groupPanel2
            // 
            this.groupPanel2.BackColor = System.Drawing.Color.White;
            this.groupPanel2.CanvasColor = System.Drawing.SystemColors.Control;
            this.groupPanel2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel2.Controls.Add(this.TChart_时域波形);
            this.groupPanel2.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupPanel2.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.groupPanel2.Location = new System.Drawing.Point(0, 0);
            this.groupPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.groupPanel2.Name = "groupPanel2";
            this.groupPanel2.Size = new System.Drawing.Size(850, 514);
            // 
            // 
            // 
            this.groupPanel2.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel2.Style.BackColorGradientAngle = 90;
            this.groupPanel2.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel2.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderBottomWidth = 1;
            this.groupPanel2.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemDesignTimeBorder;
            this.groupPanel2.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderLeftWidth = 2;
            this.groupPanel2.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderRightWidth = 2;
            this.groupPanel2.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderTopWidth = 2;
            this.groupPanel2.Style.CornerDiameter = 4;
            this.groupPanel2.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel2.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel2.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel2.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel2.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel2.TabIndex = 556;
            this.groupPanel2.Text = "时域波形";
            // 
            // TChart_时域波形
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Aspect.View3D = false;
            // 
            // 
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Axes.Depth.MinimumOffset = 7;
            // 
            // 
            // 
            this.TChart_时域波形.Axes.Right.Visible = false;
            // 
            // 
            // 
            this.TChart_时域波形.Axes.Top.Visible = false;
            this.TChart_时域波形.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(217)))), ((int)(((byte)(247)))));
            this.TChart_时域波形.Cursor = System.Windows.Forms.Cursors.Default;
            this.TChart_时域波形.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Header.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Header.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Header.Brush.Gradient.SigmaFocus = 0F;
            this.TChart_时域波形.Header.Brush.Gradient.SigmaScale = 0F;
            this.TChart_时域波形.Header.Brush.Gradient.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TChart_时域波形.Header.Brush.Gradient.UseMiddle = true;
            // 
            // 
            // 
            this.TChart_时域波形.Header.Font.Bold = true;
            this.TChart_时域波形.Header.Lines = new string[] {
        ""};
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Legend.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Legend.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Legend.Brush.Gradient.SigmaFocus = 0F;
            this.TChart_时域波形.Legend.Brush.Gradient.SigmaScale = 0F;
            this.TChart_时域波形.Legend.Brush.Gradient.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TChart_时域波形.Legend.Brush.Gradient.UseMiddle = true;
            // 
            // 
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Legend.Title.Pen.Visible = false;
            this.TChart_时域波形.Location = new System.Drawing.Point(0, 0);
            this.TChart_时域波形.Margin = new System.Windows.Forms.Padding(2);
            this.TChart_时域波形.Name = "TChart_时域波形";
            // 
            // 
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Panel.Bevel.ColorOne = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(128)))));
            // 
            // 
            // 
            this.TChart_时域波形.Panel.Brush.Color = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(217)))), ((int)(((byte)(247)))));
            // 
            // 
            // 
            this.TChart_时域波形.Panel.Brush.Gradient.SigmaFocus = 0F;
            this.TChart_时域波形.Panel.Brush.Gradient.SigmaScale = 0F;
            this.TChart_时域波形.Series.Add(this.fastLine1);
            this.TChart_时域波形.Size = new System.Drawing.Size(844, 486);
            this.TChart_时域波形.TabIndex = 118;
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Walls.Back.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Walls.Back.Brush.Gradient.UseMiddle = true;
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Walls.Bottom.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Walls.Bottom.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Walls.Bottom.Brush.Gradient.SigmaFocus = 0F;
            this.TChart_时域波形.Walls.Bottom.Brush.Gradient.SigmaScale = 0F;
            this.TChart_时域波形.Walls.Bottom.Brush.Gradient.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TChart_时域波形.Walls.Bottom.Brush.Gradient.UseMiddle = true;
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Walls.Left.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Walls.Left.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Walls.Left.Brush.Gradient.SigmaFocus = 0F;
            this.TChart_时域波形.Walls.Left.Brush.Gradient.SigmaScale = 0F;
            this.TChart_时域波形.Walls.Left.Brush.Gradient.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TChart_时域波形.Walls.Left.Brush.Gradient.UseMiddle = true;
            // 
            // 
            // 
            // 
            // 
            // 
            this.TChart_时域波形.Walls.Right.Brush.Color = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            // 
            // 
            // 
            this.TChart_时域波形.Walls.Right.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Walls.Right.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.TChart_时域波形.Walls.Right.Brush.Gradient.SigmaFocus = 0F;
            this.TChart_时域波形.Walls.Right.Brush.Gradient.SigmaScale = 0F;
            this.TChart_时域波形.Walls.Right.Brush.Gradient.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TChart_时域波形.Walls.Right.Brush.Gradient.UseMiddle = true;
            // 
            // fastLine1
            // 
            this.fastLine1.ColorEach = false;
            // 
            // 
            // 
            this.fastLine1.LinePen.Color = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(102)))), ((int)(((byte)(163)))));
            this.fastLine1.LinePen.Width = 3;
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            this.fastLine1.Marks.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.fastLine1.Marks.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.fastLine1.Marks.Brush.Gradient.SigmaFocus = 0F;
            this.fastLine1.Marks.Brush.Gradient.SigmaScale = 0F;
            this.fastLine1.Marks.Brush.Gradient.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.fastLine1.Marks.Brush.Gradient.UseMiddle = true;
            // 
            // 
            // 
            this.fastLine1.Marks.Callout.ArrowHead = Steema.TeeChart.Styles.ArrowHeadStyles.None;
            this.fastLine1.Marks.Callout.ArrowHeadSize = 8;
            // 
            // 
            // 
            this.fastLine1.Marks.Callout.Brush.Color = System.Drawing.Color.Black;
            this.fastLine1.Marks.Callout.Distance = 0;
            this.fastLine1.Marks.Callout.Draw3D = false;
            this.fastLine1.Marks.Callout.Length = 10;
            this.fastLine1.Marks.Callout.Style = Steema.TeeChart.Styles.PointerStyles.Rectangle;
            this.fastLine1.Title = "fastLine1";
            this.fastLine1.TreatNulls = Steema.TeeChart.Styles.TreatNullsStyle.Ignore;
            // 
            // 
            // 
            this.fastLine1.XValues.DataMember = "X";
            this.fastLine1.XValues.Order = Steema.TeeChart.Styles.ValueListOrder.Ascending;
            // 
            // 
            // 
            this.fastLine1.YValues.DataMember = "Y";
            // 
            // groupPanel3
            // 
            this.groupPanel3.BackColor = System.Drawing.Color.White;
            this.groupPanel3.CanvasColor = System.Drawing.SystemColors.Control;
            this.groupPanel3.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel3.Controls.Add(this.chart2);
            this.groupPanel3.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupPanel3.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.groupPanel3.Location = new System.Drawing.Point(0, 514);
            this.groupPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.groupPanel3.Name = "groupPanel3";
            this.groupPanel3.Size = new System.Drawing.Size(850, 201);
            // 
            // 
            // 
            this.groupPanel3.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel3.Style.BackColorGradientAngle = 90;
            this.groupPanel3.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel3.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel3.Style.BorderBottomWidth = 1;
            this.groupPanel3.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemDesignTimeBorder;
            this.groupPanel3.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel3.Style.BorderLeftWidth = 2;
            this.groupPanel3.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel3.Style.BorderRightWidth = 2;
            this.groupPanel3.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel3.Style.BorderTopWidth = 2;
            this.groupPanel3.Style.CornerDiameter = 4;
            this.groupPanel3.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel3.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel3.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel3.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel3.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel3.TabIndex = 563;
            this.groupPanel3.Text = "频域波形";
            // 
            // chart2
            // 
            chartArea1.Name = "ChartArea1";
            this.chart2.ChartAreas.Add(chartArea1);
            this.chart2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart2.Location = new System.Drawing.Point(0, 0);
            this.chart2.Margin = new System.Windows.Forms.Padding(2);
            this.chart2.Name = "chart2";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Series1";
            this.chart2.Series.Add(series1);
            this.chart2.Size = new System.Drawing.Size(844, 173);
            this.chart2.TabIndex = 3;
            this.chart2.Text = "chart2";
            // 
            // groupPanel1
            // 
            this.groupPanel1.BackColor = System.Drawing.Color.White;
            this.groupPanel1.CanvasColor = System.Drawing.SystemColors.Control;
            this.groupPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel1.Controls.Add(this.lblGPS);
            this.groupPanel1.Controls.Add(this.ucSignalLamp1);
            this.groupPanel1.Controls.Add(this.txt服务器IP);
            this.groupPanel1.Controls.Add(this.txt端口);
            this.groupPanel1.Controls.Add(this.line2);
            this.groupPanel1.Controls.Add(this.label4);
            this.groupPanel1.Controls.Add(this.label5);
            this.groupPanel1.Controls.Add(this.groupPanel4);
            this.groupPanel1.Controls.Add(this.labelState);
            this.groupPanel1.Controls.Add(this.txt存储路径);
            this.groupPanel1.Controls.Add(this.label1);
            this.groupPanel1.Controls.Add(this.myVariable);
            this.groupPanel1.Controls.Add(this.label9);
            this.groupPanel1.Controls.Add(this.txt时间);
            this.groupPanel1.Controls.Add(this.txt增益倍数);
            this.groupPanel1.Controls.Add(this.txt采样率);
            this.groupPanel1.Controls.Add(this.label7);
            this.groupPanel1.Controls.Add(this.label2);
            this.groupPanel1.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupPanel1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.groupPanel1.Location = new System.Drawing.Point(850, 55);
            this.groupPanel1.Name = "groupPanel1";
            this.groupPanel1.Size = new System.Drawing.Size(400, 715);
            // 
            // 
            // 
            this.groupPanel1.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel1.Style.BackColorGradientAngle = 90;
            this.groupPanel1.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel1.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderBottomWidth = 1;
            this.groupPanel1.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemDesignTimeBorder;
            this.groupPanel1.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderLeftWidth = 2;
            this.groupPanel1.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderRightWidth = 2;
            this.groupPanel1.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderTopWidth = 2;
            this.groupPanel1.Style.CornerDiameter = 4;
            this.groupPanel1.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel1.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel1.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel1.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel1.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel1.TabIndex = 555;
            this.groupPanel1.Text = "状态";
            // 
            // lblGPS
            // 
            this.lblGPS.AutoSize = true;
            this.lblGPS.BackColor = System.Drawing.Color.Transparent;
            this.lblGPS.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblGPS.ForeColor = System.Drawing.Color.Black;
            this.lblGPS.Location = new System.Drawing.Point(296, 0);
            this.lblGPS.Name = "lblGPS";
            this.lblGPS.Size = new System.Drawing.Size(91, 12);
            this.lblGPS.TabIndex = 590;
            this.lblGPS.Text = "未读取GPS设备";
            // 
            // ucSignalLamp1
            // 
            this.ucSignalLamp1.IsHighlight = false;
            this.ucSignalLamp1.IsShowBorder = false;
            this.ucSignalLamp1.LampColor = new System.Drawing.Color[] {
        System.Drawing.Color.Crimson};
            this.ucSignalLamp1.Location = new System.Drawing.Point(279, 67);
            this.ucSignalLamp1.Name = "ucSignalLamp1";
            this.ucSignalLamp1.Size = new System.Drawing.Size(43, 43);
            this.ucSignalLamp1.TabIndex = 552;
            this.ucSignalLamp1.TwinkleSpeed = 0;
            // 
            // txt服务器IP
            // 
            this.txt服务器IP.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt服务器IP.Location = new System.Drawing.Point(136, 65);
            this.txt服务器IP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt服务器IP.Name = "txt服务器IP";
            this.txt服务器IP.ReadOnly = true;
            this.txt服务器IP.Size = new System.Drawing.Size(137, 23);
            this.txt服务器IP.TabIndex = 0;
            // 
            // txt端口
            // 
            this.txt端口.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt端口.Location = new System.Drawing.Point(136, 88);
            this.txt端口.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt端口.Name = "txt端口";
            this.txt端口.ReadOnly = true;
            this.txt端口.Size = new System.Drawing.Size(137, 23);
            this.txt端口.TabIndex = 1;
            // 
            // line2
            // 
            this.line2.AutoSize = true;
            this.line2.BackColor = System.Drawing.Color.Black;
            this.line2.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.line2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.line2.Location = new System.Drawing.Point(2, 220);
            this.line2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.line2.Name = "line2";
            this.line2.Size = new System.Drawing.Size(390, 2);
            this.line2.TabIndex = 579;
            this.line2.Text = "line2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(86, 94);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 14);
            this.label4.TabIndex = 572;
            this.label4.Text = "端口:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(57, 71);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 14);
            this.label5.TabIndex = 571;
            this.label5.Text = "服务器IP:";
            // 
            // groupPanel4
            // 
            this.groupPanel4.BackColor = System.Drawing.Color.White;
            this.groupPanel4.CanvasColor = System.Drawing.SystemColors.Control;
            this.groupPanel4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel4.Controls.Add(this.txt输出文本);
            this.groupPanel4.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel4.Location = new System.Drawing.Point(3, 226);
            this.groupPanel4.Name = "groupPanel4";
            this.groupPanel4.Size = new System.Drawing.Size(392, 324);
            // 
            // 
            // 
            this.groupPanel4.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel4.Style.BackColorGradientAngle = 90;
            this.groupPanel4.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel4.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderBottomWidth = 1;
            this.groupPanel4.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.ItemDesignTimeBorder;
            this.groupPanel4.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderLeftWidth = 2;
            this.groupPanel4.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderRightWidth = 2;
            this.groupPanel4.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderTopWidth = 2;
            this.groupPanel4.Style.CornerDiameter = 4;
            this.groupPanel4.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel4.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel4.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel4.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel4.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel4.TabIndex = 576;
            this.groupPanel4.Text = "监听数据";
            // 
            // txt输出文本
            // 
            this.txt输出文本.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt输出文本.Location = new System.Drawing.Point(0, 0);
            this.txt输出文本.MaxLength = 999999999;
            this.txt输出文本.Multiline = true;
            this.txt输出文本.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt输出文本.Name = "txt输出文本";
            this.txt输出文本.Size = new System.Drawing.Size(386, 298);
            this.txt输出文本.TabIndex = 12;
            // 
            // labelState
            // 
            this.labelState.AutoSize = true;
            this.labelState.BackColor = System.Drawing.Color.Transparent;
            this.labelState.Font = new System.Drawing.Font("隶书", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelState.ForeColor = System.Drawing.Color.OrangeRed;
            this.labelState.Location = new System.Drawing.Point(132, 28);
            this.labelState.Name = "labelState";
            this.labelState.Size = new System.Drawing.Size(120, 34);
            this.labelState.TabIndex = 568;
            this.labelState.Text = "未连接";
            // 
            // txt存储路径
            // 
            this.txt存储路径.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt存储路径.Location = new System.Drawing.Point(136, 184);
            this.txt存储路径.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt存储路径.Multiline = true;
            this.txt存储路径.Name = "txt存储路径";
            this.txt存储路径.ReadOnly = true;
            this.txt存储路径.Size = new System.Drawing.Size(202, 32);
            this.txt存储路径.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(66, 190);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 12);
            this.label1.TabIndex = 574;
            this.label1.Text = "存储路径:";
            // 
            // myVariable
            // 
            this.myVariable.AutoSize = true;
            this.myVariable.BackColor = System.Drawing.Color.Transparent;
            this.myVariable.Dock = System.Windows.Forms.DockStyle.Left;
            this.myVariable.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.myVariable.ForeColor = System.Drawing.Color.DimGray;
            this.myVariable.Location = new System.Drawing.Point(0, 0);
            this.myVariable.Name = "myVariable";
            this.myVariable.Size = new System.Drawing.Size(14, 14);
            this.myVariable.TabIndex = 571;
            this.myVariable.Text = "*";
            // 
            // 
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(92, 118);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(38, 12);
            this.label9.TabIndex = 549;
            this.label9.Text = "时间:";
            // 
            // txt时间
            // 
            this.txt时间.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt时间.Location = new System.Drawing.Point(136, 112);
            this.txt时间.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt时间.Name = "txt时间";
            this.txt时间.ReadOnly = true;
            this.txt时间.Size = new System.Drawing.Size(202, 23);
            this.txt时间.TabIndex = 2;
            // 
            // txt增益倍数
            // 
            this.txt增益倍数.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt增益倍数.Location = new System.Drawing.Point(136, 160);
            this.txt增益倍数.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt增益倍数.Name = "txt增益倍数";
            this.txt增益倍数.ReadOnly = true;
            this.txt增益倍数.Size = new System.Drawing.Size(60, 23);
            this.txt增益倍数.TabIndex = 6;
            // 
            // txt采样率
            // 
            this.txt采样率.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt采样率.Location = new System.Drawing.Point(136, 136);
            this.txt采样率.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txt采样率.Name = "txt采样率";
            this.txt采样率.ReadOnly = true;
            this.txt采样率.Size = new System.Drawing.Size(137, 23);
            this.txt采样率.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(79, 142);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(51, 12);
            this.label7.TabIndex = 550;
            this.label7.Text = "采样率:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("幼圆", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(66, 166);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 12);
            this.label2.TabIndex = 566;
            this.label2.Text = "增益档位:";
            // 
            // 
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
            this.panel_Main.Size = new System.Drawing.Size(1250, 55);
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
            this.btn_close.Location = new System.Drawing.Point(1210, 12);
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
            this.panelEx1.Location = new System.Drawing.Point(0, 770);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(1250, 30);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 25;
            this.panelEx1.Text = "Copyright ©  天顿高新  版权所有";
            // 
            // timer1
            // 
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // dataHandleTimer
            // 
            this.dataHandleTimer.Interval = 200;
            this.dataHandleTimer.Tick += new System.EventHandler(this.dataHandleTimer_Tick);
            // 
            // Form_GatherList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 800);
            this.Controls.Add(this.panel3);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(0, 81);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form_GatherList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "在线采集";
            this.Load += new System.EventHandler(this.Form_GatherList_Load);
            this.panel3.ResumeLayout(false);
            this.chartLayout.ResumeLayout(false);
            this.groupPanel2.ResumeLayout(false);
            this.groupPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart2)).EndInit();
            this.groupPanel1.ResumeLayout(false);
            this.groupPanel1.PerformLayout();
            this.groupPanel4.ResumeLayout(false);
            this.groupPanel4.PerformLayout();
            this.panel_Main.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TableLayoutPanel chartLayout;
        private DevComponents.DotNetBar.PanelEx panel_Main;
        private DevComponents.DotNetBar.Controls.ReflectionLabel lbl_Title;
        private DevComponents.DotNetBar.ButtonX btn_close;
        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel2;
        private Steema.TeeChart.TChart TChart_时域波形;
        private Steema.TeeChart.Styles.FastLine fastLine1;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel3;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel1;
        private Common.UCSignalLamp.UCSignalLamp ucSignalLamp1;
        private System.Windows.Forms.TextBox txt服务器IP;
        private System.Windows.Forms.TextBox txt端口;
        private DevComponents.DotNetBar.Controls.Line line2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel4;
        private System.Windows.Forms.TextBox txt输出文本;
        private System.Windows.Forms.Label labelState;
        private System.Windows.Forms.TextBox txt存储路径;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label myVariable;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt时间;
        private System.Windows.Forms.TextBox txt增益倍数;
        private System.Windows.Forms.TextBox txt采样率;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblGPS;
        private System.Windows.Forms.Timer dataHandleTimer;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2;
    }
}

