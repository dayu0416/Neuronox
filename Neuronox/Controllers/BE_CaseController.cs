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
    public class BE_CaseController : Controller
    {
        private CMSEntities db = new CMSEntities();

        public ActionResult MenuList()
        {
            //return View(db.Menu.Find(53));

            return View(db.Menu.Where(m => m.PMenuID == 1009).OrderBy(x => x.Priority).ToList());
        }

        public ActionResult ListByType(int id)
        {
            return View(db.Menu.Where(m => m.PMenuID == 1009).OrderBy(x => x.Priority).ToList());
        }

        [HttpPost]
        public ActionResult Ajax_GetPageContent_HeadData(int ID = 0)
        {

            var pageContent = db.PageContent.Where(m => m.MenuID == ID).FirstOrDefault();

            if (pageContent == null)
            {

                PageContent _pC = new PageContent
                {
                    MenuID = ID,
                    Title = "--"
                };

                db.PageContent.Add(_pC);
                db.SaveChanges();


                pageContent = _pC;

            }

            JsonSerializerSettings JSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return Content(JsonConvert.SerializeObject(pageContent, JSetting), "application/json");

        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_UpdatePageContent_HeadData(PageContent formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.PageContent.Find(formData.PageContentID);

                ss.Title = formData.Title;
                ss.HeadMeta = formData.HeadMeta;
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

        [HttpPost]
        public ActionResult Ajax_GetPageContent_HTMLData(int ID = 0)
        {

            var pageContent = db.PageContent.Where(m => m.MenuID == ID).FirstOrDefault();

            if (pageContent == null)
            {

                PageContent _pC = new PageContent
                {
                    MenuID = ID,
                    Title = db.Menu.Find(ID).Name_Text,
                    Title_en = db.Menu.Find(ID).Name_Text_en,
                    HTML = @"<div class=""player"">
                            <div class=""wrap d-flex flex-wrap justify-content-between align-items-center"">
                            <div class=""player-img""><img src = ""../../images/_UL_TinyMCE/0022aefc-4394-4d8f-9784-da6cdb12ff29.jpg"" width=""500"" height=""700"" /></div>
                            <div class=""player-content"">
                            <h2>該案例的標題(外生度念真天重形是聲了音親部離紅會立其)</h2>
                            <p>內容...(友現子愛回體陽師升可流來錯看李活書區直苦，異地牛灣我畫升目有深重；灣作速個以以示臺際：他現華濟、期常著生著到一弟，變數過心的官去友會清事感集定作，就管至類寫養用，見個的些了布，人到小&hellip;&hellip;同品聽長原，的加上食地沒有因獨注會賣而人等果大根點安光公子從裡：法安大家&hellip;&hellip;熱信水麼，書自我利計然品算明而吃人。一人開次輕一酒車、院要許因氣；者產的北故話功長完土老，產至著現其太也資就是、什員使進顯開裡，得腳代春一問最過線級做養新事何。灣西年要家停接期的年團個館發來！行據小致有，費把裡由不卻標小、裡團把來故法企得共仍條破一麼，會要小弟日體整花藥選們人於們且時有影&hellip;&hellip;才運卻第在院人去應的早那？進設好本對合好人，客以信來到。不雲辦)</p>
                            </div>
                            </div>
                            </div>
                            <div class=""treatment-instrument"">
                            <div class=""wrap d-flex flex-wrap justify-content-between align-items-center"">
                            <div class=""treatment-content"">
                            <h2>治療運用</h2>
                            <p>儀器解說</p>
                            <a>了解更多</a></div>
                            <div class=""treatment-img""><img class=""img-fluid"" src=""../../images/_UL_TinyMCE/22b97e2f-f36c-4f62-a30a-dce86c938eca.jpg"" alt="""" width=""1024"" height=""814"" /></div>
                            </div>
                            </div>
                            <div class=""player-talk"">
                            <div class=""wrap"">
                            <p class=""speak"">""一段話 (參相方麼是山制化。山例家念天。等的門基非及重學水起持；主市也買下險全出？)""</p>
                            <img class=""img-fluid"" src=""../../images/_UL_TinyMCE/93fd3fb4-c54e-47bf-bbc2-289b6317c59e.png"" alt="""" width=""150"" height=""150"" />
                            <p class=""name"">選手姓名</p>
                            </div>
                            </div>",
                    HTML_en = "<p>-- This page is under construction. Please come back later. --</p>",
                    CreateDT = DateTime.Now

                };

                db.PageContent.Add(_pC);
                db.SaveChanges();


                pageContent = _pC;

            }

            JsonSerializerSettings JSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return Content(JsonConvert.SerializeObject(pageContent, JSetting), "application/json");

        }

        //[HttpPost]
        //[ValidateInput(false)]
        //public ActionResult Ajax_UpdatePageContent_HTMLData(PageContent formData)
        //{
        //    SubmitStatus SubmitStatus = new SubmitStatus();

        //    try
        //    {
        //        var ss = db.PageContent.Find(formData.PageContentID);

        //        ss.Title = formData.Title;
        //        ss.HTML = formData.HTML;

        //        db.Entry(ss).State = EntityState.Modified;
        //        db.SaveChanges();
        //        SubmitStatus.IsSuccess = true;
        //    }
        //    catch (Exception e)
        //    {
        //        SubmitStatus.IsSuccess = false;
        //        SubmitStatus.ErrorMsg = "資料修改失敗!";
        //        throw;
        //    }

        //    return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        //}

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_UpdatePageContent_Summernote(int MenuID, string HTML)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.PageContent.Where(m => m.MenuID == MenuID).FirstOrDefault();

                ss.HTML = HTML;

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



        public ActionResult SEO()
        {
            var pageContent = db.PageContent.Where(m => m.MenuID == 6).FirstOrDefault();

            if (pageContent == null)
            {

                PageContent _pC = new PageContent
                {
                    MenuID = 130,
                    Title = "-- insert a title --",
                    Title_en = "--insert a title for English Version.--",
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





    }
}