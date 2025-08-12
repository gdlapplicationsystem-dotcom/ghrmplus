using AutoMapper;
using gHRM.Core.Utilities;
using gHRM.Core.Utilities.Constants;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Inventory;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels;
using gHRM.Web.ViewModels.Inventory;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Globalization;
using Newtonsoft.Json.Linq;
using gHRM.Web.ViewModels.Inventory.APIResponseViewModel;

namespace gHRM.Web.Controllers.Inventory
{
    public class StockController : BaseController
    {
        #region Variables

        public readonly IStock_InsService stock_InService;
        public readonly IStock_In_DetailsService stock_In_DetailsService;
        public readonly IEmployeeSPService employeeSPService;
        public readonly IItemStoreSummaryService itemStoreSummaryService;
        public readonly ICustomerService customerService;
        public readonly IStockOutsService stockOutsService;
        public readonly IStock_Out_DetailsService stockOutDetailsService;
        public readonly IStoreService storeService;
        public readonly IItemsService itemsService;
        public readonly IPurchaseService purchaseService;
        public readonly IPurchaseDetailService purchaseDetailService;
        private readonly IKeyCloakService keyCloakService;
        private readonly ISupplierService supplierService;
        private readonly ISupplierTransactionService supplierTransactionService;
        private readonly ISaleService saleService;
        private readonly ISaleDetailService saleDetailService;
        private readonly IAspNetRoleService aspNetRoleService;
        private readonly IItemManufacturersService iItemManufacturersService;
        private readonly IOfficeService iOfficeService;
        private readonly IStoreService _StoreService;

        public StockController(ICustomerService customerService, IStockOutsService stockOutsService, IStock_Out_DetailsService stockOutDetailsService, IStock_InsService stock_InService
            , IStock_In_DetailsService stock_In_DetailsService, IEmployeeSPService employeeSPService, IItemStoreSummaryService itemStoreSummaryService, IStoreService storeService
            , IItemsService itemsService, IPurchaseService purchaseService, IPurchaseDetailService purchaseDetailService, IKeyCloakService keyCloakService
            , ISupplierService supplierService, ISupplierTransactionService supplierTransactionService, ISaleService saleService
            , ISaleDetailService saleDetailService, IAspNetRoleService aspNetRoleService, IItemManufacturersService iItemManufacturersService
            , IOfficeService iOfficeService
             , IStoreService _StoreService
            )
        {
            this.stock_InService = stock_InService;
            this.stock_In_DetailsService = stock_In_DetailsService;
            this.employeeSPService = employeeSPService;
            this.itemStoreSummaryService = itemStoreSummaryService;
            this.customerService = customerService;
            this.stockOutsService = stockOutsService;
            this.stockOutDetailsService = stockOutDetailsService;
            this.storeService = storeService;
            this.itemsService = itemsService;
            this.purchaseService = purchaseService;
            this.purchaseDetailService = purchaseDetailService;
            this.keyCloakService = keyCloakService;
            this.supplierService = supplierService;
            this.supplierTransactionService = supplierTransactionService;
            this.saleService = saleService;
            this.saleDetailService = saleDetailService;
            this.aspNetRoleService = aspNetRoleService;
            this.iItemManufacturersService = iItemManufacturersService;
            this.iOfficeService = iOfficeService;
            this._StoreService = _StoreService;
        }

        #endregion Variables

        #region Events

        /*Partha Added this - 17/07/2025*/
        [HttpGet]
        public JsonResult GetInvoiceDetails(string invoiceNo)
        {
            var invoice = stockOutsService.GetByInvoiceNumber(invoiceNo);
            if (invoice == null)
                return Json(null, JsonRequestBehavior.AllowGet);

            var details = stockOutsService.GetStockOutDetail(invoice.Id);

            // Return both details and invoice Id as a single JSON object
            return Json(new
            {
                InvoiceId = invoice.Id,
                Items = details
            }, JsonRequestBehavior.AllowGet);
        }

        /*Partha Added this - 03/07/2025*/
        public ActionResult StockOutUnifiedView()
        {
            return View();
        }


        [HttpGet]
        public ActionResult Index()
        {
            storeService.OfficeStoreInit(LoggedInOfficeID.Value, LoggedInEmployeeId.Value);
            storeService.Save();
            ViewBag.ManufacturerList = iItemManufacturersService.GetList();
            return View();
        }
        [HttpGet]
        public ActionResult Index_Admin()
        {
            storeService.OfficeStoreInit(LoggedInOfficeID.Value, LoggedInEmployeeId.Value);
            storeService.Save();
            ViewBag.ManufacturerList = iItemManufacturersService.GetList();
            return View();
        }

        [HttpGet]
        public ActionResult Index_Store_Change()
        {
            //storeService.OfficeStoreInit(LoggedInOfficeID.Value, LoggedInEmployeeId.Value);
            //storeService.Save();
            //ViewBag.ManufacturerList = iItemManufacturersService.GetList();
            //ViewBag.OfficeList = iOfficeService.GetOfficeWithChild(LoginUserOfficeID ?? 0);

            return View();
        }



        [HttpGet]
        public ActionResult StockIn(long Id = 0, int ManufacturerId = 0)
        {
            string ItemList = "";
            try
            {
                ViewData["ManufacturerName"] = iItemManufacturersService.GetNameById(ManufacturerId);
                ItemList = JsonConvert.SerializeObject(itemsService.GetItemAll(ManufacturerId));
            }
            catch { ItemList = "[]"; }
            ViewBag.ItemList = ItemList;
            ViewBag.Id = Id;

            if (Id > 0)
            {
                if (aspNetRoleService.GetNameById(SessionHelper.LoggedInRoleId.ToString()) != "Super Admin")
                {
                    ViewBag.ErrMessage = "You are not authorized to edit Purchase";
                    return View("~/Views/Shared/ShowError.cshtml");
                }
                Dictionary<string, object> StockInInfo = stock_InService.GetStockInInfo(Id);
                foreach (KeyValuePair<string, object> InfoItem in StockInInfo) ViewData[InfoItem.Key] = InfoItem.Value;
                List<dynamic> SIDetailList = stock_InService.GetStockInDetail(Id);
                ViewBag.SIDetailList = JsonConvert.SerializeObject(SIDetailList);
            }
            return View();
        }


        [HttpGet]
        public ActionResult StockOutDetailsEdit_Admin(long Id = 0, int ManufacturerId = 0)
        {
            string ItemList = "";
            try
            {
                ViewData["ManufacturerName"] = iItemManufacturersService.GetNameById(ManufacturerId);
                ItemList = JsonConvert.SerializeObject(itemsService.GetItemAll(ManufacturerId));
            }
            catch { ItemList = "[]"; }
            ViewBag.ItemList = ItemList;
            ViewBag.Id = Id;

            if (Id > 0)
            {
                //if (aspNetRoleService.GetNameById(SessionHelper.LoggedInRoleId.ToString()) != "Super Admin")
                //{
                //    ViewBag.ErrMessage = "You are not authorized to edit Purchase";
                //    return View("~/Views/Shared/ShowError.cshtml");
                //}
                Dictionary<string, object> StockOutInfo = stockOutsService.GetStockOutInfo(Id);
                foreach (KeyValuePair<string, object> InfoItem in StockOutInfo) ViewData[InfoItem.Key] = InfoItem.Value;
                List<dynamic> SIDetailList = stockOutsService.GetStockOutDetail(Id);
                //List<dynamic> SIDetailList = stock_InService.GetStockOutDetail(Id);
                ViewBag.SIDetailList = JsonConvert.SerializeObject(SIDetailList);
            }
            return View();
        }




        [HttpGet]
        public ActionResult StockIn_Store_Edit(long Id = 0, int ManufacturerId = 0)
        {
            string ItemList = "";
            try
            {
                ViewData["ManufacturerName"] = iItemManufacturersService.GetNameById(ManufacturerId);
                ItemList = JsonConvert.SerializeObject(itemsService.GetItemAll(ManufacturerId));
            }
            catch { ItemList = "[]"; }
            ViewBag.ItemList = ItemList;
            ViewBag.Id = Id;

            if (Id > 0)
            {
                if (aspNetRoleService.GetNameById(SessionHelper.LoggedInRoleId.ToString()) != "Super Admin")
                {
                    //ViewBag.ErrMessage = "You are not authorized to edit Purchase";
                    //return View("~/Views/Shared/ShowError.cshtml");
                }
                Dictionary<string, object> StockInInfo = stock_InService.GetStockInInfo(Id);
                foreach (KeyValuePair<string, object> InfoItem in StockInInfo) ViewData[InfoItem.Key] = InfoItem.Value;
                List<dynamic> SIDetailList = stock_InService.GetStockInDetail(Id);
                ViewBag.SIDetailList = JsonConvert.SerializeObject(SIDetailList);
            }

            ViewBag.OfficeList = iOfficeService.GetOfficeWithChild_All(LoginUserOfficeID ?? 0);
            return View();
        }



        [HttpGet]
        public JsonResult Store_Update_Stock( string HealthCenter, string StockInId)
        {
            int result = 0;
            string message = String.Empty;
            try
            {       
                  
                var param = new {HealthCenter=HealthCenter,StockInId=StockInId};
                var tt = employeeSPService.GetDataWithParameter(param, "inv.stock_ins_healthcenter_interchange");


                result = 1;
                message = "Healh Center Changed Successfull";
                
               
            }
            catch (Exception e)
            {
                result = 0;
                message = "Save Denied";
            }

            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }



        [HttpGet]
        public ActionResult StockIn_Admin(long Id = 0, int ManufacturerId = 0)
        {
            string ItemList = "";
            try
            {
                ViewData["ManufacturerName"] = iItemManufacturersService.GetNameById(ManufacturerId);
                ItemList = JsonConvert.SerializeObject(itemsService.GetItemAll(ManufacturerId));
            }
            catch { ItemList = "[]"; }
            ViewBag.ItemList = ItemList;
            ViewBag.Id = Id;

            if (Id > 0)
            {
                if (aspNetRoleService.GetNameById(SessionHelper.LoggedInRoleId.ToString()) != "Super Admin")
                {
                    ViewBag.ErrMessage = "You are not authorized to edit Purchase";
                    return View("~/Views/Shared/ShowError.cshtml");
                }
                Dictionary<string, object> StockInInfo = stock_InService.GetStockInInfo(Id);
                foreach (KeyValuePair<string, object> InfoItem in StockInInfo) ViewData[InfoItem.Key] = InfoItem.Value;
                List<dynamic> SIDetailList = stock_InService.GetStockInDetail(Id);
                ViewBag.SIDetailList = JsonConvert.SerializeObject(SIDetailList);
            }
            return View();
        }


