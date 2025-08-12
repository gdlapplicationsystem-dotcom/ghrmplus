using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public class SaleRepository : RepositoryBaseCodeFirst<Sale>, ISaleRepository
    {
        public SaleRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {
        }
    }
    public interface ISaleRepository : IRepository<Sale>
    {
    }
}



