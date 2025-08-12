#region Usings

using AutoMapper;
using gHRM.Data.CodeFirstMigration.WelfareFund;
using gHRM.Service;
using gHRM.Service.WelfareFund;
using gHRM.Web.Helpers;
using gHRM.Web.Infrastructure.Date;
using gHRM.Web.ViewModels.WelfareFund.StaffWelfareFundConfiguration;
using gHRM.Web.ViewModels.WelfareFund.StaffWelfareFundSettings;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

#endregion

namespace gHRM.Web.Controllers.WelfareFund
{
    public class StaffWelfareFundConfigurationController : BaseController
    {
        #region Private Variables      
        private readonly IStaffWelfareFundSettingService staffWelfareFundSettingService;
        private readonly IStaffWelfareFundConfigurationService staffWelfareFundConfigurationService;
        private readonly IEmployeeService employeeService;

        #endregion

        #region Ctor
        public StaffWelfareFundConfigurationController(
            IStaffWelfareFundSettingService staffWelfareFundSettingService,
            IStaffWelfareFundConfigurationService staffWelfareFundConfigurationService,
            IEmployeeService employeeService
            )
        {
            this.staffWelfareFundSettingService = staffWelfareFundSettingService;
            this.staffWelfareFundConfigurationService = staffWelfareFundConfigurationService;
            this.employeeService = employeeService;
        }

        #endregion

       
        #region Listing

        public ActionResult Index()
        {
            var model = new StaffWelfareFundConfigurationViewModel();
            MapDropDownList(model);
            return View(model);
        }

        #endregion

        #region Ajax Calls      



        [HttpPost]
        public ActionResult Configure(StaffWelfareFundConfigurationViewModel model)

            //int year, int month, int staffWellfareFundSettingsId)
        {
            try
            {
                long createUser = Convert.ToInt64( SessionHelper.LoggedInEmployeeID);

                // Generate member list
                if (model.StaffWelfareFundSettingId <= 0)
                    return Json(new { type = "warning", errorLisings = false, message = "No Staff Welfare Fund Setting found" },
                              JsonRequestBehavior.AllowGet);

                var resonse = staffWelfareFundConfigurationService.ConfigureStaffWelfareFund(model.CollectionYear, model.CollectionMonth, model.StaffWelfareFundSettingId, model.CreateUser);
                if (!resonse.IsSuccess)
                    return Json(new { type = "warning", message = resonse.Message },
                             JsonRequestBehavior.AllowGet);

                return Json(new { type = "success", message = resonse.Message },
                              JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }



        [HttpPost]
        public JsonResult Update(StaffWelfareFundConfigurationViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { type = "warning", message = "You must fill all the asteric(*) required fields." },
                            JsonRequestBehavior.AllowGet);


            var newStaffWelfareFundConfigurationViewModel =
                             Mapper.Map<StaffWelfareFundConfigurationViewModel, StaffWelfareFundConfiguration>(model);
            long createdBy = Convert.ToInt64(SessionHelper.LoggedInEmployeeID);
            
            var employees = employeeService.GetAll().Select(x => x).ToList();
            foreach (var employee in employees)
            {
                newStaffWelfareFundConfigurationViewModel.EmployeeId = Convert.ToInt32(employee.EmployeeId);
                newStaffWelfareFundConfigurationViewModel.StaffWelfareFundSettingId = model.StaffWelfareFundSettingId;
                newStaffWelfareFundConfigurationViewModel.CollectionDate = DateTime.Now;
                newStaffWelfareFundConfigurationViewModel.CreateUser = createdBy;
                newStaffWelfareFundConfigurationViewModel.IsActive = true;
                var response = staffWelfareFundConfigurationService.Create(newStaffWelfareFundConfigurationViewModel);
            }
            
            return Json(new { type = "success", message = "success" },
                              JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Private Methods

        private void MapDropDownList(StaffWelfareFundConfigurationViewModel model)
        {
            var staffWelfareFundSettingList = staffWelfareFundSettingService.GetAll();
            var viewstaffWelfareFundSettingList = staffWelfareFundSettingList.Select(x => x).ToList().Select(x => new SelectListItem
            {
                Value = x.StaffWelfareFundSettingId.ToString(),
                Text = GetDeductionAmountWithConfiguration(x)
            });
            var staffWelfareFundSetting_items = new List<SelectListItem>();
            staffWelfareFundSetting_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            staffWelfareFundSetting_items.AddRange(viewstaffWelfareFundSettingList);
            model.StaffWelfareFundSettingList = staffWelfareFundSetting_items;

            model.YearList = DateHelper.GetYears(3, 15);
            model.MonthList = DateHelper.GetMonths();
        }

        private string GetDeductionAmountWithConfiguration(StaffWelfareFundSetting staffWelfareFundSetting)
        {
            var deductionAmount = "";
            var isPercentage = staffWelfareFundSetting.IsPercentage ? "%" : "Tk";

            deductionAmount = $"{staffWelfareFundSetting.DeductionAmount} {isPercentage}";

            return deductionAmount;
        }

        #endregion
    }
}
