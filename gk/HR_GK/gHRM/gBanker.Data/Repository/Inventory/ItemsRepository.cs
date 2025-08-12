using System.Linq;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IItemsRepository : IRepository<Items>
    {
        List<dynamic> GetItemAutocomplete(string Term);
        List<dynamic> GetItemAll(int ManufacturerId = 0);
    }
    public class ItemsRepository : RepositoryBaseCodeFirst<Items>, IItemsRepository
    {
        public ItemsRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public List<dynamic> GetItemAutocomplete(string Term)
        {
            Term = Term.ToLower();
            var DataList = DataContext.Items.Where(x => x.IsActive && x.ItemName.ToLower().Contains(Term)).Select(x => new {
                x.Id,
                Name = x.ItemName
            }).Take(20).ToList();
            List<dynamic> _List = new List<dynamic>();
            foreach (var Item in DataList)
            {
                _List.Add(new { Id = Item.Id, value = Item.Name });
            }
            return _List;
        }

        public List<dynamic> GetItemAll(int ManufacturerId = 0)
        {
            var DataList = (from I in DataContext.Items
                           join IT in DataContext.ItemTypes on I.TypeId equals IT.Id into c_cd_IT
                           from IT in c_cd_IT.DefaultIfEmpty()
                           where I.IsActive
                           && (ManufacturerId == 0 || I.ManufacturerId == ManufacturerId)
                           orderby I.ItemName
                           select new {
                               I.Id,
                               Name = I.ItemName + (null == IT ? "" : " (" + IT.Name + ")"),
                               Code = I.ItemCode
                           }).ToList();
            List<dynamic> _List = new List<dynamic>();
            _List.AddRange(DataList);
            return _List;
        }
    }
}
