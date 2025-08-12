using AutoMapper;
using gHRM.Data.CodeFirstMigration;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Web.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers.Basic
{
    public class EmployeeDegreeController : BaseController
    {
        #region Variables

        private readonly IEmployeeSPService employeeSPService;
        private readonly IEducationDegreeService educationDegreeService;
        public EmployeeDegreeController(IEmployeeSPService employeeSPService, IEducationDegreeService educationDegreeService)
        {
            this.employeeSPService = employeeSPService;
            this.educationDegreeService = educationDegreeService;
        }

        #endregion

        #region Degree Level
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult EducationDegreeLevelList([DataSourceRequest] DataSourceRequest request)
        {
            var param = new { };
            var degreeLevelList = employeeSPService.GetDataWithoutParameter("[dbo].[GetEducationDegreeLevelList]");
            var levelList = degreeLevelList.Tables[0].AsEnumerable().Select((row, sl) => new EducationDegreeViewModel
            {
                rowSl = sl + 1,
                DegreeId = row.Field<int>("DegreeId"),
                DegreeLevelId = row.Field<int>("DegreeLevelId"),
                DegreeLevel = row.Field<string>("DegreeLevel"),
                DegreeCode = row.Field<string>("DegreeCode"),
                DegreeName = row.Field<string>("DegreeName")
            }).ToList();

            DataSourceResult result = levelList.ToDataSourceResult(request);
            return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(EducationDegreeViewModel obj)
        {
            if (!ModelState.IsValid)
                return GetErrorMessageResult();
            var entity = Mapper.Map<EducationDegreeViewModel, EducationDegree>(obj);
            try
            {
                bool isDuplicateFound = false;
                var validationResult = CheckExistDegreeLevel(obj.DegreeId, obj.DegreeLevel, obj.DegreeCode, obj.DegreeName, out isDuplicateFound);

                if (isDuplicateFound)
                    return validationResult;

                entity.IsActive = true;
                entity.CompanyId = 1;
                entity.DegreeLevelId = 1;

                var maxDegreeLevel = educationDegreeService.GetMany(x => x.IsActive == true).OrderByDescending(x => x.DegreeLevelId).FirstOrDefault();
                if (maxDegreeLevel != null)
                {
                    entity.DegreeLevelId = maxDegreeLevel.DegreeLevelId + 1;
                }

                educationDegreeService.Create(entity);

                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ActionResult Edit(int degreeLevelId)
        {
            var degreeLevel = educationDegreeService.GetMany(f => f.DegreeLevelId == degreeLevelId).FirstOrDefault();

            if (degreeLevel == null)
            {
                return RedirectToAction("Index");
            }

            var entity = Mapper.Map<EducationDegree, EducationDegreeViewModel>(degreeLevel);
            return View(entity);
        }

        [HttpPost]
        public JsonResult Edit(EducationDegreeViewModel obj)
        {
            if (!ModelState.IsValid)
                return GetErrorMessageResult();

            try
            {
                bool isDuplicateFound = false;
                var validationResult = CheckExistDegreeLevel(obj.DegreeId, obj.DegreeLevel, obj.DegreeCode, obj.DegreeName, out isDuplicateFound);

                if (isDuplicateFound)
                    return validationResult;

                var entity = educationDegreeService.GetById(obj.DegreeId);
                if (entity == null)
                    return GetErrorMessageResult("Education degree not found.");

                entity.DegreeLevel = obj.DegreeLevel;
                entity.DegreeCode = obj.DegreeCode;
                entity.DegreeName = obj.DegreeName;

                educationDegreeService.Update(entity);
                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #endregion

        #region Degree Title

        public ActionResult DegreeTitleList(int degreeId, int levelId)
        {
            var degreeLavel = educationDegreeService.GetById(degreeId);
            if (degreeLavel == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.DegreeId = degreeId;
            ViewBag.LevelId = levelId;
            ViewBag.DegreeLevel = degreeLavel.DegreeLevel;

            return View();
        }


        public JsonResult EducationDegreeTitleList([DataSourceRequest] DataSourceRequest request, int degreeId, int levelId)
        {
            var param = new { @DegreeId = degreeId, @DegreeLevelId = levelId };
            var degreeTitleList = employeeSPService.GetDataWithParameter(param, "[dbo].[GetDegreeLevelWiseTitleList]");
            var levelList = degreeTitleList.Tables[0].AsEnumerable().Select((row, sl) => new EducationDegreeViewModel
            {
                rowSl = sl + 1,
                DegreeId = row.Field<int>("DegreeId"),
                DegreeLevelId = row.Field<int>("DegreeLevelId"),
                DegreeLevel = row.Field<string>("DegreeLevel"),
                DegreeCode = row.Field<string>("DegreeCode"),
                DegreeName = row.Field<string>("DegreeName")
            }).ToList();

            DataSourceResult result = levelList.ToDataSourceResult(request);
            return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CreateDegreeTitle(int parentDegreeId)
        {
            var degreeLavel = educationDegreeService.GetById(parentDegreeId);
            if (degreeLavel == null)
            {
                return RedirectToAction("Index");
            }

            var model = new EducationDegreeTitleViewModel
            {
                DegreeId = degreeLavel.DegreeId,
                DegreeLevelId = degreeLavel.DegreeLevelId,
                DegreeLevel = degreeLavel.DegreeLevel,
                DegreeLabelName = degreeLavel.DegreeLevel
            };

            return View(model);
        }


        [HttpPost]
        public ActionResult CreateDegreeTitle(EducationDegreeTitleViewModel obj)
        {
            if (!ModelState.IsValid)
                return GetErrorMessageResult();

            var entity = Mapper.Map<EducationDegreeTitleViewModel, EducationDegree>(obj);
            try
            {
                bool isDuplicateFound = false;
                var validationResult = CheckExistDegreeTitle(obj.DegreeId, obj.DegreeCode, obj.DegreeName, out isDuplicateFound);

                if (isDuplicateFound)
                    return validationResult;

                entity.IsActive = true;
                entity.CompanyId = 1;
                var newDegreeTitle = educationDegreeService.Create(entity);

                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public ActionResult EditDegreeTitle(int parentDegreeId, int levelId, int degreeId)
        {
            var degreeTitle = educationDegreeService.GetById(degreeId);
            if (degreeTitle == null)
            {
                return Redirect($"/EmployeeDegree/DegreeTitleList?degreeId={parentDegreeId}&levelId={levelId}");
            }

            var model = Mapper.Map<EducationDegree, EducationDegreeTitleViewModel>(degreeTitle);

            return View(model);
        }

        [HttpPost]
        public JsonResult EditDegreeTitle(EducationDegreeViewModel obj)
        {
            if (!ModelState.IsValid)
                return GetErrorMessageResult();

            try
            {
                bool isDuplicateFound = false;
                var validationResult = CheckExistDegreeTitle(obj.DegreeId,obj.DegreeCode, obj.DegreeName, out isDuplicateFound);

                if (isDuplicateFound)
                    return validationResult;

                var entity = educationDegreeService.GetById(obj.DegreeId);
                if (entity == null)
                    return GetErrorMessageResult("Education degree not found.");

                entity.DegreeLevel = obj.DegreeLevel;
                entity.DegreeCode = obj.DegreeCode;
                entity.DegreeName = obj.DegreeName;

                educationDegreeService.Update(entity);
                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region Methods
        
       

        private JsonResult CheckExistDegreeLevel(int degreeId, string degreeLevel, string degreeCode, string degreeName, out bool isDuplicateFound)
        {
            if (degreeId > 0)
            {
                isDuplicateFound = educationDegreeService.GetMany(f =>
                                                    f.DegreeId != degreeId
                                                && f.DegreeLevel == degreeLevel)
                                            .Any();


                if (isDuplicateFound)
                    return Json(new { Result = "Error", Message = $"Level '{degreeLevel}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);



                isDuplicateFound = educationDegreeService.GetMany(f =>
                                                    f.DegreeId != degreeId
                                                && f.DegreeCode == degreeCode)
                                            .Any();
                if (isDuplicateFound)
                    return Json(new { Result = "Error", Message = $"Code '{degreeCode}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);

                isDuplicateFound = educationDegreeService.GetMany(f =>
                                                    f.DegreeId != degreeId
                                                && f.DegreeName == degreeName)
                                            .Any();
                if (isDuplicateFound)
                    return Json(new { Result = "Error", Message = $"Name '{degreeName}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);

                return Json(new { Result = "Ok", Message = $"Success" }, JsonRequestBehavior.AllowGet);
            }

            isDuplicateFound = educationDegreeService.GetMany(f => f.DegreeLevel == degreeLevel)
                                        .Any();


            if (isDuplicateFound)
                return Json(new { Result = "Error", Message = $"Level '{degreeLevel}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);



            isDuplicateFound = educationDegreeService.GetMany(f => f.DegreeCode == degreeCode)
                                        .Any();
            if (isDuplicateFound)
                return Json(new { Result = "Error", Message = $"Code '{degreeCode}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);

            isDuplicateFound = educationDegreeService.GetMany(f => f.DegreeName == degreeName)
                                        .Any();
            if (isDuplicateFound)
                return Json(new { Result = "Error", Message = $"Name '{degreeName}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);

            return Json(new { Result = "Ok", Message = $"Success" }, JsonRequestBehavior.AllowGet);
        }

        private JsonResult CheckExistDegreeTitle(int degreeId, string degreeCode, string degreeName, out bool isDuplicateFound)
        {
            if (degreeId > 0)
            {                
                isDuplicateFound = educationDegreeService.GetMany(f =>
                                                    f.DegreeId != degreeId
                                                && f.DegreeCode == degreeCode)
                                            .Any();
                if (isDuplicateFound)
                    return Json(new { Result = "Error", Message = $"Code '{degreeCode}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);

                isDuplicateFound = educationDegreeService.GetMany(f =>
                                                    f.DegreeId != degreeId
                                                && f.DegreeName == degreeName)
                                            .Any();
                if (isDuplicateFound)
                    return Json(new { Result = "Error", Message = $"Title '{degreeName}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);

                return Json(new { Result = "Ok", Message = $"Success" }, JsonRequestBehavior.AllowGet);
            }
                        
            isDuplicateFound = educationDegreeService.GetMany(f => f.DegreeCode == degreeCode)
                                        .Any();
            if (isDuplicateFound)
                return Json(new { Result = "Error", Message = $"Code '{degreeCode}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);

            isDuplicateFound = educationDegreeService.GetMany(f => f.DegreeName == degreeName)
                                        .Any();
            if (isDuplicateFound)
                return Json(new { Result = "Error", Message = $"Title '{degreeName}' already exist! Please try another." }, JsonRequestBehavior.AllowGet);

            return Json(new { Result = "Ok", Message = $"Success" }, JsonRequestBehavior.AllowGet);
        }


        public JsonResult LoadManageTitleGrid([DataSourceRequest] DataSourceRequest request, int degreeLevelId)
        {
            var param = new { DegreeLevelId = degreeLevelId };
            var degreeLevelList = employeeSPService.GetDataWithParameter(param, "[dbo].[GetDegreeLevelWiseTitleList]");
            var levelList = degreeLevelList.Tables[0].AsEnumerable().Select((row, sl) => new EducationDegreeViewModel
            {
                rowSl = sl + 1,
                DegreeId = row.Field<int>("DegreeId"),
                DegreeLevelId = row.Field<int>("DegreeLevelId"),
                DegreeLevel = row.Field<string>("DegreeLevel"),
                DegreeCode = row.Field<string>("DegreeCode"),
                DegreeName = row.Field<string>("DegreeName")
            }).ToList();

            DataSourceResult result = levelList.ToDataSourceResult(request);
            return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DeleteDegreeTitle(int degreeId)
        {
            var entity = educationDegreeService.GetById(degreeId);
            entity.IsActive = false;
            educationDegreeService.Update(entity);
            return GetSuccessMessageResult("Data Deleted successfully");
        }
        #endregion

    }
}