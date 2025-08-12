using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public class PurchaseRepository : RepositoryBaseCodeFirst<Purchase>, IPurchaseRepository
    {
        public PurchaseRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
    public interface IPurchaseRepository : IRepository<Purchase>
    {
    }
}