        public ActionResult StockDetails(int Stock_In_Id)
        {
            var entity = stock_InService.GetById(Stock_In_Id);
            ViewData["Receive Number"] = entity.Receive_Number;
            ViewData["Receive Date"] = entity.Receive_Date;
            ViewData["Receive Reference"] = entity.Receive_Reference;
            ViewData["Receive Reference Number"] = entity.Receive_Reference_Number;
            ViewData["Receive Reference Date"] = entity.Receive_Reference_Date;
            return View();
        }

        public ActionResult StockOutDetail()
        {
            return View();
        }

        public ActionResult StockOutDetail_transfer()
        {
            return View();
        }

        public ActionResult StockOutDetail_Admin()
        {
            return View();
        }

        [HttpGet]
        public ActionResult StockOut()
        {
            StockOutsViewModel model = new StockOutsViewModel();
            GetCustomer(model);
            string ItemList = "";
            try
            {
                ItemList = JsonConvert.SerializeObject(itemsService.GetItemAll());
            }
            catch { ItemList = "[]"; }
            ViewBag.ItemList = ItemList;
            return View(model);
        }

        [HttpGet]
        public ActionResult StockOut_transfer()
        {
            StockOutsViewModel_transfer model = new StockOutsViewModel_transfer();
            GetHealthCenter(model);
            string ItemList = "";
            try
            {
                ItemList = JsonConvert.SerializeObject(itemsService.GetItemAll());
            }
            catch { ItemList = "[]"; }
            ViewBag.ItemList = ItemList;
            return View(model);
        }



        [HttpGet]
        public ActionResult Purchase()
        {
            Purchase obj = new Purchase();
            obj.ReceiveNumber = InvoiceGenerate("P");
            return View(obj);
        }
        [HttpGet]
        public ActionResult PurchaseDetail()
        {
            return View();
        }
        [HttpGet]
        public ActionResult PurchaseEdit(long id)
        {
            PurchaseViewModel obj = new PurchaseViewModel();
            var purchaseObj = purchaseService.GetMany(x => x.Id == id).First();
            obj = Mapper.Map<Purchase, PurchaseViewModel>(purchaseObj);
            if (purchaseObj.ReceiveDate.HasValue)
                obj.ReceiveDate = purchaseObj.ReceiveDate.Value.ToString("dd-MMM_yyyy", CultureInfo.InvariantCulture);
            if (purchaseObj.ReferenceDate.HasValue)
                obj.ReferenceDate = purchaseObj.ReferenceDate.Value.ToString("dd-MMM_yyyy", CultureInfo.InvariantCulture);

            if (purchaseObj.SupplierID.HasValue)
            {
                var cusObj = supplierService.GetById(obj.SupplierID.Value);
                obj.SupplierName = cusObj.SupplierName ?? "";
            }
            return View(obj);
        }

        [HttpGet]
        public ActionResult Sale()
        {
            SaleViewModel obj = new SaleViewModel();
            obj.InvoiceNo = InvoiceGenerate("S");
            return View(obj);
        }
        [HttpGet]
        public ActionResult SaleEdit(long id)
        {
            SaleViewModel obj = new SaleViewModel();
            var Saleobj = saleService.GetMany(x => x.Id == id).First();
            obj = Mapper.Map<Sale, SaleViewModel>(Saleobj);

            if ((Saleobj.CustomerID??0)>0)
            {
                obj.CustomerID = (int)Saleobj.CustomerID;
                var cusObj = customerService.GetById(obj.CustomerID.Value);
                obj.CustomerName = cusObj.Name ?? "";
                obj.Contact_Number = cusObj.Contact_Number ?? "";
                obj.Contact_Address = cusObj.Contact_Address ?? "";
            }
            obj.VehicleNo = obj.VehicleNo ?? "";
            obj.JobCard = obj.JobCard ?? "";
            obj.InvoiceDate = Saleobj.InvoiceDate.Value.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            return View(obj);
        }
        [HttpGet]
        public ActionResult Payment(long id)
        {
            SaleViewModel obj = new SaleViewModel();
            var Saleobj = saleService.GetMany(x => x.Id == id).First();
            obj = Mapper.Map<Sale, SaleViewModel>(Saleobj);

            if (Saleobj.CustomerID.HasValue)
            {
                obj.CustomerID = (int)Saleobj.CustomerID;
                var cusObj = customerService.GetById(obj.CustomerID.Value);
                obj.CustomerName = cusObj.Name ?? "";
                obj.Contact_Number = cusObj.Contact_Number ?? "";
                obj.Contact_Address = cusObj.Contact_Address ?? "";
            }
            obj.VehicleNo = obj.VehicleNo ?? "";
            obj.JobCard = obj.JobCard ?? "";
            obj.InvoiceDate = Saleobj.InvoiceDate.Value.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            return View(obj);
        }
        [HttpGet]
        public ActionResult SaleDetail()
        {
            return View();
        }
        #endregion Events

