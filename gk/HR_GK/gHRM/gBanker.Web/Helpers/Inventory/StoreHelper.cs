using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Inventory;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.Helpers
{
    public class StoreHelper
    {
        public IStock_InsService stock_InService;
        public IStock_In_DetailsService stock_In_DetailsService;
        public IItemStoreSummaryService itemStoreSummaryService;
        public IStockOutsService stockOutsService;
        public IStock_Out_DetailsService stockOutDetailsService;
        public ISalesReturnService salesReturnService;
        public bool IsPaidAmountRequired = true, IsExpireDateRequired = true;
        public readonly IEmployeeSPService employeeSPService;
        public IOfficeService officeService;
        public IStoreService storeService;
        public IStock_TransferService stock_TransferService;
        public IStock_Transfer_DetailsService stock_Transfer_DetailsService;
        public bool StoreIn(Stock_Ins _Stock_In, List<Stock_In_Details> SDetailList, out string Message)
        {
            Message = "";
            if (!stock_InService.IsStockInValid(_Stock_In, SDetailList, IsExpireDateRequired, out Message)) return false;
            _Stock_In.Purchase_Order_Id = 1;
            _Stock_In.IsActive = true;
            _Stock_In.CreateDate = DateTime.Now;
            stock_InService.Create(_Stock_In);

            foreach (var SDetail in SDetailList)
            {
                SDetail.Stock_In_Id = _Stock_In.Id;
                SDetail.Store_Desk_Id = 0;
                SDetail.Out_Quantity = 0;
                SDetail.Current_Quantity = SDetail.Stock_Quantity;
                SDetail.Buy_Discunt = 0;
                SDetail.Buy_Price = SDetail.Regular_Price;  // Buy_Price = Regular_Price
                SDetail.Total_Price = SDetail.Regular_Price * SDetail.Stock_Quantity;
                SDetail.Carrying_Cost_Per_Unit = 0;
                SDetail.IsActive = true;
                stock_In_DetailsService.Create(SDetail);

                // insert & update ItemStoreSummary
                var summaryEntity = new ItemStoreSummary();
                var ItemID = SDetail.ItemID;
                var StoreId = SDetail.Store_Id;
                var Current_Quantity = SDetail.Current_Quantity;

                var checkItemExists = itemStoreSummaryService.GetMany(p => p.ItemID == ItemID && p.Store_Id == StoreId).FirstOrDefault();
                if (checkItemExists != null)
                {
                    checkItemExists.Stock_Quantity = checkItemExists.Stock_Quantity + (int)Current_Quantity;
                    itemStoreSummaryService.Update(checkItemExists);
                }
                else
                {
                    summaryEntity.ItemID = ItemID;
                    summaryEntity.Store_Id = (int)StoreId;
                    summaryEntity.Stock_Quantity = (int)Current_Quantity;
                    summaryEntity.IsActive = true;
                    itemStoreSummaryService.Create(summaryEntity);
                }
            }
            return true;
        }


        public bool StoreOut_transfer(Stock_Outs _Stock_Out, List<Stock_Out_Details> SDetailList, out string Message)
        {
            Message = "";
            if (string.IsNullOrEmpty(_Stock_Out.Invoice_Number)) _Stock_Out.Invoice_Number = stockOutsService.AutoGenerateInvoiceNo_transfer(SessionHelper.LoginUserOfficeID ?? 0);
            if (!stockOutsService.IsStockOutValid_transfer(_Stock_Out, SDetailList, IsPaidAmountRequired, out Message)) return false;

            double Sub_Total = null == SDetailList ? 0 : SDetailList.Sum(x => Math.Round(
                    Convert.ToDouble(x.Quantity * x.Sale_Price) -
                    Math.Round(Convert.ToDouble((x.Quantity * x.Sale_Price * x.Discount) / 100), 2, MidpointRounding.AwayFromZero)
                , 2, MidpointRounding.AwayFromZero));
            double Payable_Amount = Sub_Total - ((Sub_Total * Convert.ToDouble(_Stock_Out.Subtotal_Discount)) / 100);
            Payable_Amount = Math.Round(Payable_Amount, 0, MidpointRounding.AwayFromZero);
                       
            _Stock_Out.CreateDate = DateTime.Now;
            _Stock_Out.Sub_Total = Convert.ToDecimal(Sub_Total);
            _Stock_Out.Less_Amount = 0;
            _Stock_Out.Payable_Amount = Convert.ToDecimal(Payable_Amount);
            _Stock_Out.Adjustment_Amount = 0;
            _Stock_Out.Return_Amount = _Stock_Out.Paid_Amount - _Stock_Out.Payable_Amount;
            _Stock_Out.Return_Amount = _Stock_Out.Return_Amount < 0 ? 0 : _Stock_Out.Return_Amount;
            _Stock_Out.Dues_Amount = _Stock_Out.Payable_Amount - _Stock_Out.Paid_Amount;
            _Stock_Out.Dues_Amount = _Stock_Out.Dues_Amount < 0 ? 0 : _Stock_Out.Dues_Amount;
            _Stock_Out.Balance = 0;

            _Stock_Out.Entry_Type = "TR";
            _Stock_Out.Submit_Type = "saved-tr";
            _Stock_Out.status = 1;
            _Stock_Out.Payment_Status = "draft-tr";
            _Stock_Out.Payment_Type = "Cash-tr";

            stockOutsService.Create(_Stock_Out);
            //stock ins to store 
            
            var db = new gHRMDBContext();

            var officename = db.Offices.Where(z => z.OfficeId == SessionHelper.LoginUserOfficeID).Select(k => k.OfficeName).FirstOrDefault();

            Stock_Ins obj_stock_ins_to = new Stock_Ins();
            obj_stock_ins_to.Receive_Number = _Stock_Out.Invoice_Number;
            obj_stock_ins_to.Receive_Reference = "Receive from " + officename.ToString();
            obj_stock_ins_to.Receive_Reference_Date = Convert.ToDateTime(_Stock_Out.Store_Out_Date).Date;
            obj_stock_ins_to.CreateDate = Convert.ToDateTime(_Stock_Out.CreateDate).Date;
            obj_stock_ins_to.CreateUser = _Stock_Out.CreateUser;
            obj_stock_ins_to.Receive_Date = Convert.ToDateTime(_Stock_Out.Store_Out_Date).Date;
            obj_stock_ins_to.Purchase_Order_Id = 2;
            obj_stock_ins_to.IsActive = true;
            db.Stock_Ins.Add(obj_stock_ins_to);
            db.SaveChanges();

            // stock transfer to track

            Stock_Transfer obj_stock_Transfer = new Stock_Transfer();
            obj_stock_Transfer.IsActive = true;
            obj_stock_Transfer.Stock_Ins_Id = obj_stock_ins_to.Id;
            obj_stock_Transfer.Stock_Out_Id = _Stock_Out.Id;
            obj_stock_Transfer.Invoice_Number = _Stock_Out.Invoice_Number;
            obj_stock_Transfer.CreateUser = _Stock_Out.CreateUser;
            obj_stock_Transfer.CreateDate = _Stock_Out.CreateDate;
            obj_stock_Transfer.From_OfficeId = SessionHelper.LoginUserOfficeID;
            obj_stock_Transfer.To_OfficeId = (int?)_Stock_Out.Customer_Id;
            obj_stock_Transfer.From_Store_Id = (int?)_Stock_Out.Store_Id;


            int OfficeId = Convert.ToInt32(_Stock_Out.Customer_Id);     
            var to_store_id = db.Stores.Where(x => x.OfficeId == OfficeId && x.Type == "office" && x.TypeId == OfficeId).Select(x => x.StoreId).FirstOrDefault();

            obj_stock_Transfer.To_Store_id = to_store_id;
            db.Stock_Transfers.Add(obj_stock_Transfer);
            db.SaveChanges();
                  


            foreach (var Item in SDetailList)
            {
                var itemSummObj = itemStoreSummaryService.GetMany(x => x.ItemID == Item.ItemID && x.Store_Id == _Stock_Out.Store_Id && x.Stock_Quantity >= Item.Quantity).FirstOrDefault();

                itemSummObj.Stock_Quantity -= Item.Quantity;
                itemStoreSummaryService.Update(itemSummObj);
                List<Stock_In_Details> stockInDetails;
                // Store in Details
                if (null == Item.StockInId)
                {
                    stockInDetails = stock_In_DetailsService.GetMany(x => x.ItemID == Item.ItemID && x.Store_Id == _Stock_Out.Store_Id && x.Current_Quantity > 0).ToList();
                }
                else
                {
                    stockInDetails = stock_In_DetailsService.GetMany(x => x.Stock_In_Id == Item.StockInId && x.ItemID == Item.ItemID && x.Store_Id == _Stock_Out.Store_Id).ToList();
                }
                int qty = Item.Quantity;
                Item.Stock_Out_Id = _Stock_Out.Id;
                foreach (var sid in stockInDetails)
                {
                    Stock_Out_Details SODetail = GetCopiedSODetail(Item);
                    SODetail.StockInId = sid.Stock_In_Id;

                    if (sid.Current_Quantity >= qty)
                    {
                        sid.Current_Quantity = sid.Current_Quantity - qty;
                        sid.Out_Quantity += qty;
                        SODetail.Quantity = qty;
                        qty = 0;
                        stock_In_DetailsService.Update(sid);
                        if (SODetail.Quantity > 0) stockOutDetailsService.Create(SODetail);
                        break;
                    }
                    else
                    {
                        SODetail.Quantity = (sid.Current_Quantity ?? 0);
                        qty = qty - (sid.Current_Quantity ?? 0);
                        sid.Out_Quantity += sid.Current_Quantity;
                        sid.Current_Quantity = 0;
                        stock_In_DetailsService.Update(sid);
                        if (SODetail.Quantity > 0) stockOutDetailsService.Create(SODetail);
                        continue;                           
                    }

    

                }
            }

            // for stock transfer 
            foreach (var Item in SDetailList)
            {
                Stock_In_Details stock_In_Details = new Stock_In_Details();
                stock_In_Details.Stock_In_Id = obj_stock_ins_to.Id;
                stock_In_Details.Store_Desk_Id = 99;
                stock_In_Details.Store_Id = to_store_id;
                stock_In_Details.Out_Quantity = 0;
                stock_In_Details.Current_Quantity = 0 ;
                stock_In_Details.Stock_Quantity = Item.Quantity;
                stock_In_Details.Buy_Discunt = 0;
                stock_In_Details.Buy_Price = Item.Sale_Price;
                stock_In_Details.Total_Price = Item.Sale_Price * Item.Quantity;
                stock_In_Details.Carrying_Cost_Per_Unit = 0;
                stock_In_Details.IsActive = true;
                stock_In_Details.ItemID = Item.ItemID;
                db.Stock_In_Details.Add(stock_In_Details);
                db.SaveChanges();


                // insert & update ItemStoreSummary
                var summaryEntity = new ItemStoreSummary();
                var ItemID = Item.ItemID;
                var StoreId = to_store_id;
                var Current_Quantity = Item.Quantity;

                var checkItemExists = itemStoreSummaryService.GetMany(p => p.ItemID == ItemID && p.Store_Id == StoreId).FirstOrDefault();
                if (checkItemExists != null)
                {
                    checkItemExists.Stock_Quantity = checkItemExists.Stock_Quantity + (int)Current_Quantity;
                    itemStoreSummaryService.Update(checkItemExists);
                }
                else
                {
                    summaryEntity.ItemID = ItemID;
                    summaryEntity.Store_Id = (int)StoreId;
                    summaryEntity.Stock_Quantity = (int)Current_Quantity;
                    summaryEntity.IsActive = true;
                    itemStoreSummaryService.Create(summaryEntity);
                }

                Stock_Transfer_Details stock_Transfer_Details = new Stock_Transfer_Details();
                stock_Transfer_Details.Stock_Ins_Details_Id = stock_In_Details.Id;
                stock_Transfer_Details.Stock_Transfer_Id = obj_stock_Transfer.Id;
                stock_Transfer_Details.From_Store_Id = (int?)_Stock_Out.Store_Id;
                stock_Transfer_Details.CreateUser = _Stock_Out.CreateUser;
                stock_Transfer_Details.CreateDate = _Stock_Out.CreateDate;
                stock_Transfer_Details.From_OfficeId = SessionHelper.LoginUserOfficeID;
                stock_Transfer_Details.To_OfficeId = (int?)_Stock_Out.Customer_Id;
                stock_Transfer_Details.From_Store_Id = (int?)_Stock_Out.Store_Id;
                stock_Transfer_Details.To_Store_id = to_store_id;
                stock_Transfer_Details.ItemID = Item.ItemID;
                stock_Transfer_Details.IsActive = true;
                db.Stock_Transfer_Detailss.Add(stock_Transfer_Details);
                db.SaveChanges();

            }

            return true;
        }

        public bool StoreOut(Stock_Outs _Stock_Out, List<Stock_Out_Details> SDetailList, out string Message)
        {
            Message = "";
            if (string.IsNullOrEmpty(_Stock_Out.Invoice_Number)) _Stock_Out.Invoice_Number = stockOutsService.AutoGenerateInvoiceNo(SessionHelper.LoginUserOfficeID ?? 0);
            if (!stockOutsService.IsStockOutValid(_Stock_Out, SDetailList, IsPaidAmountRequired, out Message)) return false;

            double Sub_Total = null == SDetailList ? 0 : SDetailList.Sum(x => Math.Round(
                    Convert.ToDouble(x.Quantity * x.Sale_Price) -
                    Math.Round(Convert.ToDouble((x.Quantity * x.Sale_Price * x.Discount) / 100), 2, MidpointRounding.AwayFromZero)
                , 2, MidpointRounding.AwayFromZero));
            double Payable_Amount = Sub_Total - ((Sub_Total * Convert.ToDouble(_Stock_Out.Subtotal_Discount)) / 100);
            Payable_Amount = Math.Round(Payable_Amount, 0, MidpointRounding.AwayFromZero);

            _Stock_Out.CreateDate = DateTime.Now;
            _Stock_Out.Sub_Total = Convert.ToDecimal(Sub_Total);
            _Stock_Out.Less_Amount = 0;
            _Stock_Out.Payable_Amount = Convert.ToDecimal(Payable_Amount);
            _Stock_Out.Adjustment_Amount = 0;
            _Stock_Out.Return_Amount = _Stock_Out.Paid_Amount - _Stock_Out.Payable_Amount;
            _Stock_Out.Return_Amount = _Stock_Out.Return_Amount < 0 ? 0 : _Stock_Out.Return_Amount;
            _Stock_Out.Dues_Amount = _Stock_Out.Payable_Amount - _Stock_Out.Paid_Amount;
            _Stock_Out.Dues_Amount = _Stock_Out.Dues_Amount < 0 ? 0 : _Stock_Out.Dues_Amount;
            _Stock_Out.Balance = 0;

            if (string.IsNullOrEmpty(_Stock_Out.Entry_Type)) _Stock_Out.Entry_Type = "on";
            if (string.IsNullOrEmpty(_Stock_Out.Submit_Type)) _Stock_Out.Submit_Type = "saved";
            if (null == _Stock_Out.status) _Stock_Out.status = 1;
            if (string.IsNullOrEmpty(_Stock_Out.Payment_Status)) _Stock_Out.Payment_Status = "draft";
            if (string.IsNullOrEmpty(_Stock_Out.Payment_Type)) _Stock_Out.Payment_Type = "Cash";

            stockOutsService.Create(_Stock_Out);

            foreach (var Item in SDetailList)
            {
                var itemSummObj = itemStoreSummaryService.GetMany(x => x.ItemID == Item.ItemID && x.Store_Id == _Stock_Out.Store_Id && x.Stock_Quantity >= Item.Quantity).FirstOrDefault();

                itemSummObj.Stock_Quantity -= Item.Quantity;
                itemStoreSummaryService.Update(itemSummObj);
                List<Stock_In_Details> stockInDetails;
                // Store in Details
                if (null == Item.StockInId)
                {
                    stockInDetails = stock_In_DetailsService.GetMany(x => x.ItemID == Item.ItemID && x.Store_Id == _Stock_Out.Store_Id && x.Current_Quantity > 0).ToList();
                }
                else
                {
                    stockInDetails = stock_In_DetailsService.GetMany(x => x.Stock_In_Id == Item.StockInId && x.ItemID == Item.ItemID && x.Store_Id == _Stock_Out.Store_Id).ToList();
                }
                int qty = Item.Quantity;
                Item.Stock_Out_Id = _Stock_Out.Id;
                foreach (var sid in stockInDetails)
                {
                    Stock_Out_Details SODetail = GetCopiedSODetail(Item);
                    SODetail.StockInId = sid.Stock_In_Id;

                    if (sid.Current_Quantity >= qty)
                    {
                        sid.Current_Quantity = sid.Current_Quantity - qty;
                        sid.Out_Quantity += qty;
                        SODetail.Quantity = qty;
                        qty = 0;
                        stock_In_DetailsService.Update(sid);
                        if (SODetail.Quantity > 0) stockOutDetailsService.Create(SODetail);
                        break;
                    }
                    else
                    {
                        SODetail.Quantity = (sid.Current_Quantity ?? 0);
                        qty = qty - (sid.Current_Quantity ?? 0);
                        sid.Out_Quantity += sid.Current_Quantity;
                        sid.Current_Quantity = 0;
                        stock_In_DetailsService.Update(sid);
                        if (SODetail.Quantity > 0) stockOutDetailsService.Create(SODetail);
                        continue;
                    }
                }
            }
            return true;
        }

        public bool ReturnSales(SalesReturn SReturn, List<SalesReturnDetail> SRDetailList, List<Stock_Out_Details> ExchangeList, out string Message)
        {
            Message = "";
            Stock_Ins _Stock_In;
            Stock_Outs _Exchange = new Stock_Outs();
            List<Stock_In_Details> SDetailList;
            if (!salesReturnService.IsSalesReturnValid(SReturn, out Message)) return false;
            SReturn.SalesReturnNo = SReturn.SalesReturnNo.Trim();

            StoreInOnSalesReturn(SReturn, SRDetailList, out _Stock_In, out SDetailList);
            if (!StoreIn(_Stock_In, SDetailList, out Message)) return false;
            if (ExchangeList.Count() > 0)
            {
                StoreOutOnExchange(SReturn, out _Exchange);
                IsPaidAmountRequired = false;
                if (!StoreOut(_Exchange, ExchangeList, out Message)) return false;
                Message = _Exchange.Invoice_Number;
            }
            SReturn.TotalAmount = SRDetailList.Sum(x => x.Qty * x.Price);
            SReturn.IsActive = true;
            SReturn.CreateDate = DateTime.Now;
            SReturn.StockInId = _Stock_In.Id;
            if (_Exchange.Id > 0) SReturn.ExchangeStockOutId = _Exchange.Id;
            salesReturnService.Create(SReturn);

            foreach (var SRDetail in SRDetailList)
            {
                SRDetail.SalesReturnId = SReturn.Id;
                salesReturnService.AddSalesReturnDetails(SRDetail);
            }
            salesReturnService.Save();
            return true;
        }

        private void StoreInOnSalesReturn(SalesReturn SReturn, List<SalesReturnDetail> SRDetailList, out Stock_Ins _Stock_In, out List<Stock_In_Details> SDetailList)
        {
            _Stock_In = new Stock_Ins();
            _Stock_In.Receive_Number = SReturn.SalesReturnNo;
            _Stock_In.Receive_Date = SReturn.Date;
            _Stock_In.Receive_Reference = "SalesReturn";
            _Stock_In.Receive_Reference_Number = SReturn.SalesReturnNo;
            _Stock_In.Receive_Reference_Date = SReturn.Date;
            _Stock_In.CreateUser = SReturn.CreateUser;
            SDetailList = new List<Stock_In_Details>();

            foreach (var item in SRDetailList)
            {
                Stock_In_Details SIDetail = stock_InService.GetStockInDetailForSalesReturn(SReturn, item);
                SDetailList.Add(SIDetail);
            }
        }

        private void StoreOutOnExchange(SalesReturn SReturn, out Stock_Outs _Exchange)
        {
            _Exchange = new Stock_Outs
            {
                Store_Id = SReturn.StoreId,
                Store_Out_Date = DateTime.Now.Date,
                Customer_Id = 0,
                Subtotal_Discount = 0,
                Paid_Amount = 0,
                CreateUser = SReturn.CreateUser
            };
        }

        private Stock_Out_Details GetCopiedSODetail(Stock_Out_Details SODetail)
        {
            Stock_Out_Details SOD = new Stock_Out_Details();
            SOD.Stock_Out_Id = SODetail.Stock_Out_Id;
            SOD.ItemID = SODetail.ItemID;
            SOD.Sale_Price = SODetail.Sale_Price;
            SOD.Quantity = SODetail.Quantity;
            SOD.Discount = SODetail.Discount;
            SOD.StockInId = SODetail.StockInId;
            return SOD;
        }
    }
}