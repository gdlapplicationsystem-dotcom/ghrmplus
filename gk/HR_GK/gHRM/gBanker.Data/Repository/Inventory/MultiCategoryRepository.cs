using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Db;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;

namespace gHRM.Data.Repository
{
    public class MultiCategoryRepository : RepositoryBaseCodeFirst<MultiCategory>, IMultiCategoryRepository
    {
        public MultiCategoryRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
    public interface IMultiCategoryRepository : IRepository<MultiCategory>
    {

    }
}



