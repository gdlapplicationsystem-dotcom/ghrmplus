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
    public interface IStock_InsService : IServiceBase<Stock_Ins>
    {
        bool IsStockInValid(Stock_Ins _Stock_In, List<Stock_In_Details> SDetailList, bool IsExpireDateRequired, out string Message);
        Stock_In_Details GetStockInDetailForSalesReturn(SalesReturn SReturn, SalesReturnDetail SRDetail);
        Dictionary<string, object> GetStockInInfo(long Id);
        List<dynamic> GetStockInDetail(long Id);
    }
    public class Stock_InsService : IStock_InsService
    {
        private readonly IStock_InsRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public Stock_InsService(IStock_InsRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public bool IsStockInValid(Stock_Ins _Stock_In, List<Stock_In_Details> SDetailList, bool IsExpireDateRequired, out string Message)
        {
            Message = "";

            if (null == _Stock_In.Receive_Number || "" == _Stock_In.Receive_Number.Trim())
            {
                Message = "Receive Number is required";
                return false;
            }
            if (null == _Stock_In.Receive_Date)
            {
                Message = "Receive Date is required";
                return false;
            }
            if (null == _Stock_In.Receive_Reference || "" == _Stock_In.Receive_Reference.Trim())
            {
                Message = "Receive Reference is required";
                return false;
            }
            foreach (var SDetail in SDetailList)
            {
                if (0 == SDetail.ItemID)
                {
                    Message = "Item Description is required";
                    return false;
                }
                if (0 == SDetail.Stock_Quantity)
                {
                    Message = "Quantity is required";
                }
                else if (SDetail.Stock_Quantity < 0)
                {
                    Message = "Quantity must be positive";
                }
                else if (0 == SDetail.Regular_Price)
                {
                    Message = "Regular Price is required";
                }
                else if (SDetail.Regular_Price < 0)
                {
                    Message = "Regular Price must be positive";
                }
                else if (0 == SDetail.Sale_Price)
                {
                    Message = "Sale Price is required";
                }
                else if (SDetail.Sale_Price < 0)
                {
                    Message = "Sale Price must be positive";
                }
                else if (IsExpireDateRequired && null == SDetail.Expired_Date)
                {
                    Message = "Exp.Date is required";
                }
                if ("" != Message)
                {
                    string ItemDesc = repository.GetItemDescriptionFromId(SDetail.ItemID);
                    Message += " for Item: " + ItemDesc;
                    return false;
                }
            }
            return true;
        }

        public Stock_In_Details GetStockInDetailForSalesReturn(SalesReturn SReturn, SalesReturnDetail SRDetail)
        {
            return repository.GetStockInDetailForSalesReturn(SReturn, SRDetail);
        }

        public IEnumerable<Stock_Ins> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public Stock_Ins GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Stock_Ins Create(Stock_Ins objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Stock_Ins objectToUpdate)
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

        public Stock_Ins Get(Expression<Func<Stock_Ins, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<Stock_Ins> GetMany(Expression<Func<Stock_Ins, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<Stock_Ins>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<Stock_Ins>> GetManyAsync(Expression<Func<Stock_Ins, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<Stock_Ins> GetAsync(Expression<Func<Stock_Ins, bool>> where)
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

        public Dictionary<string, object> GetStockInInfo(long Id)
        {
            return repository.GetStockInInfo(Id);
        }

        public List<dynamic> GetStockInDetail(long Id)
        {
            return repository.GetStockInDetail(Id);
        }
    }
}
