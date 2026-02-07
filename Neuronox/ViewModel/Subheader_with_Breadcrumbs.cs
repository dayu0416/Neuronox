using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Neuronox.ViewModel
{
    public class Breadcrumb
    {
        public string LinkText { get; set; }
        public string Link { get; set; }
        public bool IsActive { get; set; }
    }

    public class SubheaderAndBreadcrumbs
    {

        public bool IsSubheaderHidden { get; set; }
        public string Subheader__title { get; set; }
        public List<Breadcrumb> Breadcrumbs = new List<Breadcrumb>();


    }
}