using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels.Payroll;
using gHRM.Web.Reports.Payroll;
using gHRM.Core.Utilities.Constants;
using gHRM.Data.CodeFirstMigration;
using gHRM.Core.Utilities;
using System.Text;
using System.Collections;

namespace gHRM.Web.Controllers
{
    public class PRSalaryReportController : BaseController
    {

        #region Variables

        private readonly IEmployeeSPService employeeSPService;
        private readonly IOfficeTypeService officeTypeService;
        private readonly IOfficeService officeService;

        public PRSalaryReportController(
             IEmployeeSPService employeeSPService
            , IOfficeTypeService officeTypeService
            , IOfficeService officeService
        )
        {
            this.employeeSPService = employeeSPService;
            this.officeTypeService = officeTypeService;
            this.officeService = officeService;
        }

        #endregion

        #region ActionMethods

        //public ActionResult SalaryReports()
        //{
        //    ViewData["Months"] = Months();
        //    ViewData["Years"] = Years();
        //    var model = new PRWorkAreaViewModel();

        //    mapIndexDropdown(model);
        //    var list = new List<SelectListItem>();
        //    var pleaseSelect = new SelectListItem { Text = "Please Select", Value = "" };
        //    list.Add(pleaseSelect);
        //    list.Add(new SelectListItem { Text = "Salary Report", Value = "SR" });
        //    list.Add(new SelectListItem { Text = "Salary Bank Statement", Value = "SBS" });
        //    model.ReportList = list;

        //    var listBank = new List<SelectListItem>();
        //    listBank.Add(pleaseSelect);

        //    var bank = bankNameService.GetMany(b => b.IsActive == true).ToList();
        //    var listView = bank.Select(row => new SelectListItem()
        //    {
        //        Text = row.BankFullName,
        //        Value = row.BankCode
        //    }).ToList();

        //    listBank.AddRange(listView);

        //    model.BankList = listBank;

        //    return View(model);
        //}

        #endregion

        #region Salary Reports

