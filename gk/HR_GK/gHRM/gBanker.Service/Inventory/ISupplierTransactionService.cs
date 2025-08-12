using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Db;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using gHRM.Data.DBDetailModels;

namespace gHRM.Service
{
    public interface ISupplierTransactionService : IServiceBase<SupplierTransaction>
    {
    }
    public class SupplierTransactionService : ISupplierTransactionService
    {
        private readonly ISupplierTransactionRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;
        public SupplierTransactionService(ISupplierTransactionRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<SupplierTransaction> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public SupplierTransaction GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public SupplierTransaction Create(SupplierTransaction objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(SupplierTransaction objectToUpdate)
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
        public bool IsValidInv_Items(SupplierTransaction obj)
        {
            var entity = repository.Get(p => p.Id == obj.Id);
            return entity == null ? true : false; ;
        }


        public IEnumerable<SupplierTransaction> SearchInv_Items()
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
        public SupplierTransaction GetByIdLong(long id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<SupplierTransaction> GetMany(Expression<Func<SupplierTransaction, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public SupplierTransaction Get(Expression<Func<SupplierTransaction, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<SupplierTransaction>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<SupplierTransaction>> GetManyAsync(Expression<Func<SupplierTransaction, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<SupplierTransaction> GetAsync(Expression<Func<SupplierTransaction, bool>> where)
        {
            throw new NotImplementedException();
        }
    }
}
