
#region Usings

using AutoMapper;
using gHRM.Data.CodeFirstMigration.WelfareFund;
using gHRM.Service.WelfareFund;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels.WelfareFund.StaffWelfareFundSettings;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Web.Mvc;

#endregion

namespace gHRM.Web.Controllers.WelfareFund
{
    public class StaffWelfareFundSettingController : BaseController
    {
        #region Private Variables      

        private readonly IStaffWelfareFundSettingService staffWelfareFundSettingService;

        #endregion

        #region Ctor
        public StaffWelfareFundSettingController(
            IStaffWelfareFundSettingService staffWelfareFundSettingService             
            )
        {
            this.staffWelfareFundSettingService = staffWelfareFundSettingService;
        }

        #endregion

        #region Listing

        public ActionResult Index()
        {
            var model = new StaffWelfareFundSettingViewModel { };

            return View(model);
        }

        #endregion

        #region Ajax Calls

        public JsonResult GetStaffWelfareFundSetting(int id)
        {
            var single = staffWelfareFundSettingService.GetById(id);
            if(single==null)
                return Json(new { isSuccess = false }, JsonRequestBehavior.AllowGet);

            return Json(new { data = single, isSuccess = true }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetStaffWelfareFundSettingListing([DataSourceRequest]DataSourceRequest request, 
             string searchTerm,string FilterColumn, string FilterValue)
        {
            var listing = staffWelfareFundSettingService.GetAll();
            DataSourceResult result = listing.ToDataSourceResult(request);
            return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult AddNew(StaffWelfareFundSettingViewModel model)
        {
            if(!ModelState.IsValid)
                return Json(new { type = "warning", message = "You must fill all the asteric(*) required fields." },
                            JsonRequestBehavior.AllowGet);

            var newStaffWelfareFundSettingViewModel=
                             Mapper.Map<StaffWelfareFundSettingViewModel, StaffWelfareFundSetting>(model);

            long createdBy = Convert.ToInt64(SessionHelper.LoggedInEmployeeID);
            newStaffWelfareFundSettingViewModel.CreateUser = createdBy;
            newStaffWelfareFundSettingViewModel.IsActive = true;

            var response = staffWelfareFundSettingService.Create(newStaffWelfareFundSettingViewModel);

            if(!response.IsSuccess)
                return Json(new { type = "warning", message = response.Message },
                             JsonRequestBehavior.AllowGet);

            return Json(new { type = "success", message = response.Message },
                              JsonRequestBehavior.AllowGet);
        }
       
        [HttpPost]
        public JsonResult Update(StaffWelfareFundSettingViewModel model)
        {
            var newStaffWelfareFundSettingViewModel =
                              Mapper.Map<StaffWelfareFundSettingViewModel, StaffWelfareFundSetting>(model);

            long updatedBy = Convert.ToInt64(SessionHelper.LoggedInEmployeeID);
            newStaffWelfareFundSettingViewModel.UpdateUser = updatedBy;
            newStaffWelfareFundSettingViewModel.IsActive = true;

            var response = staffWelfareFundSettingService.Update(newStaffWelfareFundSettingViewModel);

            if (!response.IsSuccess)
                return Json(new { type = "warning", message = response.Message },
                             JsonRequestBehavior.AllowGet);

            return Json(new { type = "success", message = response.Message },
                              JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult Delete(int id)
        {
            var staffWelfareFundSetting = staffWelfareFundSettingService.GetById(id);

            if(staffWelfareFundSetting==null)
                return Json(new { type = "success", message = "Warning, Staff Welfare Fund Setting not found!" },
                             JsonRequestBehavior.AllowGet);

            long updatedBy = Convert.ToInt64(SessionHelper.LoggedInEmployeeID);
            staffWelfareFundSetting.UpdateUser = updatedBy;

            var response = staffWelfareFundSettingService.Delete(staffWelfareFundSetting);

            if (!response.IsSuccess)
                return Json(new { type = "warning", message = response.Message },
                             JsonRequestBehavior.AllowGet);

            return Json(new { type = "success", message = response.Message },
                              JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Private Methods


        #endregion
    }
}
