using gHRM.Core.Common;
using gHRM.Core.Utilities.Constants;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Service
{
    public interface IItemStoreSummaryService : IServiceBase<ItemStoreSummary>
    {
        int GetStockQuantity(int StoreId, int ItemId);
        int GetStockQuantity2(int StoreId, int ItemId);
    }
    public class ItemStoreSummaryService : IItemStoreSummaryService
    {
        private readonly IItemStoreSummaryRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public ItemStoreSummaryService(IItemStoreSummaryRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public int GetStockQuantity(int StoreId, int ItemId)
        {
            return repository.GetStockQuantity(StoreId, ItemId);
        }

        public int GetStockQuantity2(int StoreId, int ItemId)
        {
            return repository.GetStockQuantity2(StoreId, ItemId);
        }


        public IEnumerable<ItemStoreSummary> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public ItemStoreSummary GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public ItemStoreSummary Create(ItemStoreSummary objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(ItemStoreSummary objectToUpdate)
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

        public ItemStoreSummary Get(Expression<Func<ItemStoreSummary, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<ItemStoreSummary> GetMany(Expression<Func<ItemStoreSummary, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<ItemStoreSummary>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<ItemStoreSummary>> GetManyAsync(Expression<Func<ItemStoreSummary, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<ItemStoreSummary> GetAsync(Expression<Func<ItemStoreSummary, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion

        public bool IsContinued(long id)
        {
            var obj = repository.GetById(id);
            if (obj != null)
            {
                var isActive = obj.IsActive;
                if (isActive == false)
                {
                    return false;
                }
            }

            return true;
        }

        public bool Inactivate(long id, DateTime? inactiveDate)
        {
            throw new NotImplementedException();
        }
    }
}
