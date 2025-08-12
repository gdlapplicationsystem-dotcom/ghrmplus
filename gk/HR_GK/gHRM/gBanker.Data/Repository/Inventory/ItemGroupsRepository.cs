using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IItemGroupsRepository : IRepository<ItemGroups>
    {

    }
    public class ItemGroupsRepository : RepositoryBaseCodeFirst<ItemGroups>, IItemGroupsRepository
    {
        public ItemGroupsRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
}
