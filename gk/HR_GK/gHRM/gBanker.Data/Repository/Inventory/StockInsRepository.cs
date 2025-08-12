using System.Linq;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IStock_InsRepository : IRepository<Stock_Ins>
    {
        string GetItemDescriptionFromId(int Id);
        Stock_In_Details GetStockInDetailForSalesReturn(SalesReturn SReturn, SalesReturnDetail SRDetail);
        Dictionary<string, object> GetStockInInfo(long Id);
        List<dynamic> GetStockInDetail(long Id);
    }
    public class Stock_InsRepository : RepositoryBaseCodeFirst<Stock_Ins>, IStock_InsRepository
    {
        public Stock_InsRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public string GetItemDescriptionFromId(int Id)
        {
            return DataContext.Items.Where(x => x.Id == Id).Select(x => x.ItemName).FirstOrDefault();
        }

        public Stock_In_Details GetStockInDetailForSalesReturn(SalesReturn SReturn, SalesReturnDetail SRDetail)
        {
            var SOToBeReturnedDetail = DataContext.Stock_Out_Details.Where(x => x.Stock_Out_Id == SReturn.StockOutToBeReturnedId && x.ItemID == SRDetail.ItemId).Select(x => new
            {
                x.Sale_Price,
                x.StockInId
            }).FirstOrDefault();
            var StockInDetail = DataContext.Stock_In_Details.Where(x => x.Stock_In_Id == SOToBeReturnedDetail.StockInId && x.ItemID == SRDetail.ItemId).Select(x => new {
                x.Expired_Date,
                x.Manufacturing_Date,
                x.Regular_Price
            }).FirstOrDefault();
            return new Stock_In_Details
            {
                ItemID = SRDetail.ItemId,
                Store_Id = SReturn.StoreId,
                Stock_Quantity = SRDetail.Qty,
                Expired_Date = StockInDetail.Expired_Date,
                Manufacturing_Date = StockInDetail.Manufacturing_Date,
                Regular_Price = StockInDetail.Regular_Price,
                Sale_Price = SOToBeReturnedDetail.Sale_Price
            };
        }

        public Dictionary<string, object> GetStockInInfo(long Id)
        {
            var Data = DataContext.Stock_Ins.Where(x => x.Id == Id).Select(x => new
            {
                x.Receive_Number,
                x.Receive_Date,
                x.Receive_Reference,
                x.Receive_Reference_Number,
                x.Receive_Reference_Date,   
                x.Id
            }).FirstOrDefault();

            var Store_Id22 = DataContext.Stock_In_Details.Where(x => x.Stock_In_Id == Data.Id).Select(z => z.Store_Id).FirstOrDefault();

            var Store_Id = DataContext.Offices.Where(z => z.OfficeId == Store_Id22).Select(q => q.OfficeCode).FirstOrDefault();

            Dictionary<string, object> Item = new Dictionary<string, object>();
            Item["ReceiveNo"] = Data.Receive_Number;
            Item["ReceiveDate"] = null == Data.Receive_Date ? "" : Data.Receive_Date.Value.ToString("dd-MMM-yyyy");
            Item["ReceiveReference"] = Data.Receive_Reference;
            Item["ReceiveReferenceNo"] = Data.Receive_Reference_Number;
            Item["ReceiveReferenceDate"] = null == Data.Receive_Reference_Date ? "" : Data.Receive_Reference_Date.Value.ToString("dd-MMM-yyyy");
            Item["Store_Id"] = Store_Id22;
            return Item;
        }

        public List<dynamic> GetStockInDetail(long Id)
        {
            List<dynamic> DataList = new List<dynamic>();
            var SIDetailList = (from SD in DataContext.Stock_In_Details
                            join I in DataContext.Items on SD.ItemID equals I.Id
                            join C in DataContext.InvCategoryOrSubCategory on I.CategoryId equals C.CategorySubCategoryID
                            where SD.Stock_In_Id == Id
                            &&  SD.Current_Quantity > 0 
                            select new
                            {
                                ItemId = SD.ItemID,
                                ItemName = I.ItemName + " (" + C.CategorySubCategoryName + ")",
                                Qty = SD.Stock_Quantity,
                                CurrentQty = SD.Current_Quantity,
                                RegularPrice = SD.Regular_Price,
                                SalePrice = SD.Sale_Price,
                                MfgDate = SD.Manufacturing_Date,
                                ExpiredDate = SD.Expired_Date,
                                OutQty = SD.Out_Quantity,
                            }).ToList();
            foreach (var SID in SIDetailList)
            {
                DataList.Add(new {
                    ItemId = SID.ItemId,
                    ItemName = SID.ItemName,
                    Qty = SID.Qty,
                    CurrentQty = SID.CurrentQty,
                    RegularPrice = SID.RegularPrice,
                    SalePrice = SID.SalePrice,
                    MfgDate = null == SID.MfgDate ? "" : SID.MfgDate.Value.ToString("dd-MMM-yyyy"),
                    ExpiredDate = null == SID.ExpiredDate ? "" : SID.ExpiredDate.Value.ToString("dd-MMM-yyyy"),
                    OutQty = SID.OutQty
                });;
            }
            return DataList;
        }
    }
}
