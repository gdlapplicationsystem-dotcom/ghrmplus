using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.EmployeePromotion;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using System;
using System.Data.Entity;
using System.Linq;

namespace gHRM.Data.Repository.Promotion
{
    public interface IEmployeePromotionRepository : IRepository<EmployeePromotion>
    {
        EmployeePromotion GetEmployeePromotionByDateRange(long employeeId, DateTime startDate, DateTime endDate);
        BaseResponse ValidatePromotion(long employeeId, int promotionId, DateTime promotionDate);
        void GetDataFromExcelData(string EmployeeCode, string PayrollDesignation, string PromotionType, out long EmployeeId, out int PayrollDesignationId, out int PromotionTypeId);
        bool IsDuplicate(long EmployeeId, long PromotionTypeId, DateTime PromotionDate);
    }

    public class EmployeePromotionRepository : RepositoryBaseCodeFirst<EmployeePromotion>, IEmployeePromotionRepository
    {
        public EmployeePromotionRepository(IDatabaseFactoryCodeFirst databaseFactory) : base(databaseFactory)
        {

        }

        public EmployeePromotion GetEmployeePromotionByDateRange(long employeeId,DateTime startDate, DateTime endDate)
        {
            var single = new EmployeePromotion();
            try
            {
                single = DataContext.EmployeePromotion.Where(x => x.IsActive && !x.IsReviewed
                                    && x.EmployeeId == employeeId
                                    && (
                                        DbFunctions.TruncateTime(x.PromotionDate) >= DbFunctions.TruncateTime(startDate)
                                        && DbFunctions.TruncateTime(x.PromotionDate) <= DbFunctions.TruncateTime(endDate)
                                    )
                                )
                            .FirstOrDefault();
                return single;
            }
            catch (Exception ex)
            {
                return new EmployeePromotion();
            }           
        }

        public BaseResponse ValidatePromotion(long employeeId ,int promotionId, DateTime promotionDate)
        {
            if(promotionId<=0)
                return new BaseResponse { IsSuccess = true };

            var lastPromotion = DataContext.EmployeePromotion
                        .Where(f => 
                            f.EmployeeId == employeeId &&
                            f.IsActive &&
                            f.NextReviewDate > promotionDate)
                        .OrderByDescending(o => o.NextReviewDate).FirstOrDefault();

            if (lastPromotion != null && (((DateTime)lastPromotion.PromotionDate).ToString("dd-MMM-yyyy") == promotionDate.ToString("dd-MMM-yyyy")))
                return new BaseResponse { IsSuccess = false, Message = "PREVIOUS AND NEW PROMOTION DATE Should not be EQUAL" };

            if (lastPromotion != null && (lastPromotion.NextReviewDate > promotionDate)) 
                return new BaseResponse { IsSuccess = false, Message = "NEW PROMOTION DATE Should not Less Than previous NEXT REVIEW DATE" };
            
            return new BaseResponse { IsSuccess = true };
        }

        public void GetDataFromExcelData(string EmployeeCode, string PayrollDesignation, string PromotionType, out long EmployeeId, out int PayrollDesignationId, out int PromotionTypeId)
        {
            EmployeeId = DataContext.Employees.Where(x => x.IsActive && x.EmployeeCode.Trim().ToLower() == EmployeeCode.Trim().ToLower()).Select(x => x.EmployeeId).FirstOrDefault();
            PayrollDesignationId = DataContext.EmployeeDesignations.Where(x => x.IsActive && x.DesignationName.Trim().ToLower() == PayrollDesignation.Trim().ToLower()).Select(x => x.DesignationId).FirstOrDefault();
            PromotionTypeId = DataContext.PromotionType.Where(x => x.IsActive && x.PromotionTypeName.Trim().ToLower() == PromotionType.Trim().ToLower()).Select(x => x.PromotionTypeId).FirstOrDefault();
        }

        public bool IsDuplicate(long EmployeeId, long PromotionTypeId, DateTime PromotionDate)
        {
            return DataContext.EmployeePromotion.Where(x => x.EmployeeId == EmployeeId && x.PromotionTypeId == PromotionTypeId && x.PromotionDate == PromotionDate).Count() > 0;
        }
    }
}
