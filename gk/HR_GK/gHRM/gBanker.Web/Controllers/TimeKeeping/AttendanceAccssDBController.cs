
using gHRM.Core.Utilities.Constants;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Service.TimeKeeping;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace gHRM.Web.Controllers
{
    public class AttendanceAccssDBController : BaseController
    {
        #region DbConnection and  DbCommand

        OleDbConnection con;
        OleDbCommand cmd;

        #endregion

        #region Variables

        private readonly ICompanyService companyService;
        private readonly IEmployeeSPService employeeSPService;
        private readonly IAttAttendanceService attAttendanceService;
        private readonly ITimekeepingAttendanceDeviceService timekeepingAttendanceDeviceService;

        public AttendanceAccssDBController(
              ICompanyService companyService
             , IEmployeeSPService employeeSPService
            , IAttAttendanceService attAttendanceService
            , ITimekeepingAttendanceDeviceService timekeepingAttendanceDeviceService)
        {
            this.companyService = companyService;
            this.employeeSPService = employeeSPService;
            this.attAttendanceService = attAttendanceService;
            this.timekeepingAttendanceDeviceService = timekeepingAttendanceDeviceService;
        }

        #endregion

        #region Events

        public ActionResult Index()
        {
            IEnumerable<SelectListItem> items = new SelectList(" ");
            ViewData["OfficeDayTypeList"] = items;

            var model = new AttendanceAccssDBViewModel { };

            model.AttendanceDevicesDropdown = GetAttendanceDevicesDropdown();

            return View(model);
        }        

        #endregion

        #region TextDataUpload

        [HttpPost]
        public ActionResult TxtDataUpload(AttendanceAccssDBViewModel model)
        {
            try
            {
                var param = new
                {
                    EmployeeId = LoggedInEmployeeId
                };

                var companyId = SessionHelper.CompanyID;
                var company = companyService.GetAll().Where(p => p.CompanyId == companyId).FirstOrDefault();
                var fileNameT = Path.GetFileName(model.TxtFile_AttachmentU.FileName);
                var fileTypeT = Path.GetFileName(model.TxtFile_AttachmentU.ContentType);
                string uploadDay = "CSV-" + DateTime.Now.Day + "-" + DateTime.Now.Month + "-" + DateTime.Now.Year + DateTime.Now.Second;
                var path = Path.Combine(Server.MapPath("~/TimeKeepingFile"), uploadDay + fileNameT);
                model.TxtFile_AttachmentU.SaveAs(path);
                model.IsActive = true;

                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.GrameenCommunications)
                {
                    BulKInsertCSVForGC(model, path);
                }
                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.GrameenTelecomTrust)
                {
                    BulKInsertCSVForGTT(model, path);
                }
                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.PidimFoundation)
                {
                    BulKInsertCSVForPidim(model, path);
                }
                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.GrameenKalyan)
                {
                    BulKInsertCSVForGK(model, path);
                }
                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.JagoraniChakraFoundation)
                {
                    BulKInsertCSVForJCF(model, path);
                }
                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.Proyas)
                {
                    BulKInsertCSVForProyas(model, path);
                }
                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.Sangram)
                {
                    model.Company = company.CompanyCode.Trim();
                    BulKInsertCSVForSangram(model, path);
                }

                //let's insert into [att.attattendance]
                if (company.CompanyCode.Trim() == GHRMPlusCompanyConstants.JagoraniChakraFoundation)
                {
                    employeeSPService.GetDataWithoutParameter("att.Attendance_BulkInserttion");
                }
                else
                {
                    employeeSPService.GetDataWithoutParameter("att.SP_Att_Attendance_DataCollectonBulkInsert");
                }

                TempData["Success"] = "Success message text.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
        
        #endregion

        #region AccessDataUpload

        [HttpPost]
        public ActionResult AccessDataUpload(AttendanceAccssDBViewModel model)
        {
            model.IsActive = true;
            try
            {
                if (model.AttOfficeDayTypeIdForAccess == 0)
                {
                    Response.StatusCode = 403;
                    TempData["Error"] = "Error message text.";
                    return RedirectToAction("Index");
                }

                // File attachment
                DateTime dt = DateTime.Now;
                string uploadDay = dt.Day + "-" + dt.Month + "-" + dt.Year;
                string sec = Convert.ToString(dt.Second);
                uploadDay = "AccessDB" + uploadDay + sec;
                var fileName = Path.GetFileName(model.AccessFile_AttachmentU.FileName);
                var fileType = Path.GetFileName(model.AccessFile_AttachmentU.ContentType);

                //var path = Path.Combine(@"E:\gHRM_UploadedFile", uploadDay + fileName);
                //var path = Path.Combine(Server.MapPath("~/App_Data"), fileName);
                var path = Path.Combine(Server.MapPath("~/TimeKeepingFile"), uploadDay + fileName);

                //file.SaveAs(path);
                model.AccessFile_AttachmentU.SaveAs(path);
                //location :: path

                InsertAccessData(path, model.AttOfficeDayTypeIdForAccess);

                TempData["Success"] = "Success message text.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.InnerException;
                return RedirectToAction("Index");
                // return GetErrorMessageResult(ex);
            }
        }

        private void InsertAccessData(string Path = "", int AttOfficeDayTypeId = 0)
        {
            try
            {
                DataSet ds = BindDetails(Path);
                var List_ViewModel = ds.Tables[0].AsEnumerable().Select(dataRow => new AttendanceAccssDBViewModel
                {
                    ID = dataRow.Field<int>("EmployeeID"),
                    Date = dataRow.Field<DateTime>("AttendanceDate"),
                    time = dataRow.Field<DateTime>("AttendanceTime")
                }).ToList();

                foreach (var Data in List_ViewModel)
                {
                    string EmployeeId = "";
                    string AttenDate = "";
                    string AttendanceTimeRaw = "";

                    EmployeeId = Data.ID.ToString();
                    AttenDate = Data.Date.ToString();
                    AttendanceTimeRaw = Data.time.ToString();


                    DateTime dt = Convert.ToDateTime(AttendanceTimeRaw);
                    string AttTime = dt.Hour.ToString("00") + ":" + dt.Minute.ToString("00") + ":" + dt.Second.ToString("00");
                    DateTime time = Convert.ToDateTime(AttTime);
                    string AttendanceTime = time.ToString("hh:mm tt");

                    DateTime fc = Convert.ToDateTime(AttenDate);
                    string AttendanceDate = fc.Day.ToString("00") + "/" + fc.Month.ToString("00") + "/" + fc.Year.ToString();

                    int value;
                    if (int.TryParse(EmployeeId, out value))
                    {
                        CommonInsertMethod(EmployeeId, AttendanceDate, AttendanceTime, AttOfficeDayTypeId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected DataSet BindDetails(string Path = "")
        {
            //@"PROVIDER=Microsoft.Jet.OLEDB.4.0;" + @"DATA SOURCE=E:\AccessKTest\AttendanceAcc.mdb"
            string Connection = @"PROVIDER=Microsoft.Jet.OLEDB.4.0;" + @"DATA SOURCE=" + Path;
            DataSet ds = new DataSet();
            string strquery = "SELECT * FROM DailyAttendance";
            using (con = new OleDbConnection(Connection)) //E:\AccessKTest
            {
                using (cmd = new OleDbCommand(strquery, con))
                {
                    OleDbDataAdapter Da = new OleDbDataAdapter(cmd);
                    Da.Fill(ds);
                }
            }
            return ds;
        }

        private void CommonInsertMethod(string EmployeeId = "", string AttendanceDate = "", string AttendanceTime = "", int AttOfficeDayTypeId = 0)
        {
            DateTime d = Convert.ToDateTime(AttendanceDate + " " + AttendanceTime);
            var param = new
            {
                EmployeeCode = EmployeeId,
                AttenDate = AttendanceDate,
                LogInType = "A",
                InOutType = "",
                InOutTime = d,
                AttOfficeMachineId = 0,
                AttOfficeDayTypeId = AttOfficeDayTypeId
            };

            var val = employeeSPService.GetDataWithParameter(param, "att.SP_Att_Attendance_DataCollecton");
        }

        public JsonResult GetLastTime()
        {
            int result = 0;
            string message = "";
            var List_EmployeeViewModel = new List<AttendanceAccssDBViewModel>();
            try
            {
                var empList = employeeSPService.GetDataWithoutParameter("att.SP_Get_LastTimeAttCSVDataHistory");

                List_EmployeeViewModel = empList.Tables[0].AsEnumerable()
                    .Select(row => new AttendanceAccssDBViewModel
                    {
                        EmployeeCode = row.Field<string>("EmployeeCode"),
                        AttendanceDate = row.Field<DateTime>("AttendanceDate"),
                        AttendanceDateMsg = row.Field<string>("AttendanceDateMsg"),
                    }).ToList();

                result = 1;
                message = "Transfer Information deleted succesfully";
            }
            catch (Exception e)
            {
                result = 0;
                message = "Failed to delete transfer Information";
            }
            return Json(new { result = result, message = message, data = List_EmployeeViewModel.ToList() }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Private Methods

        private void BulKInsertCSVForGC(AttendanceAccssDBViewModel model, string path)
        {
            string CSVFilePathName = path;
            DataTable dt = GetDataTableFromCsv(CSVFilePathName, true);

            if (model.AttendanceTerminal == "ACTAtek")
                attAttendanceService.BulkInsertCSVForACTAtekGC(dt);
        }

        private void BulKInsertCSVForGTT(AttendanceAccssDBViewModel model, string path)
        {
            string CSVFilePathName = path;
            //generate datatable collections
            DataTable dt = GetDataTableFromCsv(CSVFilePathName, true);

            if (model.AttendanceTerminal == "Terminal_01")
                attAttendanceService.BulkInsertCSVForGTTTerminal01(dt);
            else if (model.AttendanceTerminal == "Terminal_02")
                attAttendanceService.BulkInsertCSVForGTTTerminal02(dt);
        }

        private void BulKInsertCSVForPidim(AttendanceAccssDBViewModel model, string path)
        {
            string CSVFilePathName = path;
            //generate datatable collections
            DataTable dt = GetDataTableFromCsv(CSVFilePathName, true);

            if (model.AttendanceTerminal == "ZKTecho")
                attAttendanceService.BulkInsertCSVForPidimZKTechoTerminal(dt);
        }

        private void BulKInsertCSVForGK(AttendanceAccssDBViewModel model, string path)
        {
            string CSVFilePathName = path;
            //generate datatable collections
           // DataTable dt = GetDataTableFromCsv(CSVFilePathName, true);
            DataTable dt = ParseDailyAttendance(CSVFilePathName);

            if (model.AttendanceTerminal == "Finger TEC")
                attAttendanceService.BulkInsertCSVForGKFingerTecTerminal(dt, model.AttenDate );
        }

        private void BulKInsertCSVForJCF(AttendanceAccssDBViewModel model, string path)
        {
            string CSVFilePathName = path;
            //generate datatable collections
            DataTable dt = GetDataTableFromCsv(CSVFilePathName, true);

            if (model.AttendanceTerminal == "ZKTeco")
                attAttendanceService.BulkInsertCSVForJCFZKTecoTerminal(dt);
        }

        private void BulKInsertCSVForProyas(AttendanceAccssDBViewModel model, string path)
        {
            string CSVFilePathName = path;
            //generate datatable collections
            DataTable dt = GetDataTableFromCsv(CSVFilePathName, true);

            if (model.AttendanceTerminal == "ZKTeco")
                attAttendanceService.BulkInsertCSVForProyasZKTecoTerminal(dt);
        }
        private void BulKInsertCSVForSangram(AttendanceAccssDBViewModel model, string path)
        {
            string CSVFilePathName = path;
            //generate datatable collections
            DataTable dt = GetDataTableFromCsv(CSVFilePathName, true);

            if (model.AttendanceTerminal == "ZKTeco")
                attAttendanceService.BulkInsertCSVForZKTecoSangramTerminal(dt,model.Company);
        }

        static DataTable GetDataTableFromCsv(string path, bool isFirstRowHeader)
        {
            StreamReader sr = new StreamReader(path);
            string[] headers = sr.ReadLine().Split(',');
            DataTable dt = new DataTable();
            foreach (string header in headers)
            {
                dt.Columns.Add(header);
            }

            while (!sr.EndOfStream)
            {
                string[] rows = Regex.Split(sr.ReadLine(), ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");
                DataRow dr = dt.NewRow();
                for (int i = 0; i < headers.Length; i++)
                {
                    dr[i] = rows[i];
                }
                dt.Rows.Add(dr);
            }
            return dt;
        }


        private IEnumerable<SelectListItem> GetAttendanceDevicesDropdown(string selected = "")
        {
            var allAttendanceDevices = timekeepingAttendanceDeviceService.GetAll();

            var attendanceDevices = allAttendanceDevices.Select(f => new ConstantDropdownItem
            {
                Text = f.DeviceName,
                Value = f.DeviceName.ToString(CultureInfo.InvariantCulture)
            });

            return attendanceDevices.Select(
               i => new SelectListItem
               {
                   Value = i.Value,
                   Text = i.Text,
                   Selected = !String.IsNullOrWhiteSpace(selected) ? selected == i.Value : i.Selected
               }).ToList();
        }


        public DataTable ParseDailyAttendance(string filePath)
        {
            DataTable dt = new DataTable("DailyAttendance");

            // Define columns
            dt.Columns.Add("SL", typeof(int));
            dt.Columns.Add("EmployeeID", typeof(int));
            dt.Columns.Add("EmployeeName", typeof(string));
            dt.Columns.Add("DayType", typeof(string));
            dt.Columns.Add("Schedule", typeof(int));
            dt.Columns.Add("InTime", typeof(DateTime));
            dt.Columns.Add("BreakStart", typeof(DateTime));
            dt.Columns.Add("ResumeTime", typeof(DateTime));
            dt.Columns.Add("OutTime", typeof(DateTime));
            dt.Columns.Add("WorkHours", typeof(decimal));
            dt.Columns.Add("Overtime", typeof(decimal));
            dt.Columns.Add("LateInHours", typeof(decimal));
            dt.Columns.Add("EarlyOutHours", typeof(decimal));
            dt.Columns.Add("Remark", typeof(string));

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets["Sheet"] ?? package.Workbook.Worksheets[0];
                int row = 12; // Header row (where column names appear)

                // Find start of data (first row with SL number)
                while (row <= worksheet.Dimension.End.Row)
                {
                    // Skip empty rows and header separators
                    if (worksheet.Cells[row, 4].Value == null ||
                        worksheet.Cells[row, 4].Text == "User ID" ||
                        string.IsNullOrWhiteSpace(worksheet.Cells[row, 4].Text))
                    {
                        row++;
                        continue;
                    }

                    // Stop at summary section
                    if (worksheet.Cells[row, 1].Text == "Day Type")
                        break;

                    try
                    {
                        DataRow dr = dt.NewRow();

                        // Corrected column indices (1-based indexing)
                        dr["SL"] = GetIntValue(worksheet.Cells[row, 4]);          // Column D
                        dr["EmployeeID"] = GetIntValue(worksheet.Cells[row, 6]);   // Column F
                        dr["EmployeeName"] = GetStringValue(worksheet.Cells[row, 9]); // Column I
                        dr["DayType"] = GetStringValue(worksheet.Cells[row, 14]);  // Column N
                        dr["Schedule"] = GetIntValue(worksheet.Cells[row, 18]);    // Column R
                        dr["InTime"] = ParseTime(worksheet.Cells[row, 21]);        // Column U
                        dr["BreakStart"] = ParseTime(worksheet.Cells[row, 26]);    // Column Y
                        dr["ResumeTime"] = ParseTime(worksheet.Cells[row, 32]);    // Column AE
                        dr["OutTime"] = ParseTime(worksheet.Cells[row, 41]);       // Column AI
                        dr["WorkHours"] = GetDecimalValue(worksheet.Cells[row, 54]); // Column AV
                        dr["Overtime"] = GetDecimalValue(worksheet.Cells[row, 60]);  // Column AZ
                        dr["LateInHours"] = GetDecimalValue(worksheet.Cells[row, 62]); // Column BD
                        dr["EarlyOutHours"] = GetDecimalValue(worksheet.Cells[row, 63]); // Column BH
                        dr["Remark"] = GetStringValue(worksheet.Cells[row, 67]);   // Column BJ

                        dt.Rows.Add(dr);
                    }
                    catch (Exception ex)
                    {
                        // Handle parsing errors
                        Console.WriteLine($"Error parsing row {row}: {ex.Message}");
                    }

                    row++;
                }
            }
            return dt;
        }

        // Helper Methods
        private int GetIntValue(ExcelRange cell) =>
            int.TryParse(cell?.Text, out int result) ? result : 0;

        private decimal GetDecimalValue(ExcelRange cell) =>
            decimal.TryParse(cell?.Text, out decimal result) ? result : 0m;

        private string GetStringValue(ExcelRange cell) =>
            cell?.Text?.Trim() ?? string.Empty;

        private DateTime ParseTime(ExcelRange cell)
        {
            if (cell == null || cell.Text == null)
                return DateTime.MinValue;

            string[] formats = { "h:mm tt", "hh:mm tt", "H:mm", "HH:mm" };
            if (DateTime.TryParseExact(cell.Text, formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            {
                return result;
            }
            return DateTime.MinValue;
        }


        #endregion
    }
}