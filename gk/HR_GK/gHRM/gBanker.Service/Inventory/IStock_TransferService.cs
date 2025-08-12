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
    public interface IStock_TransferService : IServiceBase<Stock_Transfer>
    {
  
    }
    public class Stock_TransferService : IStock_TransferService
    {
        private readonly IStock_TransferRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public Stock_TransferService(IStock_TransferRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }



        public IEnumerable<Stock_Transfer> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public Stock_Transfer GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Stock_Transfer Create(Stock_Transfer objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Stock_Transfer objectToUpdate)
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

        public Stock_Transfer Get(Expression<Func<Stock_Transfer, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<Stock_Transfer> GetMany(Expression<Func<Stock_Transfer, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<Stock_Transfer>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<Stock_Transfer>> GetManyAsync(Expression<Func<Stock_Transfer, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<Stock_Transfer> GetAsync(Expression<Func<Stock_Transfer, bool>> where)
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
