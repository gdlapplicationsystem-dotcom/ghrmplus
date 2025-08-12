using BasicDataAccess;
using gHRM.Core.Common;
using gHRM.Core.Filters.Offices;
using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.Inventory;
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

namespace gHRM.Service
{
    public interface ISalesReturnService : IServiceBase<SalesReturn>
    {
        void AddSalesReturnDetails(SalesReturnDetail SRDetail);
        bool IsSalesReturnValid(SalesReturn SReturn, out string Message);
        string AutoGenerateSalesReturnNo(int OfficeId);
    }
    public class SalesReturnService : ISalesReturnService
    {
        private readonly ISalesReturnRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public SalesReturnService(ISalesReturnRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public void AddSalesReturnDetails(SalesReturnDetail SRDetail)
        {
            repository.AddSalesReturnDetails(SRDetail);
        }

        public bool IsSalesReturnValid(SalesReturn SReturn, out string Message)
        {
            return repository.IsSalesReturnValid(SReturn, out Message);
        }

        public string AutoGenerateSalesReturnNo(int OfficeId)
        {
            using (var gbData = new gHRMDataAccess())
            {
                DataSet Dt = gbData.GetDataOnDateset("inv.SP_GenerateSalesReturnNo", new { OfficeId = OfficeId });
                return Dt.Tables[0].Rows[0]["Code"].ToString();
            }
        }

        #region Implementation for IServiceBase
        public IEnumerable<SalesReturn> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public SalesReturn GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public SalesReturn Create(SalesReturn objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(SalesReturn objectToUpdate)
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

        public SalesReturn Get(Expression<Func<SalesReturn, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }

        public IEnumerable<SalesReturn> GetMany(Expression<Func<SalesReturn, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public virtual async Task<IEnumerable<SalesReturn>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<SalesReturn>> GetManyAsync(Expression<Func<SalesReturn, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }

        public virtual async Task<SalesReturn> GetAsync(Expression<Func<SalesReturn, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion
    }
}

