using Neuronox.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Neuronox.ViewModel
{
    //public class WebMenu
    //{
    //    public int MenuID { get; set; }
    //    public int? PMenuID { get; set; }
    //    public string GroupName { get; set; }
    //    public string Name_Text { get; set; }
    //    public string Name_HTML { get; set; }
    //    public int LayerLevel { get; set; }
    //    public string A_Tag_Href { get; set; }
    //    public string A_Tag_Target { get; set; }
    //    public string IconClass { get; set; }
    //    public int IsActive { get; set; }
    //    public int? Priority { get; set; }
    //    public string Remark { get; set; }
    //}
    public class WebMenuList
    {
        public Menu MenuLevel_1 { get; set; }
        public List<Menu> MenuLevel_2 { get; set; }
    }
}