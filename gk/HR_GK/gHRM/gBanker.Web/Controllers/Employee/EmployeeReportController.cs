#region Usings

using System.Data;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using gHRM.Web.ViewModels;
using gHRM.Core.Filters.Employee;
using gHRM.Core.Utilities;
using gHRM.Web.Infrastucture.Utility;
using Microsoft.Reporting.WebForms;
using System.Threading.Tasks;
using System.IO;
using ZXing;
using System.Drawing;
using System.Drawing.Imaging;
using Microsoft.Ajax.Utilities;
using System.Globalization;

#endregion

namespace gHRM.Web.Controllers
{
    public class EmployeeReportController : BaseController
    {
        #region Private Methods
       
        private readonly IEmployeeDocumentService employeeDocumentService;
        private readonly IEmployeeService employeeService;
        private readonly IEmployeeSPService employeeSpService;
        private readonly IOfficeService officeService;
        private readonly IOfficeTypeService officeTypeService;
        private readonly IEmployeeStatusService employeeStatusService;
        private readonly IEmployeeDepartmentService employeeDepartmentService;
        private readonly IEmployeeReportOptionService employeeReportOptionService;
        private readonly IEmployeeDesignationService employeeDesignationService;
        private readonly IEmployementTypeService employementTypeService;
        private readonly IEmployeeTrainingService employeeTrainingService;
        private readonly IEmployeeTranningDropDownService employeeTranningDropDownService;
        #endregion

        #region Ctor

        public EmployeeReportController(
            IEmployeeService employeeService,
            IEmployeeSPService employeeSpService,
            IOfficeService officeService,
            IOfficeTypeService officeTypeService,
            IEmployeeStatusService employeeStatusService,
            IEmployeeDepartmentService employeeDepartmentService,
            IEmployeeReportOptionService employeeReportOptionService,
            IEmployeeDesignationService employeeDesignationService,
            IEmployementTypeService employementTypeService,
            IEmployeeTrainingService employeeTrainingService,
            IEmployeeDocumentService employeeDocumentService,
            IEmployeeTranningDropDownService employeeTranningDropDownService

            )
        {
            this.employeeDocumentService = employeeDocumentService;
            this.employeeService = employeeService;
            this.employeeSpService = employeeSpService;
            this.officeService = officeService;
            this.officeTypeService = officeTypeService;
            this.employeeStatusService = employeeStatusService;
            this.employeeDepartmentService = employeeDepartmentService;
            this.employeeReportOptionService = employeeReportOptionService;
            this.employeeDesignationService = employeeDesignationService;
            this.employementTypeService = employementTypeService;
            this.employeeTrainingService = employeeTrainingService;
            this.employeeTranningDropDownService = employeeTranningDropDownService;
        }
        #endregion

        #region Events

        public ActionResult EmployeeReport()
        {
            var model = new EmployeeReportViewModel();
            MapDropdownForDropoutReasonList(model);
            MapDropdownForOfficeTypeList(model);
            MapDropdownForReport(model);

            return View(model);
        }

        public ActionResult EmployeeReport2()
        {
            var model = new EmployeeReportViewModel();
            MapDropdownForDropoutReasonList(model);
            MapDropdownForOfficeTypeList(model);
            MapDropdownForReport(model);

            return View(model);
        }


        public ActionResult EmployeeTrainingReport()
        {
            var model = new EmployeeReportViewModel();
            MapDropdownForReport(model);
            return View(model);
        }

