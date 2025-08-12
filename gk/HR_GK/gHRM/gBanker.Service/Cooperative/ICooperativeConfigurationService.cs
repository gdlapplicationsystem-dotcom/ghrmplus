using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Cooperative;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.CodeFirstMigration.WelfareFund;
using gHRM.Data.DBDetailModels.Cooperative;
using gHRM.Data.Repository.Cooperative;
using gHRM.Data.Repository.WelfareFund;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace gHRM.Service.Cooperative
{
    public interface ICooperativeConfigurationService
    {
        IEnumerable<CooperativeConfiguration> GetAll();
        CooperativeConfiguration GetById(int id);
        IEnumerable<DBEmployeeWiseCooperativeConfigurationDetailModel> GetEmployeeWiseCooperativeConfigurationListing(int collectionYear, int collectionMonth);
        GlobalResponse<CooperativeConfiguration> Create(CooperativeConfiguration objectToCreate);
        GlobalResponse<CooperativeConfiguration> Update(CooperativeConfiguration objectToUpdate);
        bool CheckDuplicateCooperativeConfiguration(CooperativeConfiguration employeeGuarantorInformation);
    }
    public class CooperativeConfigurationService : ICooperativeConfigurationService
    {
        private readonly ICooperativeConfigurationRepository repository;
        private readonly IUnitOfWorkCodeFirst unitOfWork;

        public CooperativeConfigurationService(ICooperativeConfigurationRepository repository,
            IUnitOfWorkCodeFirst unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }


        public IEnumerable<CooperativeConfiguration> GetAll()
        {
            var listing = new List<CooperativeConfiguration>();
            using (var db = new gHRMDBContext())
            {
                listing = db.CooperativeConfigurations.Where(f => f.IsActive)
                    .AsParallel().ToList();
            }

            return listing;
        }

        public CooperativeConfiguration GetById(int id)
        {
            var single = new CooperativeConfiguration();
            using (var db = new gHRMDBContext())
            {
                single = db.CooperativeConfigurations
                    .FirstOrDefault(f => f.CooperativeConfigurationId == id);
            }

            return single;
        }

        public bool CheckDuplicateCooperativeConfiguration(CooperativeConfiguration employeeGuarantorInformation)
        {
            var isDuplicate = false;
            using (var db = new gHRMDBContext())
            {
                isDuplicate = db.CooperativeConfigurations
                    .Any(p => p.IsActive
                            && p.EmployeeId == employeeGuarantorInformation.EmployeeId
                            && p.CollectionYear == employeeGuarantorInformation.CollectionYear
                            && p.CollectionMonth == employeeGuarantorInformation.CollectionMonth
                            );
            }

            return isDuplicate;
        }

        public IEnumerable<DBEmployeeWiseCooperativeConfigurationDetailModel>
            GetEmployeeWiseCooperativeConfigurationListing(int collectionYear, int collectionMonth)
        {
            var listing = new List<DBEmployeeWiseCooperativeConfigurationDetailModel>();

            using (var db = new gHRMDBContext())
            {
                var sqlCommand = $@"[dbo].[CooperativeConfiguration_GetEmployeeWiseCooperativeConfiguration]
                                {collectionYear},
                                {collectionMonth}";

                listing = db.Database.SqlQuery<DBEmployeeWiseCooperativeConfigurationDetailModel>(sqlCommand)
                    .AsParallel().ToList();
            }

            return listing;
        }

        public GlobalResponse<CooperativeConfiguration> Create(CooperativeConfiguration objectToCreate)
        {
            var response = new GlobalResponse<CooperativeConfiguration>();
            var currentDate = DateTime.Now;
            try
            {
                using (var db = new gHRMDBContext())
                {
                    objectToCreate.CreateDate = currentDate;
                    db.CooperativeConfigurations.Add(objectToCreate);

                    db.SaveChanges();

                    response.IsSuccess = true;
                    response.Message = "Success, Added Cooperative Configuration";
                    response.Result = objectToCreate;
                }

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
                response.Result = objectToCreate;
            }

            return response;
        }
        public GlobalResponse<CooperativeConfiguration> Update(CooperativeConfiguration objectToUpdate)
        {
            var response = new GlobalResponse<CooperativeConfiguration>();
            var isOperationSuccess = true;
            var currentDate = DateTime.Now;
            try
            {
                using (var db = new gHRMDBContext())
                {
                    var updateCooperativeConfiguration = db.CooperativeConfigurations
                        .FirstOrDefault(f => f.CooperativeConfigurationId == objectToUpdate.CooperativeConfigurationId
                        && f.EmployeeId == objectToUpdate.EmployeeId);

                    if (updateCooperativeConfiguration == null)
                    {
                        isOperationSuccess = false;
                        response.IsSuccess = false;
                        response.Message = "Warning, Cooperative Configuration not exist";
                        response.Result = null;
                    }

                    var oldCollectionAmount = updateCooperativeConfiguration.CollectionAmount;

                    if (isOperationSuccess)
                    {
                        updateCooperativeConfiguration.CollectionAmount = objectToUpdate.CollectionAmount;
                        updateCooperativeConfiguration.UpdateUser = objectToUpdate.UpdateUser;
                        updateCooperativeConfiguration.UpdateDate = currentDate;
                        
                        var newCooperativeHistory = PopulatedCooperationHistory(objectToUpdate, currentDate, oldCollectionAmount);

                        //let's add into history table
                        db.CooperativeHistorys.Add(newCooperativeHistory);

                        db.SaveChanges();

                        response.IsSuccess = true;
                        response.Message = "Success, Updated Cooperative Configuration";
                        response.Result = objectToUpdate;
                    }
                }

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
                response.Result = objectToUpdate;
            }

            return response;
        }

        private CooperativeHistory PopulatedCooperationHistory(CooperativeConfiguration objectToUpdate, DateTime currentDate, decimal oldCollectionAmount)
        {
            return new CooperativeHistory
            {
                CooperativeConfigurationId = objectToUpdate.CooperativeConfigurationId,
                EmployeeId = objectToUpdate.EmployeeId,
                CollectionAmount = oldCollectionAmount,
                CollectionHistoryDate = currentDate,
                CreateUser = Convert.ToInt64(objectToUpdate.UpdateUser),
                CreateDate = currentDate
            };
        }
    }
}
