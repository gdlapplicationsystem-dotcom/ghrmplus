using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IELEncashmentAuthorityRepository : IRepository<ELEncashmentAuthority>
    {

    }
    public class ELEncashmentAuthorityRepository : RepositoryBaseCodeFirst<gHRM.Data.CodeFirstMigration.ELEncashmentAuthority>, IELEncashmentAuthorityRepository
    {
        public ELEncashmentAuthorityRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }


    }
}

