
#region Usings
using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;
using System.Transactions;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using AutoMapper;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels;
using gHRM.Web.EmailSenderService;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.DBDetailModels;
using System.Text;
using gHRM.Web.CommonDropdown;
using gHRM.Service.Payroll;
using gHRM.Web.Reports.Leave;
using gHRM.Core.Utilities.Constants;
using gHRM.Core.Filters.Leaves;
using System.Web;
using System.IO;
using gHRM.Core.Utilities;
using BasicDataAccess;
using Newtonsoft.Json;
using System.Web.Configuration;
using gHRM.Web.ViewModels.FeedBack;
using System.Data.SqlClient;
using System.Net;
#endregion

namespace gHRM.Web.Controllers
{
    public class FileManagementController : BaseController
    {
     
        private readonly IEmployeeService employeeService;
        private readonly IEmployeeSPService employeeSPService;
        private readonly IOfficeService officeService;
        private readonly IEmployeeDepartmentService employeeDepartmentService;
        private readonly ILeaveHistoryService leaveHistoryService;
        private readonly ILeaveTypeService leaveTypeService;
        private readonly ILeaveSellService leaveSellService;
        private readonly ILeaveELOpeningService leaveELOpeningService;
        private readonly ILeaveMaternityOpeningService leaveMaternityOpeningService;
        private readonly IEmployeeFamilyInfoService employeeFamilyInfoService;
        private readonly IApprovalNotificationService approvalNotificationService;
        private readonly ILeaveAdjustmentAuthorityService leaveAdjustmentAuthorityService;
        private readonly IOfficeDesignationService officeDesignationService;
        private readonly IAttHolidayDeclarationService attHolidayDeclarationService;
        private readonly ILeaveApproversAuthorityService leaveApproversAuthorityService;

        private readonly IPRComponentService prComponentService;
        private readonly IEmployeeMonthlySalaryService employeeMonthlySalaryService;
        private readonly IEmployeeSalaryDeductionService employeeSalaryDeductionService;

        private readonly ILeaveApproversService leaveApproversService;
        private readonly ILeaveHistoryAttachmentService leaveHistoryAttachmentService;
        private readonly EmailSender emailSenderService;
        private readonly SmsSender smsSenderService;
        private string AttachmentFolder = "UploadedFiles/Leave/LeaveEntry";

        public CommonStaticDropDown commonStaticDropDown;
        public CommonDynamicDropDown commonDynamicDropDown;

        public FileManagementController(
              IEmployeeService employeeService
            , IOfficeService officeService
            , IEmployeeDepartmentService employeeDepartmentService
            , ILeaveHistoryService leaveHistoryService
            , ILeaveTypeService leaveTypeService
            , ILeaveSellService leaveSellService, IEmployeeSPService employeeSPService
            , ILeaveELOpeningService leaveELOpeningService
            , ILeaveMaternityOpeningService leaveMaternityOpeningService
            , IEmployeeFamilyInfoService employeeFamilyInfoService
            , IApprovalNotificationService approvalNotificationService
            , ILeaveAdjustmentAuthorityService leaveAdjustmentAuthorityService
            , IOfficeDesignationService officeDesignationService
            , IAttHolidayDeclarationService attHolidayDeclarationService
            , IPRComponentService prComponentService
            , IEmployeeMonthlySalaryService employeeMonthlySalaryService
            , IEmployeeSalaryDeductionService employeeSalaryDeductionService
            , ILeaveApproversService leaveApproversService
            , ILeaveApproversAuthorityService leaveApproversAuthorityService
            , ILeaveHistoryAttachmentService leaveHistoryAttachmentService
            )
        {
            this.employeeService = employeeService;
            this.officeService = officeService;
            this.employeeDepartmentService = employeeDepartmentService;
            this.leaveHistoryService = leaveHistoryService;
            this.leaveTypeService = leaveTypeService;
            this.leaveSellService = leaveSellService;
            this.employeeSPService = employeeSPService;
            this.leaveELOpeningService = leaveELOpeningService;
            this.leaveMaternityOpeningService = leaveMaternityOpeningService;
            this.employeeFamilyInfoService = employeeFamilyInfoService;
            this.approvalNotificationService = approvalNotificationService;
            this.leaveAdjustmentAuthorityService = leaveAdjustmentAuthorityService;
            this.officeDesignationService = officeDesignationService;
            this.attHolidayDeclarationService = attHolidayDeclarationService;
            this.prComponentService = prComponentService;
            this.employeeMonthlySalaryService = employeeMonthlySalaryService;
            this.employeeSalaryDeductionService = employeeSalaryDeductionService;
            this.leaveApproversService = leaveApproversService;
            this.leaveApproversAuthorityService = leaveApproversAuthorityService;
            this.leaveHistoryAttachmentService = leaveHistoryAttachmentService;
            emailSenderService = new EmailSender();
            smsSenderService = new SmsSender();

            commonStaticDropDown = new CommonStaticDropDown();
            commonDynamicDropDown = new CommonDynamicDropDown();
        }    

