using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Mvc;

using Neuronox.Models;
using Neuronox.ViewModel;

namespace Neuronox.Controllers
{
    public class HomeController : Controller
    {
        int PatIndex(string[] array, string value)
        {
            int index = -1;
            for (int i = 0; i < array.Length; i++)
            {
                //if (value.Contains(array[i]))

                if (value.StartsWith(array[i]))//以搜索字符串开头的
                {
                    index = i;
                    break;
                }
            }
            return index;
        }

        private CMSEntities db = new CMSEntities();
        public ActionResult Index(string searchCity,string searchText,string area)
        {

            var ci = new CultureInfo("zh-tw");
            Thread.CurrentThread.CurrentCulture = new CultureInfo("zh-tw");

            Encoding enc = Encoding.GetEncoding("big5");


            ViewBag.PartialHTML_1 = db.PartialHTML.Find(1).HTML;


            var pageContent = db.PageContent.Where(m => m.MenuID == 3).FirstOrDefault();
            ViewBag.Title = pageContent.Title;
            ViewBag.HeadMeta = pageContent.HeadMeta;
            ViewBag.Page_HeadEndCSS = pageContent.HeadEndCSS;
            ViewBag.Page_HeadEndJS = pageContent.HeadEndJS;
            ViewBag.Page_BodyEndJS = pageContent.BodyEndJS;


            ViewBag.searchCity = searchCity;
            ViewBag.searchText = searchText;
            ViewBag.area = area;

            if (searchCity == "all") {
                searchCity = null;
            }

            IEnumerable<Neuronox.Models.Clinic> clinics;

            if (!string.IsNullOrEmpty(searchText))
            {
                if (searchCity == null)
                {
                    clinics = db.Clinic.Where(m => (m.ClinicName.Contains(searchText) || m.Address.Contains(searchText)));

                }
                else {
                    clinics = db.Clinic.Where(m => m.Location == searchCity && (m.ClinicName.Contains(searchText) || m.Address.Contains(searchText)));

                }
            }
            else if(!string.IsNullOrEmpty(searchCity) && string.IsNullOrEmpty(searchText))
            {
                clinics = db.Clinic.Where(m => m.Location == searchCity);
            }
            else
            {
                clinics = db.Clinic;
            }

            var cc = clinics;




            ViewBag.LocationList = clinics.OrderBy(ee => {
                var i = Array.IndexOf(new string[] { "基隆市","臺北市", "台北市", "新北市","桃園縣",  "桃園市", "新竹市", "新竹縣",  "苗栗縣",  "苗栗縣","臺中市", "台中市",  "彰化縣", "南投縣", "雲林縣", "嘉義縣", "嘉義市", "臺南市", "台南市", "高雄市", "屏東縣", "宜蘭縣", "花蓮縣", "臺東縣", "澎湖縣", "金門縣", "連江縣" }, ee.Location);
                if (i != -1) { return i; } else { return int.MaxValue; }
            });


            return View(cc);
        }


    }
}