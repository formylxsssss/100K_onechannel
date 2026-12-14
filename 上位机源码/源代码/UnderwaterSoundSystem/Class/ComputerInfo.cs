using System;
using System.Collections.Generic;
using System.Text;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Management;

namespace LJS.Class
{
    public static class ComputerInfo
    {
        public static string GetMac()
        {
            string mac = "";
            try
            {
                bool isGetMac = false;
                NetworkInterface[] fNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
                foreach (NetworkInterface adapter in fNetworkInterfaces)
                {
                    if (!isGetMac)
                    {
                        if (adapter.GetPhysicalAddress().ToString() != "")
                        {
                            mac = adapter.GetPhysicalAddress().ToString();
                            for (int i = mac.Length - 2; i > 0; i -= 2)
                                mac = mac.Insert(i, "-");
                            isGetMac = true;
                            break;
                        }
                    }
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
            return mac;
        }

        public static string GetIPAddress()
        {
            string ip = "";
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapterConfiguration");
                foreach (ManagementObject mo in searcher.Get())
                {
                    if (mo["IPEnabled"].ToString().Equals("True"))
                    {
                        try
                        {
                            String[] IPAddress = (String[])mo["IPAddress"];
                            foreach (String str in IPAddress)
                            {
                                ip = str;
                                break;
                            }
                            break;
                        }
                        catch { }
                    }
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
            return ip;
        }

        public static string GetSystem()
        {
            string system = "";
            try
            {
                RegistryKey rk = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Windows NT\\CurrentVersion");
                system = rk.GetValue("ProductName").ToString();
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
            return system;
        }

        public static string GetJQXH()
        {
            string strZZS = "";
            try
            {
                ManagementClass mc = new ManagementClass("Win32_BIOS");
                ManagementObjectCollection moc = mc.GetInstances();
                if (moc.Count != 0)
                {
                    foreach (ManagementObject mo in mc.GetInstances())
                    {
                        strZZS = mo["Version"].ToString();
                    }
                }
            }
            catch
            {
                MessageBox.Show("获取机器型号失败.");
            }
            return strZZS;
        }
    }
}
