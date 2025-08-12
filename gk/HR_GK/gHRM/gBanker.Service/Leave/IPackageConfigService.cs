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
    public interface IPackageConfigService : IServiceBase<PackageConfig>
    {
        bool IsValidPackageEntry(PackageConfig PConfig, out string Message);
        Dictionary<string, object> GetPackageDetail(int PackageId);
    }

    public class PackageConfigService : IPackageConfigService
    {
        private readonly IPackageConfigRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public PackageConfigService(IPackageConfigRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public bool IsValidPackageEntry(PackageConfig PConfig, out string Message)
        {
            return repository.IsValidPackageEntry(PConfig, out Message);
        }

        public Dictionary<string, object> GetPackageDetail(int PackageId)
        {
            return repository.GetPackageDetail(PackageId);
        }

        public IEnumerable<PackageConfig> GetAll()
        {
            var entities = repository.GetAll().Where(w => w.IsActive == true).OrderBy(c => c.PackageID);
            return entities;
        }

        public PackageConfig GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }
        public PackageConfig Create(PackageConfig objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(PackageConfig objectToUpdate)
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

        public PackageConfig Get(Expression<Func<PackageConfig, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<PackageConfig> GetMany(Expression<Func<PackageConfig, bool>> where)
        {
            var entities = repository.GetMany(where).Where(b => b.IsActive == true);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<PackageConfig>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }

        public virtual async Task<IEnumerable<PackageConfig>> GetManyAsync(Expression<Func<PackageConfig, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }

        public virtual async Task<PackageConfig> GetAsync(Expression<Func<PackageConfig, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion
    }
}
