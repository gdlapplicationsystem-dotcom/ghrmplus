using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace gHRM.Data.Repository
{
   

    public interface IAspNetRoleRepository : IRepository<AspNetRole>
    {
        Task<SSORoleMapping> GetSSORoleMapping(int roleId);
        List<AspNetRole> GetUserRoles();
        Task<AspNetRole> AddNewRole(AspNetRole aspNetRole);

        Task<SSORoleMapping> AddNewSSORole(SSORoleMapping ssoRoleMapping);
        string GetNameById(string Id);
    }
    public class AspNetRoleRepository : RepositoryBaseCodeFirst<AspNetRole>, IAspNetRoleRepository
    {
        public AspNetRoleRepository(IDatabaseFactoryCodeFirst databaseFactory): base(databaseFactory)
        {

        }

        public async Task<SSORoleMapping> GetSSORoleMapping(int roleId)
        {
            try
            {
                var ssoRoleMapping = await DataContext.SSORoleMappings.FirstOrDefaultAsync(r=>r.RoleId== roleId);
                
                return ssoRoleMapping;
            }
            catch 
            {
                return null;
            }
        }

        public List<AspNetRole> GetUserRoles()
        {
            try
            {
                var sqlCommand = $@"
                        SELECT 
                        rl.[Id], 
                        (CASE WHEN rm.ClientRole=0 THEN rl.[Name]+' (Global)' 
                        ELSE ( CASE WHEN rm.SSOClientName='AUTHSERVER.ID_CLIENT_HEALTH_APP' THEN rl.[Name] +' (Health App)'
                        WHEN rm.SSOClientName='AUTHSERVER.ID_CLIENT_ACCOUNTING_APP' THEN rl.[Name] +' (Accounting App)'
                        ELSE  rl.[Name] +' (HR App)' END
                        ) END) AS [Name], 
                        rl.[DefaultLinkURL], rl.[IsActive], rl.[CreatedBy], rl.[CreateDate], rl.[UpdateBy], rl.[UpdateDate]
                        From AspNetRoles rl
                        INNER join SSORoleMapping rm ON CAST(rm.RoleId as NVARCHAR(50)) =rl.Id
                        WHERE rl.IsActive=1
                ";
                var userRoles = DataContext.Database.SqlQuery<AspNetRole>(sqlCommand).ToList();

                return userRoles;
            }
            catch
            {
                return new List<AspNetRole>();
            }
        }

        public async Task<AspNetRole> AddNewRole(AspNetRole aspNetRole)
        {
            try
            {
                DataContext.AspNetRoles.Add(aspNetRole);
                await DataContext.SaveChangesAsync();

                return aspNetRole;
            }
            catch
            {
                return null;
            }
        }

        public async Task<SSORoleMapping> AddNewSSORole(SSORoleMapping ssoRoleMapping)
        {
            try
            {
                DataContext.SSORoleMappings.Add(ssoRoleMapping);
                await DataContext.SaveChangesAsync();

                return ssoRoleMapping;
            }
            catch(Exception ex)
            {
                return null;
            }
        }

        public string GetNameById(string Id)
        {
            return DataContext.AspNetRoles.Where(x => x.Id == Id).Select(x => x.Name).FirstOrDefault();
        }
    }
}
