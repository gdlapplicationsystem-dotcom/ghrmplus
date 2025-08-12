using AutoMapper;
using gHRM.Data.CodeFirstMigration.Payroll;
using gHRM.Data.CodeFirstMigration.Payroll;
//using gHRM.Data.CodeFirstMigration.Payroll;
using gHRM.Service;
using gHRM.Service.payroll;
using gHRM.Service.Payroll;
using gHRM.Service.StoreProcedure;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels.Loan;
using gHRM.Web.ViewModels.payroll;
using gHRM.Web.ViewModels.Payroll;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using gHRM.Web.ViewModels;
using gHRM.Service.Basic;

namespace gHRM.Web.Controllers
{
    public class OvertimeBillPayController : BaseController
    {
        #region variables

        private readonly IEmployeeService employeeService;
        private readonly IAttAttendanceService att_attendanceService;
        private readonly IOvertimeHourEmployeeService overtimeHourEmployeeService;
        private readonly IOvertimeHourEmployeeApprovedService overtimeHourEmployeeApprovedService;
        private readonly IEmployeeSPService employeeSpService;
        private readonly IEmployeeMonthlySalaryService employeeMonthlySalaryService;
        private readonly IEmployeeMonthlySalaryApprovedService employeeMonthlySalaryApprovedService;
        private readonly IOvertimeConfigurationService overtimeConfigurationService;
        private readonly IEmployeeSalaryIncentiveService employeeSalaryIncentiveService;
        private readonly IPRComponentService prComponentService;
        private readonly IBankNameService bankNameService;
        private readonly IBankBranchService bankBranchService;
        private readonly IBankAccountService bankAccountService;
        private readonly IOfficeTypeService officeTypeService;

        List<OvertimeConfiguration> OvertimeConfigurations = new List<OvertimeConfiguration>();

        public OvertimeBillPayController(
            IEmployeeService employeeService,
            IAttAttendanceService att_attendanceService,
            IOvertimeHourEmployeeService overtimeHourEmployeeService,
            IOvertimeHourEmployeeApprovedService overtimeHourEmployeeApprovedService,
            IEmployeeSPService employeeSpService,
            IEmployeeMonthlySalaryService employeeMonthlySalaryService,
            IEmployeeMonthlySalaryApprovedService employeeMonthlySalaryApprovedService,
            IOvertimeConfigurationService overtimeConfigurationService,
            IEmployeeSalaryIncentiveService employeeSalaryIncentiveService,
            IPRComponentService prComponentService
                    , IBankNameService bankNameService
                , IBankBranchService bankBranchService
                , IBankAccountService bankAccountService
            , IOfficeTypeService officeTypeService

            )
        {
            this.employeeService = employeeService;
            this.att_attendanceService = att_attendanceService;
            this.overtimeHourEmployeeService = overtimeHourEmployeeService;
            this.overtimeHourEmployeeApprovedService = overtimeHourEmployeeApprovedService;
            this.employeeSpService = employeeSpService;
            this.employeeMonthlySalaryService = employeeMonthlySalaryService;
            this.employeeMonthlySalaryApprovedService = employeeMonthlySalaryApprovedService;
            this.overtimeConfigurationService = overtimeConfigurationService;
            this.employeeSalaryIncentiveService = employeeSalaryIncentiveService;
            this.prComponentService = prComponentService;
            this.bankNameService = bankNameService;
            this.bankBranchService = bankBranchService;
            this.bankAccountService = bankAccountService;
            this.officeTypeService = officeTypeService;

            OvertimeConfigurations = overtimeConfigurationService.GetAll().ToList();
        }

        #endregion

        #region HTTPRequests

        [HttpGet]
        public ActionResult Index()
        {
            ViewData["Months"] = Months();
            ViewData["Years"] = Years();
            return View();
        }


