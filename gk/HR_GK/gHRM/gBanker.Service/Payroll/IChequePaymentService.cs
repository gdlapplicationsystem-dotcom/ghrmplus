using BasicDataAccess;
using gHRM.Core.Common;
using gHRM.Core.Filters.Offices;
using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.DBDetailModels;
using gHRM.Data.Repository;
using gHRM.Data.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using gHRM.Data.CodeFirstMigration.Payroll;

namespace gHRM.Service
{
    public interface IChequePaymentService : IServiceBase<ChequePayment>
    {
        void DeleteChequePayment(long Id);
    }
    public class ChequePaymentService : IChequePaymentService
    {
        private readonly IChequePaymentRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public ChequePaymentService(IChequePaymentRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public void DeleteChequePayment(long Id)
        {
            repository.DeleteChequePayment(Id);
        }

        #region Implementation for IServiceBase
        public IEnumerable<ChequePayment> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.ChequePaymentId);
            return entities;
        }

        public ChequePayment GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public ChequePayment Create(ChequePayment objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(ChequePayment objectToUpdate)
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

        public ChequePayment Get(Expression<Func<ChequePayment, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }

        public IEnumerable<ChequePayment> GetMany(Expression<Func<ChequePayment, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public virtual async Task<IEnumerable<ChequePayment>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<ChequePayment>> GetManyAsync(Expression<Func<ChequePayment, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }

        public virtual async Task<ChequePayment> GetAsync(Expression<Func<ChequePayment, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion
    }
}
