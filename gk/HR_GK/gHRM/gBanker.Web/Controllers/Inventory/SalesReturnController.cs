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
using Newtonsoft.Json;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using gHRM.Service.StoreProcedure;

namespace gHRM.Web.Controllers.Inventory
{
    public class SalesReturnController : BaseController
    {
        public readonly IStoreService _StoreService;
        public readonly IStock_InsService _Stock_InsService;
        public readonly IStock_In_DetailsService _Stock_In_DetailsService;
        public readonly IItemStoreSummaryService _ItemStoreSummaryService;
        public readonly IStockOutsService _StockOutsService;
        public readonly IStock_Out_DetailsService _Stock_Out_DetailsService;
        public readonly ISalesReturnService _SalesReturnService;
        public readonly IEmployeeSPService employeeSPService;
        private string Message;

        public SalesReturnController(
            IStoreService _StoreService,
            IStock_InsService _Stock_InsService,
            IStock_In_DetailsService _Stock_In_DetailsService,
            IItemStoreSummaryService _ItemStoreSummaryService,
            IStockOutsService _StockOutsService,
            IStock_Out_DetailsService _Stock_Out_DetailsService,
            ISalesReturnService _SalesReturnService,
            IEmployeeSPService employeeSPService
            )
        {
            this._StoreService = _StoreService;
            this._Stock_InsService = _Stock_InsService;
            this._Stock_In_DetailsService = _Stock_In_DetailsService;
            this._ItemStoreSummaryService = _ItemStoreSummaryService;
            this._StockOutsService = _StockOutsService;
            this._Stock_Out_DetailsService = _Stock_Out_DetailsService;
            this._SalesReturnService = _SalesReturnService;
            this.employeeSPService = employeeSPService;
        }

        [HttpPost]
        public string InvoiceNoSearch(string Term)
        {
            try
            {
                int StoreId = _StoreService.GetOfficeStoreId(LoggedInOfficeID.Value);
                var DataList = _StockOutsService.InvoiceNoSearch(StoreId, Term);
                return JsonConvert.SerializeObject(new { data = DataList });
            }
            catch { }
            return JsonConvert.SerializeObject(new { data = new string[] { } });
        }
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }

        public ActionResult SalesInvoiceChange()
        {
            return View();
        }

        [HttpPost]
        public string ReturnableInvoiceNoSearch(string Term)
        {
            try
            {
                int StoreId = _StoreService.GetOfficeStoreId(LoggedInOfficeID.Value);
                var DataList = _StockOutsService.ReturnableInvoiceNoSearch(StoreId, Term);
                return JsonConvert.SerializeObject(new { data = DataList });
            }
            catch { }
            return JsonConvert.SerializeObject(new { data = new string[] { } });
        }
        [HttpPost]
        public JsonResult CheckFullReturn(string InvoiceNo)
        {
            try
            {
                var param = new { InvoiceNo = InvoiceNo };
                var result = employeeSPService.GetDataWithParameter(param, "CheckFullReturn");

                if (result.Tables[0].Rows.Count > 0)
                {
                    var returnStatus = result.Tables[0].Rows[0]["ReturnStatus"].ToString();
                    return Json(new { data = returnStatus }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { data = "" }, JsonRequestBehavior.AllowGet); // or null
            }
            catch (Exception ex)
            {
                // You should log ex.Message here using a logger
                return Json(new { data = "", error = "An error occurred." }, JsonRequestBehavior.AllowGet);
            }
        }



        [HttpPost]
        [ValidateAntiForgeryToken()]
        public JsonResult Save()
        {
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    Message = "";
                    StoreHelper Helper = new StoreHelper();
                    Helper.stock_InService = _Stock_InsService;
                    Helper.stock_In_DetailsService = _Stock_In_DetailsService;
                    Helper.itemStoreSummaryService = _ItemStoreSummaryService;
                    Helper.stockOutsService = _StockOutsService;
                    Helper.stockOutDetailsService = _Stock_Out_DetailsService;
                    Helper.salesReturnService = _SalesReturnService;
                    List<SalesReturnDetail> SRDetailList = new List<SalesReturnDetail>();
                    List<Stock_Out_Details> ExchangeList = new List<Stock_Out_Details>();
                    SalesReturnViewModel Data = new JavaScriptSerializer().Deserialize<SalesReturnViewModel>(Request.Form["Data"].ToString());
                    SalesReturn SReturn = new SalesReturn();
                    SReturn.StoreId = _StoreService.GetOfficeStoreId(LoggedInOfficeID.Value);
                    SReturn.SalesReturnNo = _SalesReturnService.AutoGenerateSalesReturnNo(LoggedInOfficeID ?? 0);
                    SReturn.Date = Data.Date;
                    SReturn.TotalAmount = Data.ReturnList.Sum(x => x.Qty * x.Price);
                    SReturn.StockOutToBeReturnedId = Data.StockOutId;
                    SReturn.IsActive = true;
                    SReturn.CreateUser = LoggedInEmployeeId.Value;
                    SReturn.CreateDate = DateTime.Now;

                    foreach (var ReturnItem in Data.ReturnList)
                    {
                        SalesReturnDetail SRDetail = new SalesReturnDetail();
                        SRDetail.SalesReturnId = SReturn.Id;
                        SRDetail.ItemId = ReturnItem.ItemId;
                        SRDetail.Qty = ReturnItem.Qty;
                        SRDetail.Price = ReturnItem.Price;                     
                        SRDetailList.Add(SRDetail);
                    }
                    foreach (var ExDetail in Data.ExchangeList)
                    {
                        Stock_Out_Details SODetail = new Stock_Out_Details();
                        SODetail.ItemID = ExDetail.ItemId;
                        SODetail.Quantity = ExDetail.Qty;
                        SODetail.Discount = 0;
                        SODetail.Sale_Price = ExDetail.Price;
                        ExchangeList.Add(SODetail);
                    }
                    if (!Helper.ReturnSales(SReturn, SRDetailList, ExchangeList, out Message))
                    {
                        transactionScope.Dispose();
                        return GetErrorMessageResult(Message);
                    }
                    transactionScope.Complete();
                    transactionScope.Dispose();
                    return Json(new {
                        Result = "OK",
                        SalesReturnId = SReturn.Id,
                        SalesReturnNo = SReturn.SalesReturnNo,
                        ExchangeNo = Message
                    }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    return GetErrorMessageResult(ex);
                }
            }
        }

        public JsonResult LoadSalesReturn([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                using (var DB = new gHRMDBContext())
                {
                    int StoreId = _StoreService.GetOfficeStoreId(LoggedInOfficeID.Value);
                    var DataList = (from SR in DB.SalesReturns
                                    join SO in DB.Stock_Outs on SR.StockOutToBeReturnedId equals SO.Id
                                    where SR.StoreId == StoreId
                                    orderby SR.Date descending
                                    select new
                                    {
                                        SR.Id,
                                        SR.SalesReturnNo,
                                        SR.Date,
                                        SO.Invoice_Number,
                                        SO.Store_Out_Date,
                                        SR.TotalAmount
                                    }).ToList();
                    var ItemList = DataList.Select(x => new
                    {
                        x.Id,
                        x.SalesReturnNo,
                        ReturnDate = x.Date.ToString("dd-MMM-yyyy"),
                        InvoiceNo = x.Invoice_Number,
                        SaleDate = null == x.Store_Out_Date ? "" : x.Store_Out_Date.Value.ToString("dd-MMM-yyyy"),
                        ReturnAmount = x.TotalAmount
                    });
                    DataSourceResult result = ItemList.ToDataSourceResult(request);
                    return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
    }
}