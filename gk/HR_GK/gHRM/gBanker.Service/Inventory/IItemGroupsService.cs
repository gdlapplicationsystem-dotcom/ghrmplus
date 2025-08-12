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
    public interface IItemGroupsService : IServiceBase<ItemGroups>
    {

    }
    public class ItemGroupsService : IItemGroupsService
    {
        private readonly IItemGroupsRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public ItemGroupsService(IItemGroupsRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<ItemGroups> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public ItemGroups GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public ItemGroups Create(ItemGroups objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(ItemGroups objectToUpdate)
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

        public ItemGroups Get(Expression<Func<ItemGroups, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<ItemGroups> GetMany(Expression<Func<ItemGroups, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<ItemGroups>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<ItemGroups>> GetManyAsync(Expression<Func<ItemGroups, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<ItemGroups> GetAsync(Expression<Func<ItemGroups, bool>> where)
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
