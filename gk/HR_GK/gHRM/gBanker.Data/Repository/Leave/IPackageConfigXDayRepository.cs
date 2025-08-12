using System.Linq;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;

namespace gHRM.Data.Repository
{
    public interface IPackageConfigXDayRepository : IRepository<PackageConfigXDay>
    {
        bool HasDuplicate(PackageConfigXDay PConfig);
    }

    public class PackageConfigXDayRepository : RepositoryBaseCodeFirst<gHRM.Data.CodeFirstMigration.PackageConfigXDay>, IPackageConfigXDayRepository
    {
        public PackageConfigXDayRepository(IDatabaseFactoryCodeFirst databaseFactory) : base(databaseFactory)
        {

        }

        public bool HasDuplicate(PackageConfigXDay PConfig)
        {
            return DataContext.PackageConfigXDays.Where(x => null != x.IsActive && x.IsActive.Value
                && x.PackageID == PConfig.PackageID
                && x.MinimumDay == PConfig.MinimumDay && x.MaximumDay == PConfig.MaximumDay).Count() > 0;
        }
    }
}
