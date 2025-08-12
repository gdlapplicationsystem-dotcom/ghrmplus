using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IItemUnitsRepository : IRepository<ItemUnits>
    {

    }
    public class ItemUnitsRepository : RepositoryBaseCodeFirst<ItemUnits>, IItemUnitsRepository
    {
        public ItemUnitsRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
}
