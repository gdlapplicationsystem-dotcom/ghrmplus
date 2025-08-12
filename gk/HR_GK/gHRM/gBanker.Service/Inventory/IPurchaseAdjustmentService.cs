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
    public interface IPurchaseAdjustmentService : IServiceBase<PurchaseAdjustment>
    {
        string AutoGeneratePurchaseAdjustmentNo(int OfficeId);
        bool SaveAdjustment(PurchaseAdjustment PAdjustment, List<PurchaseAdjustmentDetail> PADetailList, out string Message);
    }
    public class PurchaseAdjustmentService : IPurchaseAdjustmentService
    {
        private readonly IPurchaseAdjustmentRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public PurchaseAdjustmentService(IPurchaseAdjustmentRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public string AutoGeneratePurchaseAdjustmentNo(int OfficeId)
        {
            using (var gbData = new gHRMDataAccess())
            {
                DataSet Dt = gbData.GetDataOnDateset("inv.SP_GeneratePurchaseAdjustmentNo", new { OfficeId = OfficeId });
                return Dt.Tables[0].Rows[0]["Code"].ToString();
            }
        }

        public bool SaveAdjustment(PurchaseAdjustment PAdjustment, List<PurchaseAdjustmentDetail> PADetailList, out string Message)
        {
            return repository.SaveAdjustment(PAdjustment, PADetailList, out Message);
        }

        #region Implementation for IServiceBase
        public IEnumerable<PurchaseAdjustment> GetAll()
        {
            var entities = repository.GetMany(g => 1 == 1).OrderBy(c => c.Id);
            return entities;
        }

        public PurchaseAdjustment GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public PurchaseAdjustment Create(PurchaseAdjustment objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(PurchaseAdjustment objectToUpdate)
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
                //obj.IsActive = false;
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
                var isActive = true;// obj.IsActive;
                if (isActive == true)
                {
                    return false;
                }
            }
            return true;
        }

        public PurchaseAdjustment Get(Expression<Func<PurchaseAdjustment, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }

        public IEnumerable<PurchaseAdjustment> GetMany(Expression<Func<PurchaseAdjustment, bool>> where)
        {
            var entities = repository.GetMany(where);//.Where(b => b.IsActive == true);
            return entities;
        }

        public virtual async Task<IEnumerable<PurchaseAdjustment>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<PurchaseAdjustment>> GetManyAsync(Expression<Func<PurchaseAdjustment, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }

        public virtual async Task<PurchaseAdjustment> GetAsync(Expression<Func<PurchaseAdjustment, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion
    }
}

