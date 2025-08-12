using gHRM.Core.Utilities;
using gHRM.Core.Utilities.Constants;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Payroll;
using gHRM.Service;
using gHRM.Service.Basic;
using gHRM.Service.Payroll;
using gHRM.Service.StoreProcedure;
using gHRM.Web.CommonDropdown;
using gHRM.Web.Helpers;
using gHRM.Web.Infrastucture.ExcelImport;
using gHRM.Web.ViewModels;
using gHRM.Web.ViewModels.Payroll;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Validation;
using System.Globalization;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace gHRM.Web.Controllers
{
    public class ExcelImport_SalaryConfigurationController : BaseController
    {
        public IEmployeeService _EmployeeService;
        public ILeaveTypeService _LeaveTypeService;
        public ILeaveHistoryService _LeaveHistoryService;
        public ILeaveELOpeningService _LeaveELOpeningService;
        public IEmployeeTransferService _EmployeeTransferService;
        public IEmployeePromotionService _EmployeePromotionService;
        public IPromotionConfiguredSalaryService _PromotionConfiguredSalaryService;
        public long CreateUserId;

        private IExcelImport ExcelImport;
        private string Name;
        private const string LEAVE_OB = "LeaveOB";
        private const string TRANSFER_BACKLOG = "TransferBacklog";
        private const string PROMOTION_BACKLOG = "PromotionBacklog";
        private const string PRSalaryConfigurationindex = "PRSalaryConfigurationindex";

        private readonly IEmployeeSPService employeeSPService;
        private readonly IPRSalaryConfigurationService prSalaryConfigurationService;
        private readonly IEmployeeService employeeService;
        private readonly IView_EmployeeSalaryConfigurationService viewSalaryConfigurationService;
        private readonly IEmployeeGradeListService employeeGradeListService;
        private readonly IEmployeeMonthlySalaryApprovedService employeeMonthlySalaryApprovedService;
        private readonly IEmployeeMonthlySalaryService employeeMonthlySalaryService;
        private readonly IEmployeeSalaryConfigurationHistoryService employeeSalaryConfigurationHistoryService;
        private readonly IBankNameService bankNameService;
        private readonly IPRComponentService prComponentService;
        private readonly IEmployeeDepartmentService employeeDepartmentService;
        private readonly IEmployeeDesignationService employeeDesignationService;
        private readonly IEmployeePromotionService employeePromotionService;
        private readonly ICompanyWisePayrollConfigService companyWisePayrollConfigService;

        private readonly IOfficeService officeService;
        private CommonStaticDropDown commonStaticDropDown;
        private CommonDynamicDropDown CommonDynamicDropDown;

        public ExcelImport_SalaryConfigurationController(
            IEmployeeService _EmployeeService,
            IEmployeeTransferService _EmployeeTransferService,
            ILeaveTypeService _LeaveTypeService,
            ILeaveHistoryService _LeaveHistoryService,
            ILeaveELOpeningService _LeaveELOpeningService,
            IEmployeePromotionService _EmployeePromotionService,
            IPromotionConfiguredSalaryService _PromotionConfiguredSalaryService,
            IView_EmployeeSalaryConfigurationService viewSalaryConfigurationService,
            IEmployeeSPService employeeSPService, 
            IPRSalaryConfigurationService prSalaryConfigurationService,
            IEmployeeService employeeService, IEmployeeGradeListService employeeGradeListService,
            IEmployeeMonthlySalaryApprovedService employeeMonthlySalaryApprovedService,
            IEmployeeSalaryConfigurationHistoryService employeeSalaryConfigurationHistoryService,
            IEmployeeMonthlySalaryService employeeMonthlySalaryService,
            IBankNameService bankNameService,
            IPRComponentService prComponentService,
            IEmployeeDepartmentService employeeDepartmentService,
            IEmployeeDesignationService employeeDesignationService,
            IEmployeePromotionService employeePromotionService,
            ICompanyWisePayrollConfigService companyWisePayrollConfigService,
            IOfficeService officeService

            )
        {
            CreateUserId = LoggedInEmployeeId ?? 0;
            this._EmployeeService = _EmployeeService;
            this._EmployeeTransferService = _EmployeeTransferService;
            this._LeaveTypeService = _LeaveTypeService;
            this._LeaveHistoryService = _LeaveHistoryService;
            this._LeaveELOpeningService = _LeaveELOpeningService;
            this._EmployeePromotionService = _EmployeePromotionService;
            this._PromotionConfiguredSalaryService = _PromotionConfiguredSalaryService;
            this.employeeSPService = employeeSPService;
            this.prSalaryConfigurationService = prSalaryConfigurationService;
            this.employeeService = employeeService;
            this.viewSalaryConfigurationService = viewSalaryConfigurationService;
            this.employeeGradeListService = employeeGradeListService;
            this.employeeMonthlySalaryApprovedService = employeeMonthlySalaryApprovedService;
            this.employeeSalaryConfigurationHistoryService = employeeSalaryConfigurationHistoryService;
            this.employeeMonthlySalaryService = employeeMonthlySalaryService;
            this.bankNameService = bankNameService;
            this.prComponentService = prComponentService;
            this.employeeDepartmentService = employeeDepartmentService;
            this.employeeDesignationService = employeeDesignationService;
            this.officeService = officeService;
            this.employeePromotionService = employeePromotionService;
            this.companyWisePayrollConfigService = companyWisePayrollConfigService;

            commonStaticDropDown = new CommonStaticDropDown();
            CommonDynamicDropDown = new CommonDynamicDropDown();

        }

        public ActionResult LeaveOB() { Name = LEAVE_OB; return ImportPage(); }
        public ActionResult TransferBacklog() { Name = TRANSFER_BACKLOG; return ImportPage(); }
        public ActionResult PromotionBacklog() { Name = PROMOTION_BACKLOG; return ImportPage(); }

        public ActionResult PRSalaryConfiguration_index() { Name = PRSalaryConfigurationindex; return ImportPage(); }

        [HttpPost]
        public ActionResult Import(string Name, FormCollection formCollection)
        {
            this.Name = Name;
            if (LEAVE_OB == Name) ExcelImport = new LeaveOBExcelImport();
            else if (TRANSFER_BACKLOG == Name) ExcelImport = new TransferExcelImport();
            else if (PROMOTION_BACKLOG == Name) ExcelImport = new PromotionBLExcelImport();
            else if (PRSalaryConfigurationindex == Name)
            {
                ExcelImport = new PRSalaryConfigurationBLExcelImport();

            }                
            else
            {
                ViewBag.ErrMessage = "Excel import service is not Available for " + Name;
                return View("~/Views/Shared/ShowError.cshtml");
            }
            List<string> ErrorMsgList = new List<string>();
            try
            {
                if (Request == null)
                {
                    ErrorMsgList.Add("Invalid Data");
                    ViewBag.AllErrorMsg = ExcelImport.GetAllErrorMsg();
                    return ImportPage();
                }
                HttpPostedFileBase file = Request.Files["BatchFile"];

                if (file == null || file.ContentLength == 0 || string.IsNullOrEmpty(file.FileName))
                {
                    ErrorMsgList.Add("Invalid Data");
                    ViewBag.AllErrorMsg = ExcelImport.GetAllErrorMsg();
                    return ImportPage();
                }
                using (var package = new ExcelPackage(file.InputStream))
                {
                    // ExcelImport.ProcessData(package.Workbook.Worksheets, this);
                    
                    foreach (var sheet in package.Workbook.Worksheets)
                    {
                        string Message = "";
                        var sheetName = sheet.Name;
                        string CurrentSheet = sheetName;

                        //if (PROMOTION_SHEET != sheetName)
                        //{
                        //    ErrorMsgList.Add("No Sheet Found called " + PROMOTION_SHEET);
                        //    break;
                        //}
                        var noOfCol = sheet.Dimension.End.Column;
                        var noOfRow = sheet.Dimension.End.Row;
                    
                        for (int rowIterator = 2; rowIterator <= noOfRow; rowIterator++)
                        {
                            long EmployeeId = 0;
                            int PayrollDesignationId = 0, PromotionTypeId = 0;
                            int CurrentRowNo = rowIterator;
                            try
                            {
                                string EmployeeCode22 = ExcelImportHelper.GetStringFromExcelCell(sheet, rowIterator, 1, "Employee Code", out Message);

                                string EmployeeCode = CommonHelper.GetFormattedEmployeeCodeWithFiveDigit(EmployeeCode22);

                                string GROSSSALARY
         = ExcelImportHelper.GetStringFromExcelCell(sheet, rowIterator, 2, "GROSSSALARY", out Message);
                                string ProvidentFundType
         = ExcelImportHelper.GetStringFromExcelCell(sheet, rowIterator, 3, "Provident Fund Type", out Message);
                                string SalaryType
         = ExcelImportHelper.GetStringFromExcelCell(sheet, rowIterator, 4, "SalaryType", out Message);

                                string GenerationType

         = ExcelImportHelper.GetStringFromExcelCell(sheet, rowIterator, 5, "Generation Type", out Message);

                                string GRADELIST
         = ExcelImportHelper.GetStringFromExcelCell(sheet, rowIterator, 6, "GRADELIST", out Message);

                                string STEP
        = ExcelImportHelper.GetStringFromExcelCell(sheet, rowIterator, 7, "STEP", out Message);

                                var db = new gHRMDBContext();
                                var employeeId = db.Employees.Where(z => z.EmployeeCode == EmployeeCode).Select(i => i.EmployeeId).FirstOrDefault();

                                var employeeTypeId = db.Employees.Where(z => z.EmployeeCode == EmployeeCode).Select(i => i.EmployeeTypeId).FirstOrDefault();

                                int officeId = 0;
                                int newDesignationId = 0;
                                int promotionId = 0;
                                int promotionTypeId = 0;
                                //int employeeTypeId = 0;
                                string pfTypeId = "";
                                double grossSalary = 0;
                                string gradeId = "";
                                string step = "";
                                bool isOverTime = false;
                                bool isOvertimeException = false;
                                string maxOvertimePerDay = "";
                                string maxOvertimePerMonth = "";
                                string loginTime = "";
                                string logoutTime = "";
                                string lastLoginTime = "";
                                string bankAccount = "";
                                string bankName = "";
                                string bankBranchName = "";

                                string promotionDate = "";
                                string nextReviewDate = "";

                                string effectiveStartDate = "";
                                string effectiveEndDate = "";

                                var result = "";
                                bool isOperationSuccess = true;
                                double totalEarnings = 0;
                                bool pfApplicable = false;

                                officeId = (int)db.Employees.Where(z => z.EmployeeId == employeeId).Select(k => k.OfficeId).FirstOrDefault();
                                var _officeLocation_id = db.Offices.Where(z => z.OfficeId == officeId).Select(k => k.OfficeLocationId).FirstOrDefault().ToString();

                                string empSalaryTypeId = SalaryType;
                                string grade = GRADELIST;
                                step = STEP;
                                grossSalary = (double)Convert.ToDecimal(GROSSSALARY);
                                gradeId = GRADELIST;
                                string EmployeeStatusId = db.Employees.Where(z => z.EmployeeId == employeeId).Select(k => k.EmployeeStatusId).FirstOrDefault().ToString();
                                string OfficeLocationId = _officeLocation_id;
                                string providentFundTypeId = ProvidentFundType;

                                var effectiveStartDateDt = Convert.ToDateTime("2024-04-01");
                                var effectiveEndDateDt = Convert.ToDateTime("2099-12-31");
                                var firstDayOfEndMonth = new DateTime(effectiveEndDateDt.Year, effectiveEndDateDt.Month, 1);
                                var lastDayOfEndMonth = new DateTime(effectiveEndDateDt.Year, effectiveEndDateDt.Month, 1).AddMonths(1).AddDays(-1);



                                var salaryYear = effectiveStartDateDt.Year;
                                int salaryMonth = effectiveStartDateDt.Month;

                                //check monthly salary approved (Table: [prl].[EmployeeMonthlySalaryApproved]) for this month and year and of this employee. 
                                //if not found then process will be continued
                                var paramSalaryCheck = new { SalaryYear = salaryYear, SalaryMonth = salaryMonth, EmployeeId = employeeId };
                                var listSalaryApproved = employeeSPService.GetDataWithParameter(paramSalaryCheck, "prl.SP_Check_MonthlySalaryApproved");

                                var checkSalaryConfiguration = listSalaryApproved.Tables[0].AsEnumerable().Select(row => new EmployeeMonthlySalaryApproved()
                                {
                                    EmployeeId = row.Field<long>("EmployeeId"),
                                    PRComponentId = row.Field<int>("PRComponentId"),
                                }).ToList();


                                //if (checkSalaryConfiguration.Any())
                                //    return Json(result = "Already salary Approved for this configuration, Configuration Denied", JsonRequestBehavior.AllowGet);

                                //check salary configuration (table: [prl].[EmployeeMonthlySalary]) for this month and year and IsSendForApproval=1 or IsRejected=1 or IsApproved=1 of this employee.
                                //if not found then process will be continued
                                var listSalaryBeforeApproval = employeeSPService.GetDataWithParameter(paramSalaryCheck, "prl.SP_Check_MonthlySalaryBeforeApproval");
                                var checkSalaryGenerated = listSalaryBeforeApproval.Tables[0].AsEnumerable().Select(row => new EmployeeMonthlySalary()
                                {
                                    EmployeeId = row.Field<long>("EmployeeId"),
                                    PRComponentId = row.Field<int>("PRComponentId"),
                                }).ToList();


                                //if (checkSalaryGenerated.Any())
                                //    return Json(result = "Already salary Generated for this configuration, Configuration Denied", JsonRequestBehavior.AllowGet);

                               
                                //using (TransactionScope scope = new TransactionScope())
                                //{
                                    try
                                    {
                                        //if salary configuration found for this employee ([prl].[PRSalaryConfiguration]) 
                                        //then update as isactive=0
                                        var existingEmpSalary = prSalaryConfigurationService.ExisstPRSalaryConfigurationByEmployeeId(employeeId);

                                        if (existingEmpSalary)
                                        {
                                            var paramS = new { EffectiveStartDate = effectiveStartDateDt, EmployeeId = employeeId };
                                            employeeSPService.GetDataWithParameter(paramS, "prl.SP_DeleteSalaryConfigurationForSameEffectiveStartDate");
                                        }
                                        // List<PRSalaryConfigurationViewModel> SalaryConfigurationList = new List<PRSalaryConfigurationViewModel>();

                                        List<PRSalaryScaleViewModel> SalaryConfigurationList = new List<PRSalaryScaleViewModel>();

                                        if (GenerationType == "NPS") // salary stucture pass with login time 
                                        {
                                            // Log or perform some action specific to "NPS"
                                            SalaryConfigurationList = this.GenerateSalaryForEmployeeInPayScale(empSalaryTypeId, grade, step, Convert.ToInt32(EmployeeStatusId), Convert.ToInt32(OfficeLocationId), providentFundTypeId);
                                        }
                                        else if (GenerationType == "PS")
                                        {
                                            // Log or perform some action specific to "PS"
                                            SalaryConfigurationList = this.GenerateSalaryForEmployeeInPayScale(empSalaryTypeId, grade, step, Convert.ToInt32(EmployeeStatusId), Convert.ToInt32(OfficeLocationId), providentFundTypeId);
                                        }


                                        if (SalaryConfigurationList != null && SalaryConfigurationList.Any())
                                        {
                                            //get total earnings from salary detail listings
                                            totalEarnings = Convert.ToDouble(SalaryConfigurationList.Sum(p => p.ComponentAmount));

                                            //let's insert into [prl].[PRSalaryConfiguration]
                                            InsertNewSalaryConfiguration(SalaryConfigurationList, officeId, employeeId, effectiveStartDateDt, effectiveEndDateDt);

                                            //get possible provident fund related components
                                            var prComponents = prComponentService.GetMany(p => p.IsProvidentFundComponent == true).ToList();

                                            //check provident fund is applicable or not 
                                            foreach (var item in SalaryConfigurationList)
                                            {
                                                if (prComponents.Where(p => p.PRComponentID == item.PRComponentId).Any())
                                                {
                                                    pfApplicable = true;
                                                    break;
                                                }
                                            }
                                        }

                                        int salarygradeId = 0;
                                        int salarystep = 0;
                                        gradeId = GRADELIST;
                                        if (employeeTypeId == Convert.ToInt32(EmployeeTypeConfigConstants.PayScale))//Under Pay Scale
                                        {
                                            salarygradeId =  Convert.ToInt32(gradeId);
                                            salarystep = Convert.ToInt32(step);
                                        }

                                        //let's update employee related information in employee table
                                        UpdateEmployee(employeeId, newDesignationId, Convert.ToInt32(employeeTypeId), pfApplicable, Convert.ToInt32(providentFundTypeId),
                                            grossSalary, Convert.ToInt32(salarygradeId), Convert.ToInt32(salarystep), totalEarnings,
                                            isOverTime, isOvertimeException, maxOvertimePerDay, maxOvertimePerMonth, loginTime, logoutTime, lastLoginTime,
                                            bankAccount, bankName, bankBranchName, effectiveStartDateDt, effectiveEndDateDt);

                                        //let's update promotion info in promo.EmployeePromotion table if found newDesignationId  
                                        //TODO: this feature need to review                   
                                        //if (newDesignationId > 0
                                        //    && !string.IsNullOrWhiteSpace( promotionDate) &&
                                        //    !string.IsNullOrWhiteSpace(nextReviewDate) 
                                        //    )
                                        //{
                                        //    //update this promotion as reviewed
                                        //    UpdatePromotion(promotionId);

                                        //    //let's add new employee promotion into promo.EmployeePromotion
                                        //    SavePromotion(employeeId, newDesignationId, promotionDate, nextReviewDate);
                                        //}

                                        result = "OK";
                                    }
                                    catch (Exception ex)
                                    {
                                        isOperationSuccess = false;
                                        result = ex.InnerException.Message.ToString();
                                    }

                                    //if (isOperationSuccess)
                                    //    scope.Complete();

                                    //scope.Dispose();
                              //  }



                                //this.SalaryConfigurationSave_EXCEL(0, Convert.ToInt64(employeeid), 0, 0, 0, Convert.ToInt32(employeetypeid), ProvidentFundType, Convert.ToDouble(GROSSSALARY), GRADELIST, STEP, false, false, "", "", "", SalaryType , "", "", "", "", "", "", "", "");

                                //this.SalaryConfigurationSave_EXCEL(SalaryConfigurationList, )

                            }
                            catch (Exception ex)
                            {
                                Message = ex.Message;
                                ErrorMsgList.Add(ExcelImportHelper.GetErrorWithRowNo(CurrentSheet, CurrentRowNo, Message));
                                continue;
                            }
                        }
                    }

                }
            }
            catch (DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);
                var fullErrorMessage = string.Join("; ", errorMessages);
                var exceptionMessage = string.Concat(ex.Message, " The validation errors are: ", fullErrorMessage);
                throw new DbEntityValidationException(exceptionMessage, ex.EntityValidationErrors);
            }
            ViewBag.AllErrorMsg = ExcelImport.GetAllErrorMsg();
            return ImportPage();
        }

        private ActionResult ImportPage()
        {
            ViewData["Name"] = Name;
            SetPageTitle();
            SetSaveBtnCaption();
            SetSampleFilePath();
            return View("Index");
        }

        private void SetPageTitle()
        {
            string PageTitle = "";
            switch (Name)
            {
                case LEAVE_OB:
                    PageTitle = "Import Earn Leave(EL) , Casual Leave And  Sick Leave";
                    break;
                case TRANSFER_BACKLOG:
                    PageTitle = "Import Exsting Transfer Backlogs";
                    break;
                case PROMOTION_BACKLOG:
                    PageTitle = "Import Exsting Promotion Backlogs";
                    break;
                case PRSalaryConfigurationindex:
                    PageTitle = "Import Salary Configuration";
                    break;
                default:
                    break;
            }
            ViewData["PageTitle"] = PageTitle;
        }

        private void SetSaveBtnCaption()
        {
            string SaveBtnCaption = "";
            switch (Name)
            {
                case LEAVE_OB:
                    SaveBtnCaption = "Click Here to Import EL/Cl/SL";
                    break;
                case TRANSFER_BACKLOG:
                    SaveBtnCaption = "Click Here to Import your Transfer Backlogs";
                    break;
                case PROMOTION_BACKLOG:
                    SaveBtnCaption = "Click Here to Import your Promotion Backlogs";
                    break;
                case PRSalaryConfigurationindex:
                    SaveBtnCaption = "Click Here to Import your Salary Configuration";
                    break;
                default:
                    break;
            }
            ViewData["SaveBtnCaption"] = SaveBtnCaption;
        }

        private void SetSampleFilePath()
        {
            string SampleFilePath = "";
            switch (Name)
            {
                case LEAVE_OB:
                    SampleFilePath = "leave/Leave_Opening_Data_Format.xlsx";
                    break;
                case TRANSFER_BACKLOG:
                    SampleFilePath = "transfer/transfer-backlog-import-sample-file.xlsx";
                    break;
                case PROMOTION_BACKLOG:
                    SampleFilePath = "promotion/promotion-backlog-import-sample-file.xlsx";
                    break;
                case PRSalaryConfigurationindex:
                    SampleFilePath = "salary/salary-import-sample-file.xlsx";
                    break;
                default:
                    break;
            }
            ViewData["SampleFilePath"] = "/Assets/docs/" + SampleFilePath;
        }


        private void InsertNewSalaryConfiguration(
        List<PRSalaryScaleViewModel> salaryConfigurationList,
        int officeId, long employeeId,
        DateTime effectiveStartDate,
        DateTime effectiveEndDate)
        {
            var crObj = new List<PRSalaryScaleViewModel>();
            foreach (var item in salaryConfigurationList)
            {
                var entity = new PRSalaryConfiguration();
                entity.OfficeID = officeId;
                entity.EmployeeID = employeeId;
                entity.PRComponentID = item.PRComponentId;
                entity.ComponentAmount = item.ComponentAmount;
                entity.EffectiveStartDate = effectiveStartDate;
                entity.EffectiveEndDate = effectiveEndDate;
                entity.IsActive = true;
                entity.ComponentCategory = item.ComponentCategory;
                entity.TransactionType = item.TransactionType;
                entity.CreateUser = Convert.ToInt32(SessionHelper.LoggedInEmployeeID);
                entity.CreateDate = DateTime.UtcNow;
                entity.UpdateDate = DateTime.UtcNow;
                entity.UpdateUser = Convert.ToInt32(SessionHelper.LoggedInEmployeeID);
                //entity.IncrementMonth = incrementMonth;
                //entity.IncrementYear = incrementYear;
                prSalaryConfigurationService.Create(entity);
            }
        }


        private void UpdateEmployee(
                long employeeId,
                int newDesignationId,
                int employeeTypeId,
                bool PFApplicable,
                int pfTypeId,

                double grossSalary,
                int gradeId,
                int step,
                double totalEarnings,

                bool isOverTime,
                bool isOvertimeException,
                string maxOvertimePerDay,
                string maxOvertimePerMonth,
                string loginTime,
                string logoutTime,
                string lastLoginTime,

                string bankAccount,
                string bankName,
                string bankBranchName,

                DateTime effectiveStartDate,
                DateTime effectiveEndDate
           )
        {
            var model = employeeService.GetByEmpId(employeeId);

            if (SessionHelper.PayrollConfigurationType == PayrollConfigurationTypeConstants.Basic)
            {
                model.BasicSalary = Convert.ToDecimal(grossSalary);
                model.GrossSalary = 0;
            }
            else
            {
                model.BasicSalary = 0;
                model.GrossSalary = Convert.ToDecimal(grossSalary);
            }

            model.TotalEarnings = Convert.ToDecimal(totalEarnings);
            model.EmployeeTypeId = employeeTypeId;

            if (PFApplicable == true)
            {
                model.IsPFApplicable = true;
                model.IsPFClossed = false;
            }
            else
            {
                model.IsPFApplicable = false;
                model.IsPFClossed = true;
            }

            //model.BankAccountNo = bankAccount;
            model.GradeId = gradeId;
            model.Step = step;
           // model.LoginTime = Convert.ToDateTime(DateTime.Now);
           // model.LogoutTime = Convert.ToDateTime(DateTime.Now);
           /// model.LastLoginTime = Convert.ToDateTime(DateTime.Now);
            model.EffectiveStartDate = effectiveStartDate;
            model.EffectiveEndDate = effectiveEndDate;
          //  model.IsOverTime = isOverTime;
           // model.IsOvertimeException = isOvertimeException;
           // model.MaxOvertimePerDay = maxOvertimePerDay == string.Empty ? 0 : Convert.ToDecimal(maxOvertimePerDay);
          //  model.MaxOvertimePerMonth = maxOvertimePerMonth == string.Empty ? 0 : Convert.ToDecimal(maxOvertimePerMonth);
            model.UpdateUser = SessionHelper.LoggedInEmployeeID;
            model.UpdateDate = DateTime.Now;
            //model.BankName = bankName == null ? "" : bankName;
           // model.BankBranchName = bankBranchName == null ? "" : bankBranchName;
           // model.PFTypeId = pfTypeId;

            if (newDesignationId > 0)
                model.DesignationId = newDesignationId;

            employeeService.Update(model);
        }


        public List<PRSalaryScaleViewModel> GenerateSalaryForEmployeeInPayScale(string empSalaryTypeId, string grade, string scale, int EmployeeStatusId, int OfficeLocationId, string providentFundTypeId)
        {
            List<PRSalaryScaleViewModel> dataTable = new List<PRSalaryScaleViewModel>();
            double basicSalary = 0;
            try
            {
                var param = new
                {
                    GradeId = Convert.ToInt32(grade)
                };

                //get grade by grade id from [EmployeeGradeList]
                var salaryGrade = employeeSPService.GetDataWithParameter(param, "prl.SP_Get_EmployeeGradeByGradeId");

                double initialAmt = Convert.ToDouble(salaryGrade.Tables[0].Rows[0][3].ToString());
                double amtPerIncrement = Convert.ToDouble(salaryGrade.Tables[0].Rows[0][4].ToString());
                double scaleInStep = Convert.ToDouble(scale);

                //calculate Gross about
                var grossSalary = CalcualteGross(initialAmt, amtPerIncrement, scaleInStep);

                var param2 = new
                {
                    EmployeeTypeId = Convert.ToInt32(empSalaryTypeId),
                    EmployeeStatusId = EmployeeStatusId,
                    OfficeLocationId = OfficeLocationId,
                    PFTypeId = Convert.ToInt32(providentFundTypeId)
                };

                //get payroll components from [prl].[PRComponent]
                var empTypeWiseCompConfig = employeeSPService.GetDataWithParameter(param2, "prl.SP_Get_EmployeeTypeWiseComponentConfiguration");

                for (int i = 0; i <= empTypeWiseCompConfig.Tables[0].Rows.Count - 1; i++)
                {
                    if (empTypeWiseCompConfig.Tables[0].Rows[i][3].ToString().Trim() == "Basic Salary")
                    {
                        var ratioBaseOn = empTypeWiseCompConfig.Tables[0].Rows[i][6].ToString().Trim();
                        var payrollConfigurationType = SessionHelper.PayrollConfigurationType;

                        if (payrollConfigurationType == PayrollConfigurationTypeConstants.Basic)
                        {
                            if (ratioBaseOn != SalaryRatioConstants.NotRequired)
                                continue;

                            var ratio = Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentAmount"].ToString());
                            basicSalary = CalculateBasicRatioOrFixedforComponent(ratio, grossSalary);
                            break;
                        }
                        else
                        {
                            if (ratioBaseOn != SalaryRatioConstants.Gross)
                                continue;

                            var ratio = Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentAmount"].ToString());
                            basicSalary = CalculateRatioforComponent(ratio, grossSalary);
                            break;
                        }
                    }

                    //break;
                }

                if (basicSalary > 0)
                {
                    dataTable = EmployeeInPayScale(grade, scale, empSalaryTypeId, basicSalary, grossSalary, EmployeeStatusId, OfficeLocationId, Convert.ToInt32(providentFundTypeId));
                }

                return dataTable;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        private List<PRSalaryScaleViewModel> EmployeeInPayScale(string grade, string scale, string empSalaryTypeId, double basicSalary, double gross, int EmployeeStatusId, int OfficeLocationId, int pfTypeId)
        {
            var param2 = new { EmployeeTypeId = Convert.ToInt32(empSalaryTypeId), EmployeeStatusId = EmployeeStatusId, OfficeLocationId = OfficeLocationId, PFTypeId = pfTypeId };
            var empTypeWiseCompConfig = employeeSPService.GetDataWithParameter(param2, "prl.SP_Get_EmployeeTypeWiseComponentConfiguration");
            empTypeWiseCompConfig.Tables[0].Columns.Add(new DataColumn("CalculatedAmount", typeof(System.Double)));

            List<PRSalaryScaleViewModel> dataList = new List<PRSalaryScaleViewModel>();

            for (int i = 0; i <= empTypeWiseCompConfig.Tables[0].Rows.Count - 1; i++)
            {
                var componentName = empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentName"].ToString();
                var componentType = empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentType"].ToString();

                var payrollConfigurationType = SessionHelper.PayrollConfigurationType;

                if (payrollConfigurationType == PayrollConfigurationTypeConstants.Basic
                    && componentName == "Basic Salary")
                {
                    if (componentType != SalaryCalculationTypeConstants.Fixed)
                        continue;
                }

                var ratioPercent = Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentAmount"].ToString());
                var ratioBasedOn = empTypeWiseCompConfig.Tables[0].Rows[i]["RatioBasedOn"].ToString();
                var salaryRoundType = empTypeWiseCompConfig.Tables[0].Rows[i]["SalaryRoundType"].ToString();

                if (componentType == SalaryCalculationTypeConstants.Ratio
                    && ratioBasedOn == RatioBasedOnConstants.Gross)
                {
                    var ratio = CalculateRatioforComponent(Convert.ToDouble(ratioPercent), gross);
                    if (salaryRoundType == "RoundUp")
                    {
                        ratio = Math.Round(ratio);
                    }
                    if (salaryRoundType == "RoundDown")
                    {
                        ratio = Math.Ceiling(ratio);
                    }
                    var maxLimit = Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["MaximumLimit"].ToString());
                    var minLimit = Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["MinimumLimit"].ToString());
                    if (ratio < minLimit && minLimit != 0)
                    {
                        ratio = minLimit;
                    }
                    if (ratio > maxLimit && maxLimit != 0)
                    {
                        ratio = maxLimit;
                    }

                    empTypeWiseCompConfig.Tables[0].Rows[i]["CalculatedAmount"] = ratio;
                }
                else if (componentType == SalaryCalculationTypeConstants.Ratio
                   && ratioBasedOn == RatioBasedOnConstants.Basic)
                {
                    var ratio = CalculateRatioforComponent(Convert.ToDouble(ratioPercent), basicSalary);

                    if (salaryRoundType == "RoundUp")
                    {
                        ratio = Math.Round(ratio);
                    }
                    if (salaryRoundType == "RoundDown")
                    {
                        ratio = Math.Ceiling(ratio);
                    }

                    var maxLimit = Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["MaximumLimit"].ToString());
                    var minLimit = Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["MinimumLimit"].ToString());
                    if (ratio < minLimit && minLimit != 0)
                    {
                        ratio = minLimit;
                    }
                    if (ratio > maxLimit && maxLimit != 0)
                    {
                        ratio = maxLimit;
                    }

                    empTypeWiseCompConfig.Tables[0].Rows[i]["CalculatedAmount"] = ratio;
                }
                else if (componentType == SalaryCalculationTypeConstants.Fixed
                        && ratioBasedOn == RatioBasedOnConstants.NotRequired)
                {
                    empTypeWiseCompConfig.Tables[0].Rows[i]["CalculatedAmount"] = basicSalary;
                }
                else if (componentType == SalaryCalculationTypeConstants.Fixed)
                {
                    empTypeWiseCompConfig.Tables[0].Rows[i]["CalculatedAmount"] = ratioPercent;//for fixed ratioPercentage is the fixed amount
                }

                dataList.Add(new PRSalaryScaleViewModel
                {
                    PRComponentId = empTypeWiseCompConfig.Tables[0].Rows[i].Field<int>("PRComponentId"),
                    EmployeeTypeName = empTypeWiseCompConfig.Tables[0].Rows[i].Field<string>("EmployeeTypeName"),
                    ComponentGroupName = empTypeWiseCompConfig.Tables[0].Rows[i].Field<string>("ComponentGroupName"),
                    ComponentName = empTypeWiseCompConfig.Tables[0].Rows[i].Field<string>("ComponentName"),
                    ComponentType = empTypeWiseCompConfig.Tables[0].Rows[i].Field<string>("ComponentType"),
                    ComponentAmount = empTypeWiseCompConfig.Tables[0].Rows[i].Field<decimal>("ComponentAmount"),
                    RatioBasedOn = empTypeWiseCompConfig.Tables[0].Rows[i].Field<string>("RatioBasedOn"),
                    EmployeeTypeId = empTypeWiseCompConfig.Tables[0].Rows[i].Field<int>("EmployeeTypeId"),
                    CalculatedAmount = empTypeWiseCompConfig.Tables[0].Rows[i].Field<double>("CalculatedAmount"),
                    ComponentCategory = empTypeWiseCompConfig.Tables[0].Rows[i].Field<string>("ComponentCategory"),
                    TransactionType = empTypeWiseCompConfig.Tables[0].Rows[i].Field<string>("TransactionType"),
                    EmployeeStatusId = empTypeWiseCompConfig.Tables[0].Rows[i].Field<int?>("EmployeeStatusId"),
                    TransactionTypeView = empTypeWiseCompConfig.Tables[0].Rows[i].Field<string>("TransactionTypeView")
                });
            }

            return dataList;
        }

        private double CalculateBasicRatioOrFixedforComponent(double ratio, double amount)
        {
            var payrollConfigurationType = SessionHelper.PayrollConfigurationType;
            if (payrollConfigurationType == PayrollConfigurationTypeConstants.Basic)
                return amount;

            return amount != 0 ? (ratio * amount) / 100 : 0;
        }

        private double CalcualteGross(double initialAmt, double amtPerIncrement, double scale)
        {
            double grossSalary = 0;
            if (scale == 0)
            {
                grossSalary = initialAmt;
            }
            else
            {
                grossSalary = initialAmt + (amtPerIncrement * scale);
            }
            return grossSalary;
        }

        private double CalculateRatioforComponent(double ratio, double amount)
        {
            return amount != 0 ? (ratio * amount) / 100 : 0;
        }


        private List<PRSalaryScaleViewModel> EmployeeNotInPayScale(string empSalaryTypeId, double basicSalary, double grossSalary, int EmployeeStatusId, int OfficeLocationId)
        {
            var param2 = new { EmployeeTypeId = Convert.ToInt32(empSalaryTypeId), EmployeeStatus = EmployeeStatusId, OfficeLocationId = OfficeLocationId };
            var empTypeWiseCompConfig = employeeSPService.GetDataWithParameter(param2, "prl.SP_Get_EmployeeTypeWiseComponentConfiguration");
            empTypeWiseCompConfig.Tables[0].Columns.Add(new DataColumn("CalculatedAmount", typeof(System.Double)));

            for (int i = 0; i <= empTypeWiseCompConfig.Tables[0].Rows.Count - 1; i++)
            {
                var componentName = empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentName"].ToString();
                var componentType = empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentType"].ToString();
                var ratioPercent = Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentAmount"].ToString());
                var ratioBasedOn = empTypeWiseCompConfig.Tables[0].Rows[i]["RatioBasedOn"].ToString();

                if (componentType == "R" && ratioBasedOn == "G")
                {
                    empTypeWiseCompConfig.Tables[0].Rows[i]["CalculatedAmount"] = CalculateRatioforComponent(Convert.ToDouble(ratioPercent), grossSalary);

                }
                else if (componentType == "R" && ratioBasedOn == "B")
                {
                    empTypeWiseCompConfig.Tables[0].Rows[i]["CalculatedAmount"] = CalculateRatioforComponent(Convert.ToDouble(ratioPercent), basicSalary);
                }
                else if (componentType == "F")
                {
                    empTypeWiseCompConfig.Tables[0].Rows[i]["CalculatedAmount"] = ratioPercent;//for fixed ratioPercentage is the fixed amount
                }
            }

            List<PRSalaryScaleViewModel> dataList = new List<PRSalaryScaleViewModel>();

            dataList = empTypeWiseCompConfig.Tables[0].AsEnumerable()
            .Select(row => new PRSalaryScaleViewModel
            {
                PRComponentId = row.Field<int>("PRComponentId"),
                EmployeeTypeName = row.Field<string>("EmployeeTypeName"),
                ComponentGroupName = row.Field<string>("ComponentGroupName"),
                ComponentName = row.Field<string>("ComponentName"),
                ComponentType = row.Field<string>("ComponentType"),
                ComponentAmount = row.Field<decimal>("ComponentAmount"),
                RatioBasedOn = row.Field<string>("RatioBasedOn"),
                EmployeeTypeId = row.Field<int>("EmployeeTypeId"),
                CalculatedAmount = row.Field<double>("CalculatedAmount"),
                ComponentCategory = row.Field<string>("ComponentCategory"),
                TransactionType = row.Field<string>("TransactionType"),
                TransactionTypeView = row.Field<string>("TransactionTypeView"),
            }).ToList();

            return dataList;
        }

        public List<PRSalaryScaleViewModel> GenerateSalaryForEmployeeNotInPayScale(string empSalaryTypeId, double grossSalary, int EmployeeStatusId, int OfficeLocationId)
        {
            List<PRSalaryScaleViewModel> dataTable = new List<PRSalaryScaleViewModel>();
            double basicSalary = 0;
            try
            {
                var param2 = new { EmployeeTypeId = Convert.ToInt32(empSalaryTypeId), EmployeeStatusId = EmployeeStatusId, OfficeLocationId = OfficeLocationId };
                var empTypeWiseCompConfig = employeeSPService.GetDataWithParameter(param2, "prl.SP_Get_EmployeeTypeWiseComponentConfiguration");
                for (int i = 0; i <= empTypeWiseCompConfig.Tables[0].Rows.Count - 1; i++)
                {
                    if (empTypeWiseCompConfig.Tables[0].Rows[i][3].ToString().Trim() == "Basic Salary")
                    {
                        if (empTypeWiseCompConfig.Tables[0].Rows[i][4].ToString().Trim() == "R")
                        {
                            if (empTypeWiseCompConfig.Tables[0].Rows[i][6].ToString().Trim() == "G")
                            {
                                basicSalary = CalculateRatioforComponent(Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentAmount"].ToString()), grossSalary);
                                break;
                            }
                        }
                        if (empTypeWiseCompConfig.Tables[0].Rows[i][4].ToString().Trim() == "F")
                        {
                            basicSalary = Convert.ToDouble(empTypeWiseCompConfig.Tables[0].Rows[i]["ComponentAmount"].ToString());
                            break;
                        }
                    }
                    //break;
                }

                if (basicSalary > 0)
                {
                    dataTable = EmployeeNotInPayScale(empSalaryTypeId, basicSalary, grossSalary, EmployeeStatusId, OfficeLocationId);
                }

                return dataTable;

            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public void SalaryConfigurationSave_EXCEL(
    int officeId,
    long employeeId,
    int newDesignationId,
    int promotionId,
    int promotionTypeId,
    int employeeTypeId,
    string pfTypeId,
    double grossSalary,
    string gradeId,
    string step,
    bool isOverTime,
    bool isOvertimeException,
    string maxOvertimePerDay,
    string maxOvertimePerMonth,
    string loginTime,
    string logoutTime,
    string lastLoginTime,
    string bankAccount,
    string bankName,
    string bankBranchName,

    string promotionDate,
    string nextReviewDate,

    string effectiveStartDate,
    string effectiveEndDate
   )
        {
            var result = "";
            bool isOperationSuccess = true;
            double totalEarnings = 0;
            bool pfApplicable = false;

            //if (!(employeeId > 0))
            //    return Json(result = "Employee and Employee Office Detail Missing", JsonRequestBehavior.AllowGet);

            //get office from employee table
            //officeId = Convert.ToInt32(employeeService.GetById(Convert.ToInt32(employeeId)).OfficeId);

            IEmployeeSPService employeeSPService22 = new EmployeeSPService();

            var db = new gHRMDBContext();
            officeId = (int)db.Employees.Where(z => z.EmployeeId == employeeId).Select(k => k.OfficeId).FirstOrDefault();
            var _officeLocation_id = db.Offices.Where(z => z.OfficeId == officeId).Select(k => k.OfficeLocationId).FirstOrDefault().ToString();

            string empSalaryTypeId = logoutTime;
            string grade = gradeId;
            string EmployeeStatusId = db.Employees.Where(z => z.EmployeeId == employeeId).Select(k => k.EmployeeStatusId).FirstOrDefault().ToString();
            string OfficeLocationId = _officeLocation_id;
            string providentFundTypeId = pfTypeId;

            var effectiveStartDateDt = Convert.ToDateTime("2024-04-01");
            var effectiveEndDateDt = Convert.ToDateTime("2099-12-31");
            var firstDayOfEndMonth = new DateTime(effectiveEndDateDt.Year, effectiveEndDateDt.Month, 1);
            var lastDayOfEndMonth = new DateTime(effectiveEndDateDt.Year, effectiveEndDateDt.Month, 1).AddMonths(1).AddDays(-1);



            var salaryYear = effectiveStartDateDt.Year;
            int salaryMonth = effectiveStartDateDt.Month;

            //check monthly salary approved (Table: [prl].[EmployeeMonthlySalaryApproved]) for this month and year and of this employee. 
            //if not found then process will be continued
            var paramSalaryCheck = new { SalaryYear = salaryYear, SalaryMonth = salaryMonth, EmployeeId = employeeId };
            DataSet listSalaryApproved = employeeSPService22.GetDataWithParameter(paramSalaryCheck, "prl.SP_Check_MonthlySalaryApproved");

            var checkSalaryConfiguration = listSalaryApproved.Tables[0].AsEnumerable().Select(row => new EmployeeMonthlySalaryApproved()
            {
                EmployeeId = row.Field<long>("EmployeeId"),
                PRComponentId = row.Field<int>("PRComponentId"),
            }).ToList();


            //if (checkSalaryConfiguration.Any())
            //    return Json(result = "Already salary Approved for this configuration, Configuration Denied", JsonRequestBehavior.AllowGet);

            //check salary configuration (table: [prl].[EmployeeMonthlySalary]) for this month and year and IsSendForApproval=1 or IsRejected=1 or IsApproved=1 of this employee.
            //if not found then process will be continued
            var listSalaryBeforeApproval = employeeSPService22.GetDataWithParameter(paramSalaryCheck, "prl.SP_Check_MonthlySalaryBeforeApproval");
            var checkSalaryGenerated = listSalaryBeforeApproval.Tables[0].AsEnumerable().Select(row => new EmployeeMonthlySalary()
            {
                EmployeeId = row.Field<long>("EmployeeId"),
                PRComponentId = row.Field<int>("PRComponentId"),
            }).ToList();


            //if (checkSalaryGenerated.Any())
            //    return Json(result = "Already salary Generated for this configuration, Configuration Denied", JsonRequestBehavior.AllowGet);

            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    //if salary configuration found for this employee ([prl].[PRSalaryConfiguration]) 
                    //then update as isactive=0
                    var existingEmpSalary = prSalaryConfigurationService.ExisstPRSalaryConfigurationByEmployeeId(employeeId);

                    if (existingEmpSalary)
                    {
                        var paramS = new { EffectiveStartDate = effectiveStartDateDt, EmployeeId = employeeId };
                        employeeSPService.GetDataWithParameter(paramS, "prl.SP_DeleteSalaryConfigurationForSameEffectiveStartDate");
                    }
                    // List<PRSalaryConfigurationViewModel> SalaryConfigurationList = new List<PRSalaryConfigurationViewModel>();

                    List<PRSalaryScaleViewModel> SalaryConfigurationList = new List<PRSalaryScaleViewModel>();

                    if (loginTime == "NPS") // salary stucture pass with login time 
                    {
                        // Log or perform some action specific to "NPS"
                        SalaryConfigurationList = this.GenerateSalaryForEmployeeInPayScale(empSalaryTypeId, grade, step, Convert.ToInt32(EmployeeStatusId), Convert.ToInt32(OfficeLocationId), providentFundTypeId);
                    }
                    else if (loginTime == "PS")
                    {
                        // Log or perform some action specific to "PS"
                        SalaryConfigurationList = this.GenerateSalaryForEmployeeInPayScale(empSalaryTypeId, grade, step, Convert.ToInt32(EmployeeStatusId), Convert.ToInt32(OfficeLocationId), providentFundTypeId);
                    }


                    if (SalaryConfigurationList != null && SalaryConfigurationList.Any())
                    {
                        //get total earnings from salary detail listings
                        totalEarnings = Convert.ToDouble(SalaryConfigurationList.Sum(p => p.ComponentAmount));

                        //let's insert into [prl].[PRSalaryConfiguration]
                        InsertNewSalaryConfiguration(SalaryConfigurationList, officeId, employeeId, effectiveStartDateDt, effectiveEndDateDt);

                        //get possible provident fund related components
                        var prComponents = prComponentService.GetMany(p => p.IsProvidentFundComponent == true).ToList();

                        //check provident fund is applicable or not 
                        foreach (var item in SalaryConfigurationList)
                        {
                            if (prComponents.Where(p => p.PRComponentID == item.PRComponentId).Any())
                            {
                                pfApplicable = true;
                                break;
                            }
                        }
                    }

                    int salarygradeId = 0;
                    int salarystep = 0;

                    if (employeeTypeId == Convert.ToInt32(EmployeeTypeConfigConstants.PayScale))//Under Pay Scale
                    {
                        salarygradeId = Convert.ToInt32(gradeId);
                        salarystep =  Convert.ToInt32(step);
                    }

                    //let's update employee related information in employee table
                    UpdateEmployee(employeeId, newDesignationId, employeeTypeId, pfApplicable, Convert.ToInt32(pfTypeId),
                        grossSalary, Convert.ToInt32(salarygradeId), Convert.ToInt32(salarystep), totalEarnings,
                        isOverTime, isOvertimeException, maxOvertimePerDay, maxOvertimePerMonth, loginTime, logoutTime, lastLoginTime,
                        bankAccount, bankName, bankBranchName, effectiveStartDateDt, effectiveEndDateDt);

                    //let's update promotion info in promo.EmployeePromotion table if found newDesignationId  
                    //TODO: this feature need to review                   
                    //if (newDesignationId > 0
                    //    && !string.IsNullOrWhiteSpace( promotionDate) &&
                    //    !string.IsNullOrWhiteSpace(nextReviewDate) 
                    //    )
                    //{
                    //    //update this promotion as reviewed
                    //    UpdatePromotion(promotionId);

                    //    //let's add new employee promotion into promo.EmployeePromotion
                    //    SavePromotion(employeeId, newDesignationId, promotionDate, nextReviewDate);
                    //}

                    result = "OK";
                }
                catch (Exception ex)
                {
                    isOperationSuccess = false;
                    result = ex.InnerException.Message.ToString();
                }

                if (isOperationSuccess)
                    scope.Complete();

                scope.Dispose();
            }


        }

        private List<View_EmployeeSalaryConfiguration> GenerateDataList(string employeeCode)
        {
            var empList = new List<View_EmployeeSalaryConfiguration>();

            var param = new { EmployeeCode = Convert.ToString(employeeCode) };
            var employeeData = employeeSPService.GetDataWithParameter(param, "prl.SP_GetPayroll_EmployeebyEmployeeCode");

            var empdataList = employeeData.Tables[0].AsEnumerable()
            .Select(row => new EmployeeViewModel
            {
                OfficeId = row.Field<int>("OfficeId"),
                EmployeeId = row.Field<long>("EmployeeId"),
                EmployeeCode = row.Field<string>("EmployeeCode"),
                EmployeeName = row.Field<string>("EmployeeName"),
                EmployeeNameBng = row.Field<string>("EmployeeNameBng"),
                EmployeeTypeId = row.Field<int?>("EmployeeTypeId"),
                EmployeeStatusId = Convert.ToInt32(row.Field<int?>("EmployeeStatusId")),
                EmployeeStatusName = row.Field<string>("EmployeeStatusName"),
                EmployeeStatusValue = row.Field<string>("EmployeeStatusValue"),
                IsSalaryApplicable = row.Field<bool?>("IsSalaryApplicable"),
                DepartmentName = row.Field<string>("DepartmentName"),
                DesignationName = row.Field<string>("OffcDesignName"),
                FirstJoiningDateMsg = row.Field<string>("FirstJoiningDate"),
                ConfirmationDateMsg = row.Field<string>("ConfirmationDate"),
                BankAccountNo = row.Field<string>("BankAccountNo"),
                OfficeLocationId = row.Field<int>("OfficeLocationId"),
                PFTypeId = row.Field<int>("PFTypeId")
            }).ToList();

            foreach (var item in empdataList)
            {
                var data = new View_EmployeeSalaryConfiguration();
                data.OfficeID = Convert.ToInt32(item.OfficeId);
                data.EmployeeID = item.EmployeeId;
                data.PRComponentId = 0;
                data.EmployeeTypeName = "";
                data.ComponentGroupName = "";
                data.ComponentName = "";
                data.IsActive = true;
                data.CalculatedAmount = 0;
                data.ComponentType = "";
                data.RatioBasedOn = "";
                data.EmployeeTypeId = item.EmployeeTypeId == null ? 0 : item.EmployeeTypeId.Value;
                data.EffectiveStartDate = DateTime.Now.ToString("dd-MMM-yyyy");//DateTime.Today.ToString();
                var dateAdv = DateTime.Now.AddYears(3);
                data.EffectiveEndDate = dateAdv.ToString("dd-MMM-yyyy");
                data.GrossSalary = 0;
                data.BasicSalary = 0;
                data.BankAccountNo = "";
                data.Step = 0;
                data.GradeId = 0;
                data.LogInTime = "10:00:00";
                data.LogOutTime = "18:00:00";
                data.LastLoginTime = "10:00:00";
                data.IsOverTime = false;
                //data.OvertimeHour = 0;
                //data.IncrementMonth = 0;
                data.EmployeeCode = item.EmployeeCode;
                data.EmployeeName = item.EmployeeName;
                data.EmployeeNameBng = item.EmployeeNameBng;
                data.EmployeeStatusId = item.EmployeeStatusId;
                data.EmployeeStatusName = item.EmployeeStatusName;
                data.OfficeLocationId = item.OfficeLocationId;
                // data.EmployeeStatusName = ReturnEmployeeStatusReverse(item.EmployeeStatus.Trim());
                //data.DepartmentName = item.DepartmentName;
                //data.DesignationName = item.DesignationName;

                empList.Add(data);
            }
            return empList;
        }

        public List<View_EmployeeSalaryConfiguration> GetExistingSalaryConfigurationListbyEmployeeCode(string employeeCode)
        {
            try
            {
                var withResignEmployee = false;
                //get employee information
                var employeeInfo = employeeService.GetByCode(employeeCode.Trim(), withResignEmployee);


                var officeInfo = officeService.Get(b => b.OfficeId == employeeInfo.OfficeId);
                var joiningDate = Convert.ToDateTime(employeeInfo.FirstJoiningDate).ToString("dd-MMM-yyyy");
                var confirmationDate = Convert.ToDateTime(employeeInfo.ConfirmationDate).ToString("dd-MMM-yyyy");

                var departmentName = employeeDepartmentService.GetById(Convert.ToInt32(employeeInfo.DepartmentId)).DepartmentName;
                var designationName = employeeDesignationService.GetById(Convert.ToInt32(employeeInfo.DesignationId)).DesignationName;

                //get employee promotion from [promo].[EmployeePromotion]
                var promotionInfo = employeePromotionService.GetPromotionInfo(employeeInfo.EmployeeId);

                var promotionDate = string.Empty;
                var nextReviewDate = string.Empty;
                if (promotionInfo != null)
                {
                    promotionDate = Convert.ToDateTime(promotionInfo.PromotionDate).ToString("dd-MMM-yyyy");
                    nextReviewDate = Convert.ToDateTime(promotionInfo.NextReviewDate).ToString("dd-MMM-yyyy");
                }

                var dataList = new List<View_EmployeeSalaryConfiguration>();
                //get existing salary configuration data [prl.View_EmployeeSalaryConfiguration]
                dataList = viewSalaryConfigurationService.GetEmployeeSalaryConfigurationListbyCode(employeeCode);

                //if not exist salary configuration data then generate fly data listing
                if (dataList.Count <= 0)
                {
                    //generate fly data listing for salary configuration
                    dataList = GenerateDataList(employeeCode);
                }

                var employeeStatusId = employeeInfo.EmployeeStatusId;
                //var employeeStatusId = employeeInfo.promo;

                var designationId = employeeInfo.DesignationId;
                var bankAccountNo = employeeInfo.BankAccountNo;
                var bankName = employeeInfo.BankName;
                var bankBranchName = employeeInfo.BankBranchName;
                var officeLocationId = officeInfo.OfficeLocationId;
                var officeId = officeInfo.OfficeId;
                var pfTypeId = employeeInfo.PFTypeId;
                var gradeId = employeeInfo.GradeId;

                return dataList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


    }
}