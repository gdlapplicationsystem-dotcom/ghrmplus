using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels
{
    public class BaseAPIResponseViewModel
    {
        public BaseAPIResponseViewModel()
        {
            message = "";
        }
        public bool success { get; set; }
        public string message { get; set; }
    }
}