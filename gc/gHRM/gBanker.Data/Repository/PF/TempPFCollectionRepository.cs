using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.PF;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.Repository.PF
{
    public interface ITempPFCollectionRepository : IRepository<TempPFCollection>
    {
        bool AddBulk(List<TempPFCollection> objs);
    }
    //public class TempPFCollectionRepository : PFRepositoryBaseCodeFirst<TempPFCollection>, ITempPFCollectionRepository
    public class TempPFCollectionRepository : RepositoryBaseCodeFirst<TempPFCollection>, ITempPFCollectionRepository
    {
        public TempPFCollectionRepository(IDatabaseFactoryCodeFirst databaseFactory) : base(databaseFactory)
        { }
        //public bool AddBulk(List<TempPFCollection> objs)
        //{
        //    DataContext.TempPFCollections.AddRange(objs);
        //    DataContext.SaveChanges();
        //    return true;
        //}


        //public bool AddBulk(List<TempPFCollection> objs)
        //{
        //    try
        //    {
        //        foreach (var obj in objs)
        //        {
        //            // Define the stored procedure and parameters
        //            string sql = @"
        //        EXEC [dbo].[InsertTempPFCollection] 
        //            @EmployeeId, 
        //            @PFDistributionMonth, 
        //            @PFDistributionYear, 
        //            @OfficeID, 
        //            @PFDistributionDate, 
        //            @EmployeeContribution, 
        //            @OfficeContribution, 
        //            @PFLoanID, 
        //            @PFLoanPrincipalColl, 
        //            @PFLoanInterestColl, 
        //            @PFLoanInterestCharge, 
        //            @PFLoanCollection, 
        //            @CLLoanID, 
        //            @CLLoanPrincipalColl, 
        //            @CLLoanInterestColl, 
        //            @CLLoanInterestCharge, 
        //            @CLLoanCollection, 
        //            @ApprovedBy, 
        //            @ApprovedDate";

        //            // Handle nullable values for DateTime and other fields
        //            var pfDistributionDate = obj.PFDistributionDate == DateTime.MinValue ? (object)DBNull.Value : obj.PFDistributionDate;
        //            var approvedDate = obj.ApprovedDate == DateTime.MinValue ? (object)DBNull.Value : obj.ApprovedDate;
        //            var pfLoanId = obj.PFLoanID.HasValue ? (object)obj.PFLoanID.Value : DBNull.Value;
        //            var clLoanId = obj.CLLoanID.HasValue ? (object)obj.CLLoanID.Value : DBNull.Value;

        //            // Execute the stored procedure with parameters
        //            DataContext.Database.ExecuteSqlCommand(sql,
        //                new SqlParameter("@EmployeeId", obj.EmployeeId),
        //                new SqlParameter("@PFDistributionMonth", obj.PFDistributionMonth),
        //                new SqlParameter("@PFDistributionYear", obj.PFDistributionYear),
        //                new SqlParameter("@OfficeID", obj.OfficeID),
        //                new SqlParameter("@PFDistributionDate", pfDistributionDate),
        //                new SqlParameter("@EmployeeContribution", obj.EmployeeContribution.HasValue ? (object)obj.EmployeeContribution.Value : DBNull.Value),
        //                new SqlParameter("@OfficeContribution", obj.OfficeContribution.HasValue ? (object)obj.OfficeContribution.Value : DBNull.Value),
        //                new SqlParameter("@PFLoanID", pfLoanId),
        //                new SqlParameter("@PFLoanPrincipalColl", obj.PFLoanPrincipalColl.HasValue ? (object)obj.PFLoanPrincipalColl.Value : DBNull.Value),
        //                new SqlParameter("@PFLoanInterestColl", obj.PFLoanInterestColl.HasValue ? (object)obj.PFLoanInterestColl.Value : DBNull.Value),
        //                new SqlParameter("@PFLoanInterestCharge", obj.PFLoanInterestCharge.HasValue ? (object)obj.PFLoanInterestCharge.Value : DBNull.Value),
        //                new SqlParameter("@PFLoanCollection", obj.PFLoanCollection.HasValue ? (object)obj.PFLoanCollection.Value : DBNull.Value),
        //                new SqlParameter("@CLLoanID", clLoanId),
        //                new SqlParameter("@CLLoanPrincipalColl", obj.CLLoanPrincipalColl.HasValue ? (object)obj.CLLoanPrincipalColl.Value : DBNull.Value),
        //                new SqlParameter("@CLLoanInterestColl", obj.CLLoanInterestColl.HasValue ? (object)obj.CLLoanInterestColl.Value : DBNull.Value),
        //                new SqlParameter("@CLLoanInterestCharge", obj.CLLoanInterestCharge.HasValue ? (object)obj.CLLoanInterestCharge.Value : DBNull.Value),
        //                new SqlParameter("@CLLoanCollection", obj.CLLoanCollection.HasValue ? (object)obj.CLLoanCollection.Value : DBNull.Value),
        //                new SqlParameter("@ApprovedBy", obj.ApprovedBy.HasValue ? (object)obj.ApprovedBy.Value : DBNull.Value),
        //                new SqlParameter("@ApprovedDate", approvedDate)
        //            );
        //        }

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle exceptions (e.g. logging)
        //        Console.WriteLine($"Error: {ex.Message}");
        //        return false;
        //    }
        //}



        public bool AddBulk(List<TempPFCollection> objs)
        {
            try
            {
                foreach (var obj in objs)
                {
                    // Define the stored procedure and parameters
                    string sql = @"
                    EXEC [dbo].[InsertTempPFCollection] 
                    @EmployeeId, 
                    @PFDistributionMonth, 
                    @PFDistributionYear, 
                    @OfficeID, 
                    @PFDistributionDate, 
                    @EmployeeContribution, 
                    @OfficeContribution, 
                    @PFLoanID, 
                    @PFLoanPrincipalColl, 
                    @PFLoanInterestColl, 
                    @PFLoanInterestCharge, 
                    @PFLoanCollection, 
                    @CLLoanID, 
                    @CLLoanPrincipalColl, 
                    @CLLoanInterestColl, 
                    @CLLoanInterestCharge, 
                    @CLLoanCollection, 
                    @ApprovedBy, 
                    @ApprovedDate";

                    // Prepare parameters with DBNull handling for nullable values
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@EmployeeId", obj.EmployeeId),
                new SqlParameter("@PFDistributionMonth", obj.PFDistributionMonth),
                new SqlParameter("@PFDistributionYear", obj.PFDistributionYear),
                new SqlParameter("@OfficeID", obj.OfficeID),
                new SqlParameter("@PFDistributionDate", obj.PFDistributionDate != DateTime.MinValue ? (object)obj.PFDistributionDate : DBNull.Value),
                new SqlParameter("@EmployeeContribution", obj.EmployeeContribution.HasValue ? (object)obj.EmployeeContribution.Value : DBNull.Value),
                new SqlParameter("@OfficeContribution", obj.OfficeContribution.HasValue ? (object)obj.OfficeContribution.Value : DBNull.Value),
                new SqlParameter("@PFLoanID", obj.PFLoanID.HasValue ? (object)obj.PFLoanID.Value : DBNull.Value),
                new SqlParameter("@PFLoanPrincipalColl", obj.PFLoanPrincipalColl.HasValue ? (object)obj.PFLoanPrincipalColl.Value : DBNull.Value),
                new SqlParameter("@PFLoanInterestColl", obj.PFLoanInterestColl.HasValue ? (object)obj.PFLoanInterestColl.Value : DBNull.Value),
                new SqlParameter("@PFLoanInterestCharge", obj.PFLoanInterestCharge.HasValue ? (object)obj.PFLoanInterestCharge.Value : DBNull.Value),
                new SqlParameter("@PFLoanCollection", obj.PFLoanCollection.HasValue ? (object)obj.PFLoanCollection.Value : DBNull.Value),
                new SqlParameter("@CLLoanID", obj.CLLoanID.HasValue ? (object)obj.CLLoanID.Value : DBNull.Value),
                new SqlParameter("@CLLoanPrincipalColl", obj.CLLoanPrincipalColl.HasValue ? (object)obj.CLLoanPrincipalColl.Value : DBNull.Value),
                new SqlParameter("@CLLoanInterestColl", obj.CLLoanInterestColl.HasValue ? (object)obj.CLLoanInterestColl.Value : DBNull.Value),
                new SqlParameter("@CLLoanInterestCharge", obj.CLLoanInterestCharge.HasValue ? (object)obj.CLLoanInterestCharge.Value : DBNull.Value),
                new SqlParameter("@CLLoanCollection", obj.CLLoanCollection.HasValue ? (object)obj.CLLoanCollection.Value : DBNull.Value),
                new SqlParameter("@ApprovedBy", obj.ApprovedBy.HasValue ? (object)obj.ApprovedBy.Value : DBNull.Value),
                new SqlParameter("@ApprovedDate", obj.ApprovedDate.HasValue ? (object)obj.ApprovedDate.Value : DBNull.Value)
            };

                    // Execute the stored procedure with parameters
                    DataContext.Database.ExecuteSqlCommand(sql, parameters.ToArray());
                }

                return true;
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g. logging)
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }


    }
}

    
