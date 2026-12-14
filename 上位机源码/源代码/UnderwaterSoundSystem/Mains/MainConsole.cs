using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LJS.Mains
{
    public class MainConsole
    {
        private System.Windows.Forms.Form _showForm;
        /// <summary>
        /// 获取要显示的窗体
        /// </summary>
        public System.Windows.Forms.Form ShowForm
        {
            get { return _showForm; }
        }

        /// <summary>
        /// 判断是否已登陆
        /// </summary>
        /// <returns></returns>
        public bool IsLogin()
        {
            Login.Login login = new Login.Login();
            if (login.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                _showForm = new Form_Main();
                return true;
            }
            else
                return false;
        }
    }
}
