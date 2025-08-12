using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Db;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;

namespace gHRM.Data.Repository
{
    public class SupplierRepository : RepositoryBaseCodeFirst<Supplier>, ISupplierRepository
    {
        public SupplierRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
    public interface ISupplierRepository : IRepository<Supplier>
    {
    }
}



