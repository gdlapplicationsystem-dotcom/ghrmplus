using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IStock_In_DetailsRepository : IRepository<Stock_In_Details>
    {

    }
    public class Stock_In_DetailsRepository : RepositoryBaseCodeFirst<Stock_In_Details>, IStock_In_DetailsRepository
    {
        public Stock_In_DetailsRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }
    }
}
