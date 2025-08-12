using System.Text;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.DBDetailModels;
using System.Collections.Generic;
using System.Linq;
using gHRM.Data.Utility;
using System;
using System.Threading.Tasks;
using gHRM.Core.Filters.Offices;
using System.Data.Entity;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public interface IPurchaseAdjustmentRepository : IRepository<PurchaseAdjustment>
    {
        bool SaveAdjustment(PurchaseAdjustment PAdjustment, List<PurchaseAdjustmentDetail> PADetailList, out string Message);
    }
    public class PurchaseAdjustmentRepository : RepositoryBaseCodeFirst<PurchaseAdjustment>, IPurchaseAdjustmentRepository
    {
        public PurchaseAdjustmentRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public bool SaveAdjustment(PurchaseAdjustment PAdjustment, List<PurchaseAdjustmentDetail> PADetailList, out string Message)
        {
            Message = "";
            long Store_Id = DataContext.Stock_In_Details.Where(x => x.Stock_In_Id == PAdjustment.StockInId).Select(x => x.Store_Id).FirstOrDefault();
            PAdjustment.StoreId = Convert.ToInt32(Store_Id);
            PAdjustment.Date = DateTime.Now;
            PAdjustment.CreateDate = DateTime.Now;
            DataContext.PurchaseAdjustments.Add(PAdjustment);
            DataContext.SaveChanges();

            foreach (var PADetail in PADetailList)
            {
                PADetail.PurchaseAdjustmentId = PAdjustment.Id;
                DataContext.PurchaseAdjustmentDetails.Add(PADetail);

                if (!UpdatePurchase(PAdjustment, PADetail, out Message)) return false;
            }
            return true;
        }

        private bool UpdatePurchase(PurchaseAdjustment PAdjustment, PurchaseAdjustmentDetail PADetail, out string Message)
        {
            Message = "";
            Stock_In_Details StockInDetail = DataContext.Stock_In_Details.Where(x => x.Stock_In_Id == PAdjustment.StockInId && x.ItemID == PADetail.ItemId).First();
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
            DataContext.Stock_In_DetailsHistorys.Add(_History);

            if (!PADetail.IsAdjTypePlus && PADetail.Quantity > StockInDetail.Current_Quantity)
            {
                string ItemName = DataContext.Items.Where(x => x.Id == PADetail.ItemId).Select(x => x.ItemName).FirstOrDefault();
                Message = "Stock is not available. Curren Stock: " + StockInDetail.Current_Quantity + " for Item: " + ItemName;
                return false;
            }
            int AdjQty = PADetail.IsAdjTypePlus ? PADetail.Quantity : -PADetail.Quantity;
            StockInDetail.Stock_Quantity += AdjQty;
            StockInDetail.Current_Quantity += AdjQty;
            StockInDetail.Total_Price = StockInDetail.Regular_Price * StockInDetail.Stock_Quantity;

            ItemStoreSummary ISSummary = DataContext.ItemStoreSummary.Where(x => x.Store_Id == PAdjustment.StoreId && x.ItemID == PADetail.ItemId).First();
            ISSummary.Stock_Quantity += AdjQty;
            DataContext.SaveChanges();
            return true;
        }
    }
}

