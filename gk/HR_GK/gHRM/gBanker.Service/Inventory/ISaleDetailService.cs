using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Expressions;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Service
{
    public interface ISaleDetailService : IServiceBase<SaleDetail>
    {
    }
    public class SaleDetailService : ISaleDetailService
    {
        private readonly ISaleDetailRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;
        public SaleDetailService(ISaleDetailRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<SaleDetail> GetAll()
        {
            var entities = repository.GetMany(g => g.IsActive == true).OrderBy(c => c.Id);
            return entities;
        }

        public SaleDetail GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public SaleDetail Create(SaleDetail objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(SaleDetail objectToUpdate)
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
        public bool IsValidInv_Items(SaleDetail obj)
        {
            var entity = repository.Get(p => p.Id == obj.Id);
            return entity == null ? true : false; ;
        }


        public IEnumerable<SaleDetail> SearchInv_Items()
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
        public SaleDetail GetByIdLong(long id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<SaleDetail> GetMany(Expression<Func<SaleDetail, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public SaleDetail Get(Expression<Func<SaleDetail, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<SaleDetail>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<SaleDetail>> GetManyAsync(Expression<Func<SaleDetail, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<SaleDetail> GetAsync(Expression<Func<SaleDetail, bool>> where)
        {
            throw new NotImplementedException();
        }
    }
}
