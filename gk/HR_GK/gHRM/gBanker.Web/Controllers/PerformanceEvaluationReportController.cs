using gHRM.Service.StoreProcedure;
using gHRM.Web.CommonDropdown;
using gHRM.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers
{
    public class PerformanceEvaluationReportController : Controller
    {
        private readonly IEmployeeSPService employeeSPService;
        public CommonDynamicDropDown commonDynamicDropDown;

        public PerformanceEvaluationReportController(IEmployeeSPService employeeSPService)
        {
            this.employeeSPService = employeeSPService;
            commonDynamicDropDown = new CommonDynamicDropDown();
        }

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult PerformanceEvaluationHistory()
        {
            var model = new PerformanceEvaluationViewModel();
            model.OfficeTypeList = commonDynamicDropDown.GetOfficeTypeList();
            model.ZoneList = commonDynamicDropDown.GetZoneOfficeList();
            model.AreaList = commonDynamicDropDown.ddlInitial();
            model.UnitList = commonDynamicDropDown.ddlInitial();
            return View(model);
        }
    }
}