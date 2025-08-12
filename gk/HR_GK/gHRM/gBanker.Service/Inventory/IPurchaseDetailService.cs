using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Db;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using gHRM.Data.DBDetailModels;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Service
{
    public interface IPurchaseDetailService : IServiceBase<PurchaseDetails>
    {
    }
    public class PurchaseDetailService : IPurchaseDetailService
    {
        private readonly IPurchaseDetailRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;
        public PurchaseDetailService(IPurchaseDetailRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<PurchaseDetails> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public PurchaseDetails GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public PurchaseDetails Create(PurchaseDetails objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(PurchaseDetails objectToUpdate)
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
            //throw new NotImplementedException();
            unitOfWork.Commit();
        }
        public bool IsValidInv_Items(PurchaseDetails obj)
        {
            var entity = repository.Get(p => p.Id == obj.Id);
            return entity == null ? true : false; ;
        }


        public IEnumerable<PurchaseDetails> SearchInv_Items()
        {
            return repository.GetMany(g => g.IsActive == true).OrderBy(g => g.Id);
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
        public PurchaseDetails GetByIdLong(long id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<PurchaseDetails> GetMany(Expression<Func<PurchaseDetails, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public PurchaseDetails Get(Expression<Func<PurchaseDetails, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PurchaseDetails>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PurchaseDetails>> GetManyAsync(Expression<Func<PurchaseDetails, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<PurchaseDetails> GetAsync(Expression<Func<PurchaseDetails, bool>> where)
        {
            throw new NotImplementedException();
        }
    }
}