        public ActionResult Index()
        {
            var model = new FileManagementRegisterViewModel();
            ViewData["OfficeTypeId"] = SessionHelper.LoginUserOfficeType;
            model.DepartmentList = commonDynamicDropDown.GetAllActiveDepartmentList();
            return View(model);
        }

        public ActionResult Forward()
        {
            var model = new FileManagementRegisterViewModel();
            ViewData["OfficeTypeId"] = SessionHelper.LoginUserOfficeType;
            model.DepartmentList = commonDynamicDropDown.GetAllActiveDepartmentList();
            return View(model);
        }

        public ActionResult Approve()
        {
            var model = new FileManagementRegisterViewModel();
            ViewData["OfficeTypeId"] = SessionHelper.LoginUserOfficeType;
            model.DepartmentList = commonDynamicDropDown.GetAllActiveDepartmentList();

            var param = new { LoggedInEmployeeId = LoggedInEmployeeId };
            var go_loc = employeeSPService.GetDataWithParameter(param, "file.Redirect_Location");

            if (go_loc.Tables[0].Rows[0]["loc"].ToString() != "")
                return new RedirectResult(go_loc.Tables[0].Rows[0]["loc"].ToString());

            return View(model);
        }

        public ActionResult Approve2()
        {
            var model = new FileManagementRegisterViewModel();
            ViewData["OfficeTypeId"] = SessionHelper.LoginUserOfficeType;
            model.DepartmentList = commonDynamicDropDown.GetAllActiveDepartmentList();

            //var param = new { LoggedInEmployeeId = LoggedInEmployeeId };
            //var go_loc = employeeSPService.GetDataWithParameter(param, "file.Redirect_Location");

            //if (go_loc.Tables[0].Rows[0]["loc"].ToString() != "")
            //    return new RedirectResult(go_loc.Tables[0].Rows[0]["loc"].ToString());

            return View(model);
        }

        public ActionResult ApproveFile3(int id=0, string notes="", int empid=0 )
        {
            var model = new FileManagementRegisterViewModel();
            ViewData["OfficeTypeId"] = SessionHelper.LoginUserOfficeType;
            model.DepartmentList = commonDynamicDropDown.GetAllActiveDepartmentList();

            var param = new { LoggedInEmployeeId = LoggedInEmployeeId, id = id , notes = notes, empid = empid };
            var go_loc = employeeSPService.GetDataWithParameter(param, "file.forward_with_comments");

            //if (go_loc.Tables[0].Rows[0]["loc"].ToString() != "")
            //    return new RedirectResult(go_loc.Tables[0].Rows[0]["loc"].ToString());
            //var redirectUrl = $"/home/index";
            //return Redirect(redirectUrl);
            //return new RedirectResult("~/home/index");

            string result = "OK";   

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult Status()
        {
            var model = new FileManagementRegisterViewModel();
            ViewData["OfficeTypeId"] = SessionHelper.LoginUserOfficeType;
            model.DepartmentList = commonDynamicDropDown.GetAllActiveDepartmentList();
            return View(model);
        }

        public JsonResult FileRegisterSolvedStatusWise(int jtStartIndex, int jtPageSize, string jtSorting, string QType, string SolvedStatus)
        {

            List<FeedbackRegisterViewModel> List_FeedbackRegisterSolvedStatusWise = new List<FeedbackRegisterViewModel>();
            var param = new { EmployeeId = LoggedInEmployeeId };
            var visitor = employeeSPService.GetDataWithParameter(param, "SP_GET_FileRegister");
            List_FeedbackRegisterSolvedStatusWise = visitor.Tables[0].AsEnumerable()
                  .Select(row => new FeedbackRegisterViewModel
                  {

                      FeedbackRegisterID = row.Field<long>("id"),
                      EmployeeName = row.Field<string>("EmployeeName"),
                      FeedbackDateMsg = row.Field<string>("FeedbackDateMsg"),
                      ChkStatus = row.Field<string>("ChkStatus"),
                      FileLocation = row.Field<string>("FileLocation"),
                      EmployeeCode = row.Field<string>("EmployeeCode"),

                  }).ToList();
            var currentPageRecords = List_FeedbackRegisterSolvedStatusWise.Skip(jtStartIndex).Take(jtPageSize);
            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = List_FeedbackRegisterSolvedStatusWise.LongCount(), JsonRequestBehavior.AllowGet });
        }

