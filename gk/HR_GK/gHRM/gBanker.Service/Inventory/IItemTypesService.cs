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
    public interface IItemTypesService : IServiceBase<ItemTypes>
    {

    }
    public class ItemTypesService : IItemTypesService
    {
        private readonly IItemTypesRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public ItemTypesService(IItemTypesRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<ItemTypes> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public ItemTypes GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public ItemTypes Create(ItemTypes objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(ItemTypes objectToUpdate)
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

        public ItemTypes Get(Expression<Func<ItemTypes, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<ItemTypes> GetMany(Expression<Func<ItemTypes, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<ItemTypes>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<ItemTypes>> GetManyAsync(Expression<Func<ItemTypes, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<ItemTypes> GetAsync(Expression<Func<ItemTypes, bool>> where)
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
