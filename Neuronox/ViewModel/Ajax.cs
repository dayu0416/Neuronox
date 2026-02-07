using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Neuronox.ViewModel
{
    public class SubmitStatus
    {
        public bool IsSuccess { get; set; }
        public string ErrorMsg { get; set; } = "";
        public string ErrorHtmlMsg { get; set; } = "";
    }

    public class ReStatus
    {
        public bool IsSuccess { get; set; }
        public string MSG { get; set; }
        public string thisVal { get; set; }
    }
}