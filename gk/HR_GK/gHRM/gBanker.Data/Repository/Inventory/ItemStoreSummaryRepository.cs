using System.Linq;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
using System.Collections.Generic;
using System;
using System.Data;

namespace gHRM.Data.Repository
{
    public interface IItemStoreSummaryRepository : IRepository<ItemStoreSummary>
    {
        int GetStockQuantity(int StoreId, int ItemId);
        int GetStockQuantity2(int StoreId, int ItemId);
    }
    public class ItemStoreSummaryRepository : RepositoryBaseCodeFirst<ItemStoreSummary>, IItemStoreSummaryRepository
    {
        public ItemStoreSummaryRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public int GetStockQuantity(int StoreId, int ItemId)
        {
            return DataContext.ItemStoreSummary.Where(x => x.IsActive
                && x.Store_Id == StoreId && x.ItemID == ItemId
                && x.Stock_Quantity > 0).Select(x => x.Stock_Quantity).DefaultIfEmpty(0).Sum();
        }

        public int GetStockQuantity2(int StoreId, int ItemId)
        {
            var SP_Param = new { StoreId = StoreId, FromDate = System.DateTime.Now.Date , ToDate = System.DateTime.Now.Date, ItemId = ItemId };

            using (var gbData = new BasicDataAccess.gHRMDataAccess())
            {
                DataSet mainDataSource = gbData.GetDataOnDateset("inv.SP_StockSummaryItemWise_Stock", SP_Param);
                return Convert.ToInt32(mainDataSource.Tables[0].Rows[0]["ClQty"].ToString());

            }

        }
    }
}
