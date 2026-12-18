using System;
using System.Configuration;


namespace DataTier
{
     public class clsConnectionstring
     {
        public static string Connection = ConfigurationManager.AppSettings["ReleaseConnectionString"]?? string.Empty;
     }
}