        public ActionResult PrintSalaryBeforeApprovalReportPDF(int Year, int Month, int officeTypeId,string salaryDate, int OfficeId = 0 )
        {
            try
            {
                var param = new { SalaryYear = Year, SalaryMonth = Month, salaryDate = salaryDate, OfficeId = OfficeId, officeTypeId = officeTypeId };

                var firstDate = new DateTime(Year, Month, 1);
                DateTime firstOfNextMonth = new DateTime(Year, Month, 1).AddMonths(1);
                var lastDate = firstOfNextMonth.AddDays(-1);

                var sqlProcedureName = "";
                sqlProcedureName = GetStoredProcedureMonthlySalaryBeforeApproval();

                var salaryData = employeeSPService.GetDataWithParameter(param, sqlProcedureName);                
                var reportParam = new Dictionary<string, object>();

                var param2 = new { EffectiveStartDate = firstDate, EffectiveEndDate = lastDate, OfficeTypeId = officeTypeId, OfficeId = OfficeId };

                var subreportData = new DataSet();

                if (salaryData != null && salaryData.Tables.Count > 0)
                {                    
                    subreportData = employeeSPService.GetDataWithParameter(param2, "prl.SP_GET_SalaryIncentive_ArrearAllEmployee_Office");
                }

                var subReportDB = new Dictionary<string, DataTable>();

                subReportDB.Add("EmployeeArrearReport", subreportData.Tables[0]);
                ReportHelper.PrintWithSubReport("Payroll/rptMothlySalaryReport.rpt", salaryData.Tables[0], new Dictionary<string, object>(), subReportDB, new rptMothlySalaryReport());
                                                         
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        public ActionResult PrintSalary(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID, string type )
        {
            try
            {
                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO", Value = "false" });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "ReportType", Value = type });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                var sqlparam = new { ReportType = type };

                var tt = employeeSPService.GetDataWithParameter(sqlparam, "GetReportConfig");

                var f = tt.Tables[0].Rows[0]["OutputFormat"].ToString();
                var p = tt.Tables[0].Rows[0]["ReportPath"].ToString();

                 PrintSSRSMultiformat(f,p, paramValues.ToArray());

                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult PrintSalaryBeforeApprovalReportPDF2(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID)
        {
            try
            {
                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO", Value = "false" });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT_new", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "VERC")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_VERC", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GK")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GK", paramValues.ToArray());

                //if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                //       PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT", paramValues.ToArray());
                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }


        public ActionResult PrintSalaryBeforeApprovalReportPDF2_MD(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID)
        {
            try
            {
                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO", Value = "false" });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT_new", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "VERC")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_VERC", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GK")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GK_MD", paramValues.ToArray());

                //if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                //       PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT", paramValues.ToArray());
                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult PrintSalaryBeforeApprovalReportExel(int Year, int Month,  int officeTypeId, string salaryDate, int OfficeId = 0 )
        {
            try
            {
                var param = new { SalaryYear = Year, SalaryMonth = Month, salaryDate = salaryDate, OfficeId = OfficeId, officeTypeId = officeTypeId };

                var firstDate = new DateTime(Year, Month, 1);
                DateTime firstOfNextMonth = new DateTime(Year, Month, 1).AddMonths(1);
                var lastDate = firstOfNextMonth.AddDays(-1);

                var sqlProcedureName = "";
                sqlProcedureName = GetStoredProcedureMonthlySalaryBeforeApproval_Excel();

                var salaryData = employeeSPService.GetDataWithParameter(param, sqlProcedureName);

                var reportParam = new Dictionary<string, object>();

                var param2 = new { EffectiveStartDate = firstDate, EffectiveEndDate = lastDate, OfficeTypeId = officeTypeId };
                var subreportData = employeeSPService.GetDataWithParameter(param2, "prl.SP_GET_SalaryIncentive_ArrearAllEmployee");

                var subReportDB = new Dictionary<string, DataTable>();

                subReportDB.Add("EmployeeArrearReport", subreportData.Tables[0]);

                ReportHelper.ExportExcelWithSubReport("Payroll/rptMothlySalaryReport.rpt", salaryData.Tables[0], new Dictionary<string, object>(), subReportDB, new rptMothlySalaryReport());

                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message },JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult PrintApprovedSalaryReportExel2(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID)
        {
            try
            {
                if (officeTypeId == 0 && SessionHelper.LoggedInOfficeTypeId == 1)
                    officeTypeId = SessionHelper.LoggedInOfficeTypeId;


                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO", Value = "false" });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT_new", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GT", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GK")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GK", paramValues.ToArray());

                //if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                //       PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT", paramValues.ToArray());
                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }


        public ActionResult PrintApprovedSalaryReportExel2_MD(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID)
        {
            try
            {
                if (officeTypeId == 0 && SessionHelper.LoggedInOfficeTypeId == 1)
                    officeTypeId = SessionHelper.LoggedInOfficeTypeId;


                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO", Value = "false" });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT_new", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GT", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GK")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GK_MD", paramValues.ToArray());

                //if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                //       PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT", paramValues.ToArray());
                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult PrintSalaryBeforeApprovalReportExel2(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID )
        {
            try
            {
                if (officeTypeId == 0 && SessionHelper.LoggedInOfficeTypeId == 1)
                    officeTypeId = SessionHelper.LoggedInOfficeTypeId;


                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO",  Value = "false"  });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT_new", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GT", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GK")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GK", paramValues.ToArray());

                //if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                //       PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT", paramValues.ToArray());
                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }


        public ActionResult PrintSalaryBeforeApprovalReportExel2_MD(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID)
        {
            try
            {
                if (officeTypeId == 0 && SessionHelper.LoggedInOfficeTypeId == 1)
                    officeTypeId = SessionHelper.LoggedInOfficeTypeId;


                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO", Value = "false" });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT_new", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GT", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GK")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GK_MD", paramValues.ToArray());

                //if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                //       PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT", paramValues.ToArray());
                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }


        public ActionResult PrintSalaryBeforeApprovalReportExel3(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID)
        {
            try
            {
                if (officeTypeId == 0 && SessionHelper.LoggedInOfficeTypeId == 1)
                    officeTypeId = SessionHelper.LoggedInOfficeTypeId;


                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO", Value = "false" });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT_new", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GT")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GT", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GK")
                    PrintSSRSMultiformat("excel", "/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GK2", paramValues.ToArray());

                //if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                //       PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT", paramValues.ToArray());
                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }


        public ActionResult PrintRejectedEmployeesSalaryReportPDF(int Year = 0, int Month = 0 )
        {
            try
            {
                var param = new { SalaryYear = Year, SalaryMonth = Month };
                var salaryData = employeeSPService.GetDataWithParameter(param, "prl.SP_rpt_MothlySalaryReport_RejectedEmployee");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Payroll/rptMothlySalaryReport.rpt", salaryData.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult PrintRejectedEmployeesSalaryReportPDF_Office(int Year = 0, int Month = 0, int officeTypeId = 0, string salaryDate = "", int OfficeId = 0)
        {
            try
            {
                var param = new { SalaryYear = Year, SalaryMonth = Month, officeTypeId = officeTypeId, salaryDate = salaryDate, OfficeId = OfficeId };
                var salaryData = employeeSPService.GetDataWithParameter(param, "prl.SP_rpt_MothlySalaryReport_RejectedEmployee_Office");
                var reportParam = new Dictionary<string, object>();
                ReportHelper.PrintReport("Payroll/rptMothlySalaryReport.rpt", salaryData.Tables[0], reportParam);
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }




        public ActionResult PrintApprovedSalaryReportPDF(int Year = 0, int Month = 0, int OfficeTypeId = 0, string salaryDate = "", int OfficeId = 0)
        {
            try
            {
               // var param = new { SalaryYear = Year, SalaryMonth = Month, OfficeTypeId = OfficeTypeId };
                var firstDate = new DateTime(Year, Month, 1);
                DateTime firstOfNextMonth = new DateTime(Year, Month, 1).AddMonths(1);
                var lastDate = firstOfNextMonth.AddDays(-1);

                //var salaryData = employeeSPService.GetDataWithParameter(param, "prl.SP_rpt_MothlySalaryReportAfterApproval");  changed by mhb @29-12-2022
                var param = new { SalaryYear = Year, SalaryMonth = Month, SalaryDate = salaryDate, OfficeId = OfficeId , OfficeTypeId = OfficeTypeId};
                var salaryData = employeeSPService.GetDataWithParameter(param, "prl.EmployeeMonthlySalary_GetMothlySalaryAfterApproval");

                var reportParam = new Dictionary<string, object>();

                var param2 = new { EffectiveStartDate = firstDate, EffectiveEndDate = lastDate, OfficeTypeId = OfficeTypeId , OfficeId = OfficeId };
                var subreportData = employeeSPService.GetDataWithParameter(param2, "prl.SP_GET_SalaryIncentive_ArrearAllEmployee");

                var subReportDB = new Dictionary<string, DataTable>();

                subReportDB.Add("EmployeeArrearReport", subreportData.Tables[0]);
                ReportHelper.PrintWithSubReport("Payroll/rptMothlySalaryReport.rpt", salaryData.Tables[0], new Dictionary<string, object>(), subReportDB, new rptMothlySalaryReport());
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult PrintApprovedSalaryReportExel(int Year, int Month, int OfficeTypeId = 0, int OfficeId = 0 )
        {
            try
            {
                var param = new { SalaryYear = Year, SalaryMonth = Month, OfficeTypeId = OfficeTypeId, OfficeId = OfficeId };

                var firstDate = new DateTime(Year, Month, 1);
                DateTime firstOfNextMonth = new DateTime(Year, Month, 1).AddMonths(1);
                var lastDate = firstOfNextMonth.AddDays(-1);

                var salaryData = employeeSPService.GetDataWithParameter(param, "prl.SP_rpt_MothlySalaryReportAfterApproval");
                var reportParam = new Dictionary<string, object>();

                var param2 = new { EffectiveStartDate = firstDate, EffectiveEndDate = lastDate, OfficeTypeId = OfficeTypeId, OfficeId = OfficeId };
                var subreportData = employeeSPService.GetDataWithParameter(param2, "prl.SP_GET_SalaryIncentive_ArrearAllEmployee");

                var subReportDB = new Dictionary<string, DataTable>();
                subReportDB.Add("EmployeeArrearReport", subreportData.Tables[0]);
                ReportHelper.ExportExcelWithSubReport("Payroll/rptMothlySalaryReport.rpt", salaryData.Tables[0], new Dictionary<string, object>(), subReportDB, new rptMothlySalaryReport());
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public ActionResult PrintSalaryReportAfterApprovalGroupByOfficePDF(int Year, int Month, int OfficeTypeId = 0, int OfficeId = 0 )
        {
            try
            {
                var param = new { SalaryYear = Year, SalaryMonth = Month, OfficeTypeId = OfficeTypeId, OfficeId = OfficeId };

                var firstDate = new DateTime(Year, Month, 1);
                DateTime firstOfNextMonth = new DateTime(Year, Month, 1).AddMonths(1);
                var lastDate = firstOfNextMonth.AddDays(-1);

                var salaryData = employeeSPService.GetDataWithParameter(param, "prl.SP_rpt_MothlySalaryReportAfterApproval");
                var reportParam = new Dictionary<string, object>();

                var param2 = new { EffectiveStartDate = firstDate, EffectiveEndDate = lastDate, OfficeTypeId = OfficeTypeId, OfficeId = OfficeId };
                var subreportData = employeeSPService.GetDataWithParameter(param2, "prl.SP_GET_SalaryIncentive_ArrearAllEmployee");

                var subReportDB = new Dictionary<string, DataTable>();
                subReportDB.Add("EmployeeArrearReport", subreportData.Tables[0]);
                ReportHelper.PrintWithSubReport("Payroll/rptMothlySalaryReportGroupBy.rpt", salaryData.Tables[0], new Dictionary<string, object>(), subReportDB, new rptMothlySalaryReportGroupBy());

                return Content(string.Empty);

            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult PrintSalaryReportAfterApprovalGroupByOffice(int Year, int Month, int OfficeTypeId = 0)
        {
            try
            {
                var param = new { SalaryYear = Year, SalaryMonth = Month, OfficeTypeId = OfficeTypeId };

                var firstDate = new DateTime(Year, Month, 1);
                DateTime firstOfNextMonth = new DateTime(Year, Month, 1).AddMonths(1);
                var lastDate = firstOfNextMonth.AddDays(-1);

                var salaryData = employeeSPService.GetDataWithParameter(param, "prl.SP_rpt_MothlySalaryReportAfterApproval");
                var reportParam = new Dictionary<string, object>();

                var param2 = new { EffectiveStartDate = firstDate, EffectiveEndDate = lastDate, OfficeTypeId = OfficeTypeId };
                var subreportData = employeeSPService.GetDataWithParameter(param2, "prl.SP_GET_SalaryIncentive_ArrearAllEmployee");

                var subReportDB = new Dictionary<string, DataTable>();
                subReportDB.Add("EmployeeArrearReport", subreportData.Tables[0]);
                ReportHelper.ExportExcelWithSubReport("Payroll/rptMothlySalaryReportGroupBy.rpt", salaryData.Tables[0], new Dictionary<string, object>(), subReportDB, new rptMothlySalaryReportGroupBy());

                return Content(string.Empty);

            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult PrintSalaryReportAfterApprovalGroupByZoneAreaPDF(int Year, int Month, int OfficeId = 0)
        {
            try
            {
                var param = new { SalaryYear = Year, SalaryMonth = Month, OfficeId = OfficeId };

                var firstDate = new DateTime(Year, Month, 1);
                DateTime firstOfNextMonth = new DateTime(Year, Month, 1).AddMonths(1);
                var lastDate = firstOfNextMonth.AddDays(-1);

                var salaryData = employeeSPService.GetDataWithParameter(param, "prl.SP_rpt_MothlySalaryReportAfterApprovalZoneArea");
                var reportParam = new Dictionary<string, object>();

                var param2 = new { EffectiveStartDate = firstDate, EffectiveEndDate = lastDate, OfficeId = OfficeId };
                var subreportData = employeeSPService.GetDataWithParameter(param2, "prl.SP_GET_SalaryIncentive_ArrearAllEmployeeZoneArea");

                var subReportDB = new Dictionary<string, DataTable>();
                subReportDB.Add("EmployeeArrearReport", subreportData.Tables[0]);
                ReportHelper.PrintWithSubReport("Payroll/rptMothlySalaryReportGroupByZoneArea.rpt", salaryData.Tables[0], new Dictionary<string, object>(), subReportDB, new rptMothlySalaryReportGroupBy());

                return Content(string.Empty);

            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SalaryBeforeApprovalNonBankAccountHolder(int Year, int Month)
        {
            try
            {
                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Year", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Month", Value = Month.ToString() });
                PrintSSRSReport("/" + CommonHelper.SSRSFolder + "/NonBankAccountHolderSalarySheet", paramValues.ToArray());
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }


        public ActionResult PrintApprovedSalaryReportPDF2(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID)
        {
            try
            {
                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO", Value = "false" });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT_new", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "VERC")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_VERC", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GK")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GK_Approved", paramValues.ToArray());

                //if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                //       PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT", paramValues.ToArray());
                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult PrintApprovedSalaryReportPDF2_MD(int Year, int Month, int? officeTypeId, string salaryDate, int? officeID)
        {
            try
            {
                gHRMDBContext db = new gHRMDBContext();
                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = SessionHelper.CompanyName });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyAddress", Value = SessionHelper.CompanyAddress });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryYear", Value = Year.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryMonth", Value = Month.ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "SalaryDate", Value = salaryDate });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeTypeId", Value = (officeTypeId ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "OfficeId", Value = (officeID ?? 0).ToString() });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "w_o_HO", Value = "false" });


                var asigId1 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ASignatureId).FirstOrDefault();
                var Signature1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId1 = db.Employees.Where(x => x.EmployeeId == asigId1).Select(z => z.DesignationId).FirstOrDefault();
                var Designation1 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId1).Select(z => z.DesignationName).FirstOrDefault();


                var asigId2 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.BSignatureId).FirstOrDefault();
                var Signature2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId2 = db.Employees.Where(x => x.EmployeeId == asigId2).Select(z => z.DesignationId).FirstOrDefault();
                var Designation2 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId2).Select(z => z.DesignationName).FirstOrDefault();

                var asigId3 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.CSignatureId).FirstOrDefault();
                var Signature3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId3 = db.Employees.Where(x => x.EmployeeId == asigId3).Select(z => z.DesignationId).FirstOrDefault();
                var Designation3 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId3).Select(z => z.DesignationName).FirstOrDefault();


                var asigId4 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.DSignatureId).FirstOrDefault();
                var Signature4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId4 = db.Employees.Where(x => x.EmployeeId == asigId4).Select(z => z.DesignationId).FirstOrDefault();
                var Designation4 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId4).Select(z => z.DesignationName).FirstOrDefault();


                var asigId5 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.ESignatureId).FirstOrDefault();
                var Signature5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId5 = db.Employees.Where(x => x.EmployeeId == asigId5).Select(z => z.DesignationId).FirstOrDefault();
                var Designation5 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId5).Select(z => z.DesignationName).FirstOrDefault();


                var asigId6 = db.ReportSignatures.Where(x => x.Code == "EMSS").Select(z => z.FSignatureId).FirstOrDefault();
                var Signature6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.EmployeeName).FirstOrDefault();

                var desigId6 = db.Employees.Where(x => x.EmployeeId == asigId6).Select(z => z.DesignationId).FirstOrDefault();
                var Designation6 = db.EmployeeDesignations.Where(x => x.DesignationId == desigId6).Select(z => z.DesignationName).FirstOrDefault();



                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature1", Value = Signature1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature2", Value = Signature2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature3", Value = Signature3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature4", Value = Signature4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature5", Value = Signature5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Signature6", Value = Signature6 });

                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation1", Value = Designation1 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation2", Value = Designation2 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation3", Value = Designation3 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation4", Value = Designation4 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation5", Value = Designation5 });
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "Designation6", Value = Designation6 });

