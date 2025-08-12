using AutoMapper;
using gHRM.Web.ViewModels;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.DBDetailModels;
using gHRM.DataDBDetailModels;
using gHRM.Service;
using gHRM.Web.Controllers;
using gHRM.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using gHRM.Web.CommonDropdown;
using gHRM.Data.CodeFirstMigration.Inventory;
using gHRM.Web.ViewModels.Inventory;

namespace gBanker.Web.Controllers.Inventory
{
    public class RequisitionController : BaseController
    {
        #region Variables
        public readonly IRequisitionService _RequisitionService;
        public readonly IStoreService _StoreService;
        public readonly IItemsService _ItemsService;
        public readonly IStock_In_DetailsService stock_In_DetailsService;
        public readonly IItemStoreSummaryService itemStoreSummaryService;
        public readonly IStockOutsService stockOutsService;
        public readonly IStock_Out_DetailsService stockOutDetailsService;
        public readonly IStock_InsService stock_InService;
        private string Message, Invoice_Number;
        #endregion

        public RequisitionController (IRequisitionService _RequisitionService, IStoreService _StoreService, IItemsService _ItemsService, IStock_In_DetailsService stock_In_DetailsService, IItemStoreSummaryService itemStoreSummaryService, IStockOutsService stockOutsService, IStock_Out_DetailsService stockOutDetailsService, IStock_InsService stock_InService)
        {
            this._RequisitionService = _RequisitionService;
            this._StoreService = _StoreService;
            this._ItemsService = _ItemsService;
            this.stock_In_DetailsService = stock_In_DetailsService;
            this.itemStoreSummaryService = itemStoreSummaryService;
            this.stockOutsService = stockOutsService;
            this.stockOutDetailsService = stockOutDetailsService;
            this.stock_InService = stock_InService;
        }

        public ActionResult Index()
        {
            ViewBag.RequisitionStatusList = _RequisitionService.GetRequisitionStatusList();
            return View();
        }

        public ActionResult Create()
        {
            string FromStoreName = _StoreService.GetOfficeStoreName(LoggedInOfficeID.Value);

            if (string.IsNullOrEmpty(FromStoreName) || "" == FromStoreName.Trim())
            {
                return View("NoStore");
            }
            _StoreService.HealthAssistantStoreInit(LoggedInOfficeID.Value, LoggedInEmployeeId.Value);
            _StoreService.Save();
            ViewBag.FromStoreName = FromStoreName;
            return View();
        }

        public ActionResult Approve()
        {
            return View();
        }