        public ActionResult ApproveFile(int id)
        {
            string result = "OK";

            using (var db = new gHRMDBContext())
            {
                var query = "UPDATE [file].[filemanagementregister] SET IsApproved = 1 WHERE Id = @id";
                db.Database.ExecuteSqlCommand(query, new SqlParameter("@id", id));
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Reject(int id)
        {
            string result = "OK";

            using (var db = new gHRMDBContext())
            {
                var query = "UPDATE [file].[filemanagementregister] SET IsReject = 1 WHERE Id = @id";
                db.Database.ExecuteSqlCommand(query, new SqlParameter("@id", id));
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public ActionResult DownloadFile(string fileUploadId)
        {
            if (string.IsNullOrEmpty(fileUploadId))
            {
                return GetErrorMessageResult();
            }

            using (var db = new gHRMDBContext())
            {
                // Define a model for the query result
                var query = "SELECT FileLocation FROM [file].[filemanagementregister] WHERE Id = @FileUploadId";
                var getFeedbackRegisterDetails = db.Database.SqlQuery<string>(query, new SqlParameter("@FileUploadId", fileUploadId)).FirstOrDefault();

                if (string.IsNullOrEmpty(getFeedbackRegisterDetails)) // If file does not exist
                {
                    return GetErrorMessageResult();
                }

                var location = getFeedbackRegisterDetails;
                var fileName = Path.GetFileName(location);

                // Save/Update downloadTimes table
                var officeId = SessionHelper.LoginUserOfficeID;
                var param = new { OfficeID = officeId, FileId = fileUploadId };
                // employeeSPService.GetDataWithParameter(param, "SP_UpdateDownloadTimes");

                return File(location, "application/pdf", fileName);
            }
        }

        // View File Content (for text or PDF files)
        public ActionResult ViewFile(string fileUploadId)
        {
            if (string.IsNullOrEmpty(fileUploadId))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Invalid file ID.");
            }

            using (var db = new gHRMDBContext())
            {
                // Query to get the file location from the database
                var query = "SELECT FileLocation FROM [file].[filemanagementregister] WHERE Id = @FileUploadId";
                var fileLocation = db.Database.SqlQuery<string>(query, new SqlParameter("@FileUploadId", fileUploadId)).FirstOrDefault();

                if (string.IsNullOrEmpty(fileLocation) || !System.IO.File.Exists(fileLocation))
                {
                    return HttpNotFound("File not found.");
                }

                try
                {
                    var fileName = Path.GetFileName(fileLocation);
                    var fileExtension = Path.GetExtension(fileLocation)?.ToLower();

                    if (fileExtension == ".pdf")
                    {
                        // Set Content-Disposition for inline display of PDF
                        ControllerContext.HttpContext.Response.AddHeader("Content-Disposition", $"inline;filename=\"{fileName}\"");
                        return File(fileLocation, "application/pdf");
                    }
                    else
                    {
                        // For text files, read and display content in a view
                        var fileContent = System.IO.File.ReadAllText(fileLocation);
                        ViewBag.FileName = fileName;
                        ViewBag.FileContent = fileContent;
                        return View("ViewTextFile"); // Ensure "ViewTextFile" is your corresponding view
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception and return an error view or message
                    // LogException(ex); // Optional: Log the error
                    return new HttpStatusCodeResult(500, "An error occurred while reading the file.");
                }
            }
        }

        public JsonResult FileRegisterStatus(int jtStartIndex, int jtPageSize, string jtSorting, string QType, string SolvedStatus)
        {

            List<FeedbackRegisterViewModel> List_FeedbackRegisterSolvedStatusWise = new List<FeedbackRegisterViewModel>();
            var param = new { EmployeeId = LoggedInEmployeeId };
            var visitor = employeeSPService.GetDataWithParameter(param, "SP_GET_FileRegister_Status");
            List_FeedbackRegisterSolvedStatusWise = visitor.Tables[0].AsEnumerable()
                  .Select(row => new FeedbackRegisterViewModel
                  {

                      FeedbackRegisterID = row.Field<long>("id"),
                      EmployeeName = row.Field<string>("EmployeeName"),
                      FeedbackDateMsg = row.Field<string>("FeedbackDateMsg"),
                      ChkStatus = row.Field<string>("ChkStatus"),
                      FileLocation = row.Field<string>("FileLocation"),
                      EmployeeCode = row.Field<string>("EmployeeCode"),

                  }).ToList();
            var currentPageRecords = List_FeedbackRegisterSolvedStatusWise.Skip(jtStartIndex).Take(jtPageSize);
            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = List_FeedbackRegisterSolvedStatusWise.LongCount(), JsonRequestBehavior.AllowGet });
        }


        [HttpPost]
        public ActionResult Index(FileManagementRegisterViewModel model)
        {
            model.IsActive = true;       
            try
            {
                // File attachment
                DateTime dt = DateTime.Now;
                string uploadDay = dt.Day + "-" + dt.Month + "-" + dt.Year;
                uploadDay = "File_" + uploadDay;
                string path = "", path2 = "", path3 = "", path4 = "", path5 = "";  
                if (model.File_AttachmentU != null)
                {
                    var fileName = Path.GetFileName(model.File_AttachmentU.FileName);
                    var fileType = Path.GetFileName(model.File_AttachmentU.ContentType);

                    //var path = Path.Combine(Server.MapPath("~/App_Data"), fileName);//E:\Project\UploadedFile
                    if(Request.IsLocal)
                      path = Path.Combine(@"G:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName);
                    else 
                    path = Path.Combine(@"F:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName);

                    //file.SaveAs(path);
                    model.File_AttachmentU.SaveAs(path);              

                }

                if (model.File_AttachmentU2 != null)
                {
                    var fileName2 = Path.GetFileName(model.File_AttachmentU2.FileName);
                    var fileType2 = Path.GetFileName(model.File_AttachmentU2.ContentType);

                    //var path = Path.Combine(Server.MapPath("~/App_Data"), fileName);//E:\Project\UploadedFile
                    if (Request.IsLocal)
                        path2 = Path.Combine(@"G:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName2);
                    else
                        path2 = Path.Combine(@"F:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName2);

                    //file.SaveAs(path);
                    model.File_AttachmentU.SaveAs(path2);

                }


                if (model.File_AttachmentU3 != null)
                {
                    var fileName3 = Path.GetFileName(model.File_AttachmentU3.FileName);
                    var fileType3 = Path.GetFileName(model.File_AttachmentU3.ContentType);

                    //var path = Path.Combine(Server.MapPath("~/App_Data"), fileName);//E:\Project\UploadedFile
                    if (Request.IsLocal)
                        path3 = Path.Combine(@"G:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName3);
                    else
                        path3 = Path.Combine(@"F:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName3);

                    //file.SaveAs(path);
                    model.File_AttachmentU.SaveAs(path3);

                }


                if (model.File_AttachmentU4 != null)
                {
                    var fileName4 = Path.GetFileName(model.File_AttachmentU4.FileName);
                    var fileType4 = Path.GetFileName(model.File_AttachmentU4.ContentType);

                    //var path = Path.Combine(Server.MapPath("~/App_Data"), fileName);//E:\Project\UploadedFile
                    if (Request.IsLocal)
                        path4 = Path.Combine(@"G:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName4);
                    else
                        path4 = Path.Combine(@"F:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName4);

                    //file.SaveAs(path);
                    model.File_AttachmentU.SaveAs(path4);

                }

 
                if (model.File_AttachmentU5 != null)
                {
                    var fileName5 = Path.GetFileName(model.File_AttachmentU5.FileName);
                    var fileType5 = Path.GetFileName(model.File_AttachmentU5.ContentType);

                    //var path = Path.Combine(Server.MapPath("~/App_Data"), fileName);//E:\Project\UploadedFile
                    if (Request.IsLocal)
                        path5 = Path.Combine(@"G:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName5);
                    else
                        path5 = Path.Combine(@"F:\IIS\ghrm\GC\GC Live\GC_File_Attachment\", uploadDay + fileName5);

                    //file.SaveAs(path);
                    model.File_AttachmentU.SaveAs(path5);

                }



                var param = new { @EmployeeIdFrom = SessionHelper.LoginUserEmployeeId, @EmployeeIdTo = model.EmployeeCode, @FileLocation = path, @FileLocation2 = path2, @FileLocation3 = path3, @FileLocation4 = path4, @FileLocation5 = path5, @MainText = model.MainText };
                var save = employeeSPService.GetDataWithParameter(param, "file.SendFile");

                TempData["Success"] = "Success message text.";
                return RedirectToAction("Index");

            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error message text.";
                return RedirectToAction("Index");
                //return GetErrorMessageResult(ex);
            }
        }

        public JsonResult getDepartmentWiseEmployee(int? DepartmentId, long? EmployeeId)
        {
            int result = 0;
            string message = "";
            object data = "";

            try
            {
                if (DepartmentId > 0 && EmployeeId > 0)
                {

                    var param = new { DepartmentId = DepartmentId };
                    var empList = employeeSPService.GetDataWithParameter(param, "leave.SP_GetAllEmployeeByDepartment");

                    var replaseEmployeeList = empList.Tables[0].AsEnumerable()
                    .Select(row => new EmployeeViewModel
                    {
                        EmployeeId = row.Field<long>("EmployeeId"),
                        EmployeeName = row.Field<string>("EmployeeName"),
                        EmployeeNameBng = row.Field<string>("EmployeeNameBng"),
                    }).ToList();

                    data = replaseEmployeeList;
                }
                result = 1;
            }
            catch (Exception e)
            {
                result = 0;
                message = e.Message;
            }
            return Json(new { result = result, message = message, data = data }, JsonRequestBehavior.AllowGet);
        }
    }
}

