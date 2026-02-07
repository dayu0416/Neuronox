using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using Newtonsoft.Json;
using System.Web.Mvc;
using Neuronox.Models;
using Neuronox.ViewModel;


namespace Neuronox.Controllers
{

    [MyAuthorize]
    public class UserController : Controller
    {
        private CMSEntities db = new CMSEntities();



        // GET: User
        public ActionResult List()
        {


            ViewBag.RoleList = new SelectList(db.Role.Where(m => m.RoleID > 2), "RoleID", "Name");
            return View();
        }

        public ActionResult DataTables_List()
        {
            var data4DT = (
                          from U in db.User
                          where U.UserID > 0
                          select new
                          {
                              U.UserID,
                              U.AccountID,
                              U.UserName,
                              U.LastLoginDT,
                              U.LastLoginIP,
                              RoleIDList = db.UserRole.Where(m => m.UserID == U.UserID).Select(m => m.RoleID)


                          }).AsEnumerable().Select((d, index) => new
                          {
                              SN = (index + 1),
                              ID = d.UserID,
                              d.UserID,
                              d.AccountID,
                              Password = "***",
                              d.UserName,
                              LastLoginDT = string.Format("{0:yyyy-MM-dd HH:mm:ss}", d.LastLoginDT),
                              d.LastLoginIP,
                              d.RoleIDList,
                              RoleNameList = db.Role.Where(r => d.RoleIDList.Contains(r.RoleID)).Select(m => m.Name)
                          });

            var returnObj = new
            {
                data = data4DT//分頁後的資料 
            };




            JsonSerializerSettings JSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return Content(JsonConvert.SerializeObject(returnObj, JSetting), "application/json");
        }

        [HttpPost]
        public ActionResult Ajax_Create([Bind(Exclude = "UserID")]User User)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            if (ModelState.IsValid == false)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "资料未填妥!";
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        SubmitStatus.ErrorHtmlMsg += "<div>" + error.ErrorMessage + "</div>";
                    }
                }
            }
            else
            {
                try
                {


                    //SHA256 sha256 = new SHA256CryptoServiceProvider();
                    //string resultSha256 = Convert.ToBase64String(sha256.ComputeHash(Encoding.Default.GetBytes(input.Text)));
                    //Response.Write("SHA256加密:  " + resultSha256);

                    User.CreateUserID = Convert.ToInt16(Session["UserID"]);
                    User.CreateIP = Helpers.Utilities.GetIP();
                    User.Password = Helpers.Utilities.SHA256(User.Password);
                    User.CreateDT = DateTime.Now;
                    db.User.Add(User);
                    db.SaveChanges();

                    UserRole userRole = new UserRole
                    {
                        RoleID = 101,     //預設角色
                        UserID = User.UserID
                    };
                    db.UserRole.Add(userRole);
                    db.SaveChanges();



                    SubmitStatus.IsSuccess = true;
                }
                catch (Exception e)
                {
                    SubmitStatus.IsSuccess = false;
                    SubmitStatus.ErrorMsg = "资料创建失败!";
                    throw;
                }
            }


            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Ajax_Edit([Bind(Include = "UserID,UserName,Password")] User User)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            if (ModelState.IsValid == false)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "资料未填妥!";
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        SubmitStatus.ErrorHtmlMsg += "<div>" + error.ErrorMessage + "</div>";
                    }
                }
            }
            else
            {
                try
                {

                    User.Password = Helpers.Utilities.SHA256(User.Password);

                    var dbUser = db.User.Find(User.UserID);
                    //dbUser.AccountID = User.AccountID;
                    dbUser.Password = User.Password;
                    //dbUser.UserName = User.UserName;

                    db.SaveChanges();


                    SubmitStatus.IsSuccess = true;
                }
                catch (Exception)
                {
                    SubmitStatus.IsSuccess = false;
                    SubmitStatus.ErrorMsg = "资料編修失败!";
                    throw;
                }
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult Ajax_Del(int ID = 0)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var query = db.UserRole.Where(x => x.UserID == ID);
                db.UserRole.RemoveRange(query);


                var User = db.User.Find(ID);
                db.User.Remove(User);



                db.SaveChanges();

                SubmitStatus.IsSuccess = true;
            }
            catch (Exception)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "资料刪除失败!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        public ActionResult Ajax_RoleEdit(int[] role, int UserID)
        {

            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {

                db.UserRole.RemoveRange(db.UserRole.Where(c => c.UserID == UserID));


                foreach (int _r in role)
                {
                    UserRole userRole = new UserRole
                    {
                        RoleID = _r,
                        UserID = UserID
                    };
                    db.UserRole.Add(userRole);
                    db.SaveChanges();
                }
                SubmitStatus.IsSuccess = true;
            }
            catch (Exception e)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "资料创建失败!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }


    }
}