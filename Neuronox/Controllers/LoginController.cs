using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using System.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;

using Newtonsoft.Json;
using Neuronox.Models;
using Neuronox.ViewModel;

namespace Neuronox.Controllers
{
    public class LoginController : Controller
    {
        private CMSEntities db = new CMSEntities();


        private String MD5code(String str)
        {
            System.Security.Cryptography.MD5CryptoServiceProvider md5Hasher = new System.Security.Cryptography.MD5CryptoServiceProvider();
            Byte[] data = md5Hasher.ComputeHash((new System.Text.ASCIIEncoding()).GetBytes(str));
            System.Text.StringBuilder sBuilder = new System.Text.StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }



        // GET
        [HttpGet]
        public ActionResult Index()
        {

            if (Session["AccountID"] != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View();
        }



        [HttpPost]
        public ActionResult Index(string accountID, string password)
        {
            LoginSubmit _model = new LoginSubmit
            {
                Status = false
            };

            if (!(String.IsNullOrEmpty(accountID) || String.IsNullOrEmpty(password)))
            {

                string pwdMD5 = MD5code(password);
                string pwdSHA256 = Helpers.Utilities.SHA256(password);

                using (SqlConnection myConn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString))
                {
                    using (SqlCommand dataCommand = new SqlCommand("SP_Login", myConn))
                    {
                        dataCommand.CommandType = CommandType.StoredProcedure;
                        dataCommand.Parameters.Add("@AccountID", SqlDbType.NVarChar).Value = accountID;
                        dataCommand.Parameters.Add("@Password", SqlDbType.NVarChar).Value = pwdSHA256;
                        dataCommand.Parameters.Add("@IP", SqlDbType.NVarChar).Value = Neuronox.Helpers.Utilities.GetIP();

                        myConn.Open();

                        SqlDataReader myDR = dataCommand.ExecuteReader();

                        while (myDR.Read())
                        {
                            Session["UserID"] = Convert.ToString(myDR["UserID"]);
                            Session["AccountID"] = Convert.ToString(myDR["AccountID"]);
                            Session["Name"] = Convert.ToString(myDR["UserName"]);
                            var _userid = Convert.ToInt16(myDR["UserID"]);



                            var RoleIDList = db.UserRole.Where(m => m.UserID == _userid).Select(m => m.RoleID).ToList();
                            var RoleNameList = db.Role.Where(r => RoleIDList.Contains(r.RoleID)).Select(m => m.Name).ToList();

                            Session["RoleIDList"] = RoleIDList;
                            Session["jsonRoleIDList"] = JsonConvert.SerializeObject(RoleIDList);
                            Session["RoleNameList"] = RoleNameList;
                            Session["jsonRoleNameList"] = JsonConvert.SerializeObject(RoleNameList);



                            _model.Status = true;
                        }
                        myDR.Close();
                    }
                }
            }

            return Json(_model, JsonRequestBehavior.DenyGet);
        }



    }
}