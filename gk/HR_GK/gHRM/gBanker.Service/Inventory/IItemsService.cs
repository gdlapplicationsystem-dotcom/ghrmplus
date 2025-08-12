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
using System.Data;
using BasicDataAccess;

namespace gHRM.Service
{
    public interface IItemsService : IServiceBase<Items>
    {
        List<dynamic> GetItemAutocomplete(string Term);
        List<dynamic> GetItemAll(int ManufacturerId = 0);
        DataSet GetDataWithParameter<TParamOType>(TParamOType target, string storeProcedureName) where TParamOType : class;
        string AutoGenerateCode();
    }
    public class ItemsService : IItemsService
    {
        private readonly IItemsRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public ItemsService(IItemsRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public List<dynamic> GetItemAutocomplete(string Term)
        {
            return repository.GetItemAutocomplete(Term);
        }

        public List<dynamic> GetItemAll(int ManufacturerId = 0)
        {
            return repository.GetItemAll(ManufacturerId);
        }

        public DataSet GetDataWithParameter<TParamOType>(TParamOType target, string storeProcedureName) where TParamOType : class
        {
            using (var gbData = new gHRMDataAccess())
            {
                return gbData.GetDataOnDateset(storeProcedureName, target);
            }
        }

        public string AutoGenerateCode()
        {
            using (var gbData = new gHRMDataAccess())
            {
                DataSet Dt = gbData.GetDataOnDateset("inv.SP_GenerateItemCode", new { });
                return Dt.Tables[0].Rows[0]["Code"].ToString();
            }
        }

        public IEnumerable<Items> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public Items GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public Items Create(Items objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(Items objectToUpdate)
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

        public Items Get(Expression<Func<Items, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<Items> GetMany(Expression<Func<Items, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<Items>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<Items>> GetManyAsync(Expression<Func<Items, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }
        public virtual async Task<Items> GetAsync(Expression<Func<Items, bool>> where)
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
