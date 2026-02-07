using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Neuronox.Models;

using Neuronox.ViewModel;
using Newtonsoft.Json;


namespace Neuronox.Controllers
{
    public class BE_PagePhotoController : Controller
    {


        private CMSEntities db = new CMSEntities();


        // GET: BE_PagePhoto
        public ActionResult SamplePage()
        {
            return View();
        }

        //上傳圖片存成圖檔
        [HttpPost]
        public ActionResult UploadFiles(IEnumerable<HttpPostedFileBase> file, int PageContentID,int Type)
        {

            string path = Server.MapPath("~/Photos/" + PageContentID.ToString());

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);


            foreach (var item in file)
            {
                string _noExtFileName = Path.GetFileNameWithoutExtension(item.FileName);
                
                //string fileName = Guid.NewGuid() + Path.GetExtension(item.FileName);
                //if (System.IO.File.Exists(Path.Combine(path, item.FileName)))
                //{
                //}
                    var s = DateTime.Now.Ticks.ToString();
                    _noExtFileName = _noExtFileName + "_" + s.Substring(s.Length - 5, 5);


                string fullFileName = _noExtFileName + Path.GetExtension(item.FileName);

                item.SaveAs(Path.Combine(path, fullFileName));

                PagePhoto pagePhoto = new PagePhoto
                {
                    URL = "/Photos/" + PageContentID.ToString() + "/" + fullFileName,
                    PageContentID = PageContentID,
                    CreateDT = DateTime.Now,
                    Type = Type,
                    IsShow = 1,
                    Lang = "tw"
                };

                db.PagePhoto.Add(pagePhoto);
                db.SaveChanges();
            }

            return Json(path);
        }




        //上傳圖片存成圖檔
        [HttpPost]
        public ActionResult Ajax_Uploaded_Data_toDB(PagePhoto pagePhoto)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                pagePhoto.CreateDT = DateTime.Now;
                pagePhoto.Type = 99;
                pagePhoto.IsShow = 1;
                db.PagePhoto.Add(pagePhoto);
                db.SaveChanges();

                SubmitStatus.IsSuccess = true;
            }
            catch (Exception e)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "圖片上傳失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);


        }


        //modal撈該項產品資料
        [HttpPost]
        public ActionResult Ajax_GetPhotosByPCID(int PCId)
        {
            var data = db.PagePhoto.Where(m => m.PageContentID == PCId).ToList();

            JsonSerializerSettings JSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return Content(JsonConvert.SerializeObject(data, JSetting), "application/json");

        }


        [HttpPost]
        public ActionResult Ajax_UpdateTypeByUID(int Type,int UID)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var pp = db.PagePhoto.Find(UID);
                pp.Type = Type;

                db.Entry(pp).State = EntityState.Modified;
                db.SaveChanges();

                SubmitStatus.IsSuccess = true;
            }
            catch (Exception e)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "圖片上傳失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }

       [HttpPost]
        public ActionResult Ajax_DeleteByUID(int UID)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var pp = db.PagePhoto.Find(UID);


                String ddd = Server.MapPath(pp.URL);


                db.PagePhoto.Remove(pp);
                db.SaveChanges();



                System.IO.File.Delete(ddd);


                SubmitStatus.IsSuccess = true;
            }
            catch (Exception e)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "圖片上傳失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult Ajax_UpdateDescByUID(string Desc, int UID)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var pp = db.PagePhoto.Find(UID);
                pp.Description = (Desc.Trim() == "" ? null : Desc);

                db.Entry(pp).State = EntityState.Modified;
                db.SaveChanges();

                SubmitStatus.IsSuccess = true;
            }
            catch (Exception e)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "描述欄位 Desc 設定失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public ActionResult Ajax_UpdateLangByUID(string Lang, int UID)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var pp = db.PagePhoto.Find(UID);
                pp.Lang = (Lang.Trim() == "" ? null : Lang);

                db.Entry(pp).State = EntityState.Modified;
                db.SaveChanges();

                SubmitStatus.IsSuccess = true;
            }
            catch (Exception e)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "語言欄位 Lang 設定失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }


       [HttpPost]
        public ActionResult Ajax_Find_or_Create_PCID_ByMenuID(int MenuID)
        {


            var pageContent = db.PageContent.Where(m => m.MenuID == MenuID).FirstOrDefault();

            if (pageContent == null)
            {

                PageContent _pC = new PageContent
                {
                    MenuID = MenuID,
                    Title = "--請設定title--",
                    HTML = "<p>--輸入 html 內容--</p>",
                    CreateDT = DateTime.Now

                };

                db.PageContent.Add(_pC);
                db.SaveChanges();


                pageContent = _pC;

            }


            return Json(pageContent.PageContentID, JsonRequestBehavior.AllowGet);
        }


    }
}