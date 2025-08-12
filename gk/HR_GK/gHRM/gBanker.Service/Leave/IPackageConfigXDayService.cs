using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

using gHRM.Core.Common;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.Repository;


namespace gHRM.Service
{
    public interface IPackageConfigXDayService : IServiceBase<PackageConfigXDay>
    {
        bool HasDuplicate(PackageConfigXDay PConfig);
    }

    public class PackageConfigXDayService : IPackageConfigXDayService
    {
        private readonly IPackageConfigXDayRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public PackageConfigXDayService(IPackageConfigXDayRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public bool HasDuplicate(PackageConfigXDay PConfig)
        {
            return repository.HasDuplicate(PConfig);
        }

        public IEnumerable<PackageConfigXDay> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.PackageID);
            return entities;
        }

        public PackageConfigXDay GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }
        public PackageConfigXDay Create(PackageConfigXDay objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(PackageConfigXDay objectToUpdate)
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
            throw new NotImplementedException();
        }
        public bool IsContinued(long id)
        {
            throw new NotImplementedException();
        }

        public PackageConfigXDay Get(Expression<Func<PackageConfigXDay, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<PackageConfigXDay> GetMany(Expression<Func<PackageConfigXDay, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<PackageConfigXDay>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<PackageConfigXDay>> GetManyAsync(Expression<Func<PackageConfigXDay, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }

        public virtual async Task<PackageConfigXDay> GetAsync(Expression<Func<PackageConfigXDay, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion
    }
}
