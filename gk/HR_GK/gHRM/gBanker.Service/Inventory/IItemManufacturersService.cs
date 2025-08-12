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

namespace gHRM.Service
{
    public interface IItemManufacturersService : IServiceBase<ItemManufacturers>
    {
        List<Dictionary<string, object>> GetList();
        string GetNameById(int Id);
    }
    public class ItemManufacturersService : IItemManufacturersService
    {
        private readonly IItemManufacturersRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public ItemManufacturersService(IItemManufacturersRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public List<Dictionary<string, object>> GetList()
        {
            return repository.GetList();
        }

        public string GetNameById(int Id)
        {
            return repository.GetNameById(Id);
        }

        public IEnumerable<ItemManufacturers> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public ItemManufacturers GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }       
        
        public ItemManufacturers Create(ItemManufacturers objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(ItemManufacturers objectToUpdate)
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

        public ItemManufacturers Get(Expression<Func<ItemManufacturers, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<ItemManufacturers> GetMany(Expression<Func<ItemManufacturers, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }
        
        #region Asyc
        public virtual async Task<IEnumerable<ItemManufacturers>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<ItemManufacturers>> GetManyAsync(Expression<Func<ItemManufacturers, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<ItemManufacturers> GetAsync(Expression<Func<ItemManufacturers, bool>> where)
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
