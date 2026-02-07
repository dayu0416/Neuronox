using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using Neuronox.Models;
using Neuronox.ViewModel;
using Newtonsoft.Json;
using NLog;

namespace Neuronox.Controllers
{
    public class BE_AdvisoryController : Controller
    {
        private CMSEntities db = new CMSEntities();

        ///NLog
        private static ILogger _log = LogManager.GetCurrentClassLogger();


        public ActionResult Index()
        {
            //List<IGrouping<int, City>> viewModel = null;
            //var Advisorys = db.Advisories.ToList();
            return View();
        }

        [HttpPost]
        public ActionResult DT_AdvisoryList()
        {
            //var Advisorys = db.Advisories.ToList();
            var Advisorys = (from a in db.Advisory
                             orderby a.CreateDT descending, a.UID descending
                             select new
                            {
                                a.UID
                                ,a.Name
                                ,a.Sex
                                ,a.Email
                                ,a.Tel
                                ,a.Line
                                ,a.Wechat
                                ,a.WhatsApp
                                ,a.Subject
                                ,a.Content
                                ,a.CreateDT
                                ,a.CreateIP
                                ,a.ResponseStatus
                                ,a.ResponseRecord
                                ,a.ResponseDT
                                ,a.ResponseName
                                ,a.County
                                ,a.Address
                                ,a.JobTitle
                                ,a.CompanyTitle
                            }).AsEnumerable().Select((a, index) => new
                            {
                                SN = (index + 1)
                                ,a.UID
                                ,a.Name
                                ,a.Sex
                                ,a.Email
                                ,a.Tel
                                ,a.Line
                                ,a.Wechat
                                ,a.WhatsApp
                                ,a.Subject
                                ,a.Content
                                ,a.CreateDT
                                ,a.CreateIP
                                ,a.ResponseStatus
                                ,a.ResponseRecord
                                ,a.ResponseDT
                                ,a.ResponseName
                                ,a.County
                                ,a.Address
                                ,a.JobTitle
                                ,a.CompanyTitle
                            });

            var returnObj =
            new
            {
                data = Advisorys,
            };

            JsonSerializerSettings JSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return Content(JsonConvert.SerializeObject(returnObj, JSetting), "application/json");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult API_Edit([Bind(Include = "UID,ResponseRecord,ResponseDT,ResponseName,ResponseStatus")]Advisory myAdvisory)
        {
            ReStatus m_reStatus = new ReStatus();

            if (ModelState.IsValid)
            {
                try
                {
                    Advisory old_Advisory = db.Advisory.Find(myAdvisory.UID);

                    old_Advisory.ResponseRecord = myAdvisory.ResponseRecord;
                    old_Advisory.ResponseName = Session["Name"].ToString();
                    old_Advisory.ResponseDT = DateTime.Now;
                    old_Advisory.ResponseStatus = 1;

                    db.Entry(old_Advisory).State = EntityState.Modified;
                    db.Entry(old_Advisory).Property(p => p.Name).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.Sex).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.Email).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.Tel).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.Line).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.Wechat).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.WhatsApp).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.Subject).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.Content).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.CreateDT).IsModified = false;
                    db.Entry(old_Advisory).Property(p => p.CreateIP).IsModified = false;
                    db.SaveChanges();
                    m_reStatus.IsSuccess = true;
                    m_reStatus.MSG = "儲存完成";


                    var _SiteSetting = db.SiteSetting.First();
                    var m_Sex = "";
                    if (myAdvisory.Sex == 0)
                    {
                        m_Sex = "女";
                    }
                    else if (myAdvisory.Sex == 1)
                    {
                        m_Sex = "男";
                    }


                    //發信
                    MailMessage mailMessage = new MailMessage();

                    //Configure mail mesage
                    //mailMessage.From = new MailAddress("queeny.hsug@eyecenter.com.tw", "資訊部");
                    mailMessage.From = new MailAddress(_SiteSetting.EMail_Advisory, _SiteSetting.SmtpUserName);

                    //Another option is the "from" attirbute in the <smtp> element in the web.config.

                    //Set additinal addresses
                    //mailMessage.To.Add(new MailAddress(System.Configuration.ConfigurationManager.AppSettings["WebMasterQueeny"]));


                    mailMessage.To.Add(new MailAddress(old_Advisory.Email));

                    foreach (var address in _SiteSetting.EMail.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        mailMessage.CC.Add(address);
                    }

                    //mailMessage.CC.Add(new MailAddress("--------@gmail.com"));
                    //mailMessage.CC.Add(new MailAddress(System.Configuration.ConfigurationManager.AppSettings["Address_01"]));
                    //mailMessage.Bcc.Add(new MailAddress("cfdayu@gmail.com"));
                    //mailMessage.ReplyTo

                    //Set additional options
                    mailMessage.Priority = MailPriority.Low;

                    //Text/HTML
                    mailMessage.IsBodyHtml = true;

                    //Set the subjet and body text
                    mailMessage.Subject = "聯繫我們回覆" + DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                    System.Text.StringBuilder mmb = new System.Text.StringBuilder();

                    mmb.Append("<div>您的聯繫我們資料如下：</div>");
                    mmb.Append("  <br/>");
                    mmb.Append("<table border='1' cellpadding='5' cellspacing='0'>");
                    mmb.Append("<tr><th>姓名</th><td>" + old_Advisory.Name + "</td></tr>");
                    mmb.Append("<tr><th>性別</th><td>" + m_Sex + "</td></tr>");
                    mmb.Append("<tr><th>信箱</th><td>" + old_Advisory.Email + "</td></tr>");
                    mmb.Append("<tr><th>聯絡電話</th><td>" + old_Advisory.Tel + "</td></tr>");
                    //mmb.Append("<tr><th>Line</th><td>" + old_Advisory.Line + "</td></tr>");
                    //mmb.Append("<tr><th>微信</th><td>" + old_Advisory.Wechat + "</td></tr>");
                    //mmb.Append("<tr><th>WhatsApp</th><td>" + old_Advisory.WhatsApp + "</td></tr>");
                    mmb.Append("<tr><th>主題</th><td>" + old_Advisory.Subject + "</td></tr>");
                    mmb.Append("<tr><th>內容</th><td>" + old_Advisory.Content.Replace("\n", "<br/>") + "</td></tr>");
                    mmb.Append("<tr><th>填單日期</th><td>" + old_Advisory.CreateDT.ToString("yyyy-MM-dd HH:mm") + "</td></tr>");
                    mmb.Append("<tr><th>回覆內容</th><td>" + old_Advisory.ResponseRecord.Replace("\n", "<br/>") + "</td></tr>");
                    mmb.Append("<tr><th>回覆日期</th><td>" + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "</td></tr>");
                    mmb.Append("</table>");

                    mailMessage.Body = mmb.ToString();
                    //Add one to many attachments
                    //mailMessage.Attachments.Add(New System.Net.Mail.Attachment("c:\temp.txt")

                    //Create an instance of the SmtpClient class for sending the email
                    SmtpClient smtpClient = new SmtpClient();
                    //smtpClient.Credentials = new System.Net.NetworkCredential(m_serviceEmail, m_servicePWD);
                    smtpClient.Credentials = new System.Net.NetworkCredential(_SiteSetting.EMail_Advisory, _SiteSetting.SmtpPassword);
                    smtpClient.Port = Int32.Parse(_SiteSetting.SmtpPort.ToString());
                    smtpClient.Host = _SiteSetting.SmtpHost;

                    //Use a Try/Catch block to trap sending errors
                    //Especially useful when looping through multiple sends
                    //發信
                    smtpClient.Send(mailMessage);







                }
                catch (Exception e)
                {
                    m_reStatus.IsSuccess = false;
                    m_reStatus.MSG = "儲存失敗[Exception:" + e.ToString() + "]";
                    m_reStatus.thisVal = myAdvisory.UID.ToString();

                    _log.Info("[BE_編輯聯繫我們-儲存失敗] " + DateTime.Now + "=========================");
                    _log.Info("資料：" + JsonConvert.SerializeObject(myAdvisory));
                    _log.Info("Exception：" + e.ToString());
                    _log.Info("=======================================================");
                }
                //return RedirectToAction("Edit");
            }
            else
            {
                m_reStatus.IsSuccess = false;
                m_reStatus.MSG = "儲存失敗[欄位驗證失敗]";
                m_reStatus.thisVal = myAdvisory.UID.ToString();
            }

            return Json(m_reStatus, JsonRequestBehavior.AllowGet);
        }


        public ActionResult SEO()
        {
            var pageContent = db.PageContent.Where(m => m.MenuID == 7).FirstOrDefault();

            if (pageContent == null)
            {

                PageContent _pC = new PageContent
                {
                    MenuID = 1088,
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





        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        //private bool AdvisoryExists(int id)
        //{
        //    return db.Advisories.Count(e => e.UID == id) > 0;
        //}
    }
}