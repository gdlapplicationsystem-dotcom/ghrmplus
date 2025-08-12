using gHRM.Data.DBDetailModels;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace gHRM.Service
{
    public interface IMultiCategoryService : IServiceBase<MultiCategory>
    {
        IEnumerable<MultiCategory> GetManyWithActiveInActive(Expression<Func<MultiCategory, bool>> where);
    }
    public class MultiCategoryService : IMultiCategoryService
    {
        private readonly IMultiCategoryRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public MultiCategoryService(IMultiCategoryRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<MultiCategory> GetAll()
        {
            var entities = repository.GetAll().OrderBy(c => c.MultiCategoryID);
            return entities;
        }

        public MultiCategory GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public MultiCategory Create(MultiCategory objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(MultiCategory objectToUpdate)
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
        public bool IsValidMultiCategory(MultiCategory MultiCategory)
        {
            var entity = repository.Get(p => p.MultiCategoryID == MultiCategory.MultiCategoryID);
            return entity == null ? true : false; ;
        }


       
        public bool Inactivate(long id, DateTime? inactiveDate)
        {
            var obj = repository.GetById(id);
            if (obj != null)
            {
                obj.IsActive = false;
                obj.UpdateDate = inactiveDate;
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
                var isActive = true;
                if (isActive == true)
                {
                    return false;
                }
            }

            return true;
        }
        public MultiCategory GetByIdLong(long id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<MultiCategory> GetMany(Expression<Func<MultiCategory, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        public IEnumerable<MultiCategory> GetManyWithActiveInActive(Expression<Func<MultiCategory, bool>> where)
        {
            var entities = repository.GetMany(where);
            return entities;
        }
        public MultiCategory Get(Expression<Func<MultiCategory, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<MultiCategory>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<MultiCategory>> GetManyAsync(Expression<Func<MultiCategory, bool>> where)
        {
            throw new NotImplementedException();
        }

        public Task<MultiCategory> GetAsync(Expression<Func<MultiCategory, bool>> where)
        {
            throw new NotImplementedException();
        }
    }
}
