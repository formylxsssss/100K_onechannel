using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LJS.Class
{
    public class userInfo
    {
        private string _UserNameLogin;
        public string UserNameLogin
        {
            get { return _UserNameLogin; }
            set { _UserNameLogin = value; }
        }
        private string _UserID;
        public string UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        private string _UserName;
        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        private string _roleId;
        public string RoleId
        {
            get { return _roleId; }
            set { _roleId = value; }
        }
        private string _roleName;
        public string RoleName
        {
            get { return _roleName; }
            set { _roleName = value; }
        }

    }
}
