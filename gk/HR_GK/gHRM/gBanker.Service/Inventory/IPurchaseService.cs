using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Expressions;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Service
{
    public interface IPurchaseService : IServiceBase<Purchase>
    {
    }
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;
        public PurchaseService(IPurchaseRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<Purchase> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public Purchase GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Purchase Create(Purchase objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Purchase objectToUpdate)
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
            //throw new NotImplementedException();
            unitOfWork.Commit();
        }
        public bool IsValidInv_Items(Purchase obj)
        {
            var entity = repository.Get(p => p.Id == obj.Id);
            return entity == null ? true : false; ;
        }


        public IEnumerable<Purchase> SearchInv_Items()
        {
            return repository.GetMany(g => g.IsActive == true).OrderBy(g => g.Id);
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
        public Purchase GetByIdLong(long id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Purchase> GetMany(Expression<Func<Purchase, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public Purchase Get(Expression<Func<Purchase, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Purchase>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Purchase>> GetManyAsync(Expression<Func<Purchase, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<Purchase> GetAsync(Expression<Func<Purchase, bool>> where)
        {
            throw new NotImplementedException();
        }
    }
}
