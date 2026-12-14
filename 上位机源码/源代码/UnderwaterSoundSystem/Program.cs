using DevComponents.DotNetBar;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using LJS.Class;

namespace LJS
{
    static class Program
    {
        public static bool isCloseApp = true;

        [STAThread]
        static void Main(string[] args)
        {
            if (args != null && args.Length >= 2 &&
                string.Equals(args[0], "--hardware-smoke-test", StringComparison.OrdinalIgnoreCase))
            {
                RunHardwareSmokeTest(args[1]);
                return;
            }
            if (args != null && args.Length >= 2 &&
                string.Equals(args[0], "--connection-self-test", StringComparison.OrdinalIgnoreCase))
            {
                RunConnectionSelfTest(args[1]);
                return;
            }

            string strPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            //获取当前进程的ID  
            int pId = Process.GetCurrentProcess().Id;
            bool isRun = false;
            foreach (Process p in Process.GetProcessesByName("水声采集"))
            {
                //取得当前程序的进程，进行比较  
                if (strPath.ToLower() == p.MainModule.FileName.ToLower())
                {
                    if (pId != p.Id)
                    {
                        isRun = true;
                        break;
                    }
                }
            }
            if (isRun == true)
            {
                MessageBox.Show("已经运行了一个程序了。");
                Application.Exit();
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            LocalizationKeys.LocalizeString += LocalizationKeys_LocalizeString;

            Display();
        }

        private static void RunHardwareSmokeTest(string outputPath)
        {
            const int targetBytes = 14430 * 12;
            object owner = new object();
            object dataLock = new object();
            MemoryStream received = new MemoryStream(targetBytes);
            DateTime started = DateTime.UtcNow;
            string status = "not connected";
            try
            {
                DeviceConnectionManager.Instance.SetDataReceiver(owner, delegate(byte[] data, int count)
                {
                    lock (dataLock)
                        received.Write(data, 0, count);
                });
                if (!DeviceConnectionManager.Instance.EnsureStarted(IPAddress.Parse("192.168.3.2"), 6000))
                    throw new InvalidOperationException("listener start failed");

                // Hardware diagnostics may deliberately reset/reflash the MCU
                // after the listener starts. Leave enough time for SD and W5500
                // initialization before declaring the device offline.
                DateTime deadline = DateTime.UtcNow.AddSeconds(120);
                while (!DeviceConnectionManager.Instance.IsConnected && DateTime.UtcNow < deadline)
                    Thread.Sleep(20);
                if (!DeviceConnectionManager.Instance.IsConnected)
                    throw new TimeoutException("device connect timeout");

                status = "connected " + DeviceConnectionManager.Instance.RemoteEndPoint +
                    " after " + (DateTime.UtcNow - started).TotalMilliseconds.ToString("F0") + " ms";
                DeviceConnectionManager.Instance.Send(new byte[] { 0x0F, 0x01, 0x01, 0, 0, 0, 0, 0, 0, 0xF0 });
                deadline = DateTime.UtcNow.AddSeconds(12);
                while (DateTime.UtcNow < deadline)
                {
                    lock (dataLock)
                    {
                        if (received.Length >= targetBytes)
                            break;
                    }
                    Thread.Sleep(20);
                }
            }
            catch (Exception ex)
            {
                status = status + "; " + ex.GetType().Name + ": " + ex.Message;
                Environment.ExitCode = 2;
            }
            finally
            {
                DeviceConnectionManager.Instance.ReleaseDataReceiver(owner);
                DeviceConnectionManager.Instance.Stop();
                byte[] bytes;
                lock (dataLock)
                    bytes = received.ToArray();
                File.WriteAllBytes(outputPath, bytes);
                File.WriteAllText(outputPath + ".txt", status + "; bytes=" + bytes.Length);
                received.Dispose();
            }
        }

        private static void RunConnectionSelfTest(string outputPath)
        {
            object owner = new object();
            int receivedBytes = 0;
            TcpClient first = null;
            TcpClient second = null;
            try
            {
                DeviceConnectionManager.Instance.SetDataReceiver(owner, delegate(byte[] data, int count)
                {
                    Interlocked.Add(ref receivedBytes, count);
                });
                if (!DeviceConnectionManager.Instance.EnsureStarted(IPAddress.Loopback, 36123))
                    throw new InvalidOperationException("listener start failed");

                first = new TcpClient();
                first.Connect(IPAddress.Loopback, 36123);
                WaitForRemotePort(((IPEndPoint)first.Client.LocalEndPoint).Port, 2000);

                second = new TcpClient();
                second.Connect(IPAddress.Loopback, 36123);
                WaitForRemotePort(((IPEndPoint)second.Client.LocalEndPoint).Port, 2000);

                if (!DeviceConnectionManager.Instance.Send(new byte[] { 0xA5 }))
                    throw new InvalidOperationException("manager send failed");
                second.ReceiveTimeout = 2000;
                if (second.GetStream().ReadByte() != 0xA5)
                    throw new InvalidDataException("replacement client did not receive data");

                second.GetStream().Write(new byte[] { 0x11, 0x22, 0x33 }, 0, 3);
                DateTime deadline = DateTime.UtcNow.AddSeconds(2);
                while (receivedBytes < 3 && DateTime.UtcNow < deadline)
                    Thread.Sleep(10);
                if (receivedBytes < 3)
                    throw new InvalidDataException("replacement client data was not dispatched");

                // A final history record can contain 0x0F in its timestamp
                // (hour 15).  It is raw data, not an incomplete STA frame, and
                // must be dispatched even when no later TCP packet arrives.
                byte[] historyTail = new byte[17];
                historyTail[0] = 0x0F;
                historyTail[5] = 0x00;
                second.GetStream().Write(historyTail, 0, historyTail.Length);
                deadline = DateTime.UtcNow.AddSeconds(2);
                while (receivedBytes < 20 && DateTime.UtcNow < deadline)
                    Thread.Sleep(10);
                if (receivedBytes < 20)
                    throw new InvalidDataException("history tail beginning with 0x0F was retained");

                File.WriteAllText(outputPath, "PASS replacement accepted; received=" + receivedBytes);
            }
            catch (Exception ex)
            {
                Environment.ExitCode = 3;
                File.WriteAllText(outputPath, "FAIL " + ex.GetType().Name + ": " + ex.Message);
            }
            finally
            {
                try { if (first != null) first.Close(); } catch { }
                try { if (second != null) second.Close(); } catch { }
                DeviceConnectionManager.Instance.ReleaseDataReceiver(owner);
                DeviceConnectionManager.Instance.Stop();
            }
        }

        private static void WaitForRemotePort(int port, int timeoutMilliseconds)
        {
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(timeoutMilliseconds);
            string suffix = ":" + port;
            while (DateTime.UtcNow < deadline)
            {
                if (DeviceConnectionManager.Instance.IsConnected &&
                    DeviceConnectionManager.Instance.RemoteEndPoint.EndsWith(suffix, StringComparison.Ordinal))
                    return;
                Thread.Sleep(10);
            }
            throw new TimeoutException("client was not installed: " + port);
        }

        static void Display()
        {
            try
            {
                isCloseApp = true;

                Mains.MainConsole main = new Mains.MainConsole();
                if (main.IsLogin())
                {
                    if (main.ShowForm != null)
                    {
                        Application.Run(new Mains.MainStart());
                        main = null;
                    }
                    if (!isCloseApp)
                    {
                        Display();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// donetbar控件汉化
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        static void LocalizationKeys_LocalizeString(object sender, LocalizeEventArgs e)
        {
            #region .MessageBox

            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.MessageBoxCancelButton)
            {
                e.LocalizedValue = "取消";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.MessageBoxNoButton)
            {
                e.LocalizedValue = "否";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.MessageBoxOkButton)
            {
                e.LocalizedValue = "确定";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.MessageBoxYesButton)
            {
                e.LocalizedValue = "是";
                e.Handled = true;
            }
            #endregion

            #region .MonthCalendar

            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.MonthCalendarClearButtonText)
            {
                e.LocalizedValue = "清除";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.MonthCalendarTodayButtonText)
            {
                e.LocalizedValue = "今天";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.TimeSelectorHourLabel)
            {
                e.LocalizedValue = "时";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.TimeSelectorMinuteLabel)
            {
                e.LocalizedValue = "分";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.TimeSelectorClearButton)
            {
                e.LocalizedValue = "清除";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.TimeSelectorOkButton)
            {
                e.LocalizedValue = "确定";
                e.Handled = true;
            }
            #endregion

            #region .SuperGrid

            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridFilterShowNotNull)
            {
                e.LocalizedValue = "(非空)";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridFilterShowNull)
            {
                e.LocalizedValue = "(空)";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridFilterCustom)
            {
                e.LocalizedValue = "(自定义)";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridFilterClear)
            {
                e.LocalizedValue = "清空";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridFilterReset)
            {
                e.LocalizedValue = "重置";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridFilterCancel)
            {
                e.LocalizedValue = "取消";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridFilterApply)
            {
                e.LocalizedValue = "应用";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridFilterOk)
            {
                e.LocalizedValue = "确定";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridNewFilter)
            {
                e.LocalizedValue = "增加";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.SuperGridDeleteFilter)
            {
                e.LocalizedValue = "删除";
                e.Handled = true;
            }
            #endregion

            #region .NavBar

            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarShowMoreButtons)
            {
                e.LocalizedValue = "向上增加";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarShowFewerButtons)
            {
                e.LocalizedValue = "向下增加";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarDialogMoveUp)
            {
                e.LocalizedValue = "上移";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarDialogMoveDown)
            {
                e.LocalizedValue = "下移";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarDialogReset)
            {
                e.LocalizedValue = "重置";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarDialogOK)
            {
                e.LocalizedValue = "确定";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarDialogCancel)
            {
                e.LocalizedValue = "取消";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarDialogTitle)
            {
                e.LocalizedValue = "更多设置";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarDialogListLabel)
            {
                e.LocalizedValue = "菜单列表";
                e.Handled = true;
            }
            if (e.Key == DevComponents.DotNetBar.LocalizationKeys.NavBarOptions)
            {
                e.LocalizedValue = "更多设置...";
                e.Handled = true;
            }
            #endregion
        }
    }
}
