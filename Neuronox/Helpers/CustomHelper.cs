using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.WebPages;
using Neuronox.Models;

namespace Neuronox.Helpers
{

    public static class CustomHelpers
    {
        private static CMSEntities db = new CMSEntities();


        public static IHtmlString MyFile(this HtmlHelper helper, string id)
        {
            TagBuilder tb = new TagBuilder("input");
            tb.Attributes.Add("type", "file");
            tb.Attributes.Add("id", id);
            return new MvcHtmlString(tb.ToString());
        }

        public static IHtmlString MyLabel(this HtmlHelper helper, string target, string text)
        {
            return new MvcHtmlString(String.Format("<label for='{0}'>{1}</label>", target, text));
        }




        public static IHtmlString AyuHTMLEditor(this HtmlHelper helper, int menuID, string partialHTML_No, string lang, Func<object, HelperResult> renderHTML, object getThis)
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

            return new MvcHtmlString(String.Format(@"<div data-mid=""{0}"" data-phno=""{1}"" data-lang=""{2}"">{3}</div>"
                                    , menuID, partialHTML_No, lang, _html));
        }


    }

}