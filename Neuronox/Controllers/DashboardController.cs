using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Neuronox.Controllers
{
    public class DashboardController : Controller
    {
        // GET: Dashboard
        [MyAuthorize]
        public ActionResult Index()
        {
            return View();
        }
    }
}