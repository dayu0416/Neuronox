using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Neuronox.Controllers
{
    public class TinyMCEController : Controller
    {
        // GET: TinyMCE
        public ActionResult UploadImage(HttpPostedFileBase file)
        {

            string filePath = Guid.NewGuid() + Path.GetExtension(file.FileName);
            file.SaveAs(Path.Combine(Server.MapPath("~/images/_UL_TinyMCE"), filePath));


            //file.SaveAs("<give it a name>");
            return Json(new { location = "/images/_UL_TinyMCE/" + filePath });
        }
    }
}