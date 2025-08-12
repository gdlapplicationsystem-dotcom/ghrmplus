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
using BasicDataAccess;
using System.Data;

namespace gHRM.Service
{
    public interface IStockOutsService : IServiceBase<Stock_Outs>
    {
        string AutoGenerateInvoiceNo(int OfficeId);

        string AutoGenerateInvoiceNo_transfer(int OfficeId);

        bool HASale(Stock_Outs _StockOut, List<Stock_Out_Details> _StockOutDetails, out string Message);
        bool IsStockOutValid(Stock_Outs _Stock_Out, List<Stock_Out_Details> SDetailList, bool IsPaidAmountRequired, out string Message);
        bool IsStockOutValid_transfer(Stock_Outs _Stock_Out, List<Stock_Out_Details> SDetailList, bool IsPaidAmountRequired, out string Message);
        List<dynamic> ReturnableInvoiceNoSearch(long StoreId, string Term);
        List<dynamic> GetStockOutDetailList(long StockOutId);

        Dictionary<string, object> GetStockOutInfo(long Id);
        Dictionary<string, object> GetStockOutInfo_admin(long Id);
        List<dynamic> GetStockOutDetail(long Id);

        Stock_Outs GetByInvoiceNumber(string invoiceNumber);

        List<dynamic> InvoiceNoSearch(long StoreId, string Term);
    }
    public class StockOutsService : IStockOutsService
    {
        private readonly IStockOutsRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public StockOutsService(IStockOutsRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public List<dynamic> GetStockOutDetail(long Id)
        {
            return repository.GetStockOutDetail(Id);
        }
        public string GetAutoInvoiceNoForOutFromReq()
        {
            return repository.GetAutoInvoiceNoForOutFromReq();
        }

        public Dictionary<string, object> GetStockOutInfo(long Id)
        {
            return repository.GetStockOutInfo(Id);
        }
        public List<dynamic> InvoiceNoSearch(long StoreId, string Term)
        {
            return repository.InvoiceNoSearch(StoreId, Term);
        }

        public Dictionary<string, object> GetStockOutInfo_admin(long Id)
        {
            return repository.GetStockOutInfo_admin(Id);
        }

        public string AutoGenerateInvoiceNo(int OfficeId)
        {
            using (var gbData = new gHRMDataAccess())
            {
                DataSet Dt = gbData.GetDataOnDateset("inv.SP_GenerateInvoiceNo", new { OfficeId = OfficeId });
                return Dt.Tables[0].Rows[0]["Code"].ToString();
            }
        }

        public string AutoGenerateInvoiceNo_transfer(int OfficeId)
        {
            using (var gbData = new gHRMDataAccess())
            {
                DataSet Dt = gbData.GetDataOnDateset("inv.SP_GenerateInvoiceNo_transfer", new { OfficeId = OfficeId });
                return Dt.Tables[0].Rows[0]["Code"].ToString();
            }
        }

        public string GetAutoInvoiceNoForOutFromExchange()
        {
            return repository.GetAutoInvoiceNoForOutFromExchange();
        }

        public bool HASale(Stock_Outs _StockOut, List<Stock_Out_Details> _StockOutDetails, out string Message)
        {
            Message = "";
            return repository.HASale(_StockOut, _StockOutDetails, out Message);
        }

        public bool IsStockOutValid(Stock_Outs _Stock_Out, List<Stock_Out_Details> SDetailList, bool IsPaidAmountRequired, out string Message)
        {
            Message = "";

            if (null == _Stock_Out.Invoice_Number || "" == _Stock_Out.Invoice_Number.Trim())
            {
                Message = "Invoice No is required";
                return false;
            }
            if (GetMany(x => x.Invoice_Number == _Stock_Out.Invoice_Number).Any())
            {
                Message = "Duplicate Invoice No exists";
                return false;
            }
            if (null == _Stock_Out.Store_Out_Date)
            {
                Message = "Sale Date is required";
                return false;
            }
            if (_Stock_Out.Store_Out_Date.Value.Date > DateTime.Now.Date)
            {
                Message = "Sale Date can not be greater than Today";
                return false;
            }
            if (IsPaidAmountRequired && (null == _Stock_Out.Paid_Amount || 0 == _Stock_Out.Paid_Amount))
            {
                Message = "Paid Amount is required";
                return false;
            }
            if (null == SDetailList || SDetailList.Count() == 0)
            {
                Message = "Atleast one Item is required for Sale";
                return false;
            }
            if (_Stock_Out.Subtotal_Discount > 0 && SDetailList.Where(x => x.Discount > 0).Count() > 0)
            {
                Message = "Discount can only be applied for either Individual item or on total";
                return false;
            }
            foreach (var SDetail in SDetailList)
            {
                if (0 == SDetail.ItemID)
                {
                    Message = "Item Description is required";
                    return false;
                }
                if (0 == SDetail.Quantity)
                {
                    Message = "Quantity is required";
                }
                else if (SDetail.Quantity < 0)
                {
                    Message = "Quantity must be positive";
                }
                else if (!repository.IsItemStockAvailable(_Stock_Out.Store_Id, SDetail.ItemID, SDetail.Quantity))
                {
                    Message = SDetail.Quantity + " Quantity is not available on Stock";
                }
                else if (0 == SDetail.Sale_Price)
                {
                    Message = "Price is required";
                }
                else if (SDetail.Sale_Price < 0)
                {
                    Message = "Price must be positive";
                }
                else if (SDetail.Discount < 0)
                {
                    Message = "Discount must be positive";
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

        public bool IsStockOutValid_transfer(Stock_Outs _Stock_Out, List<Stock_Out_Details> SDetailList, bool IsPaidAmountRequired, out string Message)
        {
            Message = "";

            if (null == _Stock_Out.Invoice_Number || "" == _Stock_Out.Invoice_Number.Trim())
            {
                Message = "Invoice No is required";
                return false;
            }
            if (GetMany(x => x.Invoice_Number == _Stock_Out.Invoice_Number).Any())
            {
                Message = "Duplicate Invoice No exists";
                return false;
            }
            if (null == _Stock_Out.Store_Out_Date)
            {
                Message = "Sale Date is required";
                return false;
            }
            if (_Stock_Out.Store_Out_Date.Value.Date > DateTime.Now.Date)
            {
                Message = "Sale Date can not be greater than Today";
                return false;
            }
            if (IsPaidAmountRequired && (null == _Stock_Out.Paid_Amount || 0 == _Stock_Out.Paid_Amount))
            {
                Message = "Paid Amount is required";
                return false;
            }
            if (null == SDetailList || SDetailList.Count() == 0)
            {
                Message = "Atleast one Item is required for Sale";
                return false;
            }
            if (_Stock_Out.Subtotal_Discount > 0 && SDetailList.Where(x => x.Discount > 0).Count() > 0)
            {
                Message = "Discount can only be applied for either Individual item or on total";
                return false;
            }
            foreach (var SDetail in SDetailList)
            {
                if (0 == SDetail.ItemID)
                {
                    Message = "Item Description is required";
                    return false;
                }
                if (0 == SDetail.Quantity)
                {
                    Message = "Quantity is required";
                }
                else if (SDetail.Quantity < 0)
                {
                    Message = "Quantity must be positive";
                }
                else if (!repository.IsItemStockAvailable(_Stock_Out.Store_Id, SDetail.ItemID, SDetail.Quantity))
                {
                    Message = SDetail.Quantity + " Quantity is not available on Stock";
                }
                else if (0 == SDetail.Sale_Price)
                {
                    Message = "Price is required";
                }
                else if (SDetail.Sale_Price < 0)
                {
                    Message = "Price must be positive";
                }
                else if (SDetail.Discount < 0)
                {
                    Message = "Discount must be positive";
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

        public List<dynamic> ReturnableInvoiceNoSearch(long StoreId, string Term)
        {
            return repository.ReturnableInvoiceNoSearch(StoreId, Term);
        }

        public List<dynamic> GetStockOutDetailList(long StockOutId)
        {
            return repository.GetStockOutDetailList(StockOutId);
        }

        public IEnumerable<Stock_Outs> GetAll()
        {
            var entities = repository.GetAll().OrderBy(c => c.Id);
            return entities;
        }

        public Stock_Outs GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Stock_Outs Create(Stock_Outs objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Stock_Outs objectToUpdate)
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

        public Stock_Outs Get(Expression<Func<Stock_Outs, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<Stock_Outs> GetMany(Expression<Func<Stock_Outs, bool>> where)
        {
            var entities = repository.GetMany(where);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<Stock_Outs>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<Stock_Outs>> GetManyAsync(Expression<Func<Stock_Outs, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<Stock_Outs> GetAsync(Expression<Func<Stock_Outs, bool>> where)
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


        //Partha modified - 03/07/2025
        public Stock_Outs GetByInvoiceNumber(string invoiceNumber)
        {
            return repository.Get(x => x.Invoice_Number == invoiceNumber);
        }


    }
}
