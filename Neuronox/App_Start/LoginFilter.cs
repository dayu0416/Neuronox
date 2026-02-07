using System;
using System.Diagnostics;
using System.Web;
using System.Web.Mvc;

using System.Data;
using System.Data.SqlClient;

namespace Neuronox
{
    public class MyAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {

            if (httpContext.Session["AccountID"] == null)
                return false;
            else
                return true;
        }


        //protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        //{
        //    filterContext.Result = new RedirectResult("~/Login");
        //}

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {

            if (!filterContext.HttpContext.Request.IsAuthenticated)
            {

                string rawUrl = filterContext.HttpContext.Request.RawUrl;

                string loginUrl = null;

                if (!String.IsNullOrEmpty(rawUrl)) { 
                    loginUrl = "~/Login?ReturnUrl=" + System.Web.HttpUtility.UrlEncode(rawUrl);
                    filterContext.HttpContext.Response.Redirect(loginUrl);

                }



                //string actionName = filterContext.ActionDescriptor.ActionName;
                //string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;

                //string authUrl = controllerName + "/" + actionName;

                //string loginUrl = null;

                //if (!String.IsNullOrEmpty(actionName))
                //    loginUrl = "~/Login?ReturnUrl=" + System.Web.HttpUtility.UrlEncode(authUrl); 

                //if (!String.IsNullOrEmpty(controllerName))
                //    filterContext.HttpContext.Response.Redirect(loginUrl);
            }

            //else do normal process
            base.HandleUnauthorizedRequest(filterContext);

        }
    }


}