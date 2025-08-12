using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IStock_Transfer_DetailsRepository : IRepository<Stock_Transfer_Details>
    {

    }
    public class Stock_Transfer_DetailsRepository : RepositoryBaseCodeFirst<Stock_Transfer_Details>, IStock_Transfer_DetailsRepository
    {
        public Stock_Transfer_DetailsRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
}
