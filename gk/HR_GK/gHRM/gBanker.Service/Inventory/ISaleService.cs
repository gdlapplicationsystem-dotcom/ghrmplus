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
    public interface ISaleService : IServiceBase<Sale>
    {
    }
    public class SaleService : ISaleService
    {
        private readonly ISaleRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;
        public SaleService(ISaleRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<Sale> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public Sale GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Sale Create(Sale objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Sale objectToUpdate)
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
        public bool IsValidInv_Items(Sale obj)
        {
            var entity = repository.Get(p => p.Id == obj.Id);
            return entity == null ? true : false; ;
        }


        public IEnumerable<Sale> SearchInv_Items()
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
        public Sale GetByIdLong(long id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Sale> GetMany(Expression<Func<Sale, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public Sale Get(Expression<Func<Sale, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Sale>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Sale>> GetManyAsync(Expression<Func<Sale, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<Sale> GetAsync(Expression<Func<Sale, bool>> where)
        {
            throw new NotImplementedException();
        }
    }
}
