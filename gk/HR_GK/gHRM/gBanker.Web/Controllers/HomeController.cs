
#region Usings

using AutoMapper;
using gHRM.Data.CodeFirstMigration;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using gHRM.Web.ViewModels.Dashboard;
using System.Configuration;

#endregion

namespace gHRM.Web.Controllers
{    
    public class HomeController : BaseController
    {
        #region Private Variables

        private readonly IEmployeeOfficeMappingService employeeOfficeService;
        private readonly IOfficeService officeService;
        private readonly IEmployeeSPService employeeSPService;

        #endregion

        #region Ctor

        public HomeController(IEmployeeOfficeMappingService employeeOfficeService, IOfficeService officeService, IEmployeeSPService employeeSPService)
        {
            this.employeeOfficeService = employeeOfficeService;
            this.officeService = officeService;
            this.employeeSPService = employeeSPService;
        }

        #endregion

        #region Index

        public ActionResult Index()
        {
            ViewBag.ShowPopup = false;

            if (SessionHelper.LoginUserOfficeID == default(int?))
                ViewBag.ShowPopup = true;

            if (SessionHelper.LoggedInEmployee != null)
            {
                var officeList = "remove";
                ViewBag.EmployeeOfficeMappings = officeList;
            }

            var returnUrl = SessionHelper.SSOReturnUrl != null ? SessionHelper.SSOReturnUrl : string.Empty;
            var model = new HomePageViewModel
            {
                ReturnUrl = returnUrl
            };

            SessionHelper.SSOReturnUrl = "";

            if (string.IsNullOrWhiteSpace(SessionHelper.SSOEncryptedUserCredential) )
            {
                return View(model);
            }

            //track credentials for possible sso instances
            model = TrackCredentialsForSSOInstances(model);

            return View(model);
        }

        #endregion

        #region Demo Video

        public ActionResult Demovideo(string filename)
        {
            string videoUrl = $"/mediacontents/app_demo_videos/{filename}.mp4";

            var model = new DemoVideoViewModel
            {
                VideoUrl = videoUrl,
                VideoType = "video/mp4"
            };

            return View(model);
        }

        #endregion

        #region Dashboard

        public ActionResult Dashboard()
        {
            ViewBag.ShowPopup = false;
            if (SessionHelper.LoginUserOfficeID == default(int?))
            {
                ViewBag.ShowPopup = true;
            }
            if (SessionHelper.LoggedInEmployee != null)
            {
                var officeList = "remove";
                ViewBag.EmployeeOfficeMappings = officeList;
            }

            return View();
        }

        #endregion

        #region About
        public ActionResult About()
        {
            ViewBag.Message = "Your app description page.";

            return View();
        }

        #endregion

        #region Contact
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        #endregion

        #region Ajax Http Requests

        [HttpPost]
        public JsonResult SelectOffice(int officeId)
        {
            if (officeId > 0)
            {
                SessionHelper.LoginUserOfficeID = officeId;
                var office = officeService.GetById(SessionHelper.LoginUserOfficeID.Value);
                var entity = Mapper.Map<Office, OfficeViewModel>(office);
                SessionHelper.LoggedInOfficeDetail = entity;
                try
                {
                    var dayInitialStatus = "1";
                    SessionHelper.TransactionDay = dayInitialStatus;
                    SessionHelper.TransactionDate = DateTime.Now;
                    SessionHelper.OrganizationName = "GC";
                    SessionHelper.ProcessType = "P";
                    SessionHelper.LastDayEndDate = DateTime.Now;
                    SessionHelper.IsDayInitiated = !string.IsNullOrEmpty(dayInitialStatus);

                }
                catch (Exception ex)
                {
                    SessionHelper.IsDayInitiated = false;
                }
            }
            var resultObj = new { TransactionDashBoardString = SessionHelper.TransactionDashBoardString };
            return new JsonResult() { Data = resultObj };
        }
        public JsonResult GetDashboardItems()
        {
            var dashboardModel = new DashboardViewModel();
            dashboardModel.TotalOfficeCount = officeService.GetAllOfficeCount();
            //dashboardModel.TotalOrganizationMemberCount = memberService.GetTotalOrganizationMember();
            return new JsonResult() { Data = dashboardModel };
        }
        public JsonResult GetZoneDashboard(string DtFrom, string DtTo)
        {
            try
            {
                //int jtStartIndex, int jtPageSize, string jtSorting
                List<DashboardViewModel> List_ZoneViewModel = new List<DashboardViewModel>();
                var param = new { DateFrom = DtFrom, DateTo = DtTo };
                var zoneList = employeeSPService.GetDataWithParameter(param, "emp.SP_GET_Zone_Dashboard");

                List_ZoneViewModel = zoneList.Tables[0].AsEnumerable()
                .Select(row => new DashboardViewModel
                {
                    ZoneName = row.Field<string>("OfficeName"),
                    TotalPO = row.Field<int>("TotPO"),
                    TotalJoin = row.Field<int>("TotJoin"),
                    TotalLeaveSale = row.Field<int>("TotLeaveSale")

                }).ToList();

                //var currentPageRecords = List_ZoneViewModel.Skip(jtStartIndex).Take(jtPageSize);
                return Json(new { Result = "OK", Records = List_ZoneViewModel, TotalRecordCount = List_ZoneViewModel.LongCount(), JsonRequestBehavior.AllowGet });

                //return Json("", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }

        }
        public JsonResult GetNotifications()
        {
            var result = 0;
            var notification = new List<NotificationModuleViewModel>();
            var param = new { EmployeeId = LoggedInEmployeeId };
            if (param.EmployeeId != null && param.EmployeeId > 0)
            {
                var notificationCount = employeeSPService.GetDataWithParameter(param, "leave.SP_GetNotificationCount");
                notification = notificationCount.Tables[0].AsEnumerable().Select(row => new NotificationModuleViewModel
                {
                    NotificationCount = row.Field<int>("NotificationCount"),
                    LinkText = row.Field<string>("LinkText") + "(" + row.Field<int>("NotificationCount").ToString() + ")",
                    ControllerName = row.Field<string>("ControllerName"),
                    ActionName = row.Field<string>("ActionName"),
                }).ToList();
                result = notification.Count();
            }
            //var notification = notificationCount.Tables[0].AsEnumerable().Select(row=>new SelectListItem
            //{
            //    Text = row.Field<string>("ModuleName")+"( "+row.Field<int>("NotificationCount").ToString()+" )",
            //    Value = row.Field<string>("ModuleName")
            //}).ToList();

            return Json(new { result = result, data = notification }, JsonRequestBehavior.AllowGet);
        }
        
        //public JsonResult GetNotificationsCar()
        //{
        //    var result = 0;
        //    var notification = new List<NotificationModuleViewModel>();
        //    var param = new { EmployeeId = LoggedInEmployeeId };
        //    if (param.EmployeeId != null && param.EmployeeId > 0)
        //    {
        //        var notificationCount = employeeSPService.GetDataWithParameter(param, "dbo.SP_GetNotificationCountCar");
        //        notification = notificationCount.Tables[0].AsEnumerable().Select(row => new NotificationModuleViewModel
        //        {
        //            NotificationCount = row.Field<int>("NotificationCount"),
        //            LinkText = row.Field<string>("LinkText") + "(" + row.Field<int>("NotificationCount").ToString() + ")",
        //            ControllerName = row.Field<string>("ControllerName"),
        //            ActionName = row.Field<string>("ActionName"),
        //        }).ToList();
        //        result = notification.Count();
        //    }
        //    //var notification = notificationCount.Tables[0].AsEnumerable().Select(row=>new SelectListItem
        //    //{
        //    //    Text = row.Field<string>("ModuleName")+"( "+row.Field<int>("NotificationCount").ToString()+" )",
        //    //    Value = row.Field<string>("ModuleName")
        //    //}).ToList();

        //    return Json(new { result = result, data = notification }, JsonRequestBehavior.AllowGet);
        //}


        #endregion

        #region Private Methods

        private HomePageViewModel TrackCredentialsForSSOInstances(HomePageViewModel model)
        {
            //let's create trigger to track this credentials for possible sso instances
            var instanceListing = ConfigurationManager.AppSettings["gHRM.Cookie.SingleSignOn.Instances"];
            if (instanceListing == null || string.IsNullOrWhiteSpace(instanceListing.ToString()))
                return model;

            string instances = instanceListing.ToString();
            var fragmentedInstances = instances.Split('@');
            var ssoInstances = new List<SSOInstanceViewModel>();

            //get current instance base url 
            var currentInstanceUrl = $"{HttpContext.Request.Url.Scheme}://{HttpContext.Request.Url.Authority}";

            foreach (var instanceUrl in fragmentedInstances)
            {
                if (currentInstanceUrl.ToLower() == instanceUrl.ToLower())
                    continue;
                var ssoInstance = new SSOInstanceViewModel
                {
                    BaseUrl = instanceUrl,                   
                    EncryptedCredential = SessionHelper.SSOEncryptedUserCredential
                };
                ssoInstances.Add(ssoInstance);
            }

            model.SSOInstances = ssoInstances;

            //reset sso session
            SessionHelper.SSOUsername = string.Empty;
            SessionHelper.SSOEncryptedUserCredential = string.Empty;

            return model;
        }

        #endregion
    }
}
