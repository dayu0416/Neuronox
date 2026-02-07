using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Neuronox.Controllers
{
    public class PluginController : Controller
    {
        // GET: Plugin
        [HttpPost]
        public ActionResult Summernote_Upload_MultipleFiles()
        {


            List<string> urlList = new List<string>();

            for (int i = 0; i < Request.Files.Count; i++)
            {
                var file = Request.Files[i];

                var fileName = Path.GetFileName(file.FileName);

                var path = Path.Combine(Server.MapPath("~/images/UploadedFiles/"), fileName);
                file.SaveAs(path);

                urlList.Add("/images/UploadedFiles/" + fileName);
            }


            return Content(JsonConvert.SerializeObject(urlList), "application/json");
        }
    }
}