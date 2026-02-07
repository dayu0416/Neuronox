using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.WebPages;
using Neuronox.Models;

namespace Neuronox.Utilities
{
    public class Ayu
    {
        private  CMSEntities db = new CMSEntities();

        public IHtmlString PartialHTML_Render(int menuID, string partialHTML_No, string lang, Func<object, HelperResult> renderHTML, object getThis)
        {
            string _html;

            var partialHTML = db.PartialHTML.Where(m => m.No == partialHTML_No && m.MenuID == menuID).FirstOrDefault();
            if (partialHTML == null)
            {
                _html = renderHTML(getThis).ToHtmlString();
            }
            else
            {
                _html = partialHTML.HTML;
            }

            return new MvcHtmlString(_html);
        }

        public IHtmlString PartialHTML_TextEditor(int menuID, string partialHTML_No, string lang, Func<object, HelperResult> renderHTML, object getThis)
        {
            string _html;

            var partialHTML = db.PartialHTML.Where(m => m.No == partialHTML_No && m.MenuID == menuID).FirstOrDefault();
            if (partialHTML == null)
            {
                _html = renderHTML(getThis).ToHtmlString();
            }
            else
            {
                _html = partialHTML.HTML;
            }


            return new MvcHtmlString(string.Format(@"<div data-mid=""{0}"" data-phno=""{1}"" data-lang=""{2}"">{3}</div>"
                        , menuID, partialHTML_No, lang, _html));
        }

    }

}