using gHRM.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers.Security
{
    public class AppController : Controller
    {
        public ActionResult HRM()
        {
            return SwitchApp("HRM");
        }

        public ActionResult Pharmacy()
        {
            return SwitchApp("Pharmacy");
        }

        public ActionResult FixedAsset()
        {
            return SwitchApp("FixedAsset");
        }

        private ActionResult SwitchApp(string Name)
        {
            try
            {
                SessionHelper.ActiveApp = Name;

                if (string.IsNullOrEmpty(SessionHelper.EmployeeFullName))
                {
                    return Redirect("/Account/Login");
                }
                return Redirect("/");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}