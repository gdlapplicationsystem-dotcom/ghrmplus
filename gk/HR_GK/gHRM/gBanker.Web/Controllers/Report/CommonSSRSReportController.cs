using gHRM.Data.DBDetailModels.Company;
using gHRM.Web.Infrastucture.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers.Report
{
    public class CommonSSRSReportController : BaseController
    {
        // GET: CommonSSRSReport
        public ActionResult EmployeeListOfficeDesig()
        {
            try
            {
                var dt = WebHelper.GetCompanyInfo();
                var com=(from DataRow dr in dt.Rows
                select new CompanyLogoViewModel()
                {
                    CompanyAddress = dr["CompanyAddress"].ToString(),
                    CompanyName = dr["CompanyName"].ToString()
                });


                var paramValues = new List<Service.ReportExecutionService.ParameterValue>();
                paramValues.Add(new Service.ReportExecutionService.ParameterValue() { Name = "CompanyName", Value = com.First().CompanyName });
                PrintSSRSReport("/gHRMPlus_Reports/Emp_Commoninfo", paramValues.ToArray());
                return Content(string.Empty);
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }
    }
}