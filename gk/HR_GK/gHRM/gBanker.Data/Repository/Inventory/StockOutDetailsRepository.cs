using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public class StockOutDetailsRepository : RepositoryBaseCodeFirst<Stock_Out_Details>, IStockOutDetailsRepository
    {
        public StockOutDetailsRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {
        }
    }
    public interface IStockOutDetailsRepository : IRepository<Stock_Out_Details>
    {
    }
}