        public ActionResult Issue()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult ItemAutocomplete()
        {
            string Term = Request.Form["Data"].ToString();
            return Json(_ItemsService.GetItemAutocomplete(Term));
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult Save()
        {
            try
            {
                Message = "";
                RequisitionViewModel Data = new JavaScriptSerializer().Deserialize<RequisitionViewModel>(Request.Form["Data"].ToString());
                if (!IsValid(Data)) return GetErrorMessageResult(Message);
                int FromStoreId = _StoreService.GetOfficeStoreId(LoggedInOfficeID.Value);
                int ToStoreId = _StoreService.GetHealthAssistantStoreId(LoggedInEmployeeId.Value);
                Requisition _Requisition = new Requisition
                {
                    RequisitionNo = Data.RequisitionNo,
                    FromStoreId = FromStoreId,
                    ToStoreId = ToStoreId,
                    RequisitionDate = Convert.ToDateTime(Data.RequisitionDate),
                    Issued = false,
                    IsActive = true,
                    CreateUser = LoggedInEmployeeId.Value,
                    CreateDate = DateTime.Now
                };
                List<RequisitionDetail> _RDetail = new List<RequisitionDetail>();
                foreach (var Item in Data.RDList)
                {
                    _RDetail.Add(new RequisitionDetail
                    {
                        ItemId = Item.ItemId,
                        RequestQty = Item.Qty,
                        ApprovedQty = 0,
                        IssuedQty = 0,
                        Remarks = Item.Remark
                    });
                }
                _RequisitionService.AddRequisition(_Requisition, _RDetail);
                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult PendingRequisitionList()
        {
            return Json(_RequisitionService.GetPendingRequisitionList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult ApprovedRequisitionList()
        {
            return Json(_RequisitionService.GetApprovedRequisitionList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult RequisitionListByEmployee()
        {
            string RequisitionStatus = Request.Form["Data"].ToString();
            return Json(_RequisitionService.GetRequisitionListByEmployee(LoggedInEmployeeId.Value, RequisitionStatus));
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult RequisitionDetailList()
        {
            int RequisitionId = Convert.ToInt32(Request.Form["Data"]);
            return Json(_RequisitionService.GetRequisitionDetailList(RequisitionId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult ApprovedRequisitionDetailList()
        {
            int RequisitionId = Convert.ToInt32(Request.Form["Data"]);
            int StoreId = _StoreService.GetOfficeStoreId(LoggedInOfficeID.Value);
            return Json(_RequisitionService.GetApprovedRequisitionDetailList(RequisitionId, StoreId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult RDApprove()
        {
            try
            {
                RequisitionApproveViewModel Data = new JavaScriptSerializer().Deserialize<RequisitionApproveViewModel>(Request.Form["Data"].ToString());
                foreach (var Item in Data.DList)
                {
                    _RequisitionService.RDApprove(Item.Id, Item.ApprQty, Item.IsRejected);
                }
                bool IsApproved = Data.DList.Where(x => !x.IsRejected).Count() > 0;
                _RequisitionService.ReqApproveOrReject(Data.Id, !IsApproved);
                _RequisitionService.Save();
                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult ReqApprove()
        {
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    int Id = Convert.ToInt32(Request.Form["Data"]);
                    _RequisitionService.ReqApproveOrReject(Id, false, true);
                    _RequisitionService.Save();
                    transactionScope.Complete();
                    transactionScope.Dispose();
                    return GetSuccessMessageResult();
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    return GetErrorMessageResult(ex);
                }
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult ReqReject()
        {
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    int Id = Convert.ToInt32(Request.Form["Data"]);
                    _RequisitionService.ReqApproveOrReject(Id, true, true);
                    _RequisitionService.Save();
                    transactionScope.Complete();
                    transactionScope.Dispose();
                    return GetSuccessMessageResult();
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    return GetErrorMessageResult(ex);
                }
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult RDIssue()
        {
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    Message = "";
                    RequisitionApproveViewModel Data = new JavaScriptSerializer().Deserialize<RequisitionApproveViewModel>(Request.Form["Data"].ToString());
                    foreach (var Item in Data.DList)
                    {
                        if (Item.IsRejected) _RequisitionService.RDApprove(Item.Id, Item.ApprQty, Item.IsRejected);
                        else _RequisitionService.RDIssue(Item.Id, Item.ApprQty);
                    }
                    bool IsIssued = Data.DList.Where(x => !x.IsRejected).Count() > 0;
                    string StockOutMessage = "";
                    if (IsIssued)
                    {
                        StockOutMessage = ReqIssueProcess(Data.Id);
                    }
                    else
                    {
                        StockOutMessage = "Success";
                        _RequisitionService.ReqApproveOrReject(Data.Id, !IsIssued);
                    }
                    if ("Success" == StockOutMessage)
                    {
                        transactionScope.Complete();
                        transactionScope.Dispose();
                        return GetSuccessMessageResult();
                    }
                    else
                    {
                        transactionScope.Dispose();
                        return GetErrorMessageResult(StockOutMessage);
                    }
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    return GetErrorMessageResult(ex);
                }
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult ReqIssue()
        {
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    int Id = Convert.ToInt32(Request.Form["Data"]);
                    string StockOutMessage = ReqIssueProcess(Id, true);

                    if ("Success" == StockOutMessage)
                    {
                        transactionScope.Complete();
                        transactionScope.Dispose();
                        return GetSuccessMessageResult();
                    }
                    else
                    {
                        transactionScope.Dispose();
                        return GetErrorMessageResult(StockOutMessage);
                    }
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    return GetErrorMessageResult(ex);
                }
            }
        }

        private bool IsValid(RequisitionViewModel Data)
        {
            bool Valid = true;

            if (string.IsNullOrEmpty(Data.RequisitionNo))
            {
                Message = "Requisition No is required";
                return false;
            }
            if (string.IsNullOrEmpty(Data.RequisitionDate))
            {
                Message = "Date is required";
                return false;
            }
            if (_RequisitionService.IsRequisitionNoDuplicate(Data.RequisitionNo))
            {
                Message = "Duplicate Requisition No found with No: " + Data.RequisitionNo;
                return false;
            }
            try { Convert.ToDateTime(Data.RequisitionDate); }
            catch
            {
                Message = "Requisition Date is not valid";
                return false;
            }

            for (var i = 0; i < Data.RDList.Count; i++)
            {
                var x = Data.RDList[i];

                if (0 == x.ItemId && 0 == x.Qty && string.IsNullOrEmpty(x.Remark))
                {
                    continue;
                }
                if (0 == x.ItemId)
                {
                    Message = "Valid Item is required on Row No: " + x.RowNo;
                    Valid = false;
                    break;
                }
                if (0 == x.Qty)
                {
                    Message = "Quantity is required on Row No: " + x.RowNo;
                    Valid = false;
                    break;
                }
                if (x.Qty < 0)
                {
                    Message = "Quantity must be positive number on Row No: " + x.RowNo;
                    Valid = false;
                    break;
                }
            }
            return Valid;
        }

        private string StockOutFromReq(int RequisitionId, out long StockOutId)
        {
            StockOutId = 0;
            string Message = "";
            List<Stock_Out_Details> SDetailList = _RequisitionService.GetIssuedReqDetailAsStockOutDetails(RequisitionId);
            Stock_Outs _Stock_Out = new Stock_Outs
            {
                Store_Id = _StoreService.GetOfficeStoreId(LoggedInOfficeID.Value),
                Store_Out_Date = DateTime.Now.Date,
                Customer_Id = 0,
                Subtotal_Discount = 0,
                Paid_Amount = 0,
                CreateUser = LoggedInEmployeeId.Value
            };
            StoreHelper Helper = new StoreHelper();
            Helper.IsPaidAmountRequired = false;
            Helper.stock_In_DetailsService = stock_In_DetailsService;
            Helper.itemStoreSummaryService = itemStoreSummaryService;
            Helper.stockOutsService = stockOutsService;
            Helper.stockOutDetailsService = stockOutDetailsService;

            if (Helper.StoreOut(_Stock_Out, SDetailList, out Message))
            {
                StockOutId = _Stock_Out.Id;
                Invoice_Number = _Stock_Out.Invoice_Number;
                return "Success";
            }
            else return Message;
        }

        private bool StockInFromReq(int RequisitionId, long StockOutId, out long StockInId, out string Message)
        {
            StockInId = 0;
            Message = "";
            Stock_Ins _Stock_In = new Stock_Ins();
            _Stock_In.Receive_Number = Invoice_Number;
            _Stock_In.Receive_Date = DateTime.Now.Date;
            _Stock_In.Receive_Reference = "Requisition";
            _Stock_In.Receive_Reference_Number = _RequisitionService.GetReqNoFromId(RequisitionId);
            _Stock_In.Receive_Reference_Date = DateTime.Now.Date;
            _Stock_In.CreateUser = SessionHelper.LoggedInEmployeeID.Value;
            int StoreId = _RequisitionService.GetStoreIdFromReqId(RequisitionId);
            List<Stock_In_Details> SDetailList = _RequisitionService.GetIssuedReqDetailAsStockInDetails(RequisitionId, StockOutId, StoreId);

            StoreHelper Helper = new StoreHelper();
            Helper.IsExpireDateRequired = false;
            Helper.stock_InService = stock_InService;
            Helper.stock_In_DetailsService = stock_In_DetailsService;
            Helper.itemStoreSummaryService = itemStoreSummaryService;

            if (Helper.StoreIn(_Stock_In, SDetailList, out Message))
            {
                StockInId = _Stock_In.Id;
                return true;
            }
            return false;
        }

        private string ReqIssueProcess(int RequisitionId, bool AllIssued = false)
        {
            long StockOutId = 0, StockInId = 0;
            _RequisitionService.ReqIssue(RequisitionId, AllIssued);
            _RequisitionService.Save();
            string Message = StockOutFromReq(RequisitionId, out StockOutId);
            if ("Success" != Message) return Message;
            if (!StockInFromReq(RequisitionId, StockOutId, out StockInId, out Message)) return Message;
            _RequisitionService.StockInfoUpdateOnRequisition(RequisitionId, StockOutId, StockInId);
            _RequisitionService.Save();
            return "Success";
        }
    }
}