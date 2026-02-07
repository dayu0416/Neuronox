using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Neuronox.Models;
using Neuronox.Utilities;
using Neuronox.ViewModel;
using Newtonsoft.Json;


namespace Neuronox.Controllers
{
    [MyAuthorize]
    public class BE_AllSiteSettingController : Controller
    {
        private CMSEntities db = new CMSEntities();

        public ActionResult MainMenuList()
        {
            return View(db.Menu.Where(m => m.PMenuID == null).OrderBy(x => x.Priority).ToList());
        }
        
        public ActionResult FooterMenuList()
        {
            return View(db.Menu.Where(m => m.PMenuID == null).OrderBy(x => x.Priority).ToList());
        }


        public ActionResult SEO()
        {
            return View(db.SiteSetting.Find(1));
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_SEO(SiteSetting formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.SiteSetting.Find(formData.UID);

                ss.Title_TailText = formData.Title_TailText;
                ss.Title_TailText_en = formData.Title_TailText_en;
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


        public ActionResult SocialLink()
        {
            return View(db.SiteSetting.Find(1));
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_SocialLink(SiteSetting formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.SiteSetting.Find(formData.UID);

                ss.Link_FB = formData.Link_FB;
                ss.Link_Blog = formData.Link_Blog;
                ss.Link_Line = formData.Link_Line;
                ss.Link_Youtube = formData.Link_Youtube;
                ss.Link_WeChat = formData.Link_WeChat;
                ss.Link_LinkIn = formData.Link_LinkIn;
                ss.Link_IG = formData.Link_IG;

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



        public ActionResult Mail()
        {
            return View(db.SiteSetting.Find(1));
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_Mail(SiteSetting formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.SiteSetting.Find(formData.UID);

                ss.EMail = formData.EMail;
                ss.EMail_Advisory = formData.EMail_Advisory;
                ss.SmtpUserName = formData.SmtpUserName;
                ss.SmtpPassword = formData.SmtpPassword;
                ss.SmtpHost = formData.SmtpHost;
                ss.SmtpPort = formData.SmtpPort;
                ss.SmtpEnableSSL = formData.SmtpEnableSSL;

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




        public ActionResult GA_GTM()
        {
            return View(db.SiteSetting.Find(1));
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_GA_GTM(SiteSetting formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.SiteSetting.Find(formData.UID);

                ss.Code_GA = formData.Code_GA;
                ss.Code_GTM = formData.Code_GTM;
                ss.Code_Other = formData.Code_Other;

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




        public ActionResult Links()
        {
            return View(db.SiteSetting.Find(1));
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_Link_4(SiteSetting formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.SiteSetting.Find(formData.UID);

                ss.Link_4_1 = formData.Link_4_1;
                ss.Link_4_2 = formData.Link_4_2;
                ss.Link_4_3 = formData.Link_4_3;
                ss.Link_4_4 = formData.Link_4_4;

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
        [ValidateInput(false)]
        public ActionResult Ajax_Link_About_Contact(SiteSetting formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.SiteSetting.Find(formData.UID);

                ss.Link_About = formData.Link_About;
                ss.Link_Contact = formData.Link_Contact;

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





        public ActionResult Logo()
        {

            List<PagePhoto> PagePhoto = new List<PagePhoto>();

            if (db.PagePhoto.Where(m => m.PageContentID == 1 && m.Type == 0).Count() > 0)
            {
                //var typeList = new int[] { 0, 1 };
                var typeList = PhotoTypeDic.LogoType.Keys;
                 PagePhoto = db.PagePhoto.Where(m => m.PageContentID == 1 && typeList.Contains(m.Type)).ToList();
            }
            else
            {
                ViewBag.LogoURL = "/images/header/Logo.png";
                ViewBag.LogoURLAlt = "---";
            }

            return View(PagePhoto);
        }





        public ActionResult PartialHTML(int id)
        {
            var _p = db.PartialHTML.Find(id);

            if (_p == null) {

                var _PartialHTML = new PartialHTML
                {
                    UID = id,
                    HTML = "-- 待設定內容 --"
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