        #region Common Methods
        private void GetCustomer(StockOutsViewModel model)
        {
            var lst = new List<SelectListItem>();
            lst.Add(new SelectListItem { Text = "Please Select", Value = "0" });
            var custlst = customerService.GetAll().AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.Name + " " + p.Contact_Number,
                Value = p.Id.ToString()
            }).ToList();
            lst.AddRange(custlst);
            model.CustomerLst = lst;
        }

        private void GetHealthCenter(StockOutsViewModel_transfer model)
        {
            var lst = new List<SelectListItem>();
            lst.Add(new SelectListItem { Text = "Please Select", Value = "0" });
            var custlst = iOfficeService.GetOfficeWithChild_All2(LoginUserOfficeID ?? 0);

            // Convert the office list (dictionary) to SelectListItem
            foreach (var item in custlst)
            {
                var selectItem = new SelectListItem
                {
                    Text = item["Name"].ToString(),
                    Value = item["Value"].ToString() // Assuming Value is an integer ID, ToString() is safe
                };
                lst.Add(selectItem);
            }

            model.CustomerLst = lst;
        }

        public JsonResult GetAllReceiveReference()
        {
            var rr = new List<SelectListItem>();
            rr.Add(new SelectListItem() { Text = "Challan", Value = "Challan", Selected = true });

            return Json(new { Result = "OK", Records = rr, TotalRecordCount = rr.Count() }, JsonRequestBehavior.AllowGet);
        }

        #endregion Common Methods

        #region Ajax Call
        [HttpPost]
        public JsonResult SaveStockInInfo(List<StockInViewModel> obj)
        {
            string msg = ""; int result = 0;
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    Stock_Ins _Stock_In = new Stock_Ins();
                    _Stock_In.Receive_Number = obj[0].Receive_Number;
                    _Stock_In.Receive_Date = obj[0].Receive_Date;
                    _Stock_In.Receive_Reference = obj[0].Receive_Reference;
                    _Stock_In.Receive_Reference_Number = obj[0].Receive_Reference_Number;
                    _Stock_In.Receive_Reference_Date = obj[0].Receive_Reference_Date;
                    _Stock_In.CreateUser = SessionHelper.LoggedInEmployeeID.Value;
                    List<Stock_In_Details> SDetailList = new List<Stock_In_Details>();
                    int StoreId = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);

                    foreach (var item in obj)
                    {
                        SDetailList.Add(new Stock_In_Details
                        {
                            ItemID = item.ItemID,
                            Store_Id = StoreId,
                            Stock_Quantity = item.Stock_Quantity,
                            Expired_Date = item.Expired_Date,
                            Manufacturing_Date = item.Manufacturing_Date,
                            Regular_Price = item.Regular_Price,
                            Sale_Price = item.Sale_Price
                        });
                    }
                    StoreHelper Helper = new StoreHelper();
                    Helper.stock_InService = stock_InService;
                    Helper.stock_In_DetailsService = stock_In_DetailsService;
                    Helper.itemStoreSummaryService = itemStoreSummaryService;

                    if (Helper.StoreIn(_Stock_In, SDetailList, out msg))
                    {
                        transactionScope.Complete();
                        transactionScope.Dispose();
                        msg = "Data Saved Successfully";
                        result = 1;
                    }
                    else
                    {
                        result = 0;
                        transactionScope.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    throw ex;
                }
            }
            return Json(new { message = msg, result = result }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveStockInInfo_Admin(List<StockInViewModel> obj)
        {
            string msg = ""; int result = 0;
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    Stock_Ins _Stock_In = new Stock_Ins();
                    _Stock_In.Receive_Number = obj[0].Receive_Number;
                    _Stock_In.Receive_Date = obj[0].Receive_Date;
                    _Stock_In.Receive_Reference = obj[0].Receive_Reference;
                    _Stock_In.Receive_Reference_Number = obj[0].Receive_Reference_Number;
                    _Stock_In.Receive_Reference_Date = obj[0].Receive_Reference_Date;
                    _Stock_In.CreateUser = SessionHelper.LoggedInEmployeeID.Value;
                    List<Stock_In_Details> SDetailList = new List<Stock_In_Details>();
                    int StoreId = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);

                    foreach (var item in obj)
                    {
                        SDetailList.Add(new Stock_In_Details
                        {
                            ItemID = item.ItemID,
                            Store_Id = StoreId,
                            Stock_Quantity = item.Stock_Quantity,
                            Expired_Date = item.Expired_Date,
                            Manufacturing_Date = item.Manufacturing_Date,
                            Regular_Price = item.Regular_Price,
                            Sale_Price = item.Sale_Price
                        });
                    }
                    StoreHelper Helper = new StoreHelper();
                    Helper.stock_InService = stock_InService;
                    Helper.stock_In_DetailsService = stock_In_DetailsService;
                    Helper.itemStoreSummaryService = itemStoreSummaryService;

                    if (Helper.StoreIn(_Stock_In, SDetailList, out msg))
                    {
                        transactionScope.Complete();
                        transactionScope.Dispose();
                        msg = "Data Saved Successfully";
                        result = 1;
                    }
                    else
                    {
                        result = 0;
                        transactionScope.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    throw ex;
                }
            }
            return Json(new { message = msg, result = result }, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public JsonResult UpdateStockInInfo(long Id, List<UpdateStockInInfoViewModel> SIDetail)
        {
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    using (var DB = new gHRMDBContext())
                    {
                        foreach (var SID in SIDetail)
                        {
                            Stock_In_Details StockInDetail = DB.Stock_In_Details.Where(x => x.Stock_In_Id == Id && x.ItemID == SID.ItemId).First();
                            if (StockInDetail.Regular_Price == SID.RegularPrice
                                && StockInDetail.Sale_Price == SID.SalePrice
                                && ((StockInDetail.Manufacturing_Date == null && SID.ManufacturingDate == null)
                                || StockInDetail.Manufacturing_Date.Value.Date == SID.ManufacturingDate.Value.Date)
                                && ((StockInDetail.Expired_Date == null && SID.ExpiredDate == null)
                                || StockInDetail.Expired_Date.Value.Date == SID.ExpiredDate.Value.Date
                            )) continue;
                            Stock_In_DetailsHistory _History = new Stock_In_DetailsHistory();
                            _History.Id = StockInDetail.Id;
                            _History.ItemID = StockInDetail.ItemID;
                            _History.Stock_In_Id = StockInDetail.Stock_In_Id;
                            _History.Store_Id = StockInDetail.Store_Id;
                            _History.Store_Desk_Id = StockInDetail.Store_Desk_Id;
                            _History.Stock_Quantity = StockInDetail.Stock_Quantity;
                            _History.Out_Quantity = StockInDetail.Out_Quantity;
                            _History.Current_Quantity = StockInDetail.Current_Quantity;
                            _History.Expired_Date = StockInDetail.Expired_Date;
                            _History.Manufacturing_Date = StockInDetail.Manufacturing_Date;
                            _History.Regular_Price = StockInDetail.Regular_Price;
                            _History.Buy_Discunt = StockInDetail.Buy_Discunt;
                            _History.Buy_Price = StockInDetail.Buy_Price;
                            _History.Sale_Price = StockInDetail.Sale_Price;
                            _History.Total_Price = StockInDetail.Total_Price;
                            _History.Carrying_Cost_Per_Unit = StockInDetail.Carrying_Cost_Per_Unit;
                            _History.IsActive = StockInDetail.IsActive;
                            _History.HistoryEntryTime = DateTime.Now;
                            DB.Stock_In_DetailsHistorys.Add(_History);

                            StockInDetail.Regular_Price = SID.RegularPrice;
                            StockInDetail.Buy_Price = SID.RegularPrice;
                            StockInDetail.Total_Price = SID.RegularPrice * StockInDetail.Stock_Quantity;
                            StockInDetail.Sale_Price = SID.SalePrice;
                            StockInDetail.Manufacturing_Date = SID.ManufacturingDate;
                            StockInDetail.Expired_Date = SID.ExpiredDate;
                        }
                        DB.SaveChanges();
                        transactionScope.Complete();
                        transactionScope.Dispose();
                        return Json(new BaseAPIResponseViewModel { success = true });
                    }
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    return Json(new BaseAPIResponseViewModel { message = ex.Message });
                }
            }
        }


        [HttpPost]
        public JsonResult UpdateStockOutInfo_Admin(long Id, List<UpdateStockInInfoViewModel> SIDetail, string Receive_Date)
        {
            try
            {
                var param = new { Id = Id, Receive_Date = Convert.ToDateTime(Receive_Date).Date };
                employeeSPService.GetDataWithParameter(param, "inv.SP_UPDATE_INVOICEDATE");

                return Json(new BaseAPIResponseViewModel { success = true });

            }
            catch (Exception ex)
            {

                return Json(new BaseAPIResponseViewModel { message = ex.Message });
            }

        }



        [HttpPost]
        public JsonResult UpdateGetStoreOutInvoiceReport_Admin(Invoice invoice)
        {
            try
            {
            
                    var param = new
                    {
                        Id = invoice.id,
                        Invoice_Number = invoice.Invoice_Number,
                        Paid_Amount = invoice.Paid_Amount,
                        Payable_Amount = invoice.Payable_Amount,
                        Dues_Amount = invoice.Dues_Amount,
                        Return_Amount = invoice.Return_Amount,
                        Less_Amount = invoice.Less_Amount,
                        Adjustment_Amount = invoice.Adjustment_Amount, // Is this correct?
                        Balance = invoice.Balance,
                        Subtotal_Discount = invoice.Subtotal_Discount,
                        Sub_Total = invoice.Sub_Total,
                    };

                    // Assuming employeeSPService is correctly implemented
                    employeeSPService.GetDataWithParameter(param, "inv.SP_UPDATE_INVOICE_PRICE");
                

                return Json(new BaseAPIResponseViewModel { success = true });
            }
            catch (Exception ex)
            {
                // Log the exception for debugging purposes
                Console.WriteLine($"An error occurred: {ex}");

                // Return an appropriate error message to the client
                return Json(new BaseAPIResponseViewModel { success = false, message = "An error occurred while updating invoice prices." });
            }
        }


        [HttpPost]
        public JsonResult UpdateStockInInfo_Admin(long Id, List<UpdateStockInInfoViewModel> SIDetail, string Receive_Date)
        {
                try
                {
                    var param = new { Id = Id, Receive_Date = Convert.ToDateTime(Receive_Date).Date };
                    employeeSPService.GetDataWithParameter(param, "inv.SP_UPDATE_RECEIVEDATE");

                    return Json(new BaseAPIResponseViewModel { success = true });
                    
                }
                catch (Exception ex)
                {
                    
                    return Json(new BaseAPIResponseViewModel { message = ex.Message });
                }
            
        }


        [HttpPost]
        public JsonResult Transfer_StockInInfo_Admin(long Id, List<TransferStockInInfoViewModel> SIDetail, int OfficeId)
        {
            try
            {
                foreach (var SID in SIDetail)
                {
                    var param2 = new { Id = Id, ItemId = SID.ItemId, TransferQuantity = SID.Transfer_Quantity, OfficeId = OfficeId, CreateBy = LoggedInEmployeeId };
                    employeeSPService.GetDataWithParameter(param2, "inv.SP_STOCK_TRANSFER_FROM_HEALTHCENTER_TO_HEALTHCENTER");
                }

                //var param = new { Id = Id, Receive_Date = Convert.ToDateTime(Receive_Date).Date };
                //employeeSPService.GetDataWithParameter(param, "inv.SP_UPDATE_RECEIVEDATE");

                return Json(new BaseAPIResponseViewModel { success = true });

            }
            catch (Exception ex)
            {

                return Json(new BaseAPIResponseViewModel { message = ex.Message });
            }

        }



        public JsonResult LoadStockItems([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                int StoreId = 0;
                if (aspNetRoleService.GetNameById(SessionHelper.LoggedInRoleId.ToString()) != "Super Admin") {
                    StoreId = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                }
                var param = new { OfficeId = StoreId };
                var itemList = employeeSPService.GetDataWithParameter(param, "inv.LoadStockItems");
                var List_ViewModel = itemList.Tables[0].AsEnumerable()
                    .Select(row => new StockInViewModel()
                    {
                        //rowSl = row.Field<string>("rowSl"),
                        //Id = row.Field<long>("Id"),
                        Stock_In_Id = row.Field<long>("Stock_In_Id"),
                        Receive_Number = row.Field<string>("Receive_Number"),
                        ReceiveDate = row.Field<DateTime>("Receive_Date").ToString("dd-MMM-yyyy"),
                        Receive_Reference = row.Field<string>("Receive_Reference"),
                        Receive_Reference_Number = row.Field<string>("Receive_Reference_Number"),
                        ReceiveReferenceDate = null == row.Field<DateTime?>("Receive_Reference_Date") ? "" : row.Field<DateTime?>("Receive_Reference_Date").Value.ToString("dd-MMM-yyyy"),
                        Total_Price = row.Field<decimal>("Total_Price")
                    }).ToList();

                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public JsonResult LoadStockItems_StockAvailable([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                int StoreId = 0;
                if (aspNetRoleService.GetNameById(SessionHelper.LoggedInRoleId.ToString()) != "Super Admin")
                {
                    StoreId = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                }
                var param = new { OfficeId = StoreId };
                var itemList = employeeSPService.GetDataWithParameter(param, "inv.LoadStockItems_Available");
                var List_ViewModel = itemList.Tables[0].AsEnumerable()
                    .Select(row => new StockInViewModel()
                    {
                        //rowSl = row.Field<string>("rowSl"),
                        //Id = row.Field<long>("Id"),
                        Stock_In_Id = row.Field<long>("Stock_In_Id"),
                        Receive_Number = row.Field<string>("Receive_Number"),
                        ReceiveDate = row.Field<DateTime>("Receive_Date").ToString("dd-MMM-yyyy"),
                        Receive_Reference = row.Field<string>("Receive_Reference"),
                        Receive_Reference_Number = row.Field<string>("Receive_Reference_Number"),
                        ReceiveReferenceDate = null == row.Field<DateTime?>("Receive_Reference_Date") ? "" : row.Field<DateTime?>("Receive_Reference_Date").Value.ToString("dd-MMM-yyyy"),
                        Total_Price = row.Field<decimal>("Total_Price"),
                        ExpiredDate = row.Field<DateTime>("Expired_Date").ToString("dd-MMM-yyyy"),
                        //ManufacturingDate = row.Field<DateTime>("Manufacturing_Date").ToString("dd-MMM-yyyy"),
                        Current_Quantity = row.Field<int>("Current_Quantity"),
                        Out_Quantity = row.Field<int>("Out_Quantity"),
                        Stock_Quantity = row.Field<int>("Stock_Quantity"),
                        ItemName = row.Field<string>("ItemName"),

                    }).ToList();

                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public JsonResult LoadStockDetails([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var itemList = employeeSPService.GetDataWithoutParameter("inv.LoadStockDetails");
                var List_ViewModel = itemList.Tables[0].AsEnumerable()
                    .Select(row => new StockInViewModel()
                    {
                        //rowSl = row.Field<string>("rowSl"),
                        //Id = row.Field<long>("Id"),
                        Stock_In_Id = row.Field<long>("Stock_In_Id"),
                        Receive_Number = row.Field<string>("Receive_Number"),
                        ReceiveDate = row.Field<DateTime>("Receive_Date").ToString("dd-MMM-yyyy"),
                        Receive_Reference = row.Field<string>("Receive_Reference"),
                        Receive_Reference_Number = row.Field<string>("Receive_Reference_Number"),
                        ReceiveReferenceDate = row.Field<DateTime>("Receive_Reference_Date").ToString("dd-MMM-yyyy"),
                        Total_Price = row.Field<decimal>("Total_Price")
                    }).ToList();

                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult StockOut(StockOutsViewModel model, List<Stock_Out_Details> dModel, StockOutCustomerViewModel mCustomer)
        {
            try
            {
                string CVMessage = "";
                var mappedData = Mapper.Map<StockOutsViewModel, Stock_Outs>(model);
                if (!IsCustomerValid(mCustomer, out CVMessage)) return GetErrorMessageResult(CVMessage);

                mappedData.Store_Id = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                mappedData.CreateUser = LoggedInEmployeeId.Value;
               
                using (TransactionScope transactionScope = new TransactionScope())
                {
                    try
                    {
                        mappedData.Customer_Id = SaveCustomer(mCustomer);
                        StoreHelper Helper = new StoreHelper();
                        Helper.stock_In_DetailsService = stock_In_DetailsService;
                        Helper.itemStoreSummaryService = itemStoreSummaryService;
                        Helper.stockOutsService = stockOutsService;
                        Helper.stockOutDetailsService = stockOutDetailsService;

                        if (Helper.StoreOut(mappedData, dModel, out CVMessage))
                        {
                            transactionScope.Complete();
                            transactionScope.Dispose();
                            return Json(new {
                                Result = "OK",
                                Message = "Data saved successfully.",
                                mid = mappedData.Id,
                                InvoiceNo = mappedData.Invoice_Number
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            transactionScope.Dispose();
                            return GetErrorMessageResult(CVMessage);
                        }
                    }
                    catch (Exception ex)
                    {
                        transactionScope.Dispose();
                        return GetErrorMessageResult(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }
        }


        [HttpPost]
        public JsonResult StockOut_transfer(StockOutsViewModel model, List<Stock_Out_Details> dModel, StockOutCustomerViewModel mCustomer)
        {
            try
            {
                string CVMessage = "";
                var mappedData = Mapper.Map<StockOutsViewModel, Stock_Outs>(model);
                if (!IsCustomerValid_transfer(mCustomer, out CVMessage)) return GetErrorMessageResult(CVMessage);

                mappedData.Store_Id = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                mappedData.CreateUser = LoggedInEmployeeId.Value;

                using (TransactionScope transactionScope = new TransactionScope())
                {
                    try
                    {
                        mappedData.Customer_Id = get_healthcenter_id(mCustomer);
                        StoreHelper Helper = new StoreHelper();
                        Helper.stock_In_DetailsService = stock_In_DetailsService;
                        Helper.itemStoreSummaryService = itemStoreSummaryService;
                        Helper.stockOutsService = stockOutsService;
                        Helper.stockOutDetailsService = stockOutDetailsService;

                        if (Helper.StoreOut_transfer(mappedData, dModel, out CVMessage))
                        {
                            transactionScope.Complete();
                            transactionScope.Dispose();
                            return Json(new
                            {
                                Result = "OK",
                                Message = "Data saved successfully.",
                                mid = mappedData.Id,
                                InvoiceNo = mappedData.Invoice_Number
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            transactionScope.Dispose();
                            return GetErrorMessageResult(CVMessage);
                        }
                    }
                    catch (Exception ex)
                    {
                        transactionScope.Dispose();
                        return GetErrorMessageResult(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }
        }

        public JsonResult LoadStockOut([DataSourceRequest] DataSourceRequest request)
        { //
            try
            {
                int StoreId = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                var lst = new gHRMDBContext().Database.SqlQuery<StockOutsViewModel>("[inv].[sp_StockOutList] " + StoreId + "").ToList();
                DataSourceResult result = lst.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }


        public JsonResult LoadStockOut_transfer([DataSourceRequest] DataSourceRequest request)
        { //
            try
            {
                int StoreId = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                var lst = new gHRMDBContext().Database.SqlQuery<StockOutsViewModel>("[inv].[sp_StockOutList_transfer] " + StoreId + "").ToList();
                DataSourceResult result = lst.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }


        public JsonResult GetModeWiseDailyTransaction(string mode, string date)
        {
            try
            {
                int StoreId = storeService.GetOfficeStoreId(LoginUserOfficeID ?? 0);
                var amt = new gHRMDBContext().Database.SqlQuery<decimal>("[inv].[sp_DailyTransaction] '" + date + "'," + StoreId + ",'" + mode + "'").First();
                return Json(amt, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(0, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult PurchaseEntry(Purchase model, List<PurchaseDetails> dModel)
        {
            try
            {
                if (model == null || dModel == null)
                    return GetErrorMessageResult("Data not found");
                else if (dModel.Where(x => x.ItemID == 0 || x.Quantity == 0).Any())
                    return GetErrorMessageResult("Item & Quantity check");
                else if (string.IsNullOrEmpty(model.ReferenceNo))
                    return GetErrorMessageResult("Reference no is Required");
                else if (!model.ReferenceDate.HasValue)
                    return GetErrorMessageResult("Reference date is Required");
                //else if (purchaseService.GetMany(x => x.ReferenceNo == model.ReferenceNo).Any())
                //    return GetErrorMessageResult("Duplicate Reference no is not allowed");
                else if (!model.ReceiveDate.HasValue)
                    return GetErrorMessageResult("Receive Date is required");
                else if (DateTime.MinValue.Equals(model.ReceiveDate))
                    return GetErrorMessageResult("Receive Date is required");
                else if (model.ReceiveDate.Value.Date > DateTime.Now.Date)
                    return GetErrorMessageResult("Receive Date can not be greater than Today");
                else if (model.TotalPrice < model.Paid)
                    return GetErrorMessageResult("Paid amount not greater than TotalPrice");
                model.OfficeID = (int)SessionHelper.LoginUserOfficeID;
                model.CreateUser = (int)LoggedInEmployeeId;
                model.CreateDate = DateTime.Now;

                var items = dModel.Select(x => x.ItemID).ToList();

                using (TransactionScope transactionScope = new TransactionScope())
                {
                    try
                    {
                        model.IsActive = true;
                        purchaseService.Create(model);
                        foreach (var d in dModel)
                        {
                            var itemSummObj = itemStoreSummaryService.GetMany(x => x.ItemID == d.ItemID && x.Store_Id == model.OfficeID);
                            if (!itemSummObj.Any())
                            {
                                ItemStoreSummary obj = new ItemStoreSummary()
                                {
                                    IsActive = true,
                                    ItemID = d.ItemID,
                                    Stock_Quantity = d.Quantity,
                                    Store_Id = model.OfficeID
                                };
                                itemStoreSummaryService.Create(obj);
                            }
                            else
                            {
                                itemSummObj.First().Stock_Quantity += d.Quantity;
                                itemStoreSummaryService.Update(itemSummObj.First());
                            }

                            // Store in Details
                            d.PurchaseID = model.Id;
                            d.CurrentQuantity = d.Quantity;
                            d.IsActive = true;
                            purchaseDetailService.Create(d);
                        }
                        if ((model.SupplierID ?? 0) > 0)
                        {

                            var s = supplierService.GetById((model.SupplierID ?? 0));
                            s.Balance += model.TotalPrice - model.Paid;
                            supplierService.Update(s);
                            decimal credit = 0, debit = 0;
                            if ((model.TotalPrice - model.Paid) > 0)
                                debit = model.TotalPrice - model.Paid;
                            else credit = model.Paid;
                            SupplierTransaction st = new SupplierTransaction()
                            {
                                SupplierID = s.SupplierID,
                                ReferenceNo = model.ReceiveNumber,
                                TransactionDate = model.ReceiveDate.Value,
                                IsActive = true,
                                Credit = credit,
                                Debit = debit,
                                OfficeID = (int)SessionHelper.LoginUserOfficeID,
                                CreatedBy = (int)LoggedInEmployeeId,
                                CreatedDate = DateTime.Now
                            };
                            supplierTransactionService.Create(st);
                        }
                        transactionScope.Complete();
                        transactionScope.Dispose();
                        //return GetSuccessMessageResult();
                        return Json(new { Result = "OK", Message = "Data saved successfully.", mid = model.Id }, JsonRequestBehavior.AllowGet);
                    }
                    catch (Exception ex)
                    {
                        transactionScope.Dispose();
                        return GetErrorMessageResult(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }
        }
        public JsonResult LoadPurchase([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var itemList = new gHRMDBContext().Database.SqlQuery<PurchaseViewModel>("inv.LoadStockItems " + LoggedInOfficeID.Value + "").ToList();
                DataSourceResult result = itemList.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        public JsonResult LoadSale([DataSourceRequest] DataSourceRequest request)
        { //
            try
            {
                var lst = new gHRMDBContext().Database.SqlQuery<StockOutsViewModel>("[inv].[sp_StockOutList] " + SessionHelper.LoginUserOfficeID + "").ToList();
                DataSourceResult result = lst.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SaleEntry(Sale model, List<SaleDetailViewModel> dModel, StockOutCustomerViewModel mCustomer)
        {
            try
            {
                if (model == null || dModel == null)
                    return GetErrorMessageResult("Data not found");
                else if (dModel.Where(x => x.ItemID == 0 || x.Quantity == 0).Any())
                    return GetErrorMessageResult("Item & Quantity check");
                else if (saleService.GetMany(x => x.InvoiceNo == model.InvoiceNo).Any())
                    return GetErrorMessageResult("Duplicate Invoice is not allowed");
                else if (!model.InvoiceDate.HasValue)
                    return GetErrorMessageResult("Date is required");
                else if (model.InvoiceDate > DateTime.Now.Date)
                    return GetErrorMessageResult("Date can not be greater than today");
                else if (dModel.Where(x => (x.UnitPrice ?? 0) < 0).Any()) return GetErrorMessageResult("Unit price check");
                model.OfficeID = (int)SessionHelper.LoginUserOfficeID;
                model.CreateUser = (int)LoggedInEmployeeId;
                model.CreateDate = DateTime.Now;

                var items = dModel.Select(x => x.ItemID).ToList();
                var itemsummary = itemStoreSummaryService.GetMany(x => items.Contains(x.ItemID) && x.Store_Id == model.OfficeID).ToList();

                foreach (var d in dModel)
                    if (itemsummary.Where(x => x.ItemID == d.ItemID && x.Stock_Quantity < d.Quantity).Any())
                        return GetErrorMessageResult("Quantity is not available");
                using (TransactionScope transactionScope = new TransactionScope())
                {
                    try
                    {
                        var saleDetail = GetSaleDetail(model.OfficeID, items, dModel);
                        if (saleDetail.Any())
                        {
                            foreach (var d in dModel)
                            {
                                var ItemSummary = itemStoreSummaryService.GetMany(x => items.Contains(x.ItemID) && x.Store_Id == model.OfficeID).ToList();
                                itemsummary.First().Stock_Quantity -= d.Quantity;
                                itemStoreSummaryService.Update(itemsummary.First());
                            }
                            model.IsPosted = false;
                            model.CreateDate = DateTime.Now;
                            model.CreateUser = (int)LoggedInEmployeeId;

                            /*Customer*/
                            long cusID = 0;
                            if (mCustomer != null)
                            {
                                if (mCustomer.CustomerId > 0)
                                    cusID = mCustomer.CustomerId;
                                else if (!string.IsNullOrEmpty(mCustomer.Name) && !string.IsNullOrEmpty(mCustomer.MobileNo))
                                {
                                    var isexists = customerService.GetMany(x => x.Contact_Number == mCustomer.MobileNo);
                                    if (!isexists.Any())
                                    {
                                        Customer c = new Customer()
                                        {
                                            Name = mCustomer.Name,
                                            Contact_Address = mCustomer.Address,
                                            Contact_Number = mCustomer.MobileNo,
                                        };
                                        customerService.Create(c);
                                        cusID = c.Id;
                                    }
                                    else
                                        cusID = isexists.First().Id;
                                }
                            }


                            model.CustomerID = cusID;
                            model.IsActive = true;
                            saleService.Create(model);
                            foreach (var d in saleDetail)
                            {
                                d.SaleID = model.Id;
                                saleDetailService.Create(d);
                            }
                            transactionScope.Complete();
                            transactionScope.Dispose();
                            return Json(new { Result = "OK", Message = "Data saved successfully.", mid = model.Id }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            transactionScope.Dispose();
                            return GetErrorMessageResult("Item is not available");
                        }
                    }
                    catch (Exception ex)
                    {
                        transactionScope.Dispose();
                        return GetErrorMessageResult(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }

            return GetErrorMessageResult("Data Not match");
        }

        [HttpPost]
        public JsonResult SaleUpdate(Sale model, List<SaleDetailViewModel> dModel, StockOutCustomerViewModel mCustomer)
        {
            try
            {
                // payment
                if (model != null && dModel == null)
                {
                    if (model.Id > 0)
                    {
                        var sale = saleService.GetMany(x => x.Id == model.Id).First();

                        sale.SubtotalDiscount = model.SubtotalDiscount;
                        sale.AdjustmentAmount = model.AdjustmentAmount;
                        sale.PayableAmount = model.PayableAmount;
                        sale.PaidAmount = model.PaidAmount;
                        sale.ReturnAmount = model.ReturnAmount;
                        saleService.Update(sale);
                        return Json(new { Result = "OK", Message = "Paid Successfully.", mid = sale.Id }, JsonRequestBehavior.AllowGet);
                    }
                    else return GetErrorMessageResult("Data Not match");
                }
                if (model != null && dModel != null)
                {
                    if (model.Id > 0)
                    {
                        using (TransactionScope transactionScope = new TransactionScope())
                        {
                            try
                            {
                                var sale = saleService.GetMany(x => x.Id == model.Id).First();
                                sale.SubTotal = model.SubTotal;
                                sale.SubtotalDiscount = model.SubtotalDiscount;
                                sale.AdjustmentAmount = model.AdjustmentAmount;
                                sale.PayableAmount = model.PayableAmount;
                                sale.PaidAmount = model.PaidAmount;
                                sale.ReturnAmount = model.ReturnAmount;

                                sale.IsService = model.IsService;
                                if (mCustomer != null)
                                    if (mCustomer.CustomerId > 0)
                                        sale.CustomerID = mCustomer.CustomerId;
                                saleService.Update(sale);
                                int officeid = (int)sale.OfficeID;
                                var saleDetailObj = saleDetailService.GetMany(x => x.SaleID == sale.Id);
                                foreach (var d in saleDetailObj)
                                {
                                    var dObj = dModel.Where(x => x.Id == d.Id);
                                    // Delete row
                                    if (!dObj.Any())
                                    {
                                        d.IsActive = false;
                                        //d.PurchaseID
                                        var purObj = purchaseDetailService.GetMany(x => x.PurchaseID == d.PurchaseID && x.ItemID == d.ItemID).First();
                                        if (purObj != null)
                                        {
                                            purObj.CurrentQuantity += d.Quantity;
                                            purchaseDetailService.Update(purObj);
                                            var ItemSummary = itemStoreSummaryService.GetMany(x => x.ItemID == d.ItemID && x.Store_Id == officeid).First();
                                            ItemSummary.Stock_Quantity += d.Quantity;
                                            itemStoreSummaryService.Update(ItemSummary);
                                        }
                                    }
                                }
                                var detailLst = dModel.Where(x => x.Id == 0).ToList();
                                if (detailLst.Any())
                                {
                                    var saleDetail = GetSaleDetail(officeid, detailLst.Select(x => x.ItemID).ToList(), detailLst);
                                    if (saleDetail.Any())
                                    {
                                        //saleDetail.ForEach(f =>  { f.SaleID =  });
                                        foreach (var d in saleDetail)
                                        {
                                            var ItemSummary = itemStoreSummaryService.GetMany(x => x.ItemID == d.ItemID && x.Store_Id == officeid).First();
                                            ItemSummary.Stock_Quantity -= d.Quantity;
                                            itemStoreSummaryService.Update(ItemSummary);
                                            d.SaleID = sale.Id;
                                            saleDetailService.Create(d);
                                        }
                                    }
                                }
                                transactionScope.Complete();
                                transactionScope.Dispose();
                                return Json(new { Result = "OK", Message = "Update Successfully.", mid = sale.Id }, JsonRequestBehavior.AllowGet);
                            }
                            catch (Exception ex)
                            {
                                transactionScope.Dispose();
                                throw ex;
                            }
                        }

                    }
                    else return GetErrorMessageResult("Data not match");
                }
                else return GetErrorMessageResult("Data not found");
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }

            return GetErrorMessageResult("Data Not match");
        }

        [HttpPost]
        public JsonResult PurchaseUpdate(Purchase model, List<PurchaseDetails> dModel)
        {
            try
            {
                if (model != null && dModel != null)
                {
                    if (model.Id > 0)
                    {
                        using (TransactionScope transactionScope = new TransactionScope())
                        {
                            try
                            {
                                var purchase = purchaseService.GetMany(x => x.Id == model.Id).First();
                                purchase.SubTotal = model.SubTotal;
                                purchase.Discount = model.Discount;
                                purchase.TotalPrice = model.TotalPrice;
                                purchase.Paid = model.Paid;
                                if (model.SupplierID.HasValue)
                                    purchase.SupplierID = model.SupplierID;
                                purchaseService.Update(purchase);
                                int officeid = (int)purchase.OfficeID;

                                var purchaseDetailObj = purchaseDetailService.GetMany(x => x.PurchaseID == purchase.Id);
                                foreach (var d in purchaseDetailObj)
                                {
                                    var dObj = dModel.Where(x => x.Id == d.Id);
                                    // Delete row
                                    if (!dObj.Any())
                                    {
                                        d.IsActive = false;
                                        //d.PurchaseID
                                        var itemSummObj = itemStoreSummaryService.GetMany(x => x.ItemID == d.ItemID && x.Store_Id == officeid);
                                        if (!itemSummObj.Any())
                                        {
                                            ItemStoreSummary obj = new ItemStoreSummary()
                                            {
                                                IsActive = true,
                                                ItemID = d.ItemID,
                                                Stock_Quantity = d.Quantity,
                                                Store_Id = model.OfficeID
                                            };
                                            itemStoreSummaryService.Create(obj);
                                        }
                                        else
                                        {
                                            itemSummObj.First().Stock_Quantity -= d.Quantity;
                                            itemStoreSummaryService.Update(itemSummObj.First());
                                        }
                                    }
                                }
                                var detailLst = dModel.Where(x => x.Id == 0).ToList();
                                if (detailLst.Any())
                                {
                                    foreach (var d in detailLst)
                                    {
                                        var itemSummObj = itemStoreSummaryService.GetMany(x => x.ItemID == d.ItemID && x.Store_Id == officeid);
                                        if (!itemSummObj.Any())
                                        {
                                            ItemStoreSummary obj = new ItemStoreSummary()
                                            {
                                                IsActive = true,
                                                ItemID = d.ItemID,
                                                Stock_Quantity = d.Quantity,
                                                Store_Id = model.OfficeID
                                            };
                                            itemStoreSummaryService.Create(obj);
                                        }
                                        else
                                        {
                                            itemSummObj.First().Stock_Quantity += d.Quantity;
                                            itemStoreSummaryService.Update(itemSummObj.First());
                                        }
                                        d.PurchaseID = model.Id;
                                        d.CurrentQuantity = d.Quantity;
                                        d.IsActive = true;
                                        purchaseDetailService.Create(d);
                                    }

                                }
                                if ((model.SupplierID ?? 0) > 0)
                                {

                                    var s = supplierService.GetById((model.SupplierID ?? 0));
                                    s.Balance += model.TotalPrice - model.Paid;
                                    supplierService.Update(s);
                                    decimal credit = 0, debit = 0;
                                    if ((model.TotalPrice - model.Paid) > 0)
                                        debit = model.TotalPrice - model.Paid;
                                    else credit = model.Paid;
                                    var supTran=supplierTransactionService.GetMany(x => x.ReferenceNo == model.ReceiveNumber).First();
                                    supTran.Credit = credit;
                                    supTran.Debit = debit;
                                    supplierTransactionService.Update(supTran);
                                    
                                }
                                transactionScope.Complete();
                                transactionScope.Dispose();
                                return Json(new { Result = "OK", Message = "Update Successfully.", mid = purchase.Id }, JsonRequestBehavior.AllowGet);
                            }
                            catch (Exception ex)
                            {
                                transactionScope.Dispose();
                                throw ex;
                            }
                        }

                    }
                    else return GetErrorMessageResult("Data not match");
                }
                else return GetErrorMessageResult("Data not found");
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }

            return GetErrorMessageResult("Data Not match");
        }

        private List<SaleDetail> GetSaleDetail(long officeid, List<int> items, List<SaleDetailViewModel> dModel)
        {
            List<SaleDetail> objDetal = new List<SaleDetail>();
            try
            {

                foreach (var d in dModel)
                {
                    int qty = 0;
                    qty = d.Quantity;
                    SaleDetail sd = new SaleDetail();
                    List<SaleDetailCommonViewModel> pdObj = new List<SaleDetailCommonViewModel>();
                    if ((d.UnitPrice ?? 0) == 0)
                    {
                        #region  d.UnitPrice is 0
                        using (gHRMDBContext db = new gHRMDBContext())
                        {
                            pdObj = (from p in db.Purchases
                                     join pd in db.PurchaseDetails on p.Id equals pd.PurchaseID
                                     where p.IsActive == true && pd.IsActive == true
                                     && p.OfficeID == officeid && pd.ItemID == d.ItemID
                                     && pd.CurrentQuantity > 0
                                     orderby pd.PurchaseID
                                     select new SaleDetailCommonViewModel { PurchaseID = pd.PurchaseID, UnitPrice = pd.UnitPrice, CurrentQuantity = pd.CurrentQuantity }).ToList();
                        };


                        if (pdObj.Any())
                        {
                            foreach (var pdb in pdObj)
                            {
                                var pdetail = purchaseDetailService.GetMany(x => x.PurchaseID == pdb.PurchaseID && x.ItemID == d.ItemID && x.CurrentQuantity > 0).ToList();
                                if (qty <= pdb.CurrentQuantity)
                                {
                                    if (pdetail.Any())
                                    {
                                        pdetail.First().CurrentQuantity = pdetail.First().CurrentQuantity - qty;
                                        purchaseDetailService.Update(pdetail.First());
                                        sd = new SaleDetail()
                                        {
                                            IsActive = true,
                                            ItemID = d.ItemID,
                                            PurchaseID = pdb.PurchaseID,
                                            Quantity = qty,
                                            SalePrice = d.SalePrice,
                                            UnitDiscunt = 0
                                        };
                                        qty = 0;
                                        objDetal.Add(sd);
                                        break;
                                    }
                                }
                                else /*if (qty > pdb.CurrentQuantity)*/
                                {
                                    if (pdetail.Any())
                                    {
                                        sd = new SaleDetail()
                                        {
                                            IsActive = true,
                                            ItemID = d.ItemID,
                                            PurchaseID = pdb.PurchaseID,
                                            Quantity = pdetail.First().CurrentQuantity,
                                            SalePrice = d.SalePrice,
                                            UnitDiscunt = 0
                                        };
                                        objDetal.Add(sd);
                                        qty = qty - pdetail.First().CurrentQuantity;
                                        pdetail.First().CurrentQuantity = 0;
                                        purchaseDetailService.Update(pdetail.First());
                                    }
                                }
                            }
                        }
                        else // no data found
                        {
                            objDetal = new List<SaleDetail>();
                            break;
                        }
                        #endregion
                    }
                    else if ((d.UnitPrice ?? 0) > 0)
                    {
                        #region d.UnitPrice >0
                        using (gHRMDBContext db = new gHRMDBContext())
                        {
                            pdObj = (from p in db.Purchases
                                     join pd in db.PurchaseDetails on p.Id equals pd.PurchaseID
                                     where p.IsActive == true && pd.IsActive == true
                                     && p.OfficeID == officeid && pd.ItemID == d.ItemID
                                     && pd.CurrentQuantity > 0 && pd.UnitPrice == d.UnitPrice
                                     orderby pd.PurchaseID
                                     select new SaleDetailCommonViewModel { PurchaseID = pd.PurchaseID, UnitPrice = pd.UnitPrice, CurrentQuantity = pd.CurrentQuantity }).ToList();
                        }
                        if (pdObj.Any())
                        {
                            foreach (var pdb in pdObj)
                            {
                                var pdetail = purchaseDetailService.GetMany(x => x.PurchaseID == pdb.PurchaseID && x.ItemID == d.ItemID && x.CurrentQuantity > 0);
                                if (qty <= pdb.CurrentQuantity)
                                {
                                    if (pdetail.Any())
                                    {
                                        pdetail.First().CurrentQuantity = pdetail.First().CurrentQuantity - qty;
                                        purchaseDetailService.Update(pdetail.First());
                                        sd = new SaleDetail()
                                        {
                                            IsActive = true,
                                            ItemID = d.ItemID,
                                            PurchaseID = pdb.PurchaseID,
                                            Quantity = qty,
                                            SalePrice = d.SalePrice,
                                            UnitDiscunt = 0
                                        };
                                        qty = 0;
                                        objDetal.Add(sd);
                                        break;
                                    }
                                }
                                else /*if (qty > pdb.CurrentQuantity)*/
                                {
                                    if (pdetail.Any())
                                    {
                                        sd = new SaleDetail()
                                        {
                                            IsActive = true,
                                            ItemID = d.ItemID,
                                            PurchaseID = pdb.PurchaseID,
                                            Quantity = pdetail.First().CurrentQuantity,
                                            SalePrice = d.SalePrice,
                                            UnitDiscunt = 0
                                        };
                                        objDetal.Add(sd);
                                        qty = qty - pdetail.First().CurrentQuantity;
                                        pdetail.First().CurrentQuantity = 0;
                                        purchaseDetailService.Update(pdetail.First());
                                    }
                                }
                            }
                        }
                        else // no data found
                        {
                            objDetal = new List<SaleDetail>();
                            break;
                        }
                        #endregion 
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return objDetal;
        }

        public JsonResult PurchaseDetailsXId(long id)
        {
            gHRMDBContext db = new gHRMDBContext();
            var obj = (from pd in db.PurchaseDetails
                       join i in db.Items on pd.ItemID equals i.Id
                       where pd.IsActive == true && pd.PurchaseID == id
                       select new
                       {
                           Id = pd.Id,
                           ItemID = pd.ItemID,
                           ItemCode = i.ItemCode,
                           ItemName = i.ItemName,
                           Quantity = pd.Quantity,
                           UnitPrice = pd.UnitPrice,
                       }).ToList();
            return Json(obj, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SaleDetailsXId(long id)
        {
            gHRMDBContext db = new gHRMDBContext();
            var obj = (from sd in db.SaleDetail
                       join i in db.Items on sd.ItemID equals i.Id
                       where sd.IsActive == true && sd.SaleID == id
                       select new
                       {
                           Id = sd.Id,
                           ItemID = sd.ItemID,
                           ItemCode = i.ItemCode,
                           ItemName = i.ItemName,
                           Quantity = sd.Quantity,
                           SalePrice = sd.SalePrice,
                       }).ToList();
            return Json(obj, JsonRequestBehavior.AllowGet);
        }

        public string InvoiceGenerate(string perfix)
        {
            return perfix + new gHRMDBContext().Database.SqlQuery<string>("[inv].[sp_GenerateLastVoucherNo] " + SessionHelper.LoginUserOfficeID + ",'" + perfix + "'," + DateTime.Now.Year + "").First().Replace("_", "");
        }
        public JsonResult InvoiceNoGenerate(string perfix)
        {
            return Json(InvoiceGenerate(perfix), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public async Task<string> GetDetailByPId()
        {
            string PId = Request.Form["Data"].ToString();
            var token = HttpContext.Request.Cookies.Get(CookieConstants.CURRENT_LOGGED_IN_ACCESSTOKEN);
            var acccessToken = token != null ? token.Value.ToString() : "";
            return await keyCloakService.GetPatientById(acccessToken, PId);
        }

        static DataSet ConvertJsonToDataSet(string jsonData)
        {
            DataSet dataSet = new DataSet();

            try
            {
                // Parse the JSON data into a JObject
                JObject json = JObject.Parse(jsonData);

                // Extract table name
                string tableName = json["pid"].ToString();

                // Create a DataTable
                DataTable dataTable = new DataTable(tableName);

                // Extract column names from the first row
                JArray columns = (JArray)json["Rows"][0];
                foreach (JProperty column in columns)
                {
                    // Assume all values are of type string for simplicity
                    dataTable.Columns.Add(column.Name, typeof(string));
                }

                // Add rows to the DataTable
                JArray rows = (JArray)json["Rows"];
                foreach (JArray row in rows)
                {
                    dataTable.Rows.Add(row.Select(r => r.ToString()).ToArray());
                }

                // Add the DataTable to the DataSet
                dataSet.Tables.Add(dataTable);
            }
            catch (Exception ex)
            {
               // Console.WriteLine($"Error converting JSON to DataSet: {ex.Message}");
            }

            return dataSet;
        }

        public async Task<string> PatientSearch(string Term, string SearchOption)
        {
            try
            {
                if (!string.IsNullOrEmpty(Term))
                {
                    var token = HttpContext.Request.Cookies.Get(CookieConstants.CURRENT_LOGGED_IN_ACCESSTOKEN);
                    var acccessToken = token != null ? token.Value.ToString() : "";
                    var healthCenterOfficeId = await keyCloakService.GetOfficeById(acccessToken, LoggedInOfficeID.Value);
                    string response = "";
                    if(SearchOption == "card")
                    {
                        response = await keyCloakService.AutocompletePatientList(acccessToken, healthCenterOfficeId.id, Term, SearchOption);
                        // Parse JSON using Newtonsoft.Json without a model
                        dynamic jsonResult = JObject.Parse(response);
                        int status = jsonResult.status;
                        var collection = jsonResult.collection;

                        List<pidList> pidLists = new List<pidList>();
                        string pid = "";
                        string fullName = "";
                        foreach (var item in collection)
                        {
                            pid = item.pid;

                            fullName = item.fullName;

                            pidLists.Add(new pidList { pid = pid, fullName = fullName });
                        }

                        response = await keyCloakService.GetPatientById(acccessToken, pid);

                        dynamic jsonResult2 = JObject.Parse(response);
                        int status2 = jsonResult2.status;
                        var members = jsonResult2.patient.registration.members;

                        foreach (var item2 in members)
                        {
                            //string pid22 = item2.cardRegistration.cardNumber;
                            string pid22 = item2.patient.pid;
                            string fullName22 = item2.patient.fullName;
                            //string ppp = item2.pid; 

                            pidLists.Add(new pidList { pid = pid22, fullName = fullName22 });
                     
                        }


                        string json = "{ \"status\":200,\"collection\":"+ JsonConvert.SerializeObject(pidLists, Formatting.Indented) + "}";
                        return json;

                    }
                    else
                    {
                        response = await keyCloakService.AutocompletePatientList(acccessToken, healthCenterOfficeId.id, Term, SearchOption);
                    }
                    return response;
                }
            }
            catch { }
            return JsonConvert.SerializeObject(new { status = 200, collection = new string[] { } });
        }
        #endregion Ajax Call

        #region    Report
        public ActionResult GetItemDetailReport(long Stock_In_Id)
        {

            try
            {
                string type = "view";
                var param = new { Stock_In_Id = Stock_In_Id };
                var mainDataSource = employeeSPService.GetDataWithParameter(param, "inv.rptStockDetails");
                var parameters = new Dictionary<string, object>();
                parameters.Add("CompanyName", SessionHelper.CompanyName);
                // parameters.Add("CompanyAddress", SessionHelper.CompanyAddress);
                var db = new gHRMDBContext();
                var HealthCenter = db.Offices.Where(z => z.OfficeId == SessionHelper.LoginUserOfficeID);
                var HealthCenterDetails = HealthCenter.Select(z => z.OfficeName).FirstOrDefault() + "," + HealthCenter.Select(k => k.OfficeAddress).FirstOrDefault();
                parameters.Add("CompanyAddress", HealthCenterDetails);
                string format = "Portrait";
                string reportDataSourceName = "StockDetailsDataSet";
                string reportTitle = "Employee Dropout By Reason Report";
                string reportPath = "~/Reports/RDLC/Inventory/StockDetails.rdlc";
                string reportViewMode = ReportViewModeConstants.Potrait;

                return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }

        public ActionResult GetStoreOutInvoiceReport_transfer(long id)
        {

            try
            {
                string type = "view";
                int Store_Id = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                var param = new { id = id, storeID = Store_Id };
                var mainDataSource = employeeSPService.GetDataWithParameter(param, "[inv].[RPT_StockOutsInvoice_transfer]");
                var parameters = new Dictionary<string, object>();
                parameters.Add("CompanyName", SessionHelper.CompanyName);

                var db = new gHRMDBContext();
                var HealthCenter = db.Offices.Where(z => z.OfficeId == LoggedInOfficeID.Value);
                var HealthCenterDetails = HealthCenter.Select(z => z.OfficeName).FirstOrDefault() + "," + HealthCenter.Select(k => k.OfficeAddress).FirstOrDefault();
                parameters.Add("CompanyAddress", HealthCenterDetails);
                // parameters.Add("CompanyAddress", SessionHelper.CompanyAddress);
                string format = "Portrait";
                string reportDataSourceName = "StockDetailsDataSet";
                string reportTitle = "Stock out Invoice Report";
                string reportPath = "~/Reports/RDLC/Inventory/StockOutInvoice_transfer.rdlc";
                string reportViewMode = ReportViewModeConstants.Potrait;
                string reportPageType = ReportPageTypeConstants.A5;

                return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode, reportPageType);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }
        public ActionResult GetStoreOutInvoiceReport(long id)
        {

            try
            {
                string type = "view";
                int Store_Id = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                var param = new { id = id, storeID = Store_Id };
                var mainDataSource = employeeSPService.GetDataWithParameter(param, "[inv].[RPT_StockOutsInvoice]");
                var parameters = new Dictionary<string, object>();
                parameters.Add("CompanyName", SessionHelper.CompanyName);

                var db = new gHRMDBContext();
                var HealthCenter = db.Offices.Where(z => z.OfficeId == LoggedInOfficeID.Value);
                var HealthCenterDetails = HealthCenter.Select(z => z.OfficeName).FirstOrDefault() + ","+ HealthCenter.Select(k=>k.OfficeAddress).FirstOrDefault();
                parameters.Add("CompanyAddress", HealthCenterDetails);
               // parameters.Add("CompanyAddress", SessionHelper.CompanyAddress);
                string format = "Portrait";
                string reportDataSourceName = "StockDetailsDataSet";
                string reportTitle = "Stock out Invoice Report";
                string reportPath = "~/Reports/RDLC/Inventory/StockOutInvoice.rdlc";
                string reportViewMode = ReportViewModeConstants.Potrait;
                string reportPageType = ReportPageTypeConstants.A5;

                return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode, reportPageType);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }

        public ActionResult GetStoreOutInvoiceReport_admin2(long id)
        {

            try
            {
                string type = "view";
                int Store_Id = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                var param = new { id = id, storeID = Store_Id };
                var mainDataSource = employeeSPService.GetDataWithParameter(param, "[inv].[RPT_StockOutsInvoice]");

                var viewInfoList = mainDataSource.Tables[0].AsEnumerable().Select((p, sl) => new StoreOutInvoiceReportViewModel()
                {
                    Adjustment_Amount = p.Field<decimal?>("Adjustment_Amount"),
                    Balance = p.Field<decimal?>("Balance"),
                    Dues_Amount = p.Field<decimal?>("Dues_Amount"),
                    Less_Amount = p.Field<decimal?>("Less_Amount"),
                    Paid_Amount = p.Field<decimal?>("Paid_Amount"),
                    Payable_Amount = p.Field<decimal?>("Payable_Amount"),
                    Return_Amount = p.Field<decimal?>("Return_Amount"),
                    Sub_Total = p.Field<decimal?>("Sub_Total"),
                    Subtotal_Discount = p.Field<decimal?>("Subtotal_Discount"),
                    Discount = p.Field<decimal?>("Discount"),
                    Sale_Price = p.Field<decimal?>("Sale_Price"),

                    ///ItemID = p.Field<int?>("ItemID"),
                    Age = p.Field<int?>("Age"),
                    Quantity = p.Field<int?>("Quantity"),

                    //Stock_Out_Id = p.Field<long?>("Stock_Out_Id"),

                    Invoice_Number = p.Field<string>("Invoice_Number"),
                    CustomerName = p.Field<string>("CustomerName"),
                    Contact_Number = p.Field<string>("Contact_Number"),
                    ItemName = p.Field<string>("ItemName"),
                    ItemCode = p.Field<string>("ItemCode"),
                    CardNumber = p.Field<string>("CardNumber"),
                    Gender = p.Field<string>("Gender"),
                    PID = p.Field<string>("PID"),

                    CreateDate = (DateTime)p.Field<DateTime?>("CreateDate"),
                    Store_Out_Date = p.Field<DateTime?>("Store_Out_Date")

                }).ToList();




                var parameters = new Dictionary<string, object>();
                parameters.Add("CompanyName", SessionHelper.CompanyName);

                var db = new gHRMDBContext();
                var HealthCenter = db.Offices.Where(z => z.OfficeId == LoggedInOfficeID.Value);
                var HealthCenterDetails = HealthCenter.Select(z => z.OfficeName).FirstOrDefault() + "," + HealthCenter.Select(k => k.OfficeAddress).FirstOrDefault();
                parameters.Add("CompanyAddress", HealthCenterDetails);
                // parameters.Add("CompanyAddress", SessionHelper.CompanyAddress);
                //string format = "Portrait";
                //string reportDataSourceName = "StockDetailsDataSet";
                //string reportTitle = "Stock out Invoice Report";
                //string reportPath = "~/Reports/RDLC/Inventory/StockOutInvoice.rdlc";
                //string reportViewMode = ReportViewModeConstants.Potrait;
                //string reportPageType = ReportPageTypeConstants.A5;

                //return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode, reportPageType);

                return View(viewInfoList);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }

        public ActionResult GetStoreOutInvoiceReport_admin(long id)
        {

            try
            {
                string type = "view";
                int Store_Id = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
                var param = new { id = id, storeID = Store_Id };
                var mainDataSource = employeeSPService.GetDataWithParameter(param, "[inv].[RPT_StockOutsInvoice]");

                var viewInfoList = mainDataSource.Tables[0].AsEnumerable().Select((p, sl) => new StoreOutInvoiceReportViewModel()
                {
                    Adjustment_Amount = p.Field<decimal?>("Adjustment_Amount"),
                    Balance = p.Field<decimal?>("Balance"),
                    Dues_Amount = p.Field<decimal?>("Dues_Amount"),
                    Less_Amount = p.Field<decimal?>("Less_Amount"),
                    Paid_Amount = p.Field<decimal?>("Paid_Amount"),
                    Payable_Amount = p.Field<decimal?>("Payable_Amount"),
                    Return_Amount = p.Field<decimal?>("Return_Amount"),
                    Sub_Total = p.Field<decimal?>("Sub_Total"),
                    Subtotal_Discount = p.Field<decimal?>("Subtotal_Discount"),
                    Discount = p.Field<decimal?>("Discount"),
                    Sale_Price = p.Field<decimal?>("Sale_Price"),

                    ///ItemID = p.Field<int?>("ItemID"),
                    Age = p.Field<int?>("Age"),
                    Quantity = p.Field<int?>("Quantity"),

                    //Stock_Out_Id = p.Field<long?>("Stock_Out_Id"),

                    Invoice_Number = p.Field<string>("Invoice_Number"),
                    CustomerName = p.Field<string>("CustomerName"),
                    Contact_Number = p.Field<string>("Contact_Number"),
                    ItemName = p.Field<string>("ItemName"),
                    ItemCode = p.Field<string>("ItemCode"),
                    CardNumber = p.Field<string>("CardNumber"),
                    Gender = p.Field<string>("Gender"),
                    PID = p.Field<string>("PID"),

                    CreateDate = (DateTime)p.Field<DateTime?>("CreateDate"),
                    Store_Out_Date = p.Field<DateTime?>("Store_Out_Date")

                }).ToList();




                var parameters = new Dictionary<string, object>();
                parameters.Add("CompanyName", SessionHelper.CompanyName);

                var db = new gHRMDBContext();
                var HealthCenter = db.Offices.Where(z => z.OfficeId == LoggedInOfficeID.Value);
                var HealthCenterDetails = HealthCenter.Select(z => z.OfficeName).FirstOrDefault() + "," + HealthCenter.Select(k => k.OfficeAddress).FirstOrDefault();
                parameters.Add("CompanyAddress", HealthCenterDetails);
                // parameters.Add("CompanyAddress", SessionHelper.CompanyAddress);
                //string format = "Portrait";
                //string reportDataSourceName = "StockDetailsDataSet";
                //string reportTitle = "Stock out Invoice Report";
                //string reportPath = "~/Reports/RDLC/Inventory/StockOutInvoice.rdlc";
                //string reportViewMode = ReportViewModeConstants.Potrait;
                //string reportPageType = ReportPageTypeConstants.A5;

                //return Report(mainDataSource.Tables[0], reportDataSourceName, parameters, reportTitle, reportPath, format, type = "view", reportViewMode, reportPageType);


                Dictionary<string, object> StockOutInfo = stockOutsService.GetStockOutInfo_admin(id);
                foreach (KeyValuePair<string, object> InfoItem in StockOutInfo) ViewData[InfoItem.Key] = InfoItem.Value;
                ViewData["id"] = id;
                return View(viewInfoList);
            }
            catch (Exception ex)
            {
                return RedirectToAction("CommonReportGenerationError");
            }
        }




        #endregion Report

        #region Post Data in Account module
        [HttpGet]
        public async Task<ActionResult> VoucherPostInAccount()
        {
            string token = "";
            Inv_Acc_RequestViewModel model = new Inv_Acc_RequestViewModel();

            try
            {
                HttpCookie cookie = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"];

                if (Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"] != null)
                    token = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"].Value;
                string responseResult;

                var hostURI = $"{AuthServerConstants.SYNC_ACC_API_PATH.ToAppSettingValue()}/auto-vouchers/by-module/INVENTORY";

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                request.Method = "GET";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = $"Bearer {token}";

                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    Stream dataStream = httpWebResponse.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    responseResult = await reader.ReadToEndAsync();
                    reader.Close();
                    dataStream.Close();
                }
                var apiObj = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<GetAutoVoucherViewModel>(responseResult);
                var ddl = new List<SelectListItem>();
                ddl.Add(new SelectListItem { Text = "Select Mode", Value = "" });
                foreach (var b in apiObj.collection)
                    ddl.Add(new SelectListItem { Text = b.name, Value = b.alias });
                model.ModeLst = ddl;
            }
            catch (Exception ex)
            {
                model.ModeLst = new List<SelectListItem>();
                RedirectToAction("Login", "Account");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> PostVoucherInAccount(string SendMode, string Description, decimal? ModeAmount, string SendDate)
        {
            try
            {
                if (!string.IsNullOrEmpty(SendMode) && ModeAmount > 0 && !string.IsNullOrEmpty(SendDate))
                {
                    DateTime dt = DateTime.Parse((string.IsNullOrEmpty(SendDate) ? DateTime.Now.ToShortDateString() : SendDate));
                    SendDate = dt.Year.ToString() + "-" + dt.Month.ToString() + "-" + dt.Day.ToString() + "T00:00:00";
                    string vNo = "S" + new gHRMDBContext().Database.SqlQuery<string>("[inv].[sp_GenerateLastVoucherNo] " + SessionHelper.LoginUserOfficeID + ",'INV'," + dt.Year + "").First();
                    SendVoucher obj = new SendVoucher()
                    {
                        alias = SendMode,
                        note = Description,
                        //officeId = (long)SessionHelper.LoginUserOfficeID,
                        totalAmount = (ModeAmount ?? 0),
                        voucherDate = SendDate,
                        voucherNo = vNo,
                        realm = CommonHelper.AppProfile()

                    };



                    string token = "";
                    HttpCookie cookie = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"];

                    if (Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"] != null)
                        token = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"].Value;

                    var healthCenterOfficeId = await keyCloakService.GetOfficeById(token, (int)SessionHelper.LoginUserOfficeID);
                    obj.officeId = healthCenterOfficeId.id;
                    obj.officeTypeId = (healthCenterOfficeId.officeTypeId ?? 6);
                    var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(obj);
                    string responseResult;
                    var hostURI = $"{AuthServerConstants.SYNC_ACC_API_PATH.ToAppSettingValue()}/vouchers/auto";

                    HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                    request.Method = "POST";
                    request.ContentType = "application/json";
                    request.Headers["Authorization"] = $"Bearer {token}";
                    using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                    {
                        await streamWriter.WriteAsync(json);
                        streamWriter.Flush();
                        streamWriter.Close();
                    }

                    using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                    {
                        Stream dataStream = httpWebResponse.GetResponseStream();
                        StreamReader reader = new StreamReader(dataStream);
                        responseResult = await reader.ReadToEndAsync();
                        reader.Close();
                        dataStream.Close();
                    }
                    var apiObj = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<PostAutoVoucherViewModel>(responseResult);
                    if (apiObj.status == "200")
                    {
                        var outLst = stockOutsService.GetMany(x => x.IsPosted == false && x.Store_Id == SessionHelper.LoginUserOfficeID && DbFunctions.TruncateTime(x.Store_Out_Date) == DbFunctions.TruncateTime(dt));
                        foreach (var o in outLst)
                        {
                            o.IsPosted = true;
                            o.VoucherNo = obj.voucherNo;
                            o.UpdateDate = DateTime.Now;
                            o.UpdateUser = (int)LoggedInEmployeeId;
                            stockOutsService.Update(o);
                        }
                        return GetSuccessMessageResult();
                    }
                    else return GetErrorMessageResult("Voucher Generate is failed");
                }
                else return GetErrorMessageResult("Data is missing");
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex);
            }
            return Json(0, JsonRequestBehavior.AllowGet);
        }

        #endregion Post Data in Account module

        private bool IsCustomerValid(StockOutCustomerViewModel mCustomer, out string CVMessage)
        {
            CVMessage = "";
            string Title = mCustomer.IsPatient ? "Patient" : "Customer";
            if (!mCustomer.IsPatient && mCustomer.CustomerId > 0) return true;
            if (!mCustomer.IsPatient && null == mCustomer.Name) return true;

            if (mCustomer.IsPatient && (null == mCustomer.PID || "" == mCustomer.PID.Trim()))
            {
                CVMessage = Title + " PID is required";
                return false;
            }
            if (null == mCustomer.Name || "" == mCustomer.Name.Trim())
            {
                CVMessage = Title + " Name is required";
                return false;
            }
            if (!mCustomer.IsPatient && 0 == mCustomer.CustomerId)
            {
                Customer DupCustomer = customerService.Get(x => x.PID == null && x.Name.Trim() == mCustomer.Name.Trim() && x.Contact_Number.Trim() == mCustomer.MobileNo.Trim());
                if (null != DupCustomer && DupCustomer.Id > 0)
                {
                    CVMessage = "Duplicate Customer found with this Name and Contact No";
                    return false;
                }
            }
            return true;
        }

        private bool IsCustomerValid_transfer(StockOutCustomerViewModel mCustomer, out string CVMessage)
        {
            CVMessage = "";
            string Title = mCustomer.IsPatient ? "Patient" : "Customer";
            if (!mCustomer.IsPatient && mCustomer.CustomerId > 0) return true;
            if (!mCustomer.IsPatient && null == mCustomer.Name) return true;

            if (mCustomer.IsPatient && (null == mCustomer.PID || "" == mCustomer.PID.Trim()))
            {
                // CVMessage = Title + " PID is required";
                return true;
            }
            if (null == mCustomer.Name || "" == mCustomer.Name.Trim())
            {
                CVMessage = Title + " Name is required";
                return false;
            }
            if (!mCustomer.IsPatient && 0 == mCustomer.CustomerId)
            {
                Customer DupCustomer = customerService.Get(x => x.PID == null && x.Name.Trim() == mCustomer.Name.Trim() && x.Contact_Number.Trim() == mCustomer.MobileNo.Trim());
                if (null != DupCustomer && DupCustomer.Id > 0)
                {
                    CVMessage = "Duplicate Customer found with this Name and Contact No";
                    return false;
                }
            }
            return true;
        }


        private long SaveCustomer(StockOutCustomerViewModel Cus)
        {
            if (!Cus.IsPatient && Cus.CustomerId > 0) return Cus.CustomerId;
            if (!Cus.IsPatient && null == Cus.Name) return 0;

            if (Cus.IsPatient)
            {
                Customer eCustomer = customerService.Get(x => x.PID == Cus.PID);
                if (null != eCustomer && eCustomer.Id > 0) return eCustomer.Id;
            }
            Customer _Customer = new Customer
            {
                Name = Cus.Name,
                Contact_Number = Cus.MobileNo
            };
            if (Cus.IsPatient) _Customer.PID = Cus.PID;
            if (null != Cus.Address && "" != Cus.Address.Trim()) _Customer.Contact_Address = Cus.Address;
            if (null != Cus.Email && "" != Cus.Email.Trim()) _Customer.Contact_Email = Cus.Email;
            customerService.Create(_Customer);
            customerService.Save();
            return _Customer.Id;
        }

        private long get_healthcenter_id(StockOutCustomerViewModel Cus)
        {
            return Cus.CustomerId;
        }


        [HttpPost]
        public string GetStockOutDetailList(long Id)
        {
            try
            {
                var DataList = stockOutsService.GetStockOutDetailList(Id);
                return JsonConvert.SerializeObject(new { success = true, data = DataList });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public string GetStockQuantity(int ItemId)
        {
            int StoreId = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
            try
            {
                int StockQuantity = itemStoreSummaryService.GetStockQuantity(StoreId, ItemId);
                using (gHRMDBContext DB = new gHRMDBContext())
                {
                    var DataList = (from SI in DB.Stock_Ins
                             join SID in DB.Stock_In_Details on SI.Id equals SID.Stock_In_Id
                             where SID.Store_Id == StoreId && SID.ItemID == ItemId && SID.Current_Quantity > 0
                             orderby SI.Receive_Date
                             select new
                             {
                                 SIId = SI.Id,
                                 RNo = SI.Receive_Number,
                                 Date = SI.Receive_Date,
                                 Qty = SID.Current_Quantity,
                                 Price = SID.Sale_Price
                             }).Take(20).ToList();
                    var PurchaseList = DataList.Select(x => new {
                        x.SIId,
                        x.RNo,
                        Date = null == x.Date ? "" : x.Date.Value.ToString("dd-MMM-yyyy"),
                        x.Qty,
                        x.Price
                    });
                    return JsonConvert.SerializeObject(new {
                        success = true,
                        stockQty = StockQuantity,
                        purchaseList = PurchaseList
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new BaseAPIResponseViewModel { message = ex.Message });
            }
        }

        [HttpGet]
        public string GetStockQuantity2(int ItemId)
        {
            int StoreId = storeService.GetOfficeStoreId(LoggedInOfficeID.Value);
            try
            {
                int StockQuantity = itemStoreSummaryService.GetStockQuantity2(StoreId, ItemId);
                using (gHRMDBContext DB = new gHRMDBContext())
                {
                    var DataList = (from SI in DB.Stock_Ins
                                    join SID in DB.Stock_In_Details on SI.Id equals SID.Stock_In_Id
                                    where SID.Store_Id == StoreId && SID.ItemID == ItemId && SID.Current_Quantity > 0
                                    orderby SI.Receive_Date
                                    select new
                                    {
                                        SIId = SI.Id,
                                        RNo = SI.Receive_Number,
                                        Date = SI.Receive_Date,
                                        Qty = SID.Current_Quantity,
                                        Price = SID.Sale_Price
                                    }).Take(20).ToList();
                    var PurchaseList = DataList.Select(x => new {
                        x.SIId,
                        x.RNo,
                        Date = null == x.Date ? "" : x.Date.Value.ToString("dd-MMM-yyyy"),
                        x.Qty,
                        x.Price
                    });
                    return JsonConvert.SerializeObject(new
                    {
                        success = true,
                        stockQty = StockQuantity,
                        purchaseList = PurchaseList
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new BaseAPIResponseViewModel { message = ex.Message });
            }
        }
    }

    public class Invoice
    {
        public string id { get; set; }
        public string Invoice_Number { get; set; }
        public decimal Paid_Amount { get; set; }
        public decimal Payable_Amount { get; set; }
        public decimal Dues_Amount { get; set; }
        public decimal Return_Amount { get; set; }
        public decimal Less_Amount { get; set; }
        public decimal Adjustment_Amount { get; set; }
        public decimal Balance { get; set; }
        public decimal Subtotal_Discount { get; set; }
        public decimal Sub_Total { get; set; }
    }

}