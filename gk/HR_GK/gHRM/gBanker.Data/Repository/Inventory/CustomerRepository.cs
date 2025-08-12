using System.Linq;
using System.Collections.Generic;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public class CustomerRepository : RepositoryBaseCodeFirst<Customer>, ICustomerRepository
    {
        public CustomerRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {
        }

        public Dictionary<string, object> GetCustomerInfoById(long Id)
        {
            var Data = DataContext.Customers.Where(x => x.Id == Id).Select(x => new {
                x.Name, x.Contact_Number, x.Contact_Address
            }).FirstOrDefault();
            Dictionary<string, object> Result = new Dictionary<string, object>();
            Result["Name"] = Data.Name;
            Result["MobileNo"] = Data.Contact_Number;
            Result["Address"] = Data.Contact_Address;
            return Result;
        }
    }
    public interface ICustomerRepository : IRepository<Customer>
    {
        Dictionary<string, object> GetCustomerInfoById(long Id);
    }
}



