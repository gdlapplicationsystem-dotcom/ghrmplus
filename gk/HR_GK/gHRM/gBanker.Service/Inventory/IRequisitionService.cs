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
    public interface IRequisitionService : IServiceBase<Requisition>
    {
        void AddRequisition(Requisition _Requisition, List<RequisitionDetail> _RDetail);
        bool IsRequisitionNoDuplicate(string RequisitionNo);
        List<dynamic> GetPendingRequisitionList();
        List<dynamic> GetApprovedRequisitionList();
        List<dynamic> GetRequisitionListByEmployee(long EmployeeId, string RequisitionStatus);
        List<string> GetRequisitionStatusList();
        List<dynamic> GetRequisitionDetailList(int RequisitionId);
        List<dynamic> GetApprovedRequisitionDetailList(int RequisitionId, int StoreId);
        void RDApprove(int Id, int ApprQty, bool IsRejected);
        void ReqApproveOrReject(int Id, bool IsRejected, bool AllApprOrReject = false);
        void ReqIssue(int Id, bool AllIssued = false);
        void RDIssue(int Id, int IssueQty);
        void StockInfoUpdateOnRequisition(int RequisitionId, long StockOutId, long StockInId);
        List<Stock_Out_Details> GetIssuedReqDetailAsStockOutDetails(int RequisitionId);
        string GetReqNoFromId(int Id);
        List<Stock_In_Details> GetIssuedReqDetailAsStockInDetails(int RequisitionId, long StockOutId, int StoreId);
        int GetStoreIdFromReqId(int Id);
        void PayOfficeFromHASale(int StoreId, List<Stock_Out_Details> HAItemList);
    }
    public class RequisitionService : IRequisitionService
    {
        private readonly IRequisitionRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public RequisitionService(IRequisitionRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public void AddRequisition(Requisition _Requisition, List<RequisitionDetail> _RDetail)
        {
            repository.AddRequisition(_Requisition);
            Save();
            repository.AddRequisitionDetails(_Requisition.RequisitionId, _RDetail);
            Save();
        }

        public bool IsRequisitionNoDuplicate(string RequisitionNo)
        {
            return repository.IsRequisitionNoDuplicate(RequisitionNo);
        }

        public List<dynamic> GetPendingRequisitionList()
        {
            return repository.GetPendingRequisitionList();
        }

        public List<dynamic> GetApprovedRequisitionList()
        {
            return repository.GetApprovedRequisitionList();
        }

        public List<dynamic> GetRequisitionListByEmployee(long EmployeeId, string RequisitionStatus)
        {
            return repository.GetRequisitionListByEmployee(EmployeeId, RequisitionStatus);
        }

        public List<string> GetRequisitionStatusList()
        {
            return repository.GetRequisitionStatusList();
        }

        public List<dynamic> GetRequisitionDetailList(int RequisitionId)
        {
            return repository.GetRequisitionDetailList(RequisitionId);
        }

        public List<dynamic> GetApprovedRequisitionDetailList(int RequisitionId, int StoreId)
        {
            return repository.GetApprovedRequisitionDetailList(RequisitionId, StoreId);
        }

        public void RDApprove(int Id, int ApprQty, bool IsRejected)
        {
            repository.RDApprove(Id, ApprQty, IsRejected);
        }

        public void ReqApproveOrReject(int Id, bool IsRejected, bool AllApprOrReject = false)
        {
            repository.ReqApproveOrReject(Id, IsRejected, AllApprOrReject);
        }

        public void ReqIssue(int Id, bool AllIssued = false)
        {
            repository.ReqIssue(Id, AllIssued);
        }

        public void RDIssue(int Id, int IssueQty)
        {
            repository.RDIssue(Id, IssueQty);
        }

        public void StockInfoUpdateOnRequisition(int RequisitionId, long StockOutId, long StockInId)
        {
            repository.StockInfoUpdateOnRequisition(RequisitionId, StockOutId, StockInId);
        }

        public List<Stock_Out_Details> GetIssuedReqDetailAsStockOutDetails(int RequisitionId)
        {
            return repository.GetIssuedReqDetailAsStockOutDetails(RequisitionId);
        }

        public string GetReqNoFromId(int Id)
        {
            return repository.GetReqNoFromId(Id);
        }

        public List<Stock_In_Details> GetIssuedReqDetailAsStockInDetails(int RequisitionId, long StockOutId, int StoreId)
        {
            return repository.GetIssuedReqDetailAsStockInDetails(RequisitionId, StockOutId, StoreId);
        }

        public int GetStoreIdFromReqId(int Id)
        {
            return repository.GetStoreIdFromReqId(Id);
        }

        public void PayOfficeFromHASale(int StoreId, List<Stock_Out_Details> HAItemList)
        {
            repository.PayOfficeFromHASale(StoreId, HAItemList);
        }

        #region Implementation for IServiceBase
        public IEnumerable<Requisition> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.RequisitionId);
            return entities;
        }

        public Requisition GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Requisition Create(Requisition objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Requisition objectToUpdate)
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

        public Requisition Get(Expression<Func<Requisition, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }

        public IEnumerable<Requisition> GetMany(Expression<Func<Requisition, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public virtual async Task<IEnumerable<Requisition>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<Requisition>> GetManyAsync(Expression<Func<Requisition, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }

        public virtual async Task<Requisition> GetAsync(Expression<Func<Requisition, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion
    }
}

