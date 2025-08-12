#region Usings

using gHRM.Service.PF;
using gHRM.Service.StoreProcedure;
using gHRM.Web.ViewModels.PF;
using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

#endregion

namespace gHRM.Web.Controllers
{
    public class PFProfitDistributionProcessController : BaseController
    {
        #region Usings

        private readonly IProcessLogService processLogService;
        private readonly IYearEndProcessLogService yearEndProcessLogService;
        private readonly IProfitDistProcessLogService profitDistProcessLogService;
        private readonly IOrganizationSetupService orgSetupService;
        private readonly IProfitDeclarationService profitDeclarationService;
        private readonly IEmployeeSPService employeeSPService;
        private readonly int transactionCategoryId = 3; //Contribution Interest

        #endregion

        #region Ctor
        public PFProfitDistributionProcessController(IProcessLogService processLogService, IYearEndProcessLogService yearEndProcessLogService, IProfitDistProcessLogService profitDistProcessLogService, IOrganizationSetupService orgSetupService, IProfitDeclarationService profitDeclarationService, IEmployeeSPService employeeSPService)
        {
            this.processLogService = processLogService;
            this.yearEndProcessLogService = yearEndProcessLogService;
            this.profitDistProcessLogService = profitDistProcessLogService;
            this.orgSetupService = orgSetupService;
            this.profitDeclarationService = profitDeclarationService;
            this.employeeSPService = employeeSPService;
        }
        #endregion

        #region Process

        //Addition: Add another option- Already distributed
        public ActionResult Create()
        {
            int profitStartYear = 0;
            int profitEndYear = 0;

            var model = new ProfitDistributionProcessViewModel();

            //get organization setup from [gcpf.OrganizationSetup]
            var objOrgSetup = orgSetupService.GetMany(x => x.IsDeleted == false && x.IsActive == true).FirstOrDefault();

            if (objOrgSetup == null)
            {
                model.IsValidDistribution = false; model.Message = "Previous year did not ended";
                return View(model);
            }

            //get year end process log from [gcpf.YearEndProcessLog]
            var objYearEndProcessLog = yearEndProcessLogService.GetMany(x => x.IsDeleted == false && x.IsProcessed == true).ToList();

            if (!objYearEndProcessLog.Any())
            {
                model.IsValidDistribution = false; model.Message = "No Year ended yet";
                return View(model);
            }

            profitStartYear = objOrgSetup.YearStartDate.AddYears(-1).Year;
            profitEndYear = objOrgSetup.YearEndDate.AddYears(-1).Year;

            var objyEndProcessLog = objYearEndProcessLog.FirstOrDefault(x => x.YearStartDate.Year == profitStartYear && x.YearEndDate.Year == profitEndYear);

            if (profitStartYear <= 0)
            {
                model.IsValidDistribution = false; model.Message = "Previous year did not ended";
                return View(model);
            }

            //get profit declaration from [gcpf.ProfitDeclaration]
            var profitDeclaration = profitDeclarationService.GetMany(x =>!x.IsDeleted && x.IsDeclared
                                                        && x.YearStartDate.Year == profitStartYear)
                                                        .FirstOrDefault();
            if (profitDeclaration == null)
            {
                model.IsValidDistribution = false; model.Message = "Profit has not been declared yet";
                return View(model);
            }

            model.DistributionYear =$@"{objOrgSetup.YearStartDate.AddYears(-1).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)} to {objOrgSetup.YearEndDate.AddYears(-1).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)}";
            model.TransactionDate = objOrgSetup.YearStartDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            model.ProfitRate = Math.Round(profitDeclaration.InduceRate, 2).ToString();
            model.IsValidDistribution = true;
            model.Message = "Successfull- You can distribute.";

            return View(model);
        }

        public JsonResult ProcessProfitDistribution(string distributionYear, string transDate)
        {
            bool isProcessed = false;

            var model = new ProfitDistributionProcessViewModel();
            try
            {
                DateTime yearStarDate = Convert.ToDateTime(distributionYear.Split(new string[] { "to" }, StringSplitOptions.None)[0].Trim());
                DateTime yearEndDate = Convert.ToDateTime(distributionYear.Split(new string[] { "to" }, StringSplitOptions.None)[1].Trim());

                //Checking Day Ending Status from [gcpf.ProcessLog]
                var processLog = processLogService.GetLastProcessLog();

                if (processLog == null)
                    return Json(new { message = "Please Check Process Log" }, JsonRequestBehavior.AllowGet);

                if (!processLog.IsOpen)
                    return Json(new { message = "Day Closed, please Open day and then start Profit distribution " }, JsonRequestBehavior.AllowGet);

                //Checking Profit DIstribution Status
                string message = string.Empty;

                bool isValid = profitDistProcessLogService.IsValidYearForprofitDist(yearStarDate, yearEndDate, out message);
                if (!isValid)
                    return Json(new { message = message }, JsonRequestBehavior.AllowGet);

                model.TransCategoryId = transactionCategoryId;
                model.TransactionDate = processLog.StartDate.ToString();
                model.CreateUser = Convert.ToInt64(LoggedInEmployeeId.ToString());
                model.CreateDate = DateTime.Now;

                DistributionProfit(model);

                var objProDisProcessLog = profitDistProcessLogService.GetMany(x => x.YearStartDate.Date == yearStarDate.Date && x.YearEndDate.Date == yearEndDate.Date && x.IsDeleted == false).OrderByDescending(x => x.YearStartDate).FirstOrDefault();
                if (objProDisProcessLog != null)
                    isProcessed = objProDisProcessLog.IsProcessed;
            }
            catch (Exception ex)
            {
                return Json(new { message = "Sorry for inconvenience! please try again later", status = "nok", IsProcessed = isProcessed }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { message = "Processed Successfully", status = "ok", IsProcessed = isProcessed }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Private Methods

        private void DistributionProfit(ProfitDistributionProcessViewModel model)
        {
            var param = new
            {
                TransCategoryId = model.TransCategoryId,
                TransactionDate = Convert.ToDateTime(model.TransactionDate),
                CreateUser = model.CreateUser,
                CreateDate = model.CreateDate
            };
            var val = employeeSPService.GetDataWithParameter(param, "gcpf.SP_YS_ProcessProfitDistribution");
        }

        #endregion
    }
}
