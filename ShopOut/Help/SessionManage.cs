using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ShopOut.Help
{
    public static class SessionManager
    {
        public static int UserID { get; private set; }
        public static string Login { get; private set; }
        public static string FullName { get; private set; }
        public static string Role { get; private set; }

        public static bool IsLoggedIn
        {
            get { return UserID > 0; }
        }

        public static void LoginUser(
            int userID,
            string login,
            string fullName,
            string role)
        {
            UserID = userID;
            Login = login;
            FullName = fullName;
            Role = role;
        }

        public static void Logout()
        {
            UserID = 0;
            Login = null;
            FullName = null;
            Role = null;
        }
    }
}
