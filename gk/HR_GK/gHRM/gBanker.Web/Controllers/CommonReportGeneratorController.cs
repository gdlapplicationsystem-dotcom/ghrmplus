#region Usings

using gHRM.Core.Utilities.Constants;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Web.ViewModels;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;

#endregion

namespace gHRM.Web.Controllers
{
    public class CommonReportGeneratorController : BaseController
    {
        #region Private Members
        private readonly IEmployeeSPService employeeSpService;
        private readonly IEmployeeStatusService employeeStatusService;
        private readonly IOfficeTypeService officeTypeService;


        #endregion

        #region Ctor

        public CommonReportGeneratorController(IEmployeeSPService employeeSpService, IEmployeeStatusService employeeStatusService, IOfficeTypeService officeTypeService)
        {
            this.employeeSpService = employeeSpService;
            this.employeeStatusService = employeeStatusService;
            this.officeTypeService = officeTypeService;
        }
        #endregion

        #region CommonMethod
        private void MapDropdownForDropoutReasonList(EmployeeReportViewModel model)
        {
            var dropOutReasonList = employeeStatusService.GetAll().Where(p => p.IsActive == true && p.IsValid == false);
            var viewDropOutReasonList = dropOutReasonList.AsEnumerable().Select(p => new SelectListItem
            {
                Text = p.StatusName,
                Value = p.StatusId.ToString()
            });
            var dropOutReason = new List<SelectListItem>();
            dropOutReason.Add(new SelectListItem { Text = "Please Select", Value = "" });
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



        #endregion

        #region ReportCallingMethod
        public ActionResult EmployeeDropoutByReasonReport(int reasonId, string dateFrom, string dateTo, string format, int officeTypeId = 0)  
        {
            try
            {                
                string type = "view";
                DataSet mainDataSource = GetEmployeeDropoutByReasonData(reasonId, dateFrom, dateTo, officeTypeId);
                var parameters = new Dictionary<string, object>();                
                parameters.Add("DateFrom", dateFrom);
                parameters.Add("DateTo", dateTo);
                string reportDataSourceName = "EmployeeDropoutByReasonReport";
                string reportTitle = "Employee Dropout By Reason Report";
                string reportPath = "~/Reports/RDLC/Employee/DropOutByReason2.rdlc";
                string reportViewMode = ReportViewModeConstants.Potrait;

                return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }

        public ActionResult ActiveEmployeeInfoByDesignationReport(string dateFrom, string dateTo, string format, int officeTypeId = 0)
        {
            try
            {               
                string type = "view";                
                DataSet mainDataSource = GetActiveEmployeeInfoByDesignationData(dateFrom, dateTo, officeTypeId);
                var parameters = new Dictionary<string, object>();
                parameters.Add("DateFrom", dateFrom);
                parameters.Add("DateTo", dateTo);
                string reportDataSourceName = "ActiveEmployeeInfoByDesignation";
                string reportTitle = "Active Employee Info By Designation";
                string reportPath = "~/Reports/RDLC/Employee/ActiveEmployeeByDesignation.rdlc";
                string reportViewMode = ReportViewModeConstants.Potrait;

                return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }
        public ActionResult EmployeePersonalInfoReport(string format, int officeTypeId = 0)
        {
            try
            {                
                string type = "view";
                DataSet mainDataSource = GetEmployeePersonalInfoData(officeTypeId);
                string reportTitle = "Employee Personal Info Report";
                var parameters = new Dictionary<string, object>();
                parameters.Add("ReportTitle", reportTitle);                
                string reportDataSourceName = "EmployeePersonalInfo";                
                string reportPath = "~/Reports/RDLC/Employee/OfficeWisePersonalInfo.rdlc";
                string reportViewMode = ReportViewModeConstants.Landscape;

                return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }


        public ActionResult EmployeePersonalInfoReport2(string format, int officeTypeId = 0, int OfficeId = 0)
        {
            try
            {
                string type = "view";
                DataSet mainDataSource = GetEmployeePersonalInfoData2(officeTypeId,OfficeId);
                string reportTitle = "Employee Personal Info Report";
                var parameters = new Dictionary<string, object>();
                parameters.Add("ReportTitle", reportTitle);
                string reportDataSourceName = "EmployeePersonalInfo";
                string reportPath = "~/Reports/RDLC/Employee/OfficeWisePersonalInfo.rdlc";
                string reportViewMode = ReportViewModeConstants.Landscape;

                return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }

        public ActionResult MonthWiseConfirmationReport(string dateFrom, string dateTo, string format, int officeTypeId = 0)
        {
            try
            {
                string type = "view";
                DataSet mainDataSource = GetMonthWiseConfirmationData(dateFrom, dateTo, officeTypeId);
                string reportTitle = "Month Wise Confirmation Report";
                var parameters = new Dictionary<string, object>();
                parameters.Add("DateFrom", dateFrom);
                parameters.Add("DateTo", dateTo);
                parameters.Add("ReportTitle", reportTitle);
                string reportDataSourceName = "MonthWiseConfirmation";
                string reportPath = "~/Reports/RDLC/Employee/MonthWiseConfirmation.rdlc";
                string reportViewMode = ReportViewModeConstants.Potrait;
                return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }
        #endregion

        #region Common Report Generation Error

        public ActionResult CommonReportGenerationError()
        {
            return View();
        } 

        #endregion

        #region Reporting

        public ActionResult Report(DataTable dataSource, string reportDataSourceName, Dictionary<string, object> parameters,   string reportTitle,string reportPath,  string format, string type = "view", string reportViewMode = ReportViewModeConstants.Potrait)
        {           
            ReportDataSource reportDataSource = new ReportDataSource();

            reportDataSource.Name = reportDataSourceName;
            reportDataSource.Value = dataSource;

            string reportName = $@"{reportTitle.Trim().Replace(" ","").Replace("(","").Replace(")", "")}_{DateTime.UtcNow.AddHours(6).ToShortDateString()}_{DateTime.UtcNow.AddHours(6).ToShortTimeString()}";

            return ReportGenerator(reportDataSource, parameters, format, reportPath, reportTitle, reportName, type, reportViewMode);
        }

        public ActionResult ReportGenerator(ReportDataSource reportDataSource, Dictionary<string, object>  parameters, string format, string reportPath, string reportTitle, string reportName, string type = "view",string reportViewMode = ReportViewModeConstants.Potrait)
        {
            format = format.Trim().ToLower();
            if (string.IsNullOrEmpty(format))
            {
                format = "pdf";
            }
            else if (format != "pdf" && format != "word" && format != "excel")
            {
                format = "pdf";
            }
            LocalReport localReport = new LocalReport();
            localReport.ReportPath = Server.MapPath(reportPath);
            localReport.DataSources.Add(reportDataSource);

            localReport.EnableExternalImages = true;
            string imagePath = @"file:\" + AppDomain.CurrentDomain.BaseDirectory;

            var reportParameters = new List<ReportParameter>();
            if (parameters.Any())
            {
                foreach (var item in parameters)
                {
                   var reportParameter = new ReportParameter(item.Key, item.Value.ToString());
                    reportParameters.Add(reportParameter);
                }
            }
            localReport.SetParameters(reportParameters);

            string reportType = format; //"Image";            
            string mimeType;
            string encoding;
            string fileNameExtension;
            //The DeviceInfo settings should be changed based on the reportType            
            //http://msdn2.microsoft.com/en-us/library/ms155397.aspx   

            string pageWidth = "8.27in"; string pageHeight = "11.69in";

            if (reportViewMode == ReportViewModeConstants.Landscape)
            {
                pageWidth = "11.69in";
                pageHeight = "8.27in";
            }

            string deviceInfo = $@"<DeviceInfo>
                <OutputFormat>PDF</OutputFormat>
                <PageWidth>{pageWidth}</PageWidth>
                <PageHeight>{pageHeight}</PageHeight>
                <MarginTop>0.25in</MarginTop>
                <MarginLeft>0.75in</MarginLeft>
                <MarginRight>0.25in</MarginRight>
                <MarginBottom>0.25in</MarginBottom>
                </DeviceInfo>";

            Warning[] warnings;
            string[] streams;
            byte[] renderedBytes;
            //Render the report            
            renderedBytes = localReport.Render(reportType, deviceInfo, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);

            if (format == "pdf")
            {
                if (type == "view")
                {
                    return File(renderedBytes, mimeType);
                }
                else
                {
                    reportName = reportName + ".pdf";
                    return File(renderedBytes, mimeType, reportName);
                }
            }
            else if (format == "word")
            {
                if (type == "view")
                {
                    return File(renderedBytes, mimeType);
                }
                else
                {
                    reportName = reportName + ".doc";
                    return File(renderedBytes, mimeType, reportName);
                }
            }
            else
            {
                reportName = reportName + ".xls";
                return File(renderedBytes, mimeType, reportName);
            }
        }

        #endregion

        #region Private Methods
        private DataSet GetEmployeeDropoutByReasonData(int reasonId, string dateFrom, string dateTo, int officeTypeId)
        {
            var param = new { ReasonId = reasonId, OfficeTypeID = officeTypeId, DateFrom = dateFrom, DateTo = dateTo };
            var mainDataSource = employeeSpService.GetDataWithParameter(param, "dbo.rpt_DropOutByReason");
            return mainDataSource;
        }
        private DataSet GetActiveEmployeeInfoByDesignationData(string dateFrom, string dateTo, int officeTypeId)
        {
            var param = new { OfficeTypeID = officeTypeId, DateFrom = dateFrom, DateTo = dateTo };
            var mainDataSource = employeeSpService.GetDataWithParameter(param, "dbo.GetActiveStaffByDesignation");
            return mainDataSource;
        }
        private DataSet GetEmployeePersonalInfoData(int officeTypeId)
        {
            var param = new { OfficeTypeID = officeTypeId};
            var mainDataSource = employeeSpService.GetDataWithParameter(param, "dbo.GetEmployeePersonalInfo");
            return mainDataSource;
        }
        private DataSet GetEmployeePersonalInfoData2(int officeTypeId, int OfficeId )
        {
            var param = new { OfficeTypeID = officeTypeId, OfficeId = OfficeId };
            var mainDataSource = employeeSpService.GetDataWithParameter(param, "dbo.GetEmployeePersonalInfo2");
            return mainDataSource;
        }

        private DataSet GetMonthWiseConfirmationData(string dateFrom, string dateTo, int officeTypeId)
        {
            var param = new { OfficeTypeID = officeTypeId, DateFrom = dateFrom, DateTo = dateTo };
            var mainDataSource = employeeSpService.GetDataWithParameter(param, "dbo.GetMonthWiseConfirmationList");
            return mainDataSource;
        }
        #endregion
    }
}
