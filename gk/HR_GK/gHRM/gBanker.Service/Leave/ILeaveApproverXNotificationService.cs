using gHRM.Core.Common;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Service
{
    public interface ILeaveApproverXNotificationService : IServiceBase<LeaveApproverXNotification>
    {
    }
    public class LeaveApproverXNotificationService : ILeaveApproverXNotificationService
    {
        private readonly ILeaveApproverXNotificationRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public LeaveApproverXNotificationService(ILeaveApproverXNotificationRepository repository, IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public IEnumerable<LeaveApproverXNotification> GetAll()
        {
            var entities = repository.GetAll().OrderBy(c => c.Id);
            return entities;
        }

        public LeaveApproverXNotification GetById(int id)
        {
            var entity = repository.GetById(id);
            return entity;
        }

        public LeaveApproverXNotification Create(LeaveApproverXNotification objectToCreate)
        {
            repository.Add(objectToCreate);
            Save();
            return objectToCreate;
        }

        public void Update(LeaveApproverXNotification objectToUpdate)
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
            throw new NotImplementedException(); ;
        }


        public bool IsContinued(long id)
        {
            throw new NotImplementedException();
        }

        public LeaveApproverXNotification Get(Expression<Func<LeaveApproverXNotification, bool>> where)
        {
            var entities = repository.Get(where);
            return entities;
        }
        public IEnumerable<LeaveApproverXNotification> GetMany(Expression<Func<LeaveApproverXNotification, bool>> where)
        {
            var entities = repository.GetMany(where);
            return entities;
        }

        #region Asyc
        public virtual async Task<IEnumerable<LeaveApproverXNotification>> GetAllAsync()
        {

            return await repository.GetAllAsync();
        }


        public virtual async Task<IEnumerable<LeaveApproverXNotification>> GetManyAsync(Expression<Func<LeaveApproverXNotification, bool>> where)
        {
            return await repository.GetManyAsync(where);
        }

        public virtual async Task<LeaveApproverXNotification> GetAsync(Expression<Func<LeaveApproverXNotification, bool>> where)
        {
            return await repository.GetAsync(where);
        }
        #endregion

    }
}

