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
    public class BE_AboutUsSettingController : Controller
    {
        // GET: BE_AboutUsSetting
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ContentA()
        {
            return View();
        }

        public ActionResult ContentAEmbed(string LG)
        {
            ViewBag.LG = LG;
            return View();
        }

        public ActionResult ContentB()
        {
            return View();
        }

        public ActionResult ContentBEmbed(string LG)
        {
            ViewBag.LG = LG;
            return View();
        }

    }

}