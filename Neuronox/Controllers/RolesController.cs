using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Neuronox.Models;

namespace Neuronox.Controllers
{
    public class RolesController : Controller
    {
        private CMSEntities db = new CMSEntities();

        /// <summary>
        /// Render all of Roles. 
        /// </summary>
        /// <returns></returns>
        [ChildActionOnly]
        public ActionResult RoleFormGroupHTML()
        {
            return PartialView(db.Role.ToList());
        }




        // GET: Roles
        public ActionResult Index()
        {
            return View(db.Role.ToList());
        }

        // GET: Roles/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Role role = db.Role.Find(id);
            if (role == null)
            {
                return HttpNotFound();
            }
            return View(role);
        }

    }
}