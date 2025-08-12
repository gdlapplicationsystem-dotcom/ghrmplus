using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public class SaleDetailRepository : RepositoryBaseCodeFirst<SaleDetail>, ISaleDetailRepository
    {
        public SaleDetailRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {        }
    }
    public interface ISaleDetailRepository : IRepository<SaleDetail>
    {
    }
}



