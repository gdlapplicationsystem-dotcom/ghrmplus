using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Db;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;

namespace gHRM.Data.Repository
{
    public class SupplierTransactionRepository : RepositoryBaseCodeFirst<SupplierTransaction>, ISupplierTransactionRepository
    {
        public SupplierTransactionRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
    public interface ISupplierTransactionRepository : IRepository<SupplierTransaction>
    {
    }
}



