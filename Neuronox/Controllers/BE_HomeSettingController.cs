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
    public class BE_HomeSettingController : Controller
    {
        private CMSEntities db = new CMSEntities();


        public ActionResult SEO()
        {
            var pageContent = db.PageContent.Where(m => m.MenuID == 3).FirstOrDefault();
            if (pageContent == null)
            {

                PageContent _pC = new PageContent
                {
                    MenuID = 3,
                    Title = "--首頁Title--",
                    Title_en = "--Title for English Version.--",
                    CreateDT = DateTime.Now
                };

                db.PageContent.Add(_pC);
                db.SaveChanges();


                pageContent = _pC;

            }
            return View(pageContent);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_SEO(PageContent formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.PageContent.Find(formData.PageContentID);

                ss.Title = formData.Title;
                ss.Title_en = formData.Title_en;
                ss.HeadMeta = formData.HeadMeta;
                ss.HeadMeta_en = formData.HeadMeta_en;
                ss.HeadEndCSS = formData.HeadEndCSS;
                ss.HeadEndJS = formData.HeadEndJS;
                ss.BodyEndJS = formData.BodyEndJS;

                db.Entry(ss).State = EntityState.Modified;
                db.SaveChanges();
                SubmitStatus.IsSuccess = true;
            }
            catch (Exception e)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料修改失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }



        public ActionResult Content()
        {
            return View();
        }

        public ActionResult ContentEmbed(string LG)
        {
            ViewBag.LG = LG;   
            return View();
        }






        public ActionResult PartialHTML(int id)
        {
            var _p = db.PartialHTML.Find(id);

            if (_p == null)
            {

                var _PartialHTML = new PartialHTML
                {
                    UID = id,
                    HTML = "-- 待設定內容 --",
                    Remark = "---"
                };

                db.Database.ExecuteSqlCommand("SET IDENTITY_INSERT [dbo].[PartialHTML] ON");
                db.PartialHTML.Add(_PartialHTML);
                db.SaveChanges();
                db.Database.ExecuteSqlCommand("SET IDENTITY_INSERT [dbo].[PartialHTML] OFF");

            }
            return View(db.PartialHTML.Find(id));
        }


        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_PartialHTML(PartialHTML formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ph = db.PartialHTML.Find(formData.UID);
                ph.HTML = formData.HTML;
                ph.HTML_en = formData.HTML_en;
                db.Entry(ph).State = EntityState.Modified;
                db.SaveChanges();
                SubmitStatus.IsSuccess = true;
            }
            catch (Exception e)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料修改失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }




    }
}