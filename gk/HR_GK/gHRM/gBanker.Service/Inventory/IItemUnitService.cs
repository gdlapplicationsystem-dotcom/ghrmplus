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
    public interface IItemUnitsService : IServiceBase<ItemUnits>
    {

    }
    public class ItemUnitsService : IItemUnitsService
    {
        private readonly IItemUnitsRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public ItemUnitsService(IItemUnitsRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<ItemUnits> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public ItemUnits GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public ItemUnits Create(ItemUnits objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(ItemUnits objectToUpdate)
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

        public ItemUnits Get(Expression<Func<ItemUnits, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<ItemUnits> GetMany(Expression<Func<ItemUnits, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<ItemUnits>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<ItemUnits>> GetManyAsync(Expression<Func<ItemUnits, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<ItemUnits> GetAsync(Expression<Func<ItemUnits, bool>> where)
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
