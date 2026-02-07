using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Neuronox.Models;

using Neuronox.ViewModel;
using Newtonsoft.Json;


namespace Neuronox.Controllers
{
    [MyAuthorize]
    public class BE_PartialHTMLController : Controller
    {
        private CMSEntities db = new CMSEntities();


        // GET: BE_PartialHTML

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_InitByNo_MID(PartialHTML formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            var partialHTML = db.PartialHTML.Where(m => m.No == formData.No && m.MenuID == formData.MenuID).FirstOrDefault();
            if (partialHTML == null)
            {

                PartialHTML _partialHTML = new PartialHTML
                {
                    No = formData.No,
                    MenuID = formData.MenuID,
                    HTML = formData.HTML.Trim(),
                    HTML_Init = formData.HTML.Trim()
                };

                db.PartialHTML.Add(_partialHTML);
                db.SaveChanges();

                SubmitStatus.IsSuccess = true;
                SubmitStatus.ErrorMsg = "資料初始化成功!";
            }
            else
            {
                SubmitStatus.IsSuccess = true;
                SubmitStatus.ErrorMsg = "已有資料，故不進行初始化!";
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Ajax_GetInitHTMLByNo_MID(PartialHTML formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            var partialHTML = db.PartialHTML.Where(m => m.No == formData.No && m.MenuID == formData.MenuID).FirstOrDefault();

            return Json(partialHTML.HTML_Init, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_UpdateByNo_MID(PartialHTML formData, string Lang)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            var partialHTML = db.PartialHTML.Where(m => m.No == formData.No && m.MenuID == formData.MenuID).FirstOrDefault();
            if (partialHTML == null)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "PartialHTML 中找不到對應的資料!";
            }
            else
            {
                if (Lang == "tw")
                {
                    partialHTML.HTML = formData.HTML;
                }
                else if (Lang == "en") {
                    partialHTML.HTML_en = formData.HTML;
                }


                db.Entry(partialHTML).State = EntityState.Modified;
                db.SaveChanges();
                
                SubmitStatus.IsSuccess = true;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }
    }
}