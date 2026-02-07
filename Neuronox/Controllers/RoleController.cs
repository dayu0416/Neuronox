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
    public class RoleController : Controller
    {
        private CMSEntities db = new CMSEntities();


        // GET: Role
        public ActionResult List()
        {
            return View();
        }

        public ActionResult DataTables_List()
        {
            var today = DateTime.Now.Date;
            var data4DT = (
                          from R in db.Role
                          select new
                          {
                              R.RoleID,
                              R.Name,
                              R.IsForSystem,
                              R.CreateDT,
                              R.Remark
                              //Price = ugp != null ? ugp.Price : 0 //this is to handle nulls as even when Price is non-nullable prop it may come as null from SQL (result of Left Outer Join)
                          }).AsEnumerable().Select((d, index) => new
                          {
                              SN = (index + 1),
                              ID = d.RoleID,
                              d.RoleID,
                              d.Name,
                              d.IsForSystem,
                              d.Remark,
                              CreateDT = string.Format("{0:yyyy-MM-dd}", d.CreateDT),
                          });
            var returnObj =
            new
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
        public ActionResult Ajax_Create([Bind(Exclude = "RoleID")]Role Role)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            if (ModelState.IsValid == false)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料未填妥!";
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

                    db.Role.Add(Role);
                    db.SaveChanges();

                    SubmitStatus.IsSuccess = true;
                }
                catch (Exception e)
                {
                    SubmitStatus.IsSuccess = false;
                    SubmitStatus.ErrorMsg = "資料創建失敗!";
                    throw;
                }
            }


            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Ajax_Edit(Role Role)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            if (ModelState.IsValid == false)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料未填妥!";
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

                    db.Entry(Role).State = EntityState.Modified;
                    db.SaveChanges();

                    SubmitStatus.IsSuccess = true;
                }
                catch (Exception)
                {
                    SubmitStatus.IsSuccess = false;
                    SubmitStatus.ErrorMsg = "資料編修失敗!";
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

                var Role = db.Role.Find(ID);
                db.Role.Remove(Role);
                db.SaveChanges();

                SubmitStatus.IsSuccess = true;
            }
            catch (Exception)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料刪除失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }



    }
}