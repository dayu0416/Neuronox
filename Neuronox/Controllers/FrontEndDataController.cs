using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Neuronox.Models;
using Neuronox.ViewModel;
using System.Drawing;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TaiXue.Controllers
{
    public class FrontEndDataTablesController : Controller
    {

        private CMSEntities db = new CMSEntities();

        // GET: FrontEndDataTables/Config
        public ActionResult Config(string controlerName, string actionName)
        {
            var _config = db.DataTablesConfig.Where(m => m.ControllerName == controlerName && m.ActionName == actionName).SingleOrDefault();
            _config.DataTablesColumns = _config.DataTablesColumns.OrderBy(m => m.DisplayOrder).ToList();

            var _ddFormRenderConfig = (from s in db.DataTablesColumns
                                       where s.FormType != null && s.DataTableConfigID == _config.DataTableConfigID
                                       orderby s.FormOrder
                                       select new
                                       {
                                           s.data,
                                           s.title,
                                           s.FormType,
                                           s.FormNullable,
                                           s.FormClassName,
                                           s.FormMaxLength,
                                           s.FormAttributes,
                                           s.FormCreateDisabled,
                                           s.FormCreateReadonly,
                                           s.FormUpdateDisabled,
                                           s.FormUpdateReadonly
                                           //IsClosed = s.IsClosed.ToString()
                                       }).AsEnumerable();


            var returnObj =
              new
              {
                  dataTableConfig = _config,
                  ddFormRenderConfig = new
                  {
                      controlerName,
                      formColumns = _ddFormRenderConfig
                  }
              };



            JsonSerializerSettings JSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return Content(JsonConvert.SerializeObject(returnObj, JSetting), "application/json");
        }




        //GET: FrontEndDataTables/DDFormConfig
        //public ActionResult DDFormConfig(int DataFormConfigID)
        //{
        //    var _config = db.DDFormConfigs.Find(DataFormConfigID);
        //    _config.DDFormElements = _config.DDFormElements.OrderBy(m => m.DisplayOrder).ToList();

        //    var returnObj = _config;


        //    JsonSerializerSettings JSetting = new JsonSerializerSettings()
        //    {
        //        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        //    };

        //    return Content(JsonConvert.SerializeObject(returnObj, JSetting), "application/json");
        //}




        //取得下拉選單的項目
        [HttpPost]
        public ActionResult DDForm_SelectList_ByRefTable(string RefTable, string Text_FieldName, string Value_FieldName)
        {



            var data4SelectList = db.SP_DDForm_SelectList_ByRefTable(RefTable, Text_FieldName, Value_FieldName);


            var returnObj =
            new
            {
                data = data4SelectList//分頁後的資料 
            };


            JsonSerializerSettings JSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return Content(JsonConvert.SerializeObject(returnObj, JSetting), "application/json");
        }





        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

    }
}