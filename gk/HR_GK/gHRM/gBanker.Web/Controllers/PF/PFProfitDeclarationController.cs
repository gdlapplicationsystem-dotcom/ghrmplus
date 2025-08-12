#region Usings

using gHRM.Data.CodeFirstMigration.PF;
using gHRM.Service.PF;
using gHRM.Web.ViewModels.PF;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc; 

#endregion

namespace gHRM.Web.Controllers
{
    public class PFProfitDeclarationController : BaseController
    {
        #region Private Methods
        private readonly IProfitDeclarationService profitDeclarationService;

        #endregion

        #region Ctor
        public PFProfitDeclarationController(IProfitDeclarationService profitDeclarationService)
        {
            this.profitDeclarationService = profitDeclarationService;
        }
        #endregion

        #region Listings
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetProfitDeclarationList(int jtStartIndex = 0, int jtPageSize = 0, string jtSorting = "", string filterColumn = "", string filterValue = "", string Id = "")
        {
            try
            {
                var objProfitDeclarationList = new List<ProfitDeclaration>();

                //get profit declaration from [gcpf.ProfitDeclaration]
                if (string.IsNullOrEmpty(Id))
                    objProfitDeclarationList = profitDeclarationService.GetMany(x => x.IsDeleted == false).OrderByDescending(x => x.YearStartDate).ToList();

                var List_ViewModel = objProfitDeclarationList.AsEnumerable()
                      .Select(row => new ProfitDeclarationViewModel
                      {
                          DeclararionId = row.DeclararionId.ToString(),
                          DeclarationYear = row.YearStartDate != null ? row.YearStartDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : string.Empty + " - " + row.YearEndDate != null ? row.YearEndDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) : string.Empty,
                          Profit = Math.Round(row.Profit, 2).ToString(),
                          ProfitRate = Math.Round(row.ProfitRate, 2).ToString(),
                          InduceRate = Math.Round(row.InduceRate, 2).ToString(),
                          IsDeclared = row.IsDeclared

                      }).ToList();

                var currentPageRecords = List_ViewModel.ToList().Skip(jtStartIndex).Take(jtPageSize);
                return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = List_ViewModel.LongCount(), JsonRequestBehavior.AllowGet });
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        #endregion
        
        #region Edit

        public ActionResult Edit(int id)
        {
            var model = new ProfitDeclarationViewModel();
            
            var profitDeclaration = profitDeclarationService.GetById(id);
            if (profitDeclaration != null)
            {
                model.DeclararionId = profitDeclaration.DeclararionId.ToString();

                model.DeclarationYear = profitDeclaration.YearStartDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) + " - " + profitDeclaration.YearEndDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

                model.Profit = Math.Round(profitDeclaration.Profit, 2).ToString();
                model.ProfitRate = Math.Round(profitDeclaration.ProfitRate, 2).ToString();
                model.InduceRate = Math.Round(profitDeclaration.InduceRate, 2).ToString();
                model.IsDeclared = profitDeclaration.IsDeclared;

                bool isValid = isValidForEdit(profitDeclaration.YearStartDate.Year);
                if (isValid)
                    model.IsInduceRateReadonly = false;
                else
                    model.IsInduceRateReadonly = true;
            }

            return View(model);
        }

        public JsonResult UpdateProfitDeclaration(int declararionId, string induceRate, bool isDeclared)
        {
            try
            {
                ProfitDeclaration objProfitDeclaration = profitDeclarationService.GetById(declararionId);
                if (objProfitDeclaration == null)
                    return Json(new { message = "Does not exist" }, JsonRequestBehavior.AllowGet);

                bool isValid = isValidForEdit(objProfitDeclaration.YearStartDate.Year);
                if (!isValid)
                    return Json(new { message = "You are trying to edit back dated induce rate" }, JsonRequestBehavior.AllowGet);

                objProfitDeclaration.DeclararionId = declararionId;
                objProfitDeclaration.InduceRate = Convert.ToDecimal(induceRate);
                objProfitDeclaration.IsDeclared = isDeclared;

                objProfitDeclaration.UpdateUser = Convert.ToInt64(LoggedInEmployeeId.ToString());
                objProfitDeclaration.UpdateDate = DateTime.Now;
                profitDeclarationService.Update(objProfitDeclaration);
            }
            catch
            {
                return Json(new { message = "Sorry for inconvenience! please try again later" }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { message = "Updated Successfully" }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Private Methods  

        private bool isValidForEdit(int declarationYear)
        {
            bool isValid = false;
            try
            {
                int maxDeclarationYear = profitDeclarationService.GetMany(x => x.IsDeleted == false).Max(x => x.YearStartDate.Year);
                isValid = maxDeclarationYear == declarationYear ? true : false;
            }
            catch (Exception)
            {

            }
            return isValid;
        }

        #endregion
    }
}
