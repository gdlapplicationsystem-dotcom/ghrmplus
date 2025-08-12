using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using gHRM.Data.CodeFirstMigration;
using gHRM.Service;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;

namespace gHRM.Web.Controllers
{
    public class ResignNoticeController : BaseController
    {
        private readonly IResignNoticeService _ResignNoticeService;

        public ResignNoticeController(IResignNoticeService _ResignNoticeService)
        {
            this._ResignNoticeService = _ResignNoticeService;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]     
        public JsonResult Save()
        {

            //string Message = "";
            //try
            //{
            //    ResignNotice _Data = new JavaScriptSerializer().Deserialize<ResignNotice>(Request.Form["Data"].ToString());
            //    if (!IsSaveValid(_Data, out Message)) return GetErrorMessageResult(Message);
            //    _Data.IsActive = true;
            //    _Data.CreateUser = LoggedInEmployeeId ?? 0;
            //    _Data.CreateDate = DateTime.Now;
            //    _ResignNoticeService.Create(_Data);
            //    return GetSuccessMessageResult();
            //}
            //catch (Exception ex)
            //{
            //    return GetErrorMessageResult(ex);
            //}


            string result = "OK";
            try
            {
                string InformDate = Request.Form["InformDate"].ToString();
                string ResignDate = Request.Form["ResignDate"].ToString();
                string EmployeeId = Request.Form["EmployeeId"].ToString();
                string Remark = Request.Form["Remark"].ToString();
                string LastWorkingDate = Request.Form["LastWorkingDate"].ToString();
                //string __RequestVerificationToken = Request.Form["__RequestVerificationToken"].ToString();

                DateTime dt = DateTime.Now;
                string uploadDay = dt.Day + "-" + dt.Month + "-" + dt.Year;
                uploadDay = "ResignNotice_" + uploadDay;
                string fname;
                var path = "";
                // Checking no of files injected in Request object  
                if (Request.Files.Count > 0)
                {
                    try
                    {
                        //  Get all files from Request object  
                        HttpFileCollectionBase files = Request.Files;
                        for (int i = 0; i < files.Count; i++)
                        {
                            //string path = AppDomain.CurrentDomain.BaseDirectory + "Uploads/";  
                            //string filename = Path.GetFileName(Request.Files[i].FileName);  

                            HttpPostedFileBase file = files[i];

                            // Checking for Internet Explorer  
                            if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                            {
                                string[] testfiles = file.FileName.Split(new char[] { '\\' });
                                fname = testfiles[testfiles.Length - 1];
                            }
                            else
                            {
                                fname = file.FileName;
                            }

                            // Get the complete folder path and store the file inside it.
                            // 
                            var fileName = Path.GetFileName(fname);
                            var fileType = Path.GetFileName(file.ContentType);

                            //var path = Path.Combine(Server.MapPath("~/App_Data"), fileName);//E:\Project\UploadedFile
                            

                            path = Path.Combine(@"E:\IIS\ghrm\TEST_SITE\gkqa\ResignNoticeAttachment\", uploadDay + fileName);

                            //fname = Path.Combine(Server.MapPath("~/Uploads/"), fname);
                            file.SaveAs(path);
                        }
                        // Returns message that successfully uploaded  
                        // return Json("File Uploaded Successfully!");
                    }
                    catch (Exception ex)
                    {
                        return Json("Error occurred. Error details: " + ex.Message);
                    }
                }
                else
                {
                    // return Json("No files selected.");
                }


                Int64 UpdateUser = Convert.ToInt64(LoggedInEmployeeId.ToString());
                DateTime UpdateDate = DateTime.Now;
                //[SP_FeedBackRegUpdate](@FeedbackCategoryID int,@IsChecked bit ,@IsSolved bit, @SolvedBy varchar(100), @SolvedDate datetime, @UpdateUser varchar(100), @UpdateDate datetime)

                ResignNotice _Data = new ResignNotice();
                _Data.InformDate = Convert.ToDateTime(InformDate);
                _Data.ResignDate = Convert.ToDateTime(ResignDate);
                _Data.EmployeeId = Convert.ToInt64(EmployeeId);
                _Data.Remark = Remark;
                _Data.LastWorkingDate = Convert.ToDateTime(LastWorkingDate);
                _Data.IsActive = true;
                _Data.CreateUser = LoggedInEmployeeId ?? 0;
                _Data.CreateDate = DateTime.Now;
                _Data.FileLocationReply = path;
                _ResignNoticeService.Create(_Data);
               // var param = new { InformDate = InformDate, ResignDate = ResignDate, EmployeeId = EmployeeId, Remark = Remark, LastWorkingDate = LastWorkingDate, IsActive = true, CreateUser = LoggedInEmployeeId ?? 0, FilePath = path, CreateDate = DateTime.Now };
                //var val = employeeSPService.GetDataWithParameter(param, "SP_FeedBackRegUpdate");
                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                // Response.StatusCode = 403;
                return GetErrorMessageResult(ex);
            }
           // return Json(result, JsonRequestBehavior.AllowGet);
        


        }

        public ActionResult DownloadFile2(int FileUploadId)
        {
            //var dData = officialFileUploadService.GetById(Convert.ToInt32(FileUploadId));
            //return File("~/Content/gBanker6.0_User_Manual.pdf", "application/pdf", "gBanker6.0_User_Manual.pdf");



            var getFeedbackRegisterDetails = _ResignNoticeService.GetById(FileUploadId);



            var location = getFeedbackRegisterDetails.FileLocationReply;// dData.FileLocation + "/" + dData.FileName;
            if (location == null || location == "")// If File Not Exist.
            {
                return GetErrorMessageResult2(); ;
            }
            var fileName = Path.GetFileName(location);

    
            return File(location, "application/pdf", fileName); //dData.FileName
                                                                //return View();
        }

        public JsonResult LoadResignNoticeList([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                using (var DB = new gHRMDBContext())
                {
                    var _List = (from RN in DB.ResignNotices
                                 join E in DB.Employees on RN.EmployeeId equals E.EmployeeId
                                 where RN.IsActive
                                 orderby RN.CreateDate descending
                                 select new
                                 {
                                     Id = RN.Id,
                                     E.EmployeeCode,
                                     E.EmployeeName,
                                     RN.InformDate,
                                     RN.ResignDate,
                                     RN.Remark
                                 }).ToList();
                    var DataList = _List.Select(x => new
                    {
                        Id = x.Id,
                        x.EmployeeCode,
                        x.EmployeeName,
                        InformDate = x.InformDate.ToString("dd-MMM-yyyy"),
                        ResignDate = x.ResignDate.ToString("dd-MMM-yyyy"),
                        x.Remark
                    });
                    DataSourceResult result = DataList.ToDataSourceResult(request);
                    return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult Delete()
        {
            try
            {
                int Id = Convert.ToInt32(Request.Form["Id"]);
                _ResignNoticeService.DeleteResignNotice(Id);
                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }
        }

        private bool IsSaveValid(ResignNotice _Data, out string Message)
        {
            Message = "";
            if (_Data.EmployeeId == 0)
            {
                Message = "Employee is required";
                return false;
            }
            if (_ResignNoticeService.HasDuplicate(_Data.EmployeeId))
            {
                Message = "Duplicate Resign Notice found with this Employee";
                return false;
            }
            return true;
        }
    }
}
