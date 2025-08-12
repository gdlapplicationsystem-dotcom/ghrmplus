using System.Linq;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IItemManufacturersRepository : IRepository<ItemManufacturers>
    {
        List<Dictionary<string, object>> GetList();
        string GetNameById(int Id);
    }
    public class ItemManufacturersRepository : RepositoryBaseCodeFirst<ItemManufacturers>, IItemManufacturersRepository
    {
        public ItemManufacturersRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public List<Dictionary<string, object>> GetList()
        {
            List<Dictionary<string, object>> _List = new List<Dictionary<string, object>>();
            var DataList = DataContext.ItemManufacturers.Where(x => x.IsActive).OrderBy(x => x.Name)
                .Select(x => new { x.Id, x.Name }).ToList();
            foreach (var DataItem in DataList)
            {
                Dictionary<string, object> Item = new Dictionary<string, object>();
                Item["Id"] = DataItem.Id;
                Item["Name"] = DataItem.Name;
                _List.Add(Item);
            }
            return _List;
        }

        public string GetNameById(int Id)
        {
            return DataContext.ItemManufacturers.Where(x => x.Id == Id).Select(x => x.Name).FirstOrDefault();
        }
    }
}