                if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT_new", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "VERC")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_VERC", paramValues.ToArray());
                else if (SessionHelper.CompanyInfo.CompanyShortName == "GK")
                    PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GK_MD", paramValues.ToArray());

                //if (SessionHelper.CompanyInfo.CompanyShortName == "GTT")
                //       PrintSSRSReport("/gHRMPlus_Reports/EmployeeMonthlySalaryReport_GTT", paramValues.ToArray());
                return Content(string.Empty);


            }
            catch (Exception ex)
            {
                var exceptionDetails = new StringBuilder();
                exceptionDetails.AppendLine($"Message: {ex.Message}");

                if (ex.InnerException != null)
                    exceptionDetails.AppendLine($"Inner Exception: {ex.InnerException.Message}");

                if (!string.IsNullOrEmpty(ex.HelpLink))
                    exceptionDetails.AppendLine($"Help Link: {ex.HelpLink}");

                exceptionDetails.AppendLine($"Source: {ex.Source}");
                exceptionDetails.AppendLine($"Data: {string.Join(", ", ex.Data.Cast<DictionaryEntry>().Select(de => $"{de.Key}: {de.Value}"))}");

                return Json(new
                {
                    Result = "ERROR",
                    Message = exceptionDetails.ToString()
                }, JsonRequestBehavior.AllowGet);
            }

        }

        #endregion

        #region Unknows/unused Reports

        public ActionResult PrintOfficeTypeWiseSalaryReportAfterApproval(int OfficeTypeId, int Year, int Month, string BankCode)
        {
            try
            {
                var param = new { SalaryYear = Year, SalaryMonth = Month };

                var firstDate = new DateTime(Year, Month, 1);
                DateTime firstOfNextMonth = new DateTime(Year, Month, 1).AddMonths(1);
                var lastDate = firstOfNextMonth.AddDays(-1);

                var salaryData = employeeSPService.GetDataWithParameter(param, "prl.SP_rpt_MothlySalaryReportAfterApproval");
                var reportParam = new Dictionary<string, object>();

                var param2 = new { EffectiveStartDate = firstDate, EffectiveEndDate = lastDate, OfficeTypeId = OfficeTypeId };
                var subreportData = employeeSPService.GetDataWithParameter(param2, "prl.SP_GET_SalaryIncentive_ArrearAllEmployee");

                var subReportDB = new Dictionary<string, DataTable>();
                subReportDB.Add("EmployeeArrearReport", subreportData.Tables[0]);
                ReportHelper.PrintWithSubReport("Payroll/rptMothlySalaryReport.rpt", salaryData.Tables[0], new Dictionary<string, object>(), subReportDB, new rptMothlySalaryReport());
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Dropdown Methods

        public void mapIndexDropdown(PRWorkAreaViewModel model)
        {
            var pleaseSelect = new SelectListItem { Text = "Please Select", Value = "" };
            var view_list = new List<SelectListItem>();
            view_list.Add(pleaseSelect);

            var officeTypeList = officeTypeService.GetMany(x => x.IsActive == true);
            var list = officeTypeList.AsEnumerable().Select(row => new SelectListItem
            {
                Text = row.OfficeTypeName,
                Value = row.OfficeTypeId.ToString()

            }).ToList();
            view_list.AddRange(list);

            model.OfficeTypeList = view_list;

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
        }

        #endregion

        #region Private Methods

        private string GetStoredProcedureMonthlySalaryBeforeApproval()
        {
            var sqlProcedureName = "prl.EmployeeMonthlySalary_GetMothlySalaryBeforeApproval";

            if (SessionHelper.CompanyInfo.CompanyShortName == GHRMPlusCompanyConstants.GrameenTelecomTrust)
                sqlProcedureName = "prl.EmployeeMonthlySalary_GetGTTMothlySalaryBeforeApproval";

            return sqlProcedureName;
        }


        private string GetStoredProcedureMonthlySalaryBeforeApproval_Excel()
        {
            var sqlProcedureName = "prl.EmployeeMonthlySalary_GetMothlySalaryBeforeApproval_Excel";

            if (SessionHelper.CompanyInfo.CompanyShortName == GHRMPlusCompanyConstants.GrameenTelecomTrust)
                sqlProcedureName = "prl.EmployeeMonthlySalary_GetGTTMothlySalaryBeforeApproval_Excel";

            return sqlProcedureName;
        }
        #endregion

    } // End of Class
}