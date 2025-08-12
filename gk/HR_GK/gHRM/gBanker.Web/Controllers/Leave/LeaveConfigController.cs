using AutoMapper;
using gHRM.Data.CodeFirstMigration;
using gHRM.Service;
using gHRM.Web.CommonDropdown;
using gHRM.Web.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using gHRM.Service.StoreProcedure;
using System.Data;
using System.Text;
using System.Transactions;

namespace gHRM.Web.Controllers.Leave
{
    public class LeaveConfigController : BaseController
    {
        private readonly IPackageConfigService packageConfigService;
        private readonly IPackageConfigXDayService packageConfigXDayService;
        private readonly IEmployeeSPService employeeSpService;
        private readonly IOfficeService officeService;
        private readonly IOfficeTypeService officeTypeService;
        private readonly IEmployeeStatusService employeeStatusService;
        private readonly IEmployeeDepartmentService employeeDepartmentService;
        private readonly IEmployeeService employeeService;
        private readonly IEmployeeDesignationService employeeDesignationService;
        private readonly IEmployementTypeService employementTypeService;
        public CommonDynamicDropDown commonDynamicDropDown;

        public LeaveConfigController(IPackageConfigService packageConfigService, IPackageConfigXDayService packageConfigXDayService,
            IEmployeeSPService employeeSpService,
            IOfficeService officeService,
            IOfficeTypeService officeTypeService,
            IEmployeeStatusService employeeStatusService,
            IEmployeeDepartmentService employeeDepartmentService,
            IEmployeeService employeeService,
            //IEmployeeReportOptionService employeeReportOptionService,
            IEmployeeDesignationService employeeDesignationService,
            IEmployementTypeService employementTypeService)
        {
            this.packageConfigService = packageConfigService;
            this.packageConfigXDayService = packageConfigXDayService;
            this.employeeSpService = employeeSpService;
            this.officeService = officeService;
            this.officeTypeService = officeTypeService;
            this.employeeStatusService = employeeStatusService;
            this.employeeDepartmentService = employeeDepartmentService;
            this.employeeService = employeeService;
            this.employeeDesignationService = employeeDesignationService;
            this.employementTypeService = employementTypeService;
            commonDynamicDropDown = new CommonDynamicDropDown();
        }
        #region Events
        // GET: LeaveConfig

        public ActionResult Index()
        {
            PackageConfigViewModel model = new PackageConfigViewModel();
            GetOfficeType(model);
            return View(model);
        }

        public ActionResult DayWisePackageConfig()
        {
            
            return View();
        }

        public ActionResult PackageDetails(int? PackageId)
        {
            try
            {
                var model = new PackageDetailsViewModel();
                if ((PackageId ?? 0) > 0)
                {
                    model.ProjectId = PackageId;
                    Dictionary<string, object> PackageDetail = packageConfigService.GetPackageDetail(PackageId ?? 0);
                    ViewData["PackageName"] = PackageDetail["PackageName"];
                    ViewData["AprOfficeTypeName"] = PackageDetail["AprOfficeTypeName"];
                    ViewData["AplOfficeTypeName"] = PackageDetail["AplOfficeTypeName"];
                    MapDropdownForPackageDetails(model);
                    return View(model);
                }
                else {

                    return GetErrorMessageResult("Do not have PackageId");
                }
                
            }

            catch(Exception ex)
            {
                return GetErrorMessageResult(ex);
            }
        }
        #endregion Events

        #region Methods
        private void GetOfficeType(PackageConfigViewModel model)
        {
            CommonDynamicDropDown obj = new CommonDynamicDropDown();
            List<SelectListItem> ApplicantOfficeTypeList = new List<SelectListItem>();
            List<SelectListItem> OfficeTypeList = obj.GetOfficeTypeList();

            for (int i = 0; i < OfficeTypeList.Count; i++)
            {
                ApplicantOfficeTypeList.Add(OfficeTypeList[i]);
                if (0 == i) ApplicantOfficeTypeList.Add(new SelectListItem { Text = "All", Value = "0" });
            }
            model.ApplicantOfficeTypeList = ApplicantOfficeTypeList;
            model.ApprovalOfficeTypeist = obj.GetOfficeTypeList();
        }

        public void MapDropdownForPackageDetails(PackageDetailsViewModel model)
        {
            
            var officeType = officeTypeService.GetMany(w => w.IsActive == true); ;
            var viewofficeType = officeType.Select(x => x).ToList().Select(x => new SelectListItem
            {
                Value = x.OfficeTypeId.ToString(),
                Text = string.Format("{0}", x.OfficeTypeName)
            });

            var officeType_items = new List<SelectListItem>();
            officeType_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            officeType_items.AddRange(viewofficeType);
            model.OfficeTypeList = officeType_items;


            var ofc_items = new List<SelectListItem>();
            ofc_items.Add(new SelectListItem() { Text = "Please Select", Value = "0", Selected = true });
            model.OfficeList = ofc_items;


            var ZoneList = officeService.GetMany(x => x.OfficeTypeId == 4 && x.IsActive == true);
            var viewZoneList = ZoneList.Select(x => x).ToList().Select(x => new SelectListItem
            {
                Value = x.OfficeId.ToString(),
                Text = x.OfficeName.ToString()
            });
            var zone_items = new List<SelectListItem>();
            zone_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            zone_items.AddRange(viewZoneList);
            model.ZoneList = zone_items;

            var area_items = new List<SelectListItem>();
            area_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            //zone_items.AddRange(viewZoneList);
            model.AreaList = area_items;

            var unit_items = new List<SelectListItem>();
            unit_items.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            //zone_items.AddRange(viewZoneList);
            model.UnitList = unit_items;

            var empStatus = new List<SelectListItem>();
            empStatus.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            var statusList = employeeStatusService.GetMany(x => x.IsActive == true).OrderBy(p => p.ViewOrder);
            var getEmpStatus = statusList.AsEnumerable().Select(row => new SelectListItem
            {
                Text = row.StatusName,
                Value = row.StatusValue

            }).ToList();
            empStatus.AddRange(getEmpStatus);
            model.EmployeeStatusList = empStatus;

            var dept = employeeDepartmentService.GetMany(p => p.IsActive == true);
            var viewDept = dept.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.DepartmentName,
                Value = p.DepartmentId.ToString()
            }).ToList();
            var deptList = new List<SelectListItem>();
            deptList.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            deptList.AddRange(viewDept);
            model.DepartmentList = deptList;

            var departmentList = employeeDepartmentService.GetAll();
            var viewDepartmentList = departmentList.Select(m => new SelectListItem() { Text = string.Format("{0} - {1}", m.DepartmentCode, m.DepartmentName), Value = m.DepartmentId.ToString() });
            var dep_items = new List<SelectListItem>();
            dep_items.Add(new SelectListItem() { Text = "Please Select", Value = "0" });
            dep_items.AddRange(viewDepartmentList);
            model.DepartmentList = dep_items;


            var designationList = employeeDesignationService.GetAll();
            var viewDesignationList = designationList.Select(m => new SelectListItem() { Text = string.Format("{0} - {1}", m.DesignationCode, m.DesignationName), Value = m.DesignationId.ToString() });
            var desig_items = new List<SelectListItem>();
            desig_items.Add(new SelectListItem() { Text = "Please Select", Value = "0" });
            desig_items.AddRange(viewDesignationList);
            model.DesignationList = desig_items;

            var activeInactiveList = new List<SelectListItem>();
            activeInactiveList.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            activeInactiveList.Add(new SelectListItem() { Text = "Active", Value = "1" });
            activeInactiveList.Add(new SelectListItem() { Text = "Inactive", Value = "2" });
            model.ActiveInactiveList = activeInactiveList;

            var sectionList = new List<SelectListItem>();
            sectionList.Add(new SelectListItem() { Text = "Please Select", Value = "", Selected = true });
            model.SectionList = sectionList;

            var designationLists = employeeDesignationService.GetAll();
            var viewDesignationLists = designationLists.Select(m => new SelectListItem() { Text = string.Format("{0} - {1}", m.DesignationCode, m.DesignationName), Value = m.DesignationId.ToString() });
            var desig_item = new List<SelectListItem>();
            desig_item.Add(new SelectListItem() { Text = "Please Select", Value = "0" });
            desig_item.AddRange(viewDesignationLists);
            model.DesignationList = desig_item;
            model.ResponsibilityList = commonDynamicDropDown.GetAllOfficeDesignationList();

            var empType = employementTypeService.GetMany(p => p.IsActive == true).OrderBy(p => p.ViewOrder).ToList();
            var viewEmpType = empType.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.EmployementTypeName,
                Value = p.EmployementTypeId.ToString()
            }).ToList();
            var typeList = new List<SelectListItem>();
            typeList.Add(new SelectListItem() { Text = "Please Select", Value = "0", Selected = true });
            typeList.AddRange(viewEmpType);
            model.EmploymentTypeList = typeList;
        }

        public ActionResult GetPackageDetails([DataSourceRequest] DataSourceRequest request, string status,int officeId,int packageID)
        {
            try
            {

          
                var param = new { status = status, officeId= officeId, packageID = packageID };
                var List = employeeSpService.GetDataWithParameter(param, "leave.PackageDetails");
              
                var List_ViewModel = List.Tables[0].AsEnumerable()
                .Select(row => new PackageDetailsViewModel()
                {
                    OffcDesignName = row.Field<string>("OffcDesignName"),
                    EmployeeCode = row.Field<string>("EmployeeCode"),
                    EmployeeName = row.Field<string>("EmployeeName"),
                    OfficeTypeName = row.Field<string>("OfficeTypeName"),
                    OfficeName= row.Field<string>("OfficeName"),
                    OfficeCode = row.Field<string>("OfficeCode")

                }).ToList();

                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }


        public ActionResult PackageDelete( int packageid)
        {
            try
            {
                gHRMDBContext db = new gHRMDBContext();
                var package = db.PackageConfigs.Find(packageid);
                package.IsActive = false;
                db.SaveChanges();

                return Json(new { Records = "", Result = "Success" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }


        #endregion Methods

        #region Ajax

        public JsonResult PackageEntry(PackageConfigViewModel model)
        {
            string Message = "";
            if (ModelState.IsValid)
            {
                try
                {
                    if (model != null)
                    {
                        if (!model.ApplicantOfficeTypeID.HasValue) return GetErrorMessageResult("Applicant Office Type not select");
                        else if (!model.ApprovalOfficeTypeID.HasValue) return GetErrorMessageResult("Approval Office Type not select");
                        else if (string.IsNullOrEmpty(model.PackageName)) return GetErrorMessageResult("Package name not found");
                        else if (string.IsNullOrEmpty(model.ApplicantOfficeDesignation)) return GetErrorMessageResult("Applicant ofice designation not found");
                        else if (string.IsNullOrEmpty(model.ApprovalOfficeDesignation)) return GetErrorMessageResult("Approval ofice designation not found");
                        else if (string.IsNullOrEmpty(model.LeaveTypes)) return GetErrorMessageResult("Leave Type not found");
                        else
                        {   //update
                            var mappedData = Mapper.Map<PackageConfigViewModel, PackageConfig>(model);
                            if (!packageConfigService.IsValidPackageEntry(mappedData, out Message)) return GetErrorMessageResult(Message);
                            if (mappedData.PackageID > 0) { return GetSuccessMessageResult("Update"); }
                            else
                            {
                                if (packageConfigService.GetMany(x => x.PackageName == mappedData.PackageName).Any())
                                    return GetErrorMessageResult("Package name same not allow");
                                else
                                {
                                    if (0 == model.ApplicantOfficeTypeID)
                                    {
                                        using (TransactionScope transactionScope = new TransactionScope())
                                        {
                                            try
                                            {
                                                List<int> OfficeTypeIdList = officeTypeService.GetOfficeTypeIdList();
                                                int PCount = 0;
                                                foreach (int OfficeTypeId in OfficeTypeIdList)
                                                {
                                                    PCount++;
                                                    string PackageName = mappedData.PackageName + " " + PCount;
                                                    if (packageConfigService.GetMany(x => x.PackageName == PackageName).Any())
                                                    {
                                                        transactionScope.Dispose();
                                                        return GetErrorMessageResult("Duplicate Package name found for name: " + PackageName);
                                                    }
                                                    PackageConfig _PackageConfig = new PackageConfig
                                                    {
                                                        PackageName = PackageName,
                                                        ApprovalOfficeTypeID = mappedData.ApprovalOfficeTypeID,
                                                        ApprovalOfficeDesignation = mappedData.ApprovalOfficeDesignation,
                                                        ApplicantOfficeTypeID = OfficeTypeId,
                                                        ApplicantOfficeDesignation = mappedData.ApplicantOfficeDesignation,
                                                        LeaveTypes = mappedData.LeaveTypes,
                                                        IsActive = true,
                                                        CreateUser = mappedData.CreateUser,
                                                        CreateDate = mappedData.CreateDate
                                                    };
                                                    if (!packageConfigService.IsValidPackageEntry(_PackageConfig, out Message))
                                                    {
                                                        transactionScope.Dispose();
                                                        return GetErrorMessageResult(Message);
                                                    }
                                                    packageConfigService.Create(_PackageConfig);
                                                }
                                                transactionScope.Complete();
                                                transactionScope.Dispose();
                                                return GetSuccessMessageResult();
                                            }
                                            catch (Exception ex)
                                            {
                                                transactionScope.Dispose();
                                                return GetErrorMessageResult(ex);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        mappedData.IsActive = true;
                                        packageConfigService.Create(mappedData);
                                    }
                                    return GetSuccessMessageResult();
                                }
                            }
                        }
                    }
                    else return GetErrorMessageResult("Data not found");
                }
                catch (Exception ex)
                {
                    return GetErrorMessageResult(ex.Message);
                }

            }
            else return GetErrorMessageResult("Data not found");
        }

        public JsonResult DayXPackageConfigEntry(List<PackageConfigXDay> model)
        {
            if (model == null || model.Count() == 0)
                return GetErrorMessageResult("Data not found");
            if (model.Where(x => x.MinimumDay < 0).Any())
                return GetErrorMessageResult("Minimum Day can not be negetive");
            if (model.Where(x => x.MaximumDay <= 0).Any())
                return GetErrorMessageResult("Max. Day zero not allow");
            if (model.Where(x => x.LayerNo <= 0).Any())
                return GetErrorMessageResult("Layer No. zero not allow");
            if (packageConfigXDayService.HasDuplicate(model[0]))
                return GetErrorMessageResult("Duplicate Configuration Exists");
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    foreach (var m in model.OrderBy(x => x.LayerNo))
                    {
                        m.IsActive = true; m.CreateUser = LoggedInEmployeeId; m.CreateDate = DateTime.Now;
                        packageConfigXDayService.Create(m);
                    }
                    transactionScope.Complete();
                    transactionScope.Dispose();
                    return GetSuccessMessageResult();
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    return GetErrorMessageResult(ex);
                }
            }
        }
        public JsonResult DayXPackageConfigDelete(int id)
        {
            var p = packageConfigXDayService.GetById(id);
            p.IsActive = false;
            p.UpdateUser = LoggedInEmployeeId;
            p.UpdateDate = DateTime.Now;
            packageConfigXDayService.Update(p);
            return GetSuccessMessageResult();
        }
        public JsonResult LoadOfficeTypeXOfficeDesignation(int officeTypeID)
        {
            try
            {
                gHRMDBContext db = new gHRMDBContext();
                var obj = (from e in db.Employees
                           join o in db.Offices on e.OfficeId equals o.OfficeId
                           join od in db.OfficeDesignations on e.EmployeeRank equals od.OfficeDesignationId.ToString()
                           where od.IsActive == true
                           && (officeTypeID == 0 || o.OfficeTypeId == officeTypeID)
                           select new
                           {
                               od.OfficeDesignationId,
                               od.OffcDesignName
                           }).Distinct();

                return Json(new { Records = obj, Result = "" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        public JsonResult LoadPackage([DataSourceRequest] DataSourceRequest request)
        {
            
                var param = new { };
                var List = employeeSpService.GetDataWithoutParameter("[leave].[PackageGrid]");
                var ViewList = List.Tables[0].AsEnumerable().Select((row, sl) => new PackageConfigViewModel
                {

                    PackageID = row.Field<int>("PackageID"),
                    PackageName = row.Field<string>("PackageName"),
                    ApprovalOfficeType = row.Field<string>("ApprovalOfficeType"),
                    ApplicantOfficeType = row.Field<string>("ApplicantOfficeType"),
                    ApprovalOfficeDesignation = row.Field<string>("ApprovalOfficeDesignation"),
                    ApplicantOfficeDesignation = row.Field<string>("ApplicantOfficeDesignation"),          
                }).ToList();

                DataSourceResult result = ViewList.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
          
        }
        public JsonResult LoadPackageXDay([DataSourceRequest]DataSourceRequest request)
        {
            gHRMDBContext db = new gHRMDBContext();
            var obj = (from pd in db.PackageConfigs
                       join p in db.PackageConfigXDays on pd.PackageID equals p.PackageID
                       where p.IsActive == true && pd.IsActive == true
                       orderby p.id//p.LayerNo,p.PackageID,p.MaximumDay
                       select new
                       {
                           p.id,
                           pd.PackageName,
                           p.MinimumDay,
                           p.MaximumDay,
                           p.LayerNo,
                           p.LayerStatus
                       }).ToList();
            DataSourceResult result = obj.ToDataSourceResult(request);
            return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPackage()
        {
            var lst = packageConfigService.GetAll();
            return Json(lst, JsonRequestBehavior.AllowGet);
        }
        #endregion Ajax
    }
}