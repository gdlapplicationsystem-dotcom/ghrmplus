using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Payroll;
using gHRM.Service;
using gHRM.Service.Basic;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace gHRM.Web.Controllers
{
    public class ChequePaymentController : BaseController
    {
        private readonly IBankNameService _BankNameService;
        private readonly IChequePaymentService _ChequePaymentService;

        public ChequePaymentController(IBankNameService _BankNameService, IChequePaymentService _ChequePaymentService)
        {
            this._BankNameService = _BankNameService;
            this._ChequePaymentService = _ChequePaymentService;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Create()
        {
            ViewBag.BankList = _BankNameService.GetList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult Save()
        {
            string Message = "";
            try
            {
                ChequePayment _Data = new JavaScriptSerializer().Deserialize<ChequePayment>(Request.Form["Data"].ToString());
                if (!IsSaveValid(_Data, out Message)) return GetErrorMessageResult(Message);
                _Data.IsActive = true;
                _Data.CreateUser = LoggedInEmployeeId ?? 0;
                _Data.CreateDate = DateTime.Now;
                _ChequePaymentService.Create(_Data);
                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                Message = CommonHelper.GetError(ex);
                if (Message.Contains("UK_ChequePayment_ChequeNo"))
                {
                    return GetErrorMessageResult("Duplicate Cheque No found");
                }
                return GetErrorMessageResult(ex);
            }
        }

        public JsonResult LoadChequePaymentList([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                using (var DB = new gHRMDBContext())
                {
                    var _List = (from CP in DB.ChequePayments
                                 join E in DB.Employees on CP.EmployeeId equals E.EmployeeId
                                 join B in DB.BankName on CP.BankId equals B.Id
                                 where CP.IsActive
                                 orderby CP.Date
                                 select new
                                 {
                                     Id = CP.ChequePaymentId,
                                     E.EmployeeCode,
                                     E.EmployeeName,
                                     CP.Date,
                                     Bank = B.BankFullName,
                                     Branch = CP.BranchName,
                                     CP.ChequeNo,
                                     CP.Amount
                                 }).OrderByDescending(x => x.Date).ThenBy(x => x.EmployeeCode).ToList();
                    var DataList = _List.Select(x => new
                    {
                        Id = x.Id,
                        x.EmployeeCode,
                        x.EmployeeName,
                        Date = x.Date.ToString("dd-MMM-yyyy"),
                        x.Bank,
                        x.Branch,
                        x.ChequeNo,
                        x.Amount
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
                _ChequePaymentService.DeleteChequePayment(Id);
                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }
        }

        private bool IsSaveValid(ChequePayment _Data, out string Message)
        {
            Message = "";
            if (_Data.EmployeeId == 0)
            {
                Message = "Employee is required";
                return false;
            }
            if (_Data.BankId == 0)
            {
                Message = "Bank is required";
                return false;
            }
            if (string.IsNullOrEmpty(_Data.BranchName))
            {
                Message = "Branch Name is required";
                return false;
            }
            if (string.IsNullOrEmpty(_Data.ChequeNo))
            {
                Message = "Cheque No. is required";
                return false;
            }
            if (_Data.Amount <= 0)
            {
                Message = "Amount is required";
                return false;
            }
            return true;
        }
    }
}