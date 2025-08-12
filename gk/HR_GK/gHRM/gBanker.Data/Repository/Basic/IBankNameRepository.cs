using gHRM.Data.CodeFirstMigration.Basic;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.Repository.Basic
{
    public interface IBankNameRepository : IRepository<BankName>
    {
        List<Dictionary<string, object>> GetList();
    }

    public class BankNameRepository : RepositoryBaseCodeFirst<BankName>, IBankNameRepository
    {
        public BankNameRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public List<Dictionary<string, object>> GetList()
        {
            List<Dictionary<string, object>> DataList = new List<Dictionary<string, object>>();
            var BankList = DataContext.BankName.Where(x => x.IsActive).OrderBy(x => x.BankFullName)
                .Select(x => new { x.Id, Name = x.BankFullName }).ToList();
            foreach (var BankItem in BankList)
            {
                Dictionary<string, object> Item = new Dictionary<string, object>();
                Item["Id"] = BankItem.Id;
                Item["Name"] = BankItem.Name;
                DataList.Add(Item);
            }
            return DataList;
        }
    }
}
