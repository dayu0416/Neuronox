using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Neuronox.Models;

namespace Neuronox.Utilities
{

    public class Logs
    {
        //private TAIXUEContext db = new TAIXUEContext();

        public static string GetIP4Address()
        {
            string IP4Address = String.Empty;
            foreach (IPAddress IPA in Dns.GetHostAddresses(Dns.GetHostName()))
            {
                if (IPA.AddressFamily.ToString() == "InterNetwork")
                {
                    IP4Address = IPA.ToString();
                    break;
                }
            }
            return IP4Address;
        }


    }

    //public class EXECUTE
    //{
    //    public static object ExecuteContent(Func<object, object> func, dynamic arg, string TableName, string Action, int ID, string CName, string ControllerAction)
    //    {
    //        try
    //        {
    //            var result = func(arg);

    //            Utilities.Logs.Log(TableName, Action, ID, CName, ControllerAction);

    //            return result;
    //        }
    //        catch (Exception ex)
    //        {
    //            var GetType = func.GetType().ToString();
    //            var Meth = MethodBase.GetCurrentMethod().Name.ToString();
    //            return ex;
    //        }
    //    }
    //}
}
