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
    public class BE_ClinicController : Controller
    {
        private CMSEntities db = new CMSEntities();

        // GET: CLINIC
        public ActionResult List()
        {
            return View();
        }
        public ActionResult DataTables_List()
        {

            var data4DT = (
                          from R in db.Clinic
                          select new
                          {
                              R.ClinicUID,
                              R.ClinicName,
                              Division = R.Division.ToString(),
                              R.Tel,
                              R.Location,
                              R.Address,
                              R.Link_Web,
                              IsCertified = R.IsCertified.ToString()
                          }).AsEnumerable().Select((d, index) => new
                          {
                              SN = (index + 1),
                              ID = d.ClinicUID,
                              d.ClinicUID,
                              d.ClinicName,
                              d.Division,
                              d.Tel,
                              d.Location,
                              d.Address,
                              d.Link_Web,
                              d.IsCertified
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
        public ActionResult Ajax_Create([Bind(Exclude = "ClinicUID")]Clinic Clinic)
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

                    db.Clinic.Add(Clinic);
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
        public ActionResult Ajax_Edit(Clinic Clinic)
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

                    db.Entry(Clinic).State = EntityState.Modified;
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

                var Clinic = db.Clinic.Find(ID);
                db.Clinic.Remove(Clinic);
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
