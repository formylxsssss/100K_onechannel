using DevComponents.DotNetBar.Charts;
using DevComponents.DotNetBar.Charts.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LJS.Class
{
    public class chartEmt
    {
        public bool isShowAll;
        public List<SeriesPoint> pointList;
        public Color color;
        public string name;
        public ChartAxisY axisY;
        public ChartSeries chartSeries;
        public void resetChartXy(ref ChartXy tChartXy)
        {
            createAxisY(tChartXy.ChartSeries.Count);
            createSeries();
            tChartXy.AxisX.Title.Text = "Time";
            tChartXy.AxisX.MajorGridLines.Visible = true;
            tChartXy.AxisX.AxisAlignment = AxisAlignment.Near;
            tChartXy.AxisX.AxisFarMargin = -1;
            tChartXy.AxisX.AxisMargins = -1;
            tChartXy.AxisX.AxisNearMargin = -1;
            tChartXy.AxisX.MajorGridLines.GridLinesVisualStyle.LineColor = System.Drawing.Color.DarkGreen;
            tChartXy.AxisX.MajorTickmarks.Visible = true;
            tChartXy.AxisX.MinorGridLines.Visible = false;
            tChartXy.AxisX.MinorGridLines.GridLinesVisualStyle.LineColor = System.Drawing.Color.MidnightBlue;
            tChartXy.AxisX.MinorTickmarks.Visible = true;
            tChartXy.AxisX.MinValue = 0;
            tChartXy.AncillaryAxesY.Add(this.axisY);
            tChartXy.ChartSeries.Add(this.chartSeries);
        }
        public chartEmt(string tName, Color tColor, bool tIsShow, ref ChartXy tChartXy)
        {
            this.name = tName;
            this.color = tColor;
            this.isShowAll = tIsShow;
            this.pointList = new List<SeriesPoint>();
            resetChartXy(ref tChartXy);


        }
        void createSeries()
        {
            this.chartSeries = new ChartSeries();
            this.chartSeries.ChartLineDisplayMode = ChartLineDisplayMode.DisplaySpline;
            this.chartSeries.CrosshairHighlightPoints = Tbool.True;
            this.chartSeries.ChartSeriesVisualStyle.SplineStyle.LineColor = this.color;
            this.chartSeries.ChartSeriesVisualStyle.SplineStyle.LineWidth = 2;
            this.chartSeries.EmptyValues = null;
            this.chartSeries.Name = this.name;
            this.chartSeries.AxisY = this.axisY;
            this.chartSeries.SeriesType = SeriesType.Line;
            this.chartSeries.SeriesPoints.AddRange(pointList);

        }
        void createAxisY(int count)
        {
            axisY = new ChartAxisY();
            axisY.Name = this.name;
            axisY.Title.Name = null;
            axisY.Title.Text = name;
            axisY.Title.ChartTitleVisualStyle.TextColor = this.color;
            axisY.MajorTickmarks.ChartTickmarkVisualStyle.TickmarkColor = this.color;
            axisY.MinorTickmarks.ChartTickmarkVisualStyle.TickmarkColor = this.color;
            axisY.ChartAxisVisualStyle.AxisColor = this.color;
            axisY.MajorTickmarks.LabelVisualStyle.TextColor = this.color;
            axisY.MajorGridLines.GridLinesVisualStyle.LineColor = System.Drawing.Color.DarkGreen;
            if (count == 0)
            {
                axisY.MajorGridLines.Visible = true;
                axisY.MinorGridLines.Visible = false;
            }
            else
            {
                axisY.MajorGridLines.Visible = false;
                axisY.MinorGridLines.Visible = false;
            }
        }
    }
}
