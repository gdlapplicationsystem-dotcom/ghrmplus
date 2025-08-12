
#region Usings

using AutoMapper;
using gHRM.Core.Filters.PerformanceEvaluations;
using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration.PerformanceEvaluations;
using gHRM.Service.PerformanceEvaluations;
using gHRM.Web.Helpers;
using gHRM.Web.Infrastructure.Date;
using gHRM.Web.ViewModels.PerformanceEvaluations;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

#endregion

namespace gHRM.Web.Controllers.PerformanceEvaluations
{
    public class PerformanceEvaluationController : BaseController
    {
        #region Private Variables      

        private readonly IPerformanceEvaluationService performanceEvaluationService;

        #endregion

        #region Ctor
        public PerformanceEvaluationController(
            IPerformanceEvaluationService performanceEvaluationService
            )
        {
            this.performanceEvaluationService = performanceEvaluationService;
        }

        #endregion

        #region Listing

        public ActionResult Listing()
        {
            var filter = new PerformanceEvaluationSearchFilter
            {

            };

            var model = new PerformanceEvaluationListViewModel
            {
                SearchFilter = filter,
                Years = DateHelper.GetYears(3, 15),
                Months = DateHelper.GetMonths()
            };

            return View(model);
        }

        #endregion

        #region Manage

        public ActionResult Manage(int? performanceEvaluationId,string employeeCode)
        {
            var model = new AddOrEditPerformanceEvaluationViewModel
            {
                Years = DateHelper.GetYears(3, 15),
                Months = DateHelper.GetMonths()
            };

            if (!(performanceEvaluationId > 0))
                return View(model);

            var existingPerformanceEvaluation = performanceEvaluationService.GetById((int)performanceEvaluationId);

            if (existingPerformanceEvaluation==null)
                return View(model);

            //mapp object with model
            model =Mapper.Map< PerformanceEvaluation, AddOrEditPerformanceEvaluationViewModel>(existingPerformanceEvaluation);
            model.EmployeeCode = employeeCode;
            model.Years = DateHelper.GetYears(3, 15);
            model.Months = DateHelper.GetMonths();

            return View(model);
        }

        #endregion

        #region Ajax Calls        

        public JsonResult GetPerformanceEvaluation(int id)
        {
            var single = performanceEvaluationService.GetById(id);
            if (single == null)
                return Json(new { isSuccess = false }, JsonRequestBehavior.AllowGet);

            return Json(new { data = single, isSuccess = true }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPerformanceEvaluationListing([DataSourceRequest]DataSourceRequest request,
             string FilterColumn, string FilterValue, int year, int month, string employeeCode)
        {
            int? branchId = null;
            int? officeId = null;

            var filter = new PerformanceEvaluationSearchFilter
            {
                Year = year,
                Month = month,
                EmployeeCode = employeeCode,
                BranchId = branchId,
                OfficeId = officeId
            };

            var listing = performanceEvaluationService.GetByPerformanceEvaluationByFilter(filter);
            DataSourceResult result = listing.ToDataSourceResult(request);
            return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Manage(AddOrEditPerformanceEvaluationViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { type = "warning", message = "You must fill all the asteric(*) required fields." },
                            JsonRequestBehavior.AllowGet);

            var response = new GlobalResponse<PerformanceEvaluation>();

            var newPerformanceEvaluationViewModel =
                             Mapper.Map<AddOrEditPerformanceEvaluationViewModel, PerformanceEvaluation>(model);

            long createdBy = Convert.ToInt64(SessionHelper.LoggedInEmployeeID);
            newPerformanceEvaluationViewModel.CreatedBy = createdBy;
            newPerformanceEvaluationViewModel.IsActive = true;

            var exisingPerformanceEvaluation = performanceEvaluationService.GetByYearMonthAndEmployeeId(model.EvaluationYear, model.EvaluationMonth, model.EmployeeId);

            if (exisingPerformanceEvaluation != null)
            {
                long updatedBy = Convert.ToInt64(SessionHelper.LoggedInEmployeeID);
                newPerformanceEvaluationViewModel.UpdatedBy = updatedBy;
                newPerformanceEvaluationViewModel.PerformanceEvaluationId = exisingPerformanceEvaluation.PerformanceEvaluationId;

                //let's update [PerformanceEvaluation]
                response = performanceEvaluationService.Update(newPerformanceEvaluationViewModel);

                if (!response.IsSuccess)
                    return Json(new { type = "warning", message = response.Message },
                                 JsonRequestBehavior.AllowGet);

                return Json(new { type = "success", message = response.Message, performanceEvaluationId = response.Result.PerformanceEvaluationId },
                                  JsonRequestBehavior.AllowGet);
            }

            //let's add into [PerformanceEvaluation]
            response = performanceEvaluationService.Create(newPerformanceEvaluationViewModel);

            if (!response.IsSuccess)
                return Json(new { type = "warning", message = response.Message },
                             JsonRequestBehavior.AllowGet);

            return Json(new { type = "success", message = response.Message, performanceEvaluationId = response.Result.PerformanceEvaluationId },
                              JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult Delete(int id)
        {
            var performanceEvaluation = performanceEvaluationService.GetById(id);

            if (performanceEvaluation == null)
                return Json(new { type = "success", message = "Warning, Performance Evaluation not found!" },
                             JsonRequestBehavior.AllowGet);

            long updatedBy = Convert.ToInt64(SessionHelper.LoggedInEmployeeID);
            performanceEvaluation.UpdatedBy = updatedBy;

            var response = performanceEvaluationService.Delete(performanceEvaluation);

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
