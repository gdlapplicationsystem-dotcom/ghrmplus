using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public class PurchaseDetailRepository : RepositoryBaseCodeFirst<PurchaseDetails>, IPurchaseDetailRepository
    {
        public PurchaseDetailRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
    public interface IPurchaseDetailRepository : IRepository<PurchaseDetails>
    {
    }
}



