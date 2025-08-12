using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.DBDetailModels;
using System;
using System.Linq;

namespace gHRM.Data.Repository
{
    public interface ILeaveSellRepository : IRepository<LeaveSell>
    {
        BaseResponse UpdateLeaveSellAdviseStatus(string emmployeeCode, int leaveSellId, int status);
        LeaveSellAdviseInfoModel GetEmployeeWithELAdvise(string emmployeeCode);
    }

    public class LeaveSellRepository : RepositoryBaseCodeFirst<LeaveSell>, ILeaveSellRepository
    {
        public LeaveSellRepository(IDatabaseFactoryCodeFirst databaseFactory) : base(databaseFactory)
        {

        }

        public BaseResponse UpdateLeaveSellAdviseStatus(string emmployeeCode, int leaveSellId, int status)
        {
            
            try
            {
                var sqlCommand = $@"[leave].[LeaveSellAdvise_UpdateStatus] '{emmployeeCode}',{leaveSellId},{status}";
                var response = DataContext.Database.SqlQuery<BaseResponse>(sqlCommand).FirstOrDefault();

                return response;
            }
            catch 
            {
                return new BaseResponse { IsSuccess=false,Message="Error on updating Leave Sell advise"};
            }
        }

        public LeaveSellAdviseInfoModel GetEmployeeWithELAdvise(string emmployeeCode)
        {
            try
            {
                var sqlCommand = $@"[leave].[LeaveAdvise_GetEmployeeWithELAdvise] '{emmployeeCode}'";
                var single = DataContext.Database.SqlQuery<LeaveSellAdviseInfoModel>(sqlCommand).FirstOrDefault();

                return single;
            }
            catch(Exception ex)
            {
                return new LeaveSellAdviseInfoModel { };
            }
        }
    }
}
