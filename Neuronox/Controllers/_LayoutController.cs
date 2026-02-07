using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Entity;
using Neuronox.Models;
using Neuronox.ViewModel;

namespace Neuronox.Controllers
{
    public class _LayoutController : Controller
    {
        private CMSEntities db = new CMSEntities();


        [ChildActionOnly]
        public ActionResult SiteSetting(string lang)
        {
            SiteSetting AllSiteSetting = db.SiteSetting.Find(1);
            TempData["SiteSetting"] = AllSiteSetting;

            PartialHTML FooterPartialHTML1 = db.PartialHTML.Find(1);
            PartialHTML FooterPartialHTML2 = db.PartialHTML.Find(2);
            TempData["FooterPartialHTML1"] = FooterPartialHTML1;
            TempData["FooterPartialHTML2"] = FooterPartialHTML2;

            Session["EMail"] = AllSiteSetting.EMail;
            Session["EMail_Advisory"] = AllSiteSetting.EMail_Advisory;
            Session["Link_Blog"] = AllSiteSetting.Link_Blog;
            Session["Link_FB"] = AllSiteSetting.Link_FB;
            Session["Link_Line"] = AllSiteSetting.Link_Line;
            Session["Link_WeChat"] = AllSiteSetting.Link_WeChat;

            Session["Link_4_1"] = AllSiteSetting.Link_4_1;
            Session["Link_4_2"] = AllSiteSetting.Link_4_2;
            Session["Link_4_3"] = AllSiteSetting.Link_4_3;
            Session["Link_4_4"] = AllSiteSetting.Link_4_4;
            Session["Link_About"] = AllSiteSetting.Link_About;
            Session["Link_Contact"] = AllSiteSetting.Link_Contact;

            Session["Tel"] = AllSiteSetting.Tel;
            Session["Cellphone"] = AllSiteSetting.Cellphone;
            Session["Address"] = AllSiteSetting.Address;
            Session["Link_Gmap"] = AllSiteSetting.Link_Gmap;


            TempData["LogoWhiteURL"] = "/images/layout/Neuronox-Asia-logo-white.png";
            TempData["LogoBlackURL"] = "/images/layout/Neuronox-Asia-logo-black_.png";
            TempData["LogoWhiteURLAlt"] = "Neuronox is a global leader in the field of Radio-Frequency (RF) solutions for the physiotherapy";
            TempData["LogoBlackURLAlt"] = "Neuronox is a global leader in the field of Radio-Frequency (RF) solutions for the physiotherapy";

            //LOGO
            if (db.PagePhoto.Where(m => m.PageContentID == 1 && (m.Type == 0 || m.Type == 1)).Count() > 0)
            {

                var logoPicWhite = db.PagePhoto.Where(m => m.PageContentID == 1 && m.Type == 0 && m.Lang == lang).FirstOrDefault();
                var logoPicBlack = db.PagePhoto.Where(m => m.PageContentID == 1 && m.Type == 1 && m.Lang == lang).FirstOrDefault();
                if (logoPicWhite != null)
                {
                    TempData["LogoWhiteURL"] = logoPicWhite.URL;
                    TempData["LogoWhiteURLAlt"] = logoPicWhite.Description;
                }
                if (logoPicBlack != null)
                {
                    TempData["LogoBlackURL"] = logoPicBlack.URL;
                    TempData["LogoBlackURLAlt"] = logoPicBlack.Description;
                }
            }



            return new EmptyResult();
        }


        [ChildActionOnly]
        public ActionResult CopyRightHTML(string lang)
        {

            ViewBag.lang = lang;

            return PartialView("_CopyRightHTML", db.PartialHTML.Find(0));
        }


        [ChildActionOnly]
        public ActionResult AboutHTML(string lang)
        {

            ViewBag.lang = lang;

            return PartialView("_AboutHTML", db.PartialHTML.Find(2));
        }



        [ChildActionOnly]
        public ActionResult Menu_ServiceHTML(string lang)
        {
            ViewBag.lang = lang;


            return PartialView("_Menu_ServiceHTML", db.Menu.Where(m => m.PMenuID == 1070 && m.IsActive == 1));
        }

        [ChildActionOnly]
        public ActionResult MenuMobile_ServiceHTML(string lang)
        {
            ViewBag.lang = lang;


            return PartialView("_MenuMobile_ServiceHTML", db.Menu.Where(m => m.PMenuID == 1070 && m.IsActive == 1));
        }


        [ChildActionOnly]
        public ActionResult FootMenu_ServiceHTML(string lang)
        {
            ViewBag.lang = lang;


            return PartialView("_FootMenu_ServiceHTML", db.Menu.Where(m => m.PMenuID == 104 && m.IsActive == 1));
        }


        [ChildActionOnly]
        public ActionResult Menu()
        {
            List<WebMenuList> MenuList = new List<WebMenuList>();

            List<Menu> MenuLevel_1 = db.Menu.Where(m => m.IsActive == 1 && m.PMenuID == 8).OrderBy(p => p.Priority).ToList();
            foreach (var m1 in MenuLevel_1)
            {
                WebMenuList Menu = new WebMenuList();
                List<Menu> MenuLevel_2 = db.Menu.Where(m => m.IsActive == 1 && m.PMenuID == m1.MenuID).OrderBy(p => p.Priority).ToList();
                Menu.MenuLevel_1 = m1;
                Menu.MenuLevel_2 = MenuLevel_2;
                MenuList.Add(Menu);
            }

            TempData["MenuList"] = MenuList;


            //Footer
            List<WebMenuList> FooterMenuList = new List<WebMenuList>();

            List<Menu> FooterMenuLevel_1 = db.Menu.Where(m => m.IsActive == 1 && m.PMenuID == 28).OrderBy(p => p.Priority).ToList();
            foreach (var m1 in FooterMenuLevel_1)
            {
                WebMenuList FooterMenu = new WebMenuList();
                List<Menu> FooterMenuLevel_2 = db.Menu.Where(m => m.IsActive == 1 && m.PMenuID == m1.MenuID).OrderBy(p => p.Priority).ToList();
                FooterMenu.MenuLevel_1 = m1;
                FooterMenu.MenuLevel_2 = FooterMenuLevel_2;
                FooterMenuList.Add(FooterMenu);
            }

            TempData["FooterMenuList"] = FooterMenuList;


            //by Dayu
            var _web_ServiceMenu = db.Menu.Where(m => m.PMenuID == 104 && m.IsActive == 1).ToList();
            TempData["_web_ServiceMenu"] = _web_ServiceMenu;

            return new EmptyResult();
        }
    }
}