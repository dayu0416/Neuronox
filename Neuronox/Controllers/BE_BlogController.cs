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
    public class BE_BlogController : Controller
    {
        private CMSEntities db = new CMSEntities();

        public ActionResult MenuList()
        {
            //return View(db.Menu.Find(53));

            return View(db.Menu.Where(m => m.PMenuID == 1038).OrderBy(x => x.Priority).ToList());
        }

        public ActionResult ListByType(int id)
        {
            return View(db.Menu.Where(m => m.PMenuID == 1038).OrderBy(x => x.Priority).ToList());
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
                    Title = "--請設定title--",
                    HTML = "<p>--輸入 html 內容--</p>",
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


        [HttpPost]
        public ActionResult Ajax_GetSettingData(int ID = 0)
        {

            var menu = db.Menu.Find(ID);

            var pageContent = db.PageContent.Where(m => m.MenuID == ID).FirstOrDefault();

            if (pageContent == null)
            {
                PageContent _pC = new PageContent
                {
                    MenuID = ID,
                    Title = db.Menu.Find(ID).Name_Text,
                    HTML = "<p>--輸入 html 內容--</p>",
                    CreateDT = DateTime.Now,
                    PostDT = DateTime.Now,
                    Hits = 0
                };
                db.PageContent.Add(_pC);
                db.SaveChanges();
                pageContent = _pC;
            }

            var returnData = new
            {
                menu,
                pageContent
            };

            JsonSerializerSettings JSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return Content(JsonConvert.SerializeObject(returnData, JSetting), "application/json");


        }




        [HttpPost]
        public ActionResult Ajax_Create([Bind(Exclude = "MenuID")]Menu menu)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            if (ModelState.IsValid == false)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料填寫未完善!";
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
                    db.Menu.Add(menu);
                    db.SaveChanges();


                    var pageContent = db.PageContent.Where(m => m.MenuID == menu.MenuID).FirstOrDefault();

                    if (pageContent == null)
                    {

                        PageContent _pC = new PageContent
                        {
                            MenuID = menu.MenuID,
                            Title = Request.Form["Title"],
                            HTML = "<p>--輸入 html 內容--</p>",
                            CreateDT = Convert.ToDateTime(Request.Form["CreateDT"]),
                            PostDT = Convert.ToDateTime(Request.Form["PostDT"]),
                            Hits = Convert.ToInt16(Request.Form["Hits"])
                        };

                        db.PageContent.Add(_pC);
                        db.SaveChanges();

                    }

                    SubmitStatus.IsSuccess = true;
                }
                catch (Exception e)
                {
                    SubmitStatus.IsSuccess = false;
                    SubmitStatus.ErrorMsg = "資料新增失敗!";
                    throw;
                }
            }


            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public ActionResult Ajax_Edit(Menu menu)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            if (ModelState.IsValid == false)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料填寫未完善!";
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

                    db.Entry(menu).State = EntityState.Modified;
                    db.Entry(menu).Property(o => o.Priority).IsModified = false;
                    db.SaveChanges();

                    var pageContent = db.PageContent.Where(m => m.MenuID == menu.MenuID).FirstOrDefault();
                    pageContent.Title = Request.Form["Title"];
                    pageContent.CreateDT = Convert.ToDateTime(Request.Form["CreateDT"]);
                    pageContent.PostDT = Convert.ToDateTime(Request.Form["PostDT"]);
                    pageContent.Hits = Convert.ToInt16(Request.Form["Hits"]);

                    db.Entry(pageContent).State = EntityState.Modified;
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




        public ActionResult SEO()
        {
            var pageContent = db.PageContent.Where(m => m.MenuID == 140).FirstOrDefault();

            if (pageContent == null)
            {

                PageContent _pC = new PageContent
                {
                    MenuID = 140,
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