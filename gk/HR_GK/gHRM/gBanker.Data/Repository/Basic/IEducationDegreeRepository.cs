using System;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using System.Collections.Generic;

namespace gHRM.Data.Repository
{
    public interface IEducationDegreeRepository : IRepository<EducationDegree>
    {        

    }
    public class EducationDegreeRepository : RepositoryBaseCodeFirst<EducationDegree>, IEducationDegreeRepository
    {
        public EducationDegreeRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }


    }
}