        public ActionResult getOvertimebillpayList([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                List<EmployeeLoanInstallmentDetailViewModel> List_ViewModel = new List<EmployeeLoanInstallmentDetailViewModel>();


                int Result = 0;

                var param = new { ID = SessionHelper.LoggedInEmployeeID };
                var loanList = employeeSpService.GetDataWithParameter(param, "prl.SP_GET_Overtime_BillPay_DetailList");
                List_ViewModel = loanList.Tables[0].AsEnumerable()
                .Select(row => new EmployeeLoanInstallmentDetailViewModel()
                {
                    rowSl = row.Field<string>("rowSl"),
                    LoanId = row.Field<int>("Id"),
                    EmployeeId = row.Field<long>("EmployeeId"),
                    EmployeeCode = row.Field<string>("EmployeeCode"),
                    EmployeeName = row.Field<string>("EmployeeName"),
                    DepartmentName = row.Field<string>("DepartmentName"),
                    DesignationName = row.Field<string>("OffcDesignName"),
                    LoanStartDateMsg = row.Field<string>("monthname"),
                    InstallmentDateMsg = row.Field<string>("CreateDate"),                 
                    EndingBalance = row.Field<decimal>("workinghour"),
                    InterestCharge = row.Field<decimal>("hoursdue"),
                    LoanOpening = row.Field<decimal>("rateinhours"),
                    PrincipalAmount = row.Field<decimal>("TotalAmount"),
                    TotalAmount = row.Field<decimal>("revenue"),
                    TotalLoanAmt = row.Field<decimal>("totalamountwithrevenue"),
                    InstallmentInterval = row.Field<int>("years"),
                      
                    //OfficeName = row.Field<string>("OfficeName"),
                    //OfficeName = row.Field<string>("OfficeName"),

                }).ToList();


                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public JsonResult GetOvertimebillpayEdit(int Id)
        {
            List<OvertimeHourPayEmployeeViewModel> List_Employee = new List<OvertimeHourPayEmployeeViewModel>();
            var param = new { Id = Id };
            var empList = employeeSpService.GetDataWithParameter(param, "SP_Get_OvertimeBillPayEdit");


            if (empList.Tables[0].Rows.Count > 0)
            {
                List_Employee = empList.Tables[0].AsEnumerable()
               .Select(row => new OvertimeHourPayEmployeeViewModel
               {
                   EmployeeCode = row.Field<string>("EmployeeCode"),
                   EmployeeName = row.Field<string>("EmployeeName"),
                   Id = row.Field<long>("id"),
                   EmployeeId = row.Field<long>("EmployeeId"),

                   GrossSalary = row.Field<decimal>("GrossSalary"),
                   WorkingHour = row.Field<decimal>("WorkingHour"),
                   HoursDue = row.Field<decimal>("HoursDue"),
                   RateInHours = row.Field<decimal>("RateInHours"),
                   TotalAmount = row.Field<decimal>("TotalAmount"),
                   Revenue = row.Field<decimal>("Revenue"),
                   TotalAmountWithRevenue = row.Field<decimal>("TotalAmountWithRevenue"),

                   Year = row.Field<int>("Years"),
                   Month = row.Field<byte>("Months"),

                   IssueDate = row.Field<string>("IssueDate"),
                   PaymentDate = row.Field<string>("PaymentDate"),

               }).ToList();
            }
            else
            {
                Response.StatusCode = 403;
            }

            return Json(List_Employee.ToList(), JsonRequestBehavior.AllowGet);
        }



        public JsonResult GetEmpInfoByCode(string employee_code)
        {
            var result = 0;
            try
            {
                var List_EmployeeViewModel = new List<EmployeeTransferViewModel>();
                var oldOfficeData = new List<EmployeeTransferViewModel>();
                var param = new { EmployeeCode = employee_code };
                var empList = employeeSpService.GetDataWithParameter(param, "cmm.SP_GetEmployeeInfo_ByEmployeeCode_PayOvertime");

                List_EmployeeViewModel = empList.Tables[0].AsEnumerable()
                    .Select(row => new EmployeeTransferViewModel
                    {
                        EmployeeId = row.Field<long>("EmployeeId"),
                        EmployeeName = row.Field<string>("EmployeeName"),
                        CurrentOfficeType = row.Field<string>("OfficeTypeName"),
                        EmployeeCurrentOfficeId = row.Field<int>("OfficeId"),
                        EmployeeCurrentOfficeName = row.Field<string>("OfficeName"),
                        EmployeeCurrentDepartmentName = row.Field<string>("DepartmentName"),
                        EmployeeCurrentDesignation = row.Field<string>("Responsibility"),
                        GrossSalary = row.Field<string>("GrossSalary"),
                        EmployeeStatus = row.Field<string>("HoursRate"),
                        
                    }).ToList();

                result = 1;
                return Json(new { result = result, data = List_EmployeeViewModel.ToList() }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { result = result }, JsonRequestBehavior.AllowGet);
            }
        }



        public JsonResult DeleteOverTimeBillPay(int Id)
        {
            var param = new { Id = Id, LoginID = SessionHelper.LoginUserEmployeeId };
            var result = 0;
            var data = "";
            try
            {
                var empList = employeeSpService.GetDataWithParameter(param, "prl.SP_Delete_OvertimeBillPay");

                var message = empList.Tables[0].Rows[0]["RESULT"].ToString();

                if (message == "allreadyapproved")
                    result = 0;
                else
                    result = 1;

            }
            catch (Exception ex)
            {
                result = 0;
                data = "";
                return Json(new { result = result, Message = ex.Message, data = data }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { result = result, Message = "", data = data }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult OverTimeBillPaySave(string PaymentDate, string EmployeeCode, string IssueDate, decimal WorkingHour, decimal HoursDue, decimal RateInHours, decimal TotalAmount, decimal Revenue, decimal TotalAmountWithRevenue, int Years, int Months )
        {

            var result = 0;
            var data = "";
            try
            {
                var param = new
                {
                    PaymentDate = PaymentDate,
                    EmployeeCode = EmployeeCode,
                    IssueDate = IssueDate,
                    WorkingHour = WorkingHour,
                    HoursDue = HoursDue,
                    RateInHours = RateInHours,
                    TotalAmount = TotalAmount,
                    Revenue = Revenue,
                    TotalAmountWithRevenue = TotalAmountWithRevenue,
                    Years = Years,
                    Months = Months,
                    CreateBy = SessionHelper.LoggedInEmployeeID
                };
                var empList = employeeSpService.GetDataWithParameter(param, "prl.OverTimeBillPaySave");
                data = "1";  //empList.Tables[0].Rows[0]["ID"].ToString();
                result = 1;
            }
            catch (Exception ex)
            {
                result = 0;
                data = "";
                return Json(new { result = result, Message = ex.Message, data = data }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { result = result, Message = "", data = data }, JsonRequestBehavior.AllowGet);
        }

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
                Value = "1"
            });
            items3.Add(new SelectListItem
            {
                Text = "February",
                Value = "2"
            });
            items3.Add(new SelectListItem
            {
                Text = "March",
                Value = "3"
            });
            items3.Add(new SelectListItem
            {
                Text = "April",
                Value = "4"
            });
            items3.Add(new SelectListItem
            {
                Text = "May",
                Value = "5"
            });
            items3.Add(new SelectListItem
            {
                Text = "June",
                Value = "6"
            });
            items3.Add(new SelectListItem
            {
                Text = "July",
                Value = "7"
            });
            items3.Add(new SelectListItem
            {
                Text = "August",
                Value = "8"
            });
            items3.Add(new SelectListItem
            {
                Text = "September",
                Value = "9"
            });
            items3.Add(new SelectListItem
            {
                Text = "October",
                Value = "10"
            });
            items3.Add(new SelectListItem
            {
                Text = "November",
                Value = "11"
            });
            items3.Add(new SelectListItem
            {
                Text = "December",
                Value = "12"
            });

            return items3;
        }

        private List<SelectListItem> Years()
        {
            List<SelectListItem> items2 = new List<SelectListItem>();
            items2.Add(new SelectListItem
            {
                Text = "Please Select",
                Value = "0"
            });
            for (int year = DateTime.Now.Year; year >= (DateTime.Now.Year) - 5; year--)
            {
                items2.Add(new SelectListItem
                {
                    Text = Convert.ToString(year),
                    Value = Convert.ToString(year)
                });
            }

            return items2;
        }


        private void mapBankDropDown(PRWorkAreaViewModel model)
        {
            var pleaseSelect = new SelectListItem { Text = "Please Select", Value = "" };

            var bankList = bankNameService.GetMany(x => x.IsActive == true);
            var viewList = bankList.AsEnumerable().Select(row => new SelectListItem
            {
                Text = row.BankFullName,
                Value = row.BankCode
            }).ToList();

            var viewBankList = new List<SelectListItem>();
            viewBankList.Add(pleaseSelect);
            viewBankList.AddRange(viewList);

            model.BankList = viewBankList;

            //var officeTypeList = new List<SelectListItem>();
            //officeTypeList.Add(PleaseSelect);
            //officeTypeList.Add(new SelectListItem() { Text = "Head Office", Value = "1" });
            //officeTypeList.Add(new SelectListItem() { Text = "Field Office", Value = "2" });
            //entity.OfficeTypeList = officeTypeList;

            var officeType = officeTypeService.GetMany(w => w.IsActive == true); ;
            var viewofficeType = officeType.Select(x => x).ToList().Select(x => new SelectListItem
            {
                Value = x.OfficeTypeId.ToString(),
                Text = string.Format("{0}", x.OfficeTypeName)
            });
            var officeType_items = new List<SelectListItem>();
            officeType_items.Add(new SelectListItem() { Text = "All", Value = "10000", Selected = true });
            officeType_items.AddRange(viewofficeType);
            model.OfficeTypeList = officeType_items;
        }

        private void mapDropDownList(PRWorkAreaViewModel entity)
        {
            var PleaseSelect = new SelectListItem { Text = "Please Select", Value = "" };
            var yearList = new List<SelectListItem>();
            yearList.Add(PleaseSelect);
            for (int i = DateTime.Now.Year; i >= (DateTime.Now.Year) - 1; i--)
            {
                yearList.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
            }
            entity.YearList = yearList;

            var monthList = new List<SelectListItem>();
            monthList.Add(PleaseSelect);
            for (var i = 1; i <= 12; i++)
            {
                monthList.Add(new SelectListItem { Text = DateTimeFormatInfo.CurrentInfo.GetMonthName(i), Value = i.ToString() });
            }
            entity.MonthList = monthList;

            var branchList = new List<SelectListItem>();
            branchList.Add(PleaseSelect);
            entity.BranchList = branchList;

            var accountList = new List<SelectListItem>();
            accountList.Add(PleaseSelect);
            entity.AccountList = accountList;

            var salaryTypeList = new List<SelectListItem>();
            salaryTypeList.Add(PleaseSelect);
            salaryTypeList.Add(new SelectListItem() { Text = "Salary", Value = "Salary" });
            salaryTypeList.Add(new SelectListItem() { Text = "Bonus for Eid-ul-Fitre", Value = "Bonus for Eid-ul-Fitre" });
            salaryTypeList.Add(new SelectListItem() { Text = "Bonus for Eid-ul-Azha", Value = "Bonus for Eid-ul-Azha" });
            salaryTypeList.Add(new SelectListItem() { Text = "Incentive", Value = "Incentive" });
            entity.SalaryTypeList = salaryTypeList;

            var componentNameList = new List<SelectListItem>();
            componentNameList.Add(PleaseSelect);

            entity.ComponentNameList = componentNameList;

            var componentList = new List<SelectListItem>();
            componentList.Add(PleaseSelect);
            componentList.Add(new SelectListItem() { Text = "Incentive", Value = "In" });
            componentList.Add(new SelectListItem() { Text = "Deduction", Value = "De" });
            entity.ComponentTypeList = componentList;


            var applicationList = new List<SelectListItem>();
           // applicationList.Add(PleaseSelect);
            applicationList.Add(new SelectListItem() { Text = "Overtime Note", Value = "Overtime_Note" });
            applicationList.Add(new SelectListItem() { Text = "Bank Advice", Value = "Bank_Advice" });
           // applicationList.Add(new SelectListItem() { Text = "Fund Transfer Application & Advice", Value = "ApplicationAdvice" });
           // applicationList.Add(new SelectListItem() { Text = "Component Wise Salary", Value = "Component" });
            entity.ReportTypeList = applicationList;

            var lists = new List<SelectListItem>();
            lists.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            lists.Add(new SelectListItem() { Text = "Salary Befor Approval (Pdf Format)", Value = "1" });
            lists.Add(new SelectListItem() { Text = "Salary Befor Approval (Excel Format)", Value = "2" });
            lists.Add(new SelectListItem() { Text = "Rejected Employees Salary (Pdf Format)", Value = "3" });
            lists.Add(new SelectListItem() { Text = "Approved Salary (Pdf Format)", Value = "4" });
            lists.Add(new SelectListItem() { Text = "Approved Salary (Excel Format)", Value = "5" });
            lists.Add(new SelectListItem() { Text = "Approved Salary Group by Office(Pdf Format)", Value = "6" });
            lists.Add(new SelectListItem() { Text = "Approved Salary Group by Office (Excel Format)", Value = "7" });
            lists.Add(new SelectListItem() { Text = "Approved Salary Group by Zone Area", Value = "8" });

            entity.ReportList = lists;
        }


        public ActionResult OvertimeNote(int OfficeTypeId = 0 , string BankCode = "", int BranchId = 0 , int Month = 0, int Year = 0, string SalaryType = "", string accountId = "" )
        {
            try
            {
               // gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = OfficeTypeId });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "BankCode", Value = BankCode });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "BranchId", Value = BranchId });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Month", Value = Month });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Year", Value = Year });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryType", Value = SalaryType });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "accountId", Value = accountId });

                PrintSSRSReport("/gHRMPlus_Reports/OvertimeNote", paramValues.ToArray());
                return Content(string.Empty);

            }
            catch (Exception e)
            {
                throw;
            }
        }

        public ActionResult Reports()
        {
            var entity = new PRWorkAreaViewModel();
            mapDropDownList(entity);
            mapBankDropDown(entity);
            return View(entity);
        }


        //[HttpGet]
        public JsonResult getOvertimeNotPaid()
        {
            try
            {
                var OTDetailsMonth = overtimeHourEmployeeApprovedService.GetAll()
                  .Where(p => p.IsActive == true && p.IsPaid != true)
                  .ToList();

                var entity = Mapper.Map<List<OvertimeHourEmployeeApproved>, List<OvertimeHourEmployeeViewModel>>(OTDetailsMonth);

                return Json(new { Result = "OK", data = entity, total = OTDetailsMonth.LongCount() }, JsonRequestBehavior.AllowGet);
            }

            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult PayOvertime(int id,string Remarks)
        {
            int result = 0;
            string message = "";

            try
            {
                var param = new { RowId = id, Remarks= Remarks };
                var UpdateOTIsPaid = employeeSpService.GetDataWithParameter(param, "OTHourEmployeeApprovedIsPaid");

                result = 1;
                message = "Overtime approved successfully";

            }
            catch (Exception ex)
            {
                result = 0;
                message = "Error occured, Save denied";
            }

            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult RejectOvertime(int id)
        {
            int result = 0;
            string message = "";

            try
            {
                var param = new { RowId = id };
                var OTHourEmployeeApprovedInActive = employeeSpService.GetDataWithParameter(param, "OTHourEmployeeApprovedIsPaid");

                result = 1;
                message = "Overtime Rejected successfully";
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Error occured, Save denied";
            }

            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult OvertimeWithSalay()
        {
            var model = new OvertimeHourEmployeeViewModel();
            MapDropdownForYearMonth(model);
            return View(model);
        }

        [HttpPost]
        public JsonResult ApproveOvertimeWithSalay(string salaryYear, string salaryMonth)
        {
            int result = 0;
            string message = "";
            try
            {
                int year = Convert.ToInt32(salaryYear);
                int month = Convert.ToInt32(salaryMonth);

                var firstDayOfMonth = new DateTime(year, month, 1);
                var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

                var CheckSalaryApproved = employeeMonthlySalaryApprovedService.GetAll().Where(p => p.SalaryYear == year && p.SalaryMonth == month).ToList();
                if (CheckSalaryApproved.Any())
                {
                    return Json(new { result = result, message = "Salary already approveed for this month" }, JsonRequestBehavior.AllowGet);
                }

                var CheckSalarySendApproved = employeeMonthlySalaryService.GetAll()
                .Where(p => p.SalaryYear == year && p.SalaryMonth == month && p.IsActive == true && p.IsSendForApproval == true).ToList();

                if (CheckSalarySendApproved.Any())
                {
                    return Json(new { result = result, message = "Salary already  Send for approval for this month" }, JsonRequestBehavior.AllowGet);
                }

                var EmployeeApprovedOT = overtimeHourEmployeeApprovedService.GetAll()
                 .Where(p => p.IsActive == true && p.IsPaid != true).ToList();

                List<EmployeeSalaryIncentive> EmployeeSalaryIncentives = new List<EmployeeSalaryIncentive>();

                foreach (var otEmployee in EmployeeApprovedOT)
                {
                    var employee = employeeService.GetByCode(otEmployee.EmployeeCode);
                    if (employee != null)
                    {
                        var prComponent = prComponentService.Get(c => c.ComponentName == "Overtime" && c.EmployeeTypeId == employee.EmployeeTypeId && c.EmployeeStatusId == employee.EmployeeStatusId);

                        if (prComponent != null)
                        {
                            EmployeeSalaryIncentive employeeSalaryIncentive = new EmployeeSalaryIncentive
                            {
                                EmployeeId = Convert.ToInt32(employee.EmployeeId),
                                PRComponentId = prComponent.PRComponentID,
                                PRComponentAmount = Convert.ToDecimal(otEmployee.TotalOTAmount),
                                PRComponentHour = otEmployee.TotalOTHour,
                                IsActive = true,
                                IsApproved = true,
                                StartDate = firstDayOfMonth,
                                EndDate = lastDayOfMonth,
                                //CreatedBy = 123,
                                //UpdatedBy = 456,
                                CreateDate = DateTime.Now.Date,
                                UpdateDate = DateTime.Now.Date
                            };
                            EmployeeSalaryIncentives.Add(employeeSalaryIncentive);
                        }
                    }
                }

                if (EmployeeSalaryIncentives.Any())
                {
                    var response = employeeSalaryIncentiveService.AddTADA(EmployeeSalaryIncentives);
                    var param = new { SalaryYear = year, SalaryMonth = month };
                    var OTHourEmployeeApprovedInActive = employeeSpService.GetDataWithParameter(param, "OTHourEmployeeApprovedIsPaidAll");
                }
                result = 1;
                message = "Over time Approved With Salary";

            }
            catch (Exception ex)
            {
                result = 0;
                message = "Error occured, Save denied";
            }

            return Json(new
            {
                result = result,
                message = message
            }, JsonRequestBehavior.AllowGet);

        }


        #endregion

        #region Methods

        public void MapDropdownForYearMonth(OvertimeHourEmployeeViewModel model)
        {
            var yearList = new List<SelectListItem>();
            yearList.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            for (var i = 0; i <= 30; i++)
            {
                yearList.Add(new SelectListItem { Text = (DateTime.Today.Year + i).ToString(), Value = (DateTime.Today.Year + i).ToString() });
            }
            model.YearList = yearList;

            var monthList = new List<SelectListItem>();
            monthList.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            for (var i = 1; i <= 12; i++)
            {
                monthList.Add(new SelectListItem { Text = DateTimeFormatInfo.CurrentInfo.GetMonthName(i), Value = i.ToString() });
            }
            model.MonthList = monthList;
        }

        #endregion

    }
}