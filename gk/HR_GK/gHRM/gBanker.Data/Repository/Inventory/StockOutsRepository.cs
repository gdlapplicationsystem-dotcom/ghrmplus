using System;
using System.Collections.Generic;
using System.Linq;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public class StockOutsRepository : RepositoryBaseCodeFirst<Stock_Outs>, IStockOutsRepository
    {
        public StockOutsRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {
        }

        public string GetAutoInvoiceNoForOutFromReq()
        {
            return GetAutoInvoiceNoWithPrefix("INV_REQ");
        }

        public string GetAutoInvoiceNoForOutFromExchange()
        {
            return GetAutoInvoiceNoWithPrefix("INV_EXCH");
        }

        public Dictionary<string, object> GetStockOutInfo(long Id)
        {
            var Data = DataContext.Stock_Outs.Where(x => x.Id == Id).Select(x => new
            {
                x.Invoice_Number,
                x.Store_Out_Date,
                x.Payment_Status,
                x.Payment_Type,
                x.CreateDate
            }).FirstOrDefault();
            Dictionary<string, object> Item = new Dictionary<string, object>();
            Item["Invoice_Number"] = Data.Invoice_Number;
            Item["Store_Out_Date"] = null == Data.Store_Out_Date ? "" : Data.Store_Out_Date.Value.ToString("dd-MMM-yyyy");
            Item["Payment_Status"] = Data.Payment_Status;
            Item["Payment_Type"] = Data.Payment_Type;
            Item["CreateDate"] = null == Data.CreateDate ? "" : Data.CreateDate.Value.ToString("dd-MMM-yyyy");
            return Item;
        }

        public Dictionary<string, object> GetStockOutInfo_admin(long Id)
        {
            var Data = DataContext.Stock_Outs.Where(x => x.Id == Id).Select(x => new
            {
                x.Invoice_Number,
                x.Store_Out_Date,
                x.Payment_Status,
                x.Payment_Type,
                x.CreateDate,
                x.Paid_Amount,
                x.Payable_Amount,
                x.Sub_Total,
                x.Subtotal_Discount,
                x.Dues_Amount,
                x.Return_Amount,
                x.Less_Amount,
                x.Adjustment_Amount,
                x.Balance
            }).FirstOrDefault();
            Dictionary<string, object> Item = new Dictionary<string, object>();
            Item["Invoice_Number"] = Data.Invoice_Number;
            Item["Store_Out_Date"] = null == Data.Store_Out_Date ? "" : Data.Store_Out_Date.Value.ToString("dd-MMM-yyyy");
            Item["Payment_Status"] = Data.Payment_Status;
            Item["Payment_Type"] = Data.Payment_Type;
            Item["CreateDate"] = null == Data.CreateDate ? "" : Data.CreateDate.Value.ToString("dd-MMM-yyyy");
            Item["Paid_Amount"] = Data.Paid_Amount;
            Item["Payable_Amount"] = Data.Payable_Amount;
            Item["Sub_Total"] = Data.Sub_Total;
            Item["Subtotal_Discount"] = Data.Subtotal_Discount;
            Item["Dues_Amount"] = Data.Dues_Amount;
            Item["Return_Amount"] = Data.Return_Amount;
            Item["Less_Amount"] = Data.Less_Amount;
            Item["Adjustment_Amount"] = Data.Adjustment_Amount;
            Item["Balance"] = Data.Balance;
            return Item;
        }

        public bool HASale(Stock_Outs _StockOut, List<Stock_Out_Details> _StockOutDetails, out string Message)
        {
            Message = "";
            DataContext.Stock_Outs.Add(_StockOut);
            DataContext.SaveChanges();
            foreach (var SODetail in _StockOutDetails)
            {
                SODetail.Stock_Out_Id = _StockOut.Id;
            }
            DataContext.SaveChanges();
            return true;
        }

        public string GetItemDescriptionFromId(int Id)
        {
            return DataContext.Items.Where(x => x.Id == Id).Select(x => x.ItemName).FirstOrDefault();
        }

        public bool IsItemStockAvailable(long StoreId, int ItemId, int Qty)
        {
            return DataContext.ItemStoreSummary.Where(x => x.Store_Id == StoreId && x.ItemID == ItemId && x.Stock_Quantity >= Qty).Count() > 0;
        }

        public List<dynamic> ReturnableInvoiceNoSearch(long StoreId, string Term)
        {
            List<dynamic> _List = new List<dynamic>();
            var DataList = DataContext.Stock_Outs.Where(x => x.Store_Id == StoreId && x.Invoice_Number.StartsWith(Term))
                .Select(x => new { x.Id, INo = x.Invoice_Number }).Take(40).ToList();
            _List.AddRange(DataList);
            return _List;
        }

        public List<dynamic> GetStockOutDetailList(long StockOutId)
        {
            List<dynamic> _List = new List<dynamic>();
            var DataList = (from SOD in DataContext.Stock_Out_Details
                join SO in DataContext.Stock_Outs on SOD.Stock_Out_Id equals SO.Id
                join I in DataContext.Items on SOD.ItemID equals I.Id
                join C in DataContext.InvCategoryOrSubCategory on I.CategoryId equals C.CategorySubCategoryID
                where SOD.Stock_Out_Id == StockOutId
                group SOD.Quantity by new
                {
                    SOD.ItemID,
                    I.ItemCode,
                    I.ItemName,
                    C.CategorySubCategoryName,
                    SOD.Sale_Price,
                    SOD.Discount,
                    SO.Subtotal_Discount
                } into g
                select new
                {
                    Id = g.Key.ItemID,
                    Name = g.Key.ItemCode + " - " + g.Key.ItemName + " (" + g.Key.CategorySubCategoryName + ")",
                    Qty = g.Sum(),
                    Price = g.Key.Sale_Price,
                    Disc = g.Key.Discount ?? 0,
                    IDisc = g.Key.Subtotal_Discount ?? 0
                }).ToList();
            _List.AddRange(DataList);
            return _List;
        }

        private string GetAutoInvoiceNoWithPrefix(string Prefix)
        {
            try
            {
                string LastInvoiceNo = DataContext.Stock_Outs.Where(x => x.Invoice_Number.Length == (Prefix.Length + 4) && x.Invoice_Number.StartsWith(Prefix)).OrderByDescending(x => x.Invoice_Number).Select(x => x.Invoice_Number).First();
                return Prefix + (Convert.ToInt64(LastInvoiceNo.Substring(Prefix.Length)) + 1).ToString().PadLeft(4, '0');
            }
            catch { return Prefix + "0001"; }
        }

        public List<dynamic> GetStockOutDetail(long Id)
        {
            List<dynamic> DataList = new List<dynamic>();
            var SIDetailList = (from SD in DataContext.Stock_Out_Details
                                join I in DataContext.Items on SD.ItemID equals I.Id
                                join C in DataContext.InvCategoryOrSubCategory on I.CategoryId equals C.CategorySubCategoryID
                                where SD.Stock_Out_Id == Id
                                select new
                                {
                                    ItemId = SD.ItemID,
                                    ItemName = I.ItemName + " (" + C.CategorySubCategoryName + ")",
                                    Qty = SD.Quantity,
                                    CurrentQty = SD.Quantity,
                                    RegularPrice = SD.Sale_Price,
                                    SalePrice = SD.Sale_Price,
                                    MfgDate = DateTime.Now ,
                                    ExpiredDate = DateTime.Now
                                }).ToList();
            foreach (var SID in SIDetailList)
            {
                DataList.Add(new
                {
                    ItemId = SID.ItemId,
                    ItemName = SID.ItemName,
                    Qty = SID.Qty,
                    CurrentQty = SID.CurrentQty,
                    RegularPrice = SID.RegularPrice,
                    SalePrice = SID.SalePrice,
                    MfgDate = null == SID.MfgDate ? "" : SID.MfgDate.ToString("dd-MMM-yyyy"),
                    ExpiredDate = null == SID.ExpiredDate ? "" : SID.ExpiredDate.ToString("dd-MMM-yyyy")
                }); ;
            }
            return DataList;
        }


        public List<dynamic> InvoiceNoSearch(long StoreId, string Term)
        {
            List<dynamic> _List = new List<dynamic>();
            var DataList = DataContext.Stock_Outs.Where(x => /*x.Store_Id == StoreId &&*/ x.Invoice_Number.StartsWith(Term))
                .Select(x => new { x.Id, INo = x.Invoice_Number }).Take(40).ToList();
            _List.AddRange(DataList);
            return _List;
        }
    }
    public interface IStockOutsRepository : IRepository<Stock_Outs>
    {
        string GetAutoInvoiceNoForOutFromReq();
        string GetAutoInvoiceNoForOutFromExchange();
        bool HASale(Stock_Outs _StockOut, List<Stock_Out_Details> _StockOutDetails, out string Message);
        string GetItemDescriptionFromId(int Id);
        bool IsItemStockAvailable(long StoreId, int ItemId, int Qty);
        List<dynamic> ReturnableInvoiceNoSearch(long StoreId, string Term);
        List<dynamic> GetStockOutDetailList(long StockOutId);
        Dictionary<string, object> GetStockOutInfo(long id);
        Dictionary<string, object> GetStockOutInfo_admin(long id);
        List<dynamic> GetStockOutDetail(long Id);
        List<dynamic> InvoiceNoSearch(long StoreId, string Term);
    }
}



