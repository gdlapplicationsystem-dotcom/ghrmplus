using System.Linq;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IStock_TransferRepository : IRepository<Stock_Transfer>
    {
   
    }
    public class Stock_TransferRepository : RepositoryBaseCodeFirst<Stock_Transfer>, IStock_TransferRepository
    {
        public Stock_TransferRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

     
    }
}
