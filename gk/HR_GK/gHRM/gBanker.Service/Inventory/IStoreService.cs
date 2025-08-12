using BasicDataAccess;
using gHRM.Core.Common;
using gHRM.Core.Filters.Offices;
using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.DBDetailModels;
using gHRM.Data.Repository;
using gHRM.Data.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Service
{
    public interface IStoreService : IServiceBase<Store>
    {
        void HealthAssistantStoreInit(int OfficeId, long UserId);
        void OfficeStoreInit(int OfficeId, long UserId);
        int GetHealthAssistantStoreId(long UserId);
        int GetOfficeStoreId(int OfficeId);
        string GetOfficeStoreName(int OfficeId);
    }
    public class StoreService : IStoreService
    {
        private readonly IStoreRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public StoreService(IStoreRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public void HealthAssistantStoreInit(int OfficeId, long UserId)
        {
            repository.HealthAssistantStoreInit(OfficeId, UserId);
        }

        public void OfficeStoreInit(int OfficeId, long UserId)
        {
            repository.OfficeStoreInit(OfficeId, UserId);
        }

        public int GetHealthAssistantStoreId(long UserId)
        {
            return repository.GetHealthAssistantStoreId(UserId);
        }

        public int GetOfficeStoreId(int OfficeId)
        {
            return repository.GetOfficeStoreId(OfficeId);
        }

        public int GetOfficeStoreId2(int OfficeId)
        {
            return repository.GetOfficeStoreId(OfficeId);
        }

        public string GetOfficeStoreName(int OfficeId)
        {
            return repository.GetOfficeStoreName(OfficeId);
        }

        #region Implementation for IServiceBase
        public IEnumerable<Store> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.StoreId);
            return entities;
        }

        public Store GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Store Create(Store objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Store objectToUpdate)
        {
            repository.Update(objectToUpdate);
            Save();
        }

        public void Delete(int id)
        {
            var entity = repository.GetById(id);
            repository.Delete(entity);
            Save();
        }

        public void Save()
        {
            unitOfWork.Commit();
        }

        public bool Inactivate(long id, DateTime? inactiveDate)
        {
            var obj = repository.GetById(id);
            if (obj != null)
            {
                obj.IsActive = false;
                repository.Update(obj);
                Save();
                return true;
            }
            return false;
        }

        public bool IsContinued(long id)
        {
            var obj = repository.GetById(id);
            if (obj != null)
            {
                var isActive = obj.IsActive;
                if (isActive == true)
                {
                    return false;
                }
            }
            return true;
        }

        public Store Get(Expression<Func<Store, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }

        public IEnumerable<Store> GetMany(Expression<Func<Store, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public virtual async Task<IEnumerable<Store>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<Store>> GetManyAsync(Expression<Func<Store, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }

        public virtual async Task<Store> GetAsync(Expression<Func<Store, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion
    }
}

