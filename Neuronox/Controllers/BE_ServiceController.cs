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
    public class BE_ServiceController : Controller
    {
        private CMSEntities db = new CMSEntities();

        public ActionResult MenuList()
        {
            //return View(db.Menu.Find(53));

            return View(db.Menu.Where(m => m.PMenuID == 1069).OrderBy(x => x.Priority).ToList());
        }

        public ActionResult ListByType(int id)
        {
            return View(db.Menu.Where(m => m.PMenuID == 1069).OrderBy(x => x.Priority).ToList());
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
                    Title = db.Menu.Find(ID).Name_Text,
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

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_UpdatePageContent_HeadData(PageContent formData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.PageContent.Find(formData.PageContentID);

                ss.Title = formData.Title;
                ss.HTML_Summary = formData.HTML_Summary;
                ss.Title_en = formData.Title_en;
                ss.HTML_Summary_en = formData.HTML_Summary_en;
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
                    HTML = @"<div class=""top-banner"">
                                <div class=""top-banner-video"" id=""device-main-video""><video autoplay=""autoplay"" loop=""loop"" muted="""" width=""300"" height=""150"">
                                            <source src=""/images/MP4_480.mp4"" type=""video/mp4"" />
                                        </video></div>
                                <div class=""top-banner-content d-flex align-items-center"">
                                <div class=""wrap w-100"">
                                <div class=""banner-content"">
                                <h2 class=""title"">儀器名</h2>
                                <p>儀器簡介-待補</p>
                                <a class=""contact-us"">聯繫我們</a></div>
                                </div>
                                </div>
                                </div>
                                <div class=""instrument-introduce"">
                                <div class=""wrap d-flex justify-content-between align-items-center flex-wrap"">
                                <div class=""instrument-content"" data-aos=""fade-right"">
                                <h2>儀器名稱</h2>
                                <p class=""mb-0"">儀器介紹的文字，儀器介紹的文字儀器介紹的文字儀器介紹的文字儀器介紹的文字儀器介紹的文字。</p>
                                </div>
                                <div class=""instrument-img"" data-aos=""fade-left""><img id=""device-main-photo"" class=""img-fluid"" src=""../../images/Noimage1024x683.jpg"" alt="""" /></div>
                                </div>
                                </div>
                                <div class=""principle"">
                                <div id=""device-sub-photo"" class=""principle-img"" style=""background-image: url('../../images/Noimage800x534.jpg');"" data-aos=""fade-left"">&nbsp;</div>
                                <div class=""wrap d-flex align-items-center"">
                                <div class=""principle-content"" data-aos=""fade-right"">
                                <h2>儀器的原理</h2>
                                <p class=""mb-0"">儀器原理的說明文字，儀器原理的說明文字儀器原理的說明文字儀器原理的說明文字儀器原理的說明文字儀器原理的說明文字儀器原理的說明文字。</p>
                                </div>
                                </div>
                                </div>
                                <div class=""treatments"">
                                <div class=""wrap"">
                                <h2 data-aos=""fade-up"">用於治療部位</h2>
                                <div class=""d-flex flex-wrap"" data-aos=""fade-up"">
                                <div class=""location"">
                                <h5>療程部位</h5>
                                <ul>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                </ul>
                                </div>
                                <div class=""location"">
                                <h5>療程部位</h5>
                                <ul>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                <li>療程療程</li>
                                </ul>
                                </div>
                                </div>
                                </div>
                                </div>
                                <div class=""doctor-say"" data-aos=""fade-up"">
                                <div class=""wrap d-flex flex-wrap"" data-aos=""fade-up"">
                                <div class=""speak"">
                                <div class=""d-flex align-items-center"" style=""background-color: #18c4b9;"">
                                <p class=""mb-0"">醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話</p>
                                </div>
                                </div>
                                <div class=""speak"">
                                <div class=""d-flex align-items-center"" style=""background-color: #18667d;"">
                                <p class=""mb-0"">醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話 醫師的話</p>
                                </div>
                                </div>
                                </div>
                                </div>
                                <div class=""accessoriesConsumables"">
                                <div class=""wrap"">
                                <h2>配件和消耗品</h2>
                                <div class=""accessories d-flex flex-wrap"" data-aos=""fade-up"">
                                <div>
                                <div class=""accessories-card"">
                                <div class=""card-img"" style=""background-image: url('../../images/instrumentIntroduction/Bodegon-Fascias-1024x683.jpg');"">&nbsp;</div>
                                <div class=""card-content"">
                                <p class=""title"">產品名稱</p>
                                <p class=""content"">產品說明產品說明產品說明產品說明產品說明產品說明產品說明</p>
                                </div>
                                </div>
                                </div>
                                <div>
                                <div class=""accessories-card"">
                                <div class=""card-img"" style=""background-image: url('../../images/instrumentIntroduction/Bodegon-Fascias-1024x683.jpg');"">&nbsp;</div>
                                <div class=""card-content"">
                                <p class=""title"">產品名稱</p>
                                <p class=""content"">產品說明產品說明產品說明產品說明產品說明產品說明產品說明</p>
                                </div>
                                </div>
                                </div>
                                <div>
                                <div class=""accessories-card"">
                                <div class=""card-img"" style=""background-image: url('../../images/instrumentIntroduction/Bodegon-Fascias-1024x683.jpg');"">&nbsp;</div>
                                <div class=""card-content"">
                                <p class=""title"">產品名稱</p>
                                <p class=""content"">產品說明產品說明產品說明產品說明產品說明產品說明產品說明</p>
                                </div>
                                </div>
                                </div>
                                <div>
                                <div class=""accessories-card"">
                                <div class=""card-img"" style=""background-image: url('../../images/instrumentIntroduction/Bodegon-Fascias-1024x683.jpg');"">&nbsp;</div>
                                <div class=""card-content"">
                                <p class=""title"">產品名稱</p>
                                <p class=""content"">產品說明產品說明產品說明產品說明產品說明產品說明產品說明</p>
                                </div>
                                </div>
                                </div>
                                <div>
                                <div class=""accessories-card"">
                                <div class=""card-img"" style=""background-image: url('../../images/instrumentIntroduction/Bodegon-Fascias-1024x683.jpg');"">&nbsp;</div>
                                <div class=""card-content"">
                                <p class=""title"">產品名稱</p>
                                <p class=""content"">產品說明產品說明產品說明產品說明產品說明產品說明產品說明</p>
                                </div>
                                </div>
                                </div>
                                <div>
                                <div class=""accessories-card"">
                                <div class=""card-img"" style=""background-image: url('../../images/instrumentIntroduction/Bodegon-Fascias-1024x683.jpg');"">&nbsp;</div>
                                <div class=""card-content"">
                                <p class=""title"">產品名稱</p>
                                <p class=""content"">產品說明產品說明產品說明產品說明產品說明產品說明產品說明</p>
                                </div>
                                </div>
                                </div>
                                <!--
                                            <div>
                                                <div class=""accessories-card"">
                                                    <div class=""card-img"" style=""background-image: url('/images/instrumentIntroduction/Bodegon-Fascias-1024x683.jpg')""></div>
                                                    <div class=""card-content"">
                                                        <p class=""title"">產品名稱</p>
                                                        <p class=""content"">產品說明產品說明產品說明產品說明產品說明產品說明產品說明</p>
                                                    </div>
                                                </div>
                                            </div>
                                        --></div>
                                </div>
                                </div>
                                <div class=""precautions"">
                                <div class=""wrap"" data-aos=""fade-up"">
                                <h2>有以下症狀者禁止使用</h2>
                                <ul>
                                <li>使用心臟起搏器或其他電子植入物。</li>
                                <li>懷孕</li>
                                <li>血栓性靜脈炎</li>
                                </ul>
                                <h2>有以下症狀者請請示醫師</h2>
                                <ul>
                                <li>腫瘤患者:
                                <ul>
                                <li>已治癒的病人，可以放心使用。</li>
                                <li>活動性腫瘤者，請避免腫瘤和區域神經節。</li>
                                <li>在腫瘤治療期間，請諮詢腫瘤科醫生。</li>
                                </ul>
                                </li>
                                <li>感染區域:不要治療涉及的區域。</li>
                                <li>抗凝藥物:諮詢主治醫師。</li>
                                <li>兒科治療:諮詢兒科主治醫師得到許可後，儀器需減少輸出功率，並密切注意皮膚顏色變化，治療師需皮膚觸診以利控制局部熱度。</li>
                                <li>認知障礙:應用較少的輸出功率，治療師需密切關注患者的皮膚顏色變化和皮膚觸診，以控制局部熱量。</li>
                                <li>感覺受損:應用較少的輸出功率，治療師需密切關注患者的皮膚顏色變化和皮膚觸診，以控制局部熱量。</li>
                                <li>傷口和燒傷:需在無菌條件等溫模式下工作。</li>
                                </ul>
                                <h2>可能的副作用</h2>
                                <p class=""mb-0"">治療後，患者在治療區域感到溫暖是正常的。患者可能還會注意到該區域有一些暫時的不適。極少數情況下，使用 Neuronox&reg; PROIONIC&reg; Creams 可能會引起 輕微的皮膚刺激。</p>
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

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Ajax_UpdatePageContent_Summernote(int MenuID, string HTML, string HTML_en)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var ss = db.PageContent.Where(m=>m.MenuID == MenuID).FirstOrDefault();

                ss.HTML = HTML;
                ss.HTML_en = HTML_en;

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
        public ActionResult Ajax_CustomizeDel(int ID = 0)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {


                var partialHTML = db.PartialHTML.Where(m => m.MenuID == ID).FirstOrDefault();
                if (partialHTML != null) {
                    db.PartialHTML.Remove(partialHTML);
                    db.SaveChanges();
                }

                var pageContent = db.PageContent.Where(m => m.MenuID == ID).FirstOrDefault();
                if (pageContent != null)
                {

                    var pagePhotos = db.PagePhoto.Where(m => m.PageContentID == pageContent.PageContentID);
                    if (pagePhotos != null)
                    {
                        db.PagePhoto.RemoveRange(pagePhotos);
                        db.SaveChanges();
                    }

                    db.PageContent.Remove(pageContent);
                    db.SaveChanges();
                }



                var menu = db.Menu.Find(ID);
                db.Menu.Remove(menu);
                db.SaveChanges();

                SubmitStatus.IsSuccess = true;
            }
            catch (Exception)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料刪除失敗...!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }



    }
}