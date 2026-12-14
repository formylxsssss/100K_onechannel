using Common;
using DevComponents.AdvTree;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LJS.Class;

namespace LJS.Mains
{
    public partial class Form_Main : Office2007Form
    {
        private DataTable _dtTree = new DataTable();
        private ResourceManager _rm = new ResourceManager("LJS.Properties.Resources", typeof(LJS.Properties.Resources).Assembly);
        private Control dragSurface;
        private Point dragStart;
        private Point dragOffset;

        public Form_Main()
        {
            InitializeComponent();
            EnableWindowDrag(panel_Main);
            EnableWindowDrag(lbl_Title);
            EnableWindowDrag(labelX1);
            tab_Main.Tabs.Remove(tab_desk);
            tab_Main.Controls.Remove(superTabControlPanel1);
            tab_Main.SelectedTabChanging += (sender, args) =>
            {
                if (PageOperationInProgress()) args.Cancel = true;
            };
        }

        private void LoadTreeView()
        {
            string sqltext = @"SELECT t.treeId,
                                       t.treeForm,
                                       t.treeText,
                                       t.treeParentId ,
                                       t.showType ,
                                       t.treeInActive,
                                       t.Remark ,
                                       '' as tree_icon
                               FROM xhx_BS_Role_Tree rm
                               LEFT JOIN xhx_BS_Tree t ON rm.treeId = t.treeId
                               WHERE t.treeInActive = 1 and rm.RoleId = '" + GlobalClass.userInfo.RoleId + @"'
                               ORDER BY CASE RTRIM(t.treeForm)
                                   WHEN 'Business.Form_GatherList' THEN 1
                                   WHEN 'Business.Form_Settings2' THEN 2
                                   WHEN 'Business.Form_DataViewing' THEN 3
                                   WHEN 'Reports.Form_ReportDataList' THEN 4
                                   ELSE 0 END, treeRootOrder";

            _dtTree = SqlHelper.ExecuteDataset(GlobalClass.sqlConn, CommandType.Text, sqltext).Tables[0];
            foreach (DataRow row in _dtTree.Rows.Cast<DataRow>().ToArray())
            {
                switch (row["treeForm"].ToString().Trim())
                {
                    case "Business.Form_Settings1":
                    case "Business.Form_Settings3":
                        _dtTree.Rows.Remove(row);
                        break;
                    case "Business.Form_GatherList":
                        row["treeText"] = "在线采集";
                        break;
                    case "Business.Form_Settings2":
                        row["treeText"] = "自存储采集";
                        break;
                    case "Business.Form_DataViewing":
                        row["treeText"] = "数据读取与查询";
                        break;
                }
            }

            DataView dv = _dtTree.DefaultView;
            dv.RowFilter = "treeParentId='00'";

            int navbarheight = 38;
            int navbarcount = 0;

            foreach (DataRowView dr in dv)
            {
                navbarcount++;
                if (navbarcount == 1)
                    navbarheight = 71;
                else
                    navbarheight = navbarheight + 49;

                string strTreeId = dr["treeId"].ToString();
                string strModuleName = dr["treeText"].ToString();
                string strImageName = dr["tree_icon"].ToString();

                CreateMenuNav(strTreeId, strModuleName, strImageName);
            }

            this.navPlan_Main.NavigationBarHeight = navbarheight;
            this.navPlan_Main.Refresh();
        }

        private void CreateMenuNav(string treeId, string moduleName, string imageName)
        {
            Image image = (Image)(_rm.GetObject("_" + imageName));
            if (image == null)
                image = Properties.Resources._20_默认_黑;

            ButtonItem btnItem = new ButtonItem();
            btnItem.Image = image;
            btnItem.ImageFixedSize = new Size(20, 20);
            btnItem.Name = "buttonItem" + treeId;
            btnItem.OptionGroup = "navBar";
            btnItem.Text = " [ " + moduleName + " ]";
            btnItem.Tooltip = " [ " + moduleName + " ] ";
            btnItem.Cursor = Cursors.Hand;

            NavigationPanePanel panels = new NavigationPanePanel();
            panels.ColorSchemeStyle = eDotNetBarStyle.StyleManagerControlled;
            panels.Dock = DockStyle.Fill;
            panels.Name = "navPanel" + treeId;
            panels.ParentItem = btnItem;
            panels.Text = moduleName;
            panels.Controls.Add(CreateTree(treeId));

            this.navPlan_Main.Controls.Add(panels);
            this.navPlan_Main.Items.AddRange(new BaseItem[] { btnItem });

            if (this.navPlan_Main.Items.Count == 1)
                btnItem.Checked = true;
        }

        private AdvTree CreateTree(string treeId)
        {
            DataView dv = _dtTree.DefaultView;
            dv.RowFilter = "treeParentId=" + treeId;

            NodeConnector nodeConnector = new NodeConnector();
            nodeConnector.LineColor = SystemColors.ControlText;

            ElementStyle elementStyle = new ElementStyle();
            elementStyle.Class = "";
            elementStyle.CornerType = eCornerType.Square;
            elementStyle.Name = "elementStyle" + treeId;
            elementStyle.TextColor = SystemColors.ControlText;

            AdvTree tree = new AdvTree();
            tree.AllowDrop = false;
            tree.BackColor = SystemColors.Window;
            tree.BackgroundStyle.Class = "TreeBorderKey";
            tree.BackgroundStyle.CornerType = eCornerType.Square;
            tree.Name = "tree" + treeId;
            tree.NodesConnector = nodeConnector;
            tree.NodeStyle = elementStyle;
            tree.ExpandButtonType = eExpandButtonType.Triangle;
            tree.PathSeparator = ";";
            tree.Dock = DockStyle.Fill;
            tree.Styles.Add(elementStyle);
            tree.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Regular, GraphicsUnit.Point, ((byte)(134)));
            tree.Cursor = Cursors.Hand;
            tree.BackgroundStyle.PaddingTop = 10;
            tree.NodeSpacing = 10;
            tree.ExpandWidth = 20;
            tree.NodeClick += Tree_NodeClick;

            AddChileNodes(tree.Nodes, treeId);
            return tree;
        }

        private void AddChileNodes(NodeCollection tncol, string id)
        {
            DataView dv = _dtTree.DefaultView;
            dv.RowFilter = "[treeParentId]=" + id + "";

            foreach (DataRowView row in dv)
            {
                string treeImage = row["tree_icon"].ToString();
                Image image = (Image)(_rm.GetObject("_" + treeImage));
                if (image == null)
                    image = Properties.Resources._20_默认_黑;

                Node node = new Node();
                node.Image = image;
                node.Name = row["treeId"].ToString();
                node.Text = row["treeText"].ToString();

                tncol.Add(node);
                AddChileNodes(node.Nodes, row["treeId"].ToString());
            }
        }

        public void AddFormToTab(Form form, string formPath, string tabText)
        {
            SuperTabItem tabPag = new SuperTabItem();
            SuperTabControlPanel tabPanel = new SuperTabControlPanel();
            tabPag.AttachedControl = tabPanel;
            tabPag.Text = tabText;
            tabPag.Name = formPath + "_" + tabText;
            tabPanel.Name = "tabPanel_" + tabPag.Name;
            tabPanel.Dock = DockStyle.Fill;
            tabPanel.TabItem = tabPag;

            if (!tab_Main.Tabs.Contains(tabPag.Name))
            {
                this.tab_Main.Controls.Add(tabPanel);
                this.tab_Main.Tabs.Add(tabPag);
                form.Owner = this;
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
                tabPanel.Controls.Add(form);
                if (form is LJS.Business.Form_GatherList livePage) livePage.AttachWindowDrag(this);
                form.Show();
            }
            else
            {
                // The menu creates a form before checking whether its tab already
                // exists. Dispose that unused instance so repeated clicks do not
                // retain duplicate controls or event handlers.
                form.Dispose();
            }
            this.tab_Main.SelectedTab = (SuperTabItem)this.tab_Main.Tabs[tabPag.Name];
        }

        public bool CloseHostedForm(Form form)
        {
            if (form == null) return false;

            for (int i = 0; i < tab_Main.Tabs.Count; i++)
            {
                SuperTabItem tab = tab_Main.Tabs[i] as SuperTabItem;
                SuperTabControlPanel panel = tab == null
                    ? null
                    : tab.AttachedControl as SuperTabControlPanel;
                if (panel == null || !panel.Controls.Contains(form))
                    continue;

                panel.Controls.Remove(form);
                tab_Main.Tabs.Remove(tab);
                tab_Main.Controls.Remove(panel);
                form.Close();
                form.Dispose();
                panel.Dispose();
                tab.Dispose();
                return true;
            }
            return false;
        }

        private void Tree_NodeClick(object sender, TreeNodeMouseEventArgs e)
        {
            if (PageOperationInProgress())
                return;
            DataRow[] dr = _dtTree.Select("treeId = '" + e.Node.Name + "'", "");
            if (dr.Length == 0) return;
            string strForm = dr[0]["treeForm"].ToString().Trim();
            string strShowType = dr[0]["showType"].ToString();

            if (string.IsNullOrEmpty(strForm))
                return;

            int showType = int.Parse(strShowType);

            try
            {
                if (strForm == "Business.Form_GatherList")
                {
                    showType = 0;
                }
                else if (strForm == "Business.Form_DataViewing")
                {
                    strForm = "Business.Form_TimeHistory";
                    showType = 0;
                }
                else if (strForm == "Business.Form_Settings2")
                {
                    strForm = "Business.Form_StorageSettings";
                    showType = 0;
                }
                strForm = "LJS." + strForm;
                string tabName = strForm + "_" + e.Node.Text;
                if (showType == 0 && tab_Main.Tabs.Contains(tabName))
                {
                    tab_Main.SelectedTab = (SuperTabItem)tab_Main.Tabs[tabName];
                    return;
                }
                Type type = Type.GetType(strForm);
                if (type != null)
                {
                    Form baseFrm = (Form)Activator.CreateInstance(type);
                    baseFrm.Dock = DockStyle.Fill;

                    if (showType == 0)
                    {
                        AddFormToTab(baseFrm, strForm, e.Node.Text);
                    }
                    if (showType == 1)
                    {
                        baseFrm.ShowInTaskbar = false;
                        baseFrm.ShowIcon = false;
                        baseFrm.StartPosition = FormStartPosition.CenterScreen;
                        baseFrm.ShowDialog();
                        baseFrm.Dispose();
                    }
                }
                else
                {
                    MessageBox.Show("加载窗体失败，请重新打开.");
                }
            }
            catch { }
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            try
            {
                StartDeviceConnection();
                LoadTreeView();
            }
            catch { }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tab_Main_TabItemClose(object sender, SuperTabStripTabItemCloseEventArgs e)
        {
            var closingPanel = (e.Tab as SuperTabItem)?.AttachedControl as SuperTabControlPanel;
            if (closingPanel != null &&
                (closingPanel.Controls.OfType<LJS.Business.Form_GatherList>().Any(page => page.IsSavingSettings) ||
                 closingPanel.Controls.OfType<LJS.Business.Form_StorageSettings>().Any(page => page.IsBusy)))
            {
                e.Cancel = true;
                return;
            }
            if (closingPanel != null && closingPanel.Controls.OfType<LJS.Business.Form_TimeHistory>().Any(page => page.IsBusy))
            {
                e.Cancel = true;
                MessageBox.Show("请先点击数据读取页的“取消操作”，等待当前操作结束。");
                return;
            }
            if (e.Tab.Text.Contains("首页"))
            {
                e.Cancel = true;
            }
            else
            {
                try
                {
                    if (MessageBoxEx.Show("您要关闭 [" + e.Tab.Text + "] 吗?", "提示", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                    {
                        e.Cancel = true;
                        return;
                    }

                    SuperTabItem closingTab = e.Tab as SuperTabItem;
                    SuperTabControlPanel panel = closingTab == null
                        ? null
                        : closingTab.AttachedControl as SuperTabControlPanel;
                    if (panel != null)
                    {
                        Form[] hostedForms = panel.Controls.OfType<Form>().ToArray();
                        foreach (Form hostedForm in hostedForms)
                        {
                            hostedForm.Close();
                            hostedForm.Dispose();
                        }
                    }
                }
                catch { }
            }
        }

        private bool PageOperationInProgress()
        {
            return tab_Main.Controls.OfType<SuperTabControlPanel>().Any(panel =>
                panel.Controls.OfType<LJS.Business.Form_TimeHistory>().Any(page => page.IsBusy) ||
                panel.Controls.OfType<LJS.Business.Form_StorageSettings>().Any(page => page.IsBusy) ||
                panel.Controls.OfType<LJS.Business.Form_GatherList>().Any(page => page.IsSavingSettings));
        }

        private void StartDeviceConnection()
        {
            try
            {
                string sql = "SELECT ip, port FROM bs_settings1";
                DataTable table = SqlHelper.ExecuteDataset(
                    GlobalClass.sqlConn,
                    CommandType.Text,
                    sql).Tables[0];
                IPAddress address;
                int port;
                if (table.Rows.Count == 1 &&
                    IPAddress.TryParse(table.Rows[0]["ip"].ToString(), out address) &&
                    int.TryParse(table.Rows[0]["port"].ToString(), out port))
                {
                    DeviceConnectionManager.Instance.EnsureStarted(address, port);
                }
            }
            catch
            {
                // Individual pages display connection errors; the main UI must still open.
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel) return;
            foreach (var panel in tab_Main.Controls.OfType<SuperTabControlPanel>())
                foreach (var page in panel.Controls.OfType<LJS.Business.Form_GatherList>())
                    page.FinishLiveCapture();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DeviceConnectionManager.Instance.Stop();
            base.OnFormClosed(e);
        }

        private void btn_loginRest_Click(object sender, EventArgs e)
        {
            if (MessageBoxEx.Show("确定要重新登录系统吗?", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                Program.isCloseApp = false;
                this.Close();
            }
        }

        private void btn_max_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.btn_max.Image = Properties.Resources._16_最大化01_白;
                this.WindowState = FormWindowState.Normal;
                this.btn_max.Tooltip = "最大化";
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
            }
            else
            {
                this.btn_max.Image = Properties.Resources._14_最大化_白;
                this.MaximumSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
                this.WindowState = FormWindowState.Maximized;
                this.btn_max.Tooltip = "向下还原";
                this.FormBorderStyle = FormBorderStyle.None;
            }
            this.Invalidate();
        }

        private void btn_min_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        internal void EnableWindowDrag(Control surface)
        {
            surface.MouseDown += BeginWindowDrag;
            surface.MouseMove += MoveWindow;
            surface.MouseUp += EndWindowDrag;
            surface.MouseCaptureChanged += (sender, args) =>
            {
                if (dragSurface == surface && !surface.Capture)
                    dragSurface = null;
            };
        }

        private void BeginWindowDrag(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            dragSurface = (Control)sender;
            dragStart = dragSurface.PointToScreen(e.Location);
            dragOffset = new Point(dragStart.X - Left, dragStart.Y - Top);
            dragSurface.Capture = true;
        }

        private void MoveWindow(object sender, MouseEventArgs e)
        {
            if (dragSurface != sender || e.Button != MouseButtons.Left) return;
            Point cursor = dragSurface.PointToScreen(e.Location);
            if (WindowState == FormWindowState.Maximized)
            {
                Size threshold = SystemInformation.DragSize;
                if (Math.Abs(cursor.X - dragStart.X) < threshold.Width / 2 &&
                    Math.Abs(cursor.Y - dragStart.Y) < threshold.Height / 2)
                    return;

                Control surface = dragSurface;
                double horizontalFraction = (double)dragOffset.X / Width;
                btn_max_Click(btn_max, EventArgs.Empty);
                dragOffset.X = (int)(Width * horizontalFraction);
                dragSurface = surface;
                surface.Capture = true;
            }
            Location = new Point(cursor.X - dragOffset.X, cursor.Y - dragOffset.Y);
        }

        private void EndWindowDrag(object sender, MouseEventArgs e)
        {
            if (dragSurface != sender || e.Button != MouseButtons.Left) return;
            Control surface = dragSurface;
            dragSurface = null;
            surface.Capture = false;
        }

        private void Form_Main_SizeChanged(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.btn_max.Image = Properties.Resources._14_最大化_白;
                this.MaximumSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
                this.WindowState = FormWindowState.Maximized;
                this.btn_max.Tooltip = "向下还原";
                this.FormBorderStyle = FormBorderStyle.None;
            }
        }
    }
}
