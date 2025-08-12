using gHRM.Core.Utilities.Constants;
using gHRM.Data.CodeFirstMigration;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Web.CommonDropdown;
using gHRM.Web.Helpers;
using gHRM.Web.Reports;
using gHRM.Web.Reports.Leave;
using gHRM.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers
{
    public class LeaveReportController : BaseController
    {
        private readonly IEmployeeSPService employeeSPService;
        private readonly IOfficeTypeService officeTypeService;
        private readonly IOfficeService officeService;
        private readonly IEmployeeService employeeService;
        private readonly ICompanyService companyService;

        public CommonStaticDropDown commonStaticDropDown;
        public CommonDynamicDropDown commonDynamicDropDown;

        public LeaveReportController(
            IEmployeeSPService employeeSPService,
            IOfficeTypeService officeTypeService,
            IOfficeService officeService,
            ICompanyService companyService,
            IEmployeeService employeeService)
        {
            this.employeeSPService = employeeSPService;
            this.officeTypeService = officeTypeService;
            this.officeService = officeService;
            this.employeeService = employeeService;
            this.companyService = companyService;

            commonStaticDropDown = new CommonStaticDropDown();
            commonDynamicDropDown = new CommonDynamicDropDown();
        }

        public ActionResult EmployeeWiseLeave2()
        {
            return View();
        }

        public ActionResult EmployeeWiseLeave()
        {
            return View();
        }

        public ActionResult EmployeeWiseLeaveReportPrint2(string dateFrom, string dateTo, string employeeCode)
        {
            try
            {
                string empCode;

                using (var db = new gHRMDBContext())
                {
                    if (string.IsNullOrWhiteSpace(employeeCode))
                    {
                        empCode = db.Employees
                                    .Where(z => z.EmployeeId == LoggedInEmployeeId)
                                    .Select(k => k.EmployeeCode)
                                    .FirstOrDefault();
                    }
                    else
                    {
                        empCode = employeeCode;
                    }
                }

                empCode = string.IsNullOrWhiteSpace(empCode) ? "0" : empCode;

                var paramValues = new List<Service.ReportExecutionService.ParameterValue>
        {
            new Service.ReportExecutionService.ParameterValue { Name = "CompanyName", Value = SessionHelper.CompanyName },
            new Service.ReportExecutionService.ParameterValue { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress },
            new Service.ReportExecutionService.ParameterValue { Name = "EmployeeCode", Value = empCode },
            new Service.ReportExecutionService.ParameterValue { Name = "Employee_Code", Value = empCode },
            new Service.ReportExecutionService.ParameterValue { Name = "DateFrom", Value = dateFrom },
            new Service.ReportExecutionService.ParameterValue { Name = "DateTo", Value = dateTo },
            new Service.ReportExecutionService.ParameterValue { Name = "Date_From", Value = dateFrom },
            new Service.ReportExecutionService.ParameterValue { Name = "Date_To", Value = dateTo }
        };

                PrintSSRSReport("/gHRMPlus_Reports/LeaveSummeryAndDetails", paramValues.ToArray());

                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                var errorMessage = SessionHelper.UserFullName.ToLower().Contains("super")
                    ? ex.Message
                    : "No Data Found";

                return Json(new { Result = "ERROR", Message = errorMessage }, JsonRequestBehavior.AllowGet);
            }
        }




        public void MapDropdownForLeaveReport(LeaveReportViewModel model)
        {
            var reportList = new List<SelectListItem>();
            reportList.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            //reportList.Add(new SelectListItem() { Text = "Leave Status Monthly", Value = "LSM" });
            //reportList.Add(new SelectListItem() { Text = "Leave Status Yearly", Value = "LSY" });
            //reportList.Add(new SelectListItem() { Text = "Employee Wise Leave Statement", Value = "ELS" });
            //reportList.Add(new SelectListItem() { Text = "Employee Leave Encashment Report", Value = "ELE" });


            reportList.Add(new SelectListItem() { Text = "Employee Wise Leave Summary And Details", Value = "EWLSUMD" });
            //reportList.Add(new SelectListItem() { Text = "Employee Leave Encashment Report", Value = "ELE" });

            model.ReportTypeList = reportList;

            var yearList = new List<SelectListItem>();
            yearList.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            yearList.Add(new SelectListItem() { Text = (DateTime.Today.Year).ToString(), Value = (DateTime.Today.Year).ToString() });
            yearList.Add(new SelectListItem() { Text = ((DateTime.Today.Year) - 1).ToString(), Value = ((DateTime.Today.Year) - 1).ToString() });
            model.YearList = yearList;

            var monthList = new List<SelectListItem>();
            monthList.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            for (var i = 1; i <= 12; i++)
            {
                monthList.Add(new SelectListItem { Text = DateTimeFormatInfo.CurrentInfo.GetMonthName(i), Value = i.ToString() });
            }
            model.MonthList = monthList;

        }



        public ActionResult Index()
        {
            var model = new LeaveReportViewModel();
            MapDropdownForLeaveReport(model);
            model.OfficeTypeList = commonDynamicDropDown.GetOfficeTypeList();
            model.ZoneList = commonDynamicDropDown.GetZoneOfficeList();
            model.AreaList = commonDynamicDropDown.ddlInitial();
            model.UnitList = commonDynamicDropDown.ddlInitial();
            return View(model);
        }

        public ActionResult LeaveStatementYearlyReportPrint(int Year, int? officeId, int? officeTypeId)
        {
            try
            {
                var DateFrom = new DateTime(Year, 1, 1);
                var DateTo = DateFrom.AddYears(1).AddDays(-1);
                var param = new { DateFrom = DateFrom, DateTo = DateTo };
                var Data = employeeSPService.GetDataWithParameter(param, "leave.SP_LeaveStatementDetail_Test");
                var reportParam = new Dictionary<string, object>();
                var companyId = SessionHelper.CompanyID;
                var company = companyService.GetAll().Where(p => p.CompanyId == companyId).FirstOrDefault();

                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.PidimFoundation)
                {
                    ReportHelper.PrintReport("Leave/rpt_LeaveStatement_For_Pidim.rpt", Data.Tables[0], reportParam);
                    return Content(string.Empty);
                }

                ReportHelper.PrintReport("Leave/rpt_LeaveStatement.rpt", Data.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }


        public ActionResult LeaveStatementMonthlyReportPrint(int Year, int Month, int? officeId, int? officeTypeId)
        {
            try
            {
                var DateFrom = new DateTime(Year, Convert.ToInt32(Month), 1);
                var DateTo = DateFrom.AddMonths(1).AddDays(-1);
                var param = new { DateFrom = DateFrom, DateTo = DateTo, officeId = officeId, officeTypeId = officeTypeId };
                var Data = employeeSPService.GetDataWithParameter(param, "leave.SP_LeaveStatementMonthlyDetail");
                var reportParam = new Dictionary<string, object>();

                var companyId = SessionHelper.CompanyID;
                var company = companyService.GetAll().Where(p => p.CompanyId == companyId).FirstOrDefault();

                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.PidimFoundation)
                {
                    ReportHelper.PrintReport("leave/rpt_LeaveStatement_For_Pidim.rpt", Data.Tables[0], reportParam);
                }
                else
                {
                    ReportHelper.PrintReport("leave/rpt_LeaveStatement.rpt", Data.Tables[0], reportParam);
                }

                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }


        public ActionResult EmployeeELEncashmentListReportPrint()
        {
            try
            {
                var Data = employeeSPService.GetDataWithoutParameter("leave.SP_rpt_GetELEncashmentList");
                var reportParam = new Dictionary<string, object>();
                var organizationName = SessionHelper.CompanyCode;

                var canShowMDSignature = (organizationName == GHRMPlusCompanyConstants.GrameenCommunications);
                reportParam.Add("CanShowMDSignature", canShowMDSignature);

                if (SessionHelper.CompanyCode == GHRMPlusCompanyConstants.GrameenCommunications)
                {
                    ReportHelper.PrintReport("leave/rpt_EarnLeave_EncashmentListFor120.rpt", Data.Tables[0], reportParam);
                }
                else 
                {
                    ReportHelper.PrintReport("leave/rpt_EarnLeave_EncashmentList.rpt", Data.Tables[0], reportParam);
                }
                
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public ActionResult EmployeeWiseLeaveStatement(int Year, string EmployeeCode)
        {
            try
            {
                var DateFrom = new DateTime(Year, 1, 1);
                var DateTo = DateFrom.AddYears(1).AddDays(-1);
                var employeeId = employeeService.GetByCode(EmployeeCode.Trim()).EmployeeId;
                var param = new { EmployeeId = employeeId, DateFrom = DateFrom, DateTo = DateTo };

                var MainReport = employeeSPService.GetDataWithParameter(param, "leave.SP_RPT_EmployeeWiseLeaveStatement");
                var LeaveRecordSummery = employeeSPService.GetDataWithParameter(param, "leave.SP_RPT_GetLeaveStatementSummeryRecord");

                var subReportDB = new Dictionary<string, DataTable>();
                subReportDB.Add("LeaveRecordSummery", LeaveRecordSummery.Tables[0]);

                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintWithSubReport("Leave/rpt_EmployeeWiseLeaveStatement.rpt", MainReport.Tables[0], reportParam, subReportDB, new rpt_EmployeeWiseLeaveStatement());

                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
    }
}