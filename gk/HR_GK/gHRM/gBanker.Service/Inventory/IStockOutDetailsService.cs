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
    public interface IStock_Out_DetailsService : IServiceBase<Stock_Out_Details>
    {

    }
    public class StockOutDetailsService : IStock_Out_DetailsService
    {
        private readonly IStockOutDetailsRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public StockOutDetailsService(IStockOutDetailsRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<Stock_Out_Details> GetAll()
        {
            var entities = repository.GetAll().OrderBy(c => c.Id);
            return entities;
        }

        public Stock_Out_Details GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Stock_Out_Details Create(Stock_Out_Details objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Stock_Out_Details objectToUpdate)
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

        public Stock_Out_Details Get(Expression<Func<Stock_Out_Details, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<Stock_Out_Details> GetMany(Expression<Func<Stock_Out_Details, bool>> where)
        {
            var entities = repository.GetMany(where);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<Stock_Out_Details>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<Stock_Out_Details>> GetManyAsync(Expression<Func<Stock_Out_Details, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<Stock_Out_Details> GetAsync(Expression<Func<Stock_Out_Details, bool>> where)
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
