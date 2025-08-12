using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;

namespace gHRM.Data.Repository
{
    public interface ILeaveApproverXNotificationRepository : IRepository<LeaveApproverXNotification>
    {
    }

    public class LeaveApproverXNotificationRepository : RepositoryBaseCodeFirst<LeaveApproverXNotification>, ILeaveApproverXNotificationRepository
    {
        public LeaveApproverXNotificationRepository(IDatabaseFactoryCodeFirst databaseFactory) : base(databaseFactory)
        {

        }
    }
}
