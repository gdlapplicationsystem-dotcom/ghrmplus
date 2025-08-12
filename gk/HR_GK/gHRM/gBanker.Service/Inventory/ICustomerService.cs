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
    public interface ICustomerService : IServiceBase<Customer>
    {
        Dictionary<string, object> GetCustomerInfoById(long Id);
    }
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public CustomerService(ICustomerRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public Dictionary<string, object> GetCustomerInfoById(long Id)
        {
            return repository.GetCustomerInfoById(Id);
        }

        public IEnumerable<Customer> GetAll()
        {
            var entities = repository.GetAll().OrderBy(c => c.Id);
            return entities;
        }

        public Customer GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Customer Create(Customer objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Customer objectToUpdate)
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

        public Customer Get(Expression<Func<Customer, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<Customer> GetMany(Expression<Func<Customer, bool>> where)
        {
            var entities = repository.GetMany(where);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<Customer>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<Customer>> GetManyAsync(Expression<Func<Customer, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<Customer> GetAsync(Expression<Func<Customer, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion

        public bool IsContinued(long id)
        {
            var obj = repository.GetById(id);
            if (obj != null)
                return true;
            else
                return false;
        }

        public bool Inactivate(long id, DateTime? inactiveDate)
        {
            throw new NotImplementedException();
        }
    }
}
