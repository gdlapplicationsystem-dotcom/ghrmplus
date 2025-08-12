using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IItemTypesRepository : IRepository<ItemTypes>
    {

    }
    public class ItemTypesRepository : RepositoryBaseCodeFirst<ItemTypes>, IItemTypesRepository
    {
        public ItemTypesRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
}
