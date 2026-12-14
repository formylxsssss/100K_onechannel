using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace LJS.Class
{
    public static class GlobalClass
    {
        public static string GetConfigValue(string key)
        {
            string strValue = ConfigurationManager.AppSettings[key];
            return strValue;
        }
        public static userInfo userInfo = new userInfo();
        public static string ExeConfigPath = System.Windows.Forms.Application.StartupPath + @"\GatherSystem.exe.config";
        public static string sqlConn = ConfigurationSettings.AppSettings["ConnectionString"];
        public static string key = "";

        public static bool UpdateAppConfig(string appKey, string appValue, string configPath)
        {
            try
            {
                XmlDocument xmldoc = new XmlDocument();
                xmldoc.Load(configPath);
                XmlNode xmlnode = xmldoc.SelectSingleNode("//appSettings");
                XmlElement xmlele = (XmlElement)xmlnode.SelectSingleNode("//add[@key='" + appKey + "']");
                if (xmlele != null)
                {
                    xmlele.SetAttribute("value", appValue);
                }
                else
                {
                    XmlElement xele = xmldoc.CreateElement("add");
                    xele.SetAttribute("key", appKey);
                    xele.SetAttribute("value", appValue);
                    xmlnode.AppendChild(xele);
                }
                xmldoc.Save(configPath);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public static string ReadAppConfig(string appKey, string configPath)
        {
            string strValue = "";
            XmlDocument xmldoc = new XmlDocument();
            xmldoc.Load(configPath);
            XmlNode xmlnode = xmldoc.SelectSingleNode("//appSettings");
            XmlElement xmlele = (XmlElement)xmlnode.SelectSingleNode("//add[@key='" + appKey + "']");
            if (xmlele != null)
                strValue = xmlele.GetAttribute("value");

            return strValue;
        }
        public static void FindControl(Control.ControlCollection controls, string controlName, string attribute, string values)
        {
            foreach (Control ctemp in controls)
            {
                if (ctemp.Name == controlName)
                {
                    switch (attribute)
                    {
                        case "Enabled":
                            ctemp.Enabled = Convert.ToBoolean(values);
                            ctemp.Tag = values;
                            return;
                        case "ReadOnly":
                            System.Windows.Forms.TextBox txt = ctemp as System.Windows.Forms.TextBox;
                            txt.ReadOnly = Convert.ToBoolean(values);
                            txt.Tag = values;
                            return;
                        case "Visible":
                            ctemp.Visible = Convert.ToBoolean(values);
                            ctemp.Tag = values;
                            return;
                        default:
                            return;
                    }
                }
                else if (ctemp.Name.Contains("MenuBar_"))
                {
                    for (int i = 0; i < ((DevComponents.DotNetBar.Bar)ctemp).Items.Count; i++)
                    {
                        if (((DevComponents.DotNetBar.Bar)ctemp).Items[i].Name == controlName) 
                        {
                            switch (attribute)
                            {
                                case "Enabled":
                                    ((DevComponents.DotNetBar.Bar)ctemp).Items[i].Enabled = Convert.ToBoolean(values);
                                    ((DevComponents.DotNetBar.Bar)ctemp).Items[i].Tag = values;
                                    return;
                                case "Visible":
                                    ((DevComponents.DotNetBar.Bar)ctemp).Items[i].Visible = Convert.ToBoolean(values);
                                    ((DevComponents.DotNetBar.Bar)ctemp).Items[i].Tag = values;
                                    return;
                                default:
                                    return;
                            }
                        }
                        if ("lbl_" + ((DevComponents.DotNetBar.Bar)ctemp).Items[i].Name == controlName)
                        {
                            switch (attribute)
                            {
                                case "Enabled":
                                    ((DevComponents.DotNetBar.Bar)ctemp).Items[i].Enabled = Convert.ToBoolean(values);
                                    ((DevComponents.DotNetBar.Bar)ctemp).Items[i].Tag = values;
                                    return;
                                case "Visible":
                                    ((DevComponents.DotNetBar.Bar)ctemp).Items[i].Visible = Convert.ToBoolean(values);
                                    ((DevComponents.DotNetBar.Bar)ctemp).Items[i].Tag = values;
                                    return;
                                default:
                                    return;
                            }
                        }
                    }
                }
                else if (ctemp.Controls.Count > 0)
                {
                    FindControl(ctemp.Controls, controlName, attribute, values);
                }
            }
        }
    }
}
