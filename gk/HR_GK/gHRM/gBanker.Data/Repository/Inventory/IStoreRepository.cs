using System.Text;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.DBDetailModels;
using System.Collections.Generic;
using System.Linq;
using gHRM.Data.Utility;
using System;
using System.Threading.Tasks;
using gHRM.Core.Filters.Offices;
using System.Data.Entity;

namespace gHRM.Data.Repository
{
    public interface IStoreRepository : IRepository<Store>
    {
        void HealthAssistantStoreInit(int OfficeId, long UserId);
        void OfficeStoreInit(int OfficeId, long UserId);
        int GetHealthAssistantStoreId(long UserId);
        int GetOfficeStoreId(int OfficeId);
        string GetOfficeStoreName(int OfficeId);
    }
    public class StoreRepository : RepositoryBaseCodeFirst<Store>, IStoreRepository
    {
        private enum StoreType { office, ha }

        public StoreRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public void HealthAssistantStoreInit(int OfficeId, long UserId)
        {
            StoreInit(StoreType.ha.ToString(), UserId, OfficeId, UserId);
        }

        public void OfficeStoreInit(int OfficeId, long UserId)
        {
            StoreInit(StoreType.office.ToString(), OfficeId, OfficeId, UserId);
        }

        public int GetHealthAssistantStoreId(long UserId)
        {
            string Type = StoreType.ha.ToString();
            return DataContext.Stores.Where(x => x.Type == Type && x.TypeId == UserId).Select(x => x.StoreId).FirstOrDefault();
        }

        public int GetOfficeStoreId(int OfficeId)
        {
            string Type = StoreType.office.ToString();
            return DataContext.Stores.Where(x => x.OfficeId == OfficeId && x.Type == Type && x.TypeId == OfficeId).Select(x => x.StoreId).FirstOrDefault();
        }

        public int GetOfficeStoreId2(int OfficeId)
        {
            string Type = StoreType.office.ToString();
            return DataContext.Stores.Where(x => x.OfficeId == OfficeId && x.Type == Type && x.TypeId == OfficeId).Select(x => x.StoreId).FirstOrDefault();
        }


        public string GetOfficeStoreName(int OfficeId)
        {
            string Type = StoreType.office.ToString();
            return DataContext.Stores.Where(x => x.OfficeId == OfficeId && x.Type == Type && x.TypeId == OfficeId).Select(x => x.StoreName ).FirstOrDefault();
        }

        private void StoreInit(string Type, long TypeId, int OfficeId, long UserId)
        {
            if (DataContext.Stores.Where(x => x.OfficeId == OfficeId && x.Type == Type && x.TypeId == TypeId).Count() == 0)
            {
                string StoreName = DataContext.Offices.Where(x => x.OfficeId == OfficeId).Select(x => x.OfficeName).FirstOrDefault();
                Store _Store = new Store
                {
                    OfficeId = OfficeId,
                    Type = Type,
                    TypeId = TypeId,
                    StoreName = StoreName,
                    IsActive = true,
                    CreateUser = UserId,
                    CreateDate = DateTime.Now
                };
                DataContext.Stores.Add(_Store);
            }
        }
    }
}

