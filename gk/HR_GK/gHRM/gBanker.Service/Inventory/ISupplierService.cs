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
    public interface ISupplierService : IServiceBase<Supplier>
    {
    }
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;
        public SupplierService(ISupplierRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<Supplier> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.SupplierID);
            return entities;
        }

        public Supplier GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Supplier Create(Supplier objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Supplier objectToUpdate)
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
        public bool IsValidInv_Items(Supplier obj)
        {
            var entity = repository.Get(p => p.SupplierID == obj.SupplierID);
            return entity == null ? true : false; ;
        }


        public IEnumerable<Supplier> SearchInv_Items()
        {
            return repository.GetMany(g => g.IsActive == true).OrderBy(g => g.SupplierID);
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
        public Supplier GetByIdLong(long id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Supplier> GetMany(Expression<Func<Supplier, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public Supplier Get(Expression<Func<Supplier, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Supplier>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Supplier>> GetManyAsync(Expression<Func<Supplier, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<Supplier> GetAsync(Expression<Func<Supplier, bool>> where)
        {
            throw new NotImplementedException();
        }
    }
}