        //EmpReportTypeId 1
        public ActionResult EmployeeWiseReportPrint(string empCode)
        {
            long employeeId = 0;
            try
            {
                var employee = employeeService.GetMany(p => p.EmployeeCode == empCode).FirstOrDefault();
                if (employee != null)
                {
                    employeeId = employee.EmployeeId;
                }

                var param = new { EmpID = employeeId };
                var mainReport = employeeSpService.GetDataWithParameter(param, "emp.rpt_CurrentProductEmplyee");
                var subReport = employeeSpService.GetDataWithParameter(param, "emp.rpt_RetProductEmpHistory");
                var subReportDb = new Dictionary<string, DataTable>();
                subReportDb.Add("rpt_EmployeeWiseProduct_Sub", subReport.Tables[0]);
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintWithSubReport("rpt_EmployeeWiseProduct.rpt", mainReport.Tables[0], reportParam, subReportDb);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 2
        public ActionResult BloodGroupWiseAllEmployeeReportPrint(string bloodGroup, int qType)
        {
            try
            {
                var param = new { BloodGroup = bloodGroup, QType = qType };
                var mainReport = employeeSpService.GetDataWithParameter(param, "emp.SP_RPT_EmpBloodGroup");
                var subReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_CountBloodGroup");
                var subReportDb = new Dictionary<string, DataTable>();
                subReportDb.Add("rpt_BloodGroupWiseAllEmployee_Sub", subReport.Tables[0]);
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintWithSubReport("Employee/rpt_BloodGroupWiseAllEmployee.rpt", mainReport.Tables[0], reportParam, subReportDb);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 3
        public ActionResult ChartOfBloodSummaryReportPrint()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_CountBloodGroup");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/rpt_ChartOfBloodSummary.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 4
        public ActionResult OfficeNameWiseEmployeeCount()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_EmpCount_OfficeNameWise");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/rpt_OfficeNameWiseEmployeeCountSummary.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 5
        public ActionResult OfficeTypeWiseEmployeeCount()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_EmpCount_OfficeTypeWise");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/rpt_OfficeTypeWiseEmployeeCountSummary.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 6
        public ActionResult GenderWiseEmployeeCount()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_GenderCountSummary");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/rpt_GenderWiseEmpCount.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 7
        public ActionResult AllDepartmentWiseEmployeeCount()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_AllDepWiseEmployee");
                var subReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_DepWiseEmpCount");
                var subReportDb = new Dictionary<string, DataTable>();
                subReportDb.Add("DepWiseEmpSum.rpt", subReport.Tables[0]);
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintWithSubReport("Employee/rpt_AllDepWiseEmployee.rpt", mainReport.Tables[0], reportParam, subReportDb);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 8
        public ActionResult DepartmentWiseTotalEmployeeCount()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_DepWiseEmpCount");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/rpt_DepWiseEmpSum.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 9
        public ActionResult DepartmentWiseTotalEmployeeGraphicalView()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_DepWiseEmpCount");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/rpt_GraphicalReportDepWiseEmpSum.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 10

        public ActionResult PayrollDesignationWiseEmployee()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_GetPayrollEmployeeCount");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/rpt_PayrollDesignationWiseEmpSummary.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 11
        public ActionResult EmployementTypeWiseEmployeeCount()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_GetEmploymentTypeNameWiseCount");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/rpt_EmploymentCountSummary_graph.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 12
        public ActionResult PayrollDesignationWiseInsuranceReport(string DateFrom, string DateTo)
        {
            try
            {
                var param = new { DateFrom = DateFrom, DateTo = DateTo };
                var mainReport = employeeSpService.GetDataWithParameter(param, "emp.SP_RPT_PayrollDesignationWishInsurance");
                var reportParam = new Dictionary<string, object>();
                reportParam.Add("DateFrom", DateFrom);
                reportParam.Add("DateTo", DateTo);
                ReportHelper.PrintReport("Employee/rpt_PayrollDesignationWishInsurance.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public ActionResult PayrollDesignationWiseInsuranceReportExcel(string DateFrom, string DateTo)
        {
            try
            {
                var param = new { DateFrom = DateFrom, DateTo = DateTo };
                var mainReport = employeeSpService.GetDataWithParameter(param, "emp.SP_RPT_PayrollDesignationWishInsurance");
                var reportParam = new Dictionary<string, object>();
                reportParam.Add("DateFrom", DateFrom);
                reportParam.Add("DateTo", DateTo);
                ReportHelper.ExportExcelReport("Employee/rpt_PayrollDesignationWishInsurance.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public ActionResult EmployeeBloodGroupReportExcel(string DateFrom, string DateTo)
        {
            try
            {
                var param = new { DateFrom = DateFrom, DateTo = DateTo };
                var mainReport = employeeSpService.GetDataWithParameter(param, "emp.SP_RPT_PayrollDesignationWishInsurance");
                var reportParam = new Dictionary<string, object>();
                reportParam.Add("DateFrom", DateFrom);
                reportParam.Add("DateTo", DateTo);
                ReportHelper.ExportExcelReport("Employee/rpt_PayrollDesignationWishInsurance.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public ActionResult EmployeeTrainingInfoReport(string DateFrom, string DateTo, string InstituteName, string TrainingTitle)
        {
            try
            {
                var param = new { DateFrom = DateFrom, DateTo = DateTo, InstituteName = InstituteName, TrainingTitle = TrainingTitle };
                var mainReport = employeeSpService.GetDataWithParameter(param, "emp.RPT_EmployeeTrainingReport");
                var reportParam = new Dictionary<string, object>();
                reportParam.Add("DateFrom", DateFrom);
                reportParam.Add("DateTo", DateTo);
                ReportHelper.PrintReport("Employee/rpt_EmployeeTrainingReport.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 13
        public ActionResult EmployeeExperienceReport()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_Employee_Experience_Info");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/rpt_EmployeeExperienceInfo.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        //EmpReportTypeId 14
        public ActionResult EmployeeDemographicReport()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_Employee_Demographic_Info");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/EmployeeDemographicReport.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        //EmpReportTypeId 16
        public ActionResult EmployeeServiceBookReport(string employeeCode, int? officeId, int? departmentId)
        {
            try
            {
                var filter = new EmployeeSearchFilter { EmployeeCode = employeeCode, OfficeId = officeId, DepartmentId = departmentId };

                var listings = employeeSpService.GetEmployeeServiceBookInfoListingByFilter(filter);

                //section 01 & 02: basic Information
                var mainReport = listings.ToDataTable();

                //section 03: servicce record and salary info
                var monthlySalaryForServiceBookListing = employeeSpService.GetMonthlySalaryForServiceBookListingByFilter(filter);
                var monthlySalaryForServiceBookReport = monthlySalaryForServiceBookListing.ToDataTable();

                //section 04: leave records
                filter.LeaveTypeId = 5; //==> Earn Leave=5
                var leaveRecordServiceBookListing = employeeSpService.GetLeaveRecordServiceBookListingByFilter(filter);
                var leaveRecordServiceBookReport = leaveRecordServiceBookListing.ToDataTable();

                //section 05: case history records
                var employeeWiseCaseHistoryListing = employeeSpService.GetEmployeeWiseCaseHistoryServiceBookListingByFilter(filter);
                var employeeWiseCaseHistoryReport = employeeWiseCaseHistoryListing.ToDataTable();

                var subReportDb = new Dictionary<string, DataTable>();
                subReportDb.Add("EmployeeServiceRecordReport", monthlySalaryForServiceBookReport);
                subReportDb.Add("LeaveRecordServiceBookReport", leaveRecordServiceBookReport);
                subReportDb.Add("EmployeeWiseCaseHistoryReport", employeeWiseCaseHistoryReport);

                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintWithSubReport("Employee/EmployeeServiceBookReport.rpt", mainReport, reportParam, subReportDb);

                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public ActionResult EmployeeCertificatesInformationReport(int EmployeeId, string copyname)
        {
            try
            {
                var sessionUserId = Convert.ToInt64(LoggedInEmployeeId);
                var param = new { EmployeeId = EmployeeId, copyname = copyname, LoggedInEmployeeId = sessionUserId };
                var dataSource = employeeSpService.GetDataWithParameter(param, "emp.SP_RPT_EmployeeCertificatesInformation");
                var dtCompanyInfo = WebHelper.GetCompanyInfo();

                var reportParam = new Dictionary<string, object>();
                reportParam.Add("copyname", copyname);
                
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";
                var reportPartialPath = "Employee/rpt_EmployeeCertificatesInformation.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, dataSource.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeeSignatureReportList()
        {
            try
            {
                var MainReport = employeeSpService.GetDataWithoutParameter("emp.SP_RPT_PROFILE_EmployeeSignature");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/EmployeeSignatureReport.rpt", MainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        
        /*
        public ActionResult EmployeeTransferHistory(string Code)
        {
            var model = new EmployeeOtherInformationViewModel();
            model.EmployeeCode = Code;

           
            return View(model);
        }

        public ActionResult IndividualEmployeePostingHistory(string EmployeeCode)
        {
            try
            {
                var param = new { EmployeeCode = EmployeeCode };

                var mainReport = employeeSpService.GetDataWithParameter(param, "[Emp].Nishan1EmployeePostingHistory");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Employee/IndividualEmployeePostHist.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        
    */
        private List<SelectListItem> Months()
        {
            List<SelectListItem> items3 = new List<SelectListItem>();
            items3.Add(new SelectListItem
            {
                Text = "Please Select",
                Value = "0"
            });
            items3.Add(new SelectListItem
            {
                Text = "January",
                Value = "January"
            });
            items3.Add(new SelectListItem
            {
                Text = "February",
                Value = "February"
            });
            items3.Add(new SelectListItem
            {
                Text = "March",
                Value = "March"
            });
            items3.Add(new SelectListItem
            {
                Text = "April",
                Value = "April"
            });
            items3.Add(new SelectListItem
            {
                Text = "May",
                Value = "May"
            });
            items3.Add(new SelectListItem
            {
                Text = "June",
                Value = "June"
            });
            items3.Add(new SelectListItem
            {
                Text = "July",
                Value = "July"
            });
            items3.Add(new SelectListItem
            {
                Text = "August",
                Value = "August"
            });
            items3.Add(new SelectListItem
            {
                Text = "September",
                Value = "September"
            });
            items3.Add(new SelectListItem
            {
                Text = "October",
                Value = "October"
            });
            items3.Add(new SelectListItem
            {
                Text = "November",
                Value = "November"
            });
            items3.Add(new SelectListItem
            {
                Text = "December",
                Value = "December"
            });

            return items3;
        }// End of Month
        private List<SelectListItem> Years()
        {
            List<SelectListItem> items2 = new List<SelectListItem>();
            items2.Add(new SelectListItem
            {
                Text = "Please Select",
                Value = "0"
            });

            int year = DateTime.Now.Year; //Current Year.
            int lowYear = year - 5;


            for (; year >= lowYear; year--)
            {
                items2.Add(new SelectListItem
                {
                    Text = Convert.ToString(year),
                    Value = Convert.ToString(year)
                });
            }

            return items2;
        }// End of Years

        /*
        private string GetNextPromotionDate(string Year, string MonthName)
        {
            var currentDateOfMonth = DateTime.Now.Day;
            var nextPromotionMaxDate = DateTime.Parse($"01-{MonthName}-{Year}").AddMonths(1).AddDays(-1);

            return nextPromotionMaxDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
        }

            */

        public ActionResult GeneralReports()
        {
            ViewData["Months"] = Months();
            ViewData["Years"] = Years();

            var model = new EmployeeOtherInformationViewModel();
            return View(model);
        }

        public ActionResult ProbationDuration()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("[EMP].Nishan4ProbesionPerionSix");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/provisionDuration.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
 
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        
        public ActionResult CuktiVittikEmployees()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("[EMP].CuktiVittikEmployee");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/Cuktivittikemployee.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
 
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public ActionResult DesiWiseEmpList()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("[EMP].DesigEmployeeList");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/DesigWiseEmpList.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
                 
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public ActionResult StaffPositionEmpList()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("[EMP].StaffPositionEmployeeList");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/StaffPositionEmpList.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
                 
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        
        /*
        public ActionResult IncrementElegibleEmpList(string MonthName, string Year)
        {
            try
            {
                // var currentDateOfMonth = DateTime.Now; //.Day;
                // var nextPromotionMaxDate = DateTime.Parse($"01-{currentDateOfMonth.Month}-{currentDateOfMonth.Year}").AddMonths(1).AddDays(-1);

                //var Dates =  nextPromotionMaxDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

                string selectedDate = GetNextPromotionDate(Year, MonthName);
                var param = new{ selectedDate = selectedDate };
                var mainReport = employeeSpService.GetDataWithParameter(param, "[EMP].IncrementElegibleEmpList");
                var reportParam = new Dictionary<string, object>();
                reportParam.Add("MonthName", MonthName);
                reportParam.Add("Year", Year);

                ReportHelper.PrintReport("Employee/IncrementElegibleEmpList.rpt", mainReport.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        
    */

        public ActionResult OfficeWiseEmpList()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("[EMP].OfficeWiseEmpNumber");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/OfficeWiseEmpNumber.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);

                 
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        
        public ActionResult PresentOfficeMoreThanTHreeYears()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("[Emp].SameOfficeMoreThanThreeYear");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/PresentOfficeMoreThanThreeYear.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
 
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        
        public ActionResult LeaveEncashment()
        {
            try
            {
                var mainReport = employeeSpService.GetDataWithoutParameter("[EMP].LeaveEncashment");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/LeaveEncashment.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
                 
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        
        public ActionResult EmployeesWillBeRetired(string SelectedDate)
        {
            try
            {
                var param = new { @SelectedDate = SelectedDate };
                var mainReport = employeeSpService.GetDataWithParameter(param, "[EMP].WHOWillBeRetired");
                var reportParam = new Dictionary<string, object>();
                reportParam.Add("SelectedDate", SelectedDate);

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/WhoWillBeRetiredt.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
 
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        public ActionResult EmployeeListWhoHasInsurance()
                {
                    try
                    {
                        var mainReport = employeeSpService.GetDataWithoutParameter("[EMP].EmpListWhoHasInsurance");
                        var reportParam = new Dictionary<string, object>();

                        var dtCompanyInfo = WebHelper.GetCompanyInfo();
                        var dataSourceName = "Command";
                        var dtCompanyInfoName = "CompanyInfo";

                        var reportPartialPath = "Employee/EmpListWithInsurance.rpt";

                        ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
                 
                        return Content(string.Empty);
                    }
                    catch (Exception ex)
                    {
                        return Json(new { Result = "ERROR", Message = ex.Message });
                    }
                }

        public ActionResult EmployeeListAbsentReleased(string FromDate)
        {
            try
            {
                var param = new { FromDate = FromDate };
                var mainReport = employeeSpService.GetDataWithParameter(param, "[EMP].EmpListAbsentReleased");
                var reportParam = new Dictionary<string, object>();
                reportParam.Add("FromDate", FromDate);

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/EmpListAbsentRelease.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);

                 
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        
        public ActionResult EmployeeListOfficeDesig()
        {
            try
            {

                var mainReport = employeeSpService.GetDataWithoutParameter("[Emp].EmpNameList");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/EmpListWithOfficeInfo.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);

                 
                return Content(string.Empty);

            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        public ActionResult EmployeeListOfficeDesigXOffice(int OfficeID, int officeTypeId)
        {
            try
            {
                var param = new { officeID = OfficeID };
                var mainReport = employeeSpService.GetDataWithParameter(param, "[Emp].EmpNameList");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/EmpListWithOfficeInfo.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);


                return Content(string.Empty);

            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        public ActionResult AgreementToEndEmpNameList()
        {
            try
            {

                var mainReport = employeeSpService.GetDataWithoutParameter("[Emp].AgrementToEndEmpNameList");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/AgrementToEndEmpList.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);
                 
                return Content(string.Empty);

            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        
        public ActionResult LeaveEncahsmentEmpList()
        {
            try
            {

                var mainReport = employeeSpService.GetDataWithoutParameter("[EMP].LeaveEncahsmentEmpList");
                var reportParam = new Dictionary<string, object>();

                var dtCompanyInfo = WebHelper.GetCompanyInfo();
                var dataSourceName = "Command";
                var dtCompanyInfoName = "CompanyInfo";

                var reportPartialPath = "Employee/LeaveEncashmentEmpList.rpt";

                ReportHelper.PrintReportWithMultipleDataSource(reportPartialPath, mainReport.Tables[0], dataSourceName, dtCompanyInfo, dtCompanyInfoName, reportParam);

                
                return Content(string.Empty);

            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }



        #endregion

        #region Digital ID Card

        public async Task<ActionResult> DigitalIDCard(int? officeID,int? departmentId, string employeeCode = "") 
        {
            string baseUrl = Request.Url.Scheme + "://" + Request.Url.Authority +Request.ApplicationPath.TrimEnd('/') + "/";

            var filter = new EmployeeSearchFilter { OfficeTypeId= officeID, DepartmentId= departmentId, EmployeeCode = employeeCode };
            var filteredList = await employeeDocumentService.GetEmployeeDigitalIDInfo(filter);

            //generate qr code
            filteredList.ForEach(f => f.QRCode = GenerateQRCode(f.EmployeeCode));

            var model = new DigitalIDCardListViewModel
            {
                DigitalIDCardInfos = filteredList,
                BaseUrl= baseUrl
            };

            return View(model);
        }

        #endregion ProvisionDuration

        #region Private Methods
        private void MapDropdownForDropoutReasonList(EmployeeReportViewModel model)
        {
            var dropOutReasonList = employeeStatusService.GetAll().Where(p => p.IsActive == true && p.IsValid == false);
            var viewDropOutReasonList = dropOutReasonList.AsEnumerable().Select(p => new SelectListItem
            {
                Text = p.StatusName,
                Value = p.StatusId.ToString()
            });
            var dropOutReason = new List<SelectListItem>();
            dropOutReason.Add(new SelectListItem { Text = "Please Select", Value = "0" });
            dropOutReason.AddRange(viewDropOutReasonList);
            model.ReasonList = dropOutReason;
        }
        private void MapDropdownForOfficeTypeList(EmployeeReportViewModel model)
        {
            var officeTypeList = officeTypeService.GetAll().Where(p => p.IsActive == true);
            var viewOfficeTypeList = officeTypeList.AsEnumerable().Select(p => new SelectListItem
            {
                Text = p.OfficeTypeName,
                Value = p.OfficeTypeId.ToString()
            });
            var officeType = new List<SelectListItem>();
            officeType.Add(new SelectListItem { Text = "Please Select", Value = "" });
            officeType.AddRange(viewOfficeTypeList);
            model.OfficeTypeList = officeType;
        }

        private string GenerateQRCode(string qrcodeText)
        {            
            string folderPath = "~/Webshared/Uploads/";
            string imagePath = $"~/Webshared/Uploads/DigitalIDQRCode/{qrcodeText}_qr_code.jpg";

            var absolutePath = HttpContext.Server.MapPath(imagePath.Replace("~/",""));
            if (System.IO.File.Exists(absolutePath))
                return imagePath.Replace("~/", "");

            // If the directory doesn't exist then create it.
            if (!Directory.Exists(Server.MapPath(folderPath)))            
            Directory.CreateDirectory(Server.MapPath(folderPath));            

            var barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            var result = barcodeWriter.Write(qrcodeText);

            string barcodePath = Server.MapPath(imagePath);
            var barcodeBitmap = new Bitmap(result);
            using (MemoryStream memory = new MemoryStream())
            {
                using (FileStream fs = new FileStream(barcodePath, FileMode.Create, FileAccess.ReadWrite))
                {
                    barcodeBitmap.Save(memory, ImageFormat.Jpeg);
                    byte[] bytes = memory.ToArray();
                    fs.Write(bytes, 0, bytes.Length);
                }
            }

            return imagePath.Replace("~/", "");
        }

        public void MapDropdownForReport(EmployeeReportViewModel model)
        {
            var empReportList = employeeReportOptionService.GetMany(p => p.IsActive == true).OrderBy(p => p.EmpReportTypeId);

            var viewList = empReportList.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.EmpReportTypeName,
                Value = p.EmpReportTypeId.ToString()
            }).ToList();

            var list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Text = "Please Select", Value = "0", Selected = true });
            list.AddRange(viewList);
            model.ReportList = list;

            var bloodGroupList = new List<SelectListItem>();
            bloodGroupList.Add(new SelectListItem() { Text = "Please Select", Value = "0", Selected = true });
            bloodGroupList.Add(new SelectListItem() { Text = "A+", Value = "A+" });
            bloodGroupList.Add(new SelectListItem() { Text = "A-", Value = "A-" });
            bloodGroupList.Add(new SelectListItem() { Text = "B+", Value = "B+" });
            bloodGroupList.Add(new SelectListItem() { Text = "B-", Value = "B-" });
            bloodGroupList.Add(new SelectListItem() { Text = "AB+", Value = "AB+" });
            bloodGroupList.Add(new SelectListItem() { Text = "AB-", Value = "AB-" });
            bloodGroupList.Add(new SelectListItem() { Text = "O+", Value = "O+" });
            bloodGroupList.Add(new SelectListItem() { Text = "O-", Value = "O-" });
            bloodGroupList.Add(new SelectListItem() { Text = "Unknown", Value = "U" });
            bloodGroupList.Add(new SelectListItem() { Text = "All Group", Value = "AG" });
            model.BloodGroupList = bloodGroupList;

            var officeType = officeTypeService.GetMany(w => w.IsActive == true); ;
            var viewofficeType = officeType.Select(x => x).ToList().Select(x => new SelectListItem
            {
                Value = x.OfficeTypeId.ToString(),
                Text = string.Format("{0}", x.OfficeTypeName)
            });

            var officeType_items = new List<SelectListItem>();
            officeType_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            officeType_items.AddRange(viewofficeType);
            model.OfficeTypeList = officeType_items;

            var ofc_items = new List<SelectListItem>();
            ofc_items.Add(new SelectListItem() { Text = "Please Select", Value = "0", Selected = true });           
            model.OfficeList = ofc_items;

            var ZoneList = officeService.GetMany(x => x.OfficeTypeId == 4 && x.IsActive == true);
            var viewZoneList = ZoneList.Select(x => x).ToList().Select(x => new SelectListItem
            {
                Value = x.OfficeId.ToString(),
                Text = x.OfficeName.ToString()
            });

            var zone_items = new List<SelectListItem>();
            zone_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            zone_items.AddRange(viewZoneList);
            model.ZoneList = zone_items;

            var area_items = new List<SelectListItem>();
            area_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });           
            model.AreaList = area_items;

            var unit_items = new List<SelectListItem>();
            unit_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });           
            model.UnitList = unit_items;

            var empStatus = new List<SelectListItem>();
            empStatus.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            var statusList = employeeStatusService.GetMany(x => x.IsActive == true).OrderBy(p => p.ViewOrder);
            var getEmpStatus = statusList.AsEnumerable().Select(row => new SelectListItem
            {
                Text = row.StatusName,
                Value = row.StatusValue

            }).ToList();

            empStatus.AddRange(getEmpStatus);
            model.EmployeeStatusList = empStatus;

            var dept = employeeDepartmentService.GetMany(p => p.IsActive == true);
            var viewDept = dept.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.DepartmentName,
                Value = p.DepartmentId.ToString()
            }).ToList();

            var deptList = new List<SelectListItem>();
            deptList.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            deptList.AddRange(viewDept);
            model.DepartmentList = deptList;

            var departmentList = employeeDepartmentService.GetAll();
            var viewDepartmentList = departmentList.Select(m => new SelectListItem() { Text = string.Format("{0} - {1}", m.DepartmentCode, m.DepartmentName), Value = m.DepartmentId.ToString() });
            var dep_items = new List<SelectListItem>();
            dep_items.Add(new SelectListItem() { Text = "Please Select", Value = "0" });
            dep_items.AddRange(viewDepartmentList);
            model.DepartmentList = dep_items;

            var designationList = employeeDesignationService.GetAll();
            var viewDesignationList = designationList.Select(m => new SelectListItem() { Text = string.Format("{0} - {1}", m.DesignationCode, m.DesignationName), Value = m.DesignationId.ToString() });
            var desig_items = new List<SelectListItem>();
            desig_items.Add(new SelectListItem() { Text = "Please Select", Value = "0" });
            desig_items.AddRange(viewDesignationList);
            model.DesignationList = desig_items;

            var empType = employementTypeService.GetMany(p => p.IsActive == true).OrderBy(p => p.ViewOrder).ToList();
            var viewEmpType = empType.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.EmployementTypeName,
                Value = p.EmployementTypeId.ToString()
            }).ToList();

            var typeList = new List<SelectListItem>();
            typeList.Add(new SelectListItem() { Text = "Please Select", Value = "0", Selected = true });
            typeList.AddRange(viewEmpType);
            model.EmploymentTypeList = typeList;

            var activeInactiveList = new List<SelectListItem>();
            activeInactiveList.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            activeInactiveList.Add(new SelectListItem() { Text = "Active", Value = "1" });
            activeInactiveList.Add(new SelectListItem() { Text = "Inactive", Value = "2" });
            model.ActiveInactiveList = activeInactiveList;

            var instituteNameList = employeeTrainingService.GetMany(x => x.IsActive == true && x.IsApproved == true).Select(x => x.InstituteName).Distinct();
            var viewinstituteNameList = instituteNameList.Select(x => x).ToList().Select(y => new SelectListItem
            {
                Value = y,
                Text = y
            });

            var instituteNameList_items = new List<SelectListItem>();
            instituteNameList_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            instituteNameList_items.AddRange(viewinstituteNameList);
            model.InstituteNameList = instituteNameList_items;

            var trainingTitle = employeeTranningDropDownService.GetAll().Where(p => p.IsActive == true);
            var viewtrainingTitlelist = trainingTitle.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.EmployeeTrainingDropDownName,
                Value = p.EmployeeTrainingDropDownId.ToString()
            }).ToList();

            var trainingTitlelist = new List<SelectListItem>();
            trainingTitlelist.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            trainingTitlelist.AddRange(viewtrainingTitlelist);
            model.TrainingTitleList = trainingTitlelist;
        }

        #endregion       
    }
}
