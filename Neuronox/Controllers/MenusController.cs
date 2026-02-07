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
    public class MenusController : Controller
    {
        private CMSEntities db = new CMSEntities();

        // GET: Menus
        public ActionResult List()
        {
            return View(db.Menu.Where(m => m.PMenuID == null).OrderBy(x => x.Priority).ToList());
        }

        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisMenu(int menuID)
        {
            return PartialView(db.Menu.Where(m => m.GroupName == "backend").FirstOrDefault(m => m.MenuID == menuID));
        }

        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisHeadMenu(int menuID)
        {
            return PartialView(db.Menu.Where(m => m.GroupName == "headMenu").FirstOrDefault(m => m.MenuID == menuID));
        }

        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisFooterMenu(int menuID)
        {
            return PartialView(db.Menu.Where(m => m.GroupName == "footerMenu").FirstOrDefault(m => m.MenuID == menuID));
        }


        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisMenuAside(int menuID)
        {
            return PartialView(db.Menu.Where(m => m.GroupName == "backend" && m.IsActive ==1).FirstOrDefault(m => m.MenuID == menuID));
        }

        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisMenu4Service(int MenuID)
        {
            return PartialView(db.Menu.Find(MenuID));
        }

        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisMenu4Case(int MenuID)
        {
            return PartialView(db.Menu.Find(MenuID));
        }

        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisMenu4Blog(int MenuID)
        {
            return PartialView(db.Menu.Find(MenuID));
        }

        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisMenu4ServiceListByType(int MenuID)
        {
            return PartialView(db.Menu.Find(MenuID));
        }

        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisMenu4CaseListByType(int MenuID)
        {
            return PartialView(db.Menu.Find(MenuID));
        }

        /// <summary>
        /// Render one level of a menu. The view will call this action for each child making this render recursively.
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult ThisMenu4BlogListByType(int MenuID)
        {
            return PartialView(db.Menu.Find(MenuID));
        }


        [HttpPost]
        public ActionResult Ajax_Create([Bind(Exclude = "MenuID")]Menu menu)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            if (ModelState.IsValid == false)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料填寫未完善!";
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        SubmitStatus.ErrorHtmlMsg += "<div>" + error.ErrorMessage + "</div>";
                    }
                }
            }
            else
            {
                try
                {
                    db.Menu.Add(menu);
                    db.SaveChanges();
                    SubmitStatus.IsSuccess = true;
                }
                catch (Exception e)
                {
                    SubmitStatus.IsSuccess = false;
                    SubmitStatus.ErrorMsg = "資料新增失敗!";
                    throw;
                }
            }


            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public ActionResult Ajax_Del(int ID = 0)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {

                var menu = db.Menu.Find(ID);
                db.Menu.Remove(menu);
                db.SaveChanges();

                SubmitStatus.IsSuccess = true;
            }
            catch (Exception)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料刪除失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        public ActionResult Ajax_GetDetail(int ID = 0)
        {



            var menu = db.Menu.Find(ID);


            JsonSerializerSettings JSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            };

            return Content(JsonConvert.SerializeObject(menu, JSetting), "application/json");


        }



        [HttpPost]
        public ActionResult Ajax_Edit(Menu menu)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();

            if (ModelState.IsValid == false)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料填寫未完善!";
                foreach (ModelState modelState in ViewData.ModelState.Values)
                {
                    foreach (ModelError error in modelState.Errors)
                    {
                        SubmitStatus.ErrorHtmlMsg += "<div>" + error.ErrorMessage + "</div>";
                    }
                }
            }
            else
            {
                try
                {

                    db.Entry(menu).State = EntityState.Modified;
                    db.Entry(menu).Property(o => o.Priority).IsModified = false;
                    db.SaveChanges();

                    SubmitStatus.IsSuccess = true;
                }
                catch (Exception)
                {
                    SubmitStatus.IsSuccess = false;
                    SubmitStatus.ErrorMsg = "資料編修失敗!";
                    throw;
                }
            }




            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }


        [HttpPost]
        public ActionResult Ajax_changeSortAndParent(SortAndParentData sortAndParentData)
        {
            SubmitStatus SubmitStatus = new SubmitStatus();
            try
            {

                var thisMenu = db.Menu.Find(sortAndParentData.MenuID);

                thisMenu.PMenuID = sortAndParentData.ToPMenuID;



                db.Entry(thisMenu).State = EntityState.Modified;



                int _priority = 0;



                List<Menu> MenuArray = new List<Menu>();

                foreach (int value in sortAndParentData.SameLayerOrderedMenuIdList)
                {
                    Menu _menu = db.Menu.Find(value);
                    _menu.Priority = _priority++;
                    MenuArray.Add(_menu);
                }

                foreach (Menu _menu in MenuArray)
                {
                    db.Entry(_menu).State = EntityState.Modified;
                }


                //db.Menu.Where(x => sortAndParentData.SameLayerOrderedMenuIdList.Contains(x.MenuID))
                //    .ToList()
                //    .ForEach(a =>
                //                {
                //                    a.Priority = _priority++;
                //                }
                //            );

                db.SaveChanges();




                SubmitStatus.IsSuccess = true;
            }
            catch (Exception)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料編修失敗!";
                throw;
            }

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);


        }

        public class SortAndParentData
        {
            public int MenuID { get; set; }
            public int? FromPMenuID { get; set; }
            public int? ToPMenuID { get; set; }
            public List<int> SameLayerOrderedMenuIdList { get; set; }
        }

        [HttpPost]
        public ActionResult Ajax_UpdateRolesOfTheMenu(int MenuID, List<int> RoleID)
        {

            SubmitStatus SubmitStatus = new SubmitStatus();

            try
            {
                var query = db.MenuRole.Where(x => x.MenuID == MenuID);
                db.MenuRole.RemoveRange(query);


                foreach (var thisRoleID in RoleID ?? Enumerable.Empty<int>())
                {
                    MenuRole beAdd = new MenuRole
                    {
                        MenuID = MenuID,
                        RoleID = thisRoleID
                    };

                    db.MenuRole.Add(beAdd);

                }

                db.SaveChanges();
                //var menu = db.Menu.Find(ID);
                //db.Menu.Remove(menu);
                //db.SaveChanges();

                SubmitStatus.IsSuccess = true;
            }
            catch (Exception)
            {
                SubmitStatus.IsSuccess = false;
                SubmitStatus.ErrorMsg = "資料刪除失敗!";
                throw;
            }

            db.Dispose();

            return Json(SubmitStatus, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult Ajax_GetRolesOfTheMenu(int ID = 0)
        {

            //var RoleList = db.MenuRole.Select(x => new { x.RoleID }).ToList();

            var RoleList = from R in db.MenuRole
                           where R.MenuID == ID
                           select new
                           {
                               R.RoleID
                           };

            return Content(JsonConvert.SerializeObject(RoleList), "application/json");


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