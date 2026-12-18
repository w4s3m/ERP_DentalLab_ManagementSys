using System;
using System.Security.Cryptography.X509Certificates;
using BusinessTier;

namespace clsCurrentUserLogin
{
    public static class clsCurrentUser
    {
        public static int UsID { get; private set; }

        public static string  userFullName { get; private set; }
         public static string UsName { get; private set; }
        public static string UsRole { get; private set; }
        public static bool IsAct { get; private set; }

        public static void SetCurrentUser(clsUser user)
        {
            UsID = user.UserID;
            userFullName = user.FullName;
            UsName = user.Username;
            UsRole = user.Role;
            IsAct = user.IsActive;  
        }


    }
}
