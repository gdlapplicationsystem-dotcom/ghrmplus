using gHRM.Data.CodeFirstMigration;
using gHRM.Service;
using gHRM.Web.ViewModels.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers.Inventory
{
    public class SupplierController : BaseController
    {
        private readonly ISupplierService isupplierService;

        public SupplierController(ISupplierService isupplierService)
        {
            this.isupplierService = isupplierService;
        }
        // GET: Supplier
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult SupplierProfile(int id)
        {
            var viewmodel = new List<SupplierViewModel>();
            try
            {
                viewmodel = new gHRMDBContext().Database.SqlQuery<SupplierViewModel>("[inv].[sp_SupplierTransaction] " + id + "").ToList();
            }
            catch (Exception ex) { viewmodel = new List<SupplierViewModel>(); }
            return View(viewmodel);
        }

        public ActionResult Collection()
        {
            return View();
        }

        #region    ajax
        public JsonResult SupplierSetup(Supplier obj, string status,bool isAutoGenerate)
        {
            var result = 0;
            var message = "";
            try
            {
                if (status == "I")
                {
                    var v = isupplierService.GetMany(x => x.MobileNo == obj.MobileNo && x.OfficeID == LoginUserOfficeID);

                    if (v.Any()) 
                        message = "Vendor Name Already Exists";
                    else
                    {
                        var suppObj=new gHRMDBContext().Database.SqlQuery<int>("select count(*) noOfRow FROM inv.Supplier").First()+1;
                        if (isAutoGenerate)
                            obj.SupplierCode = suppObj <= 9 ? "00" + suppObj.ToString() : suppObj <= 99 && suppObj > 9 ? "0" + suppObj.ToString() : suppObj.ToString();
                        obj.OfficeID = (LoginUserOfficeID ?? 1);
                        obj.CreateBy = LoginUserOfficeID;
                        obj.CreateDate = DateTime.UtcNow;
                        isupplierService.Create(obj);
                        result = 1;
                        message = "Successfully Saved";
                    }
                }
                else if (status == "U")
                {
                    var v = isupplierService.GetById(obj.SupplierID);
                    v.IsActive = obj.IsActive;
                    v.Address = obj.Address;
                    v.MobileNo = obj.MobileNo;
                    v.SupplierName = obj.SupplierName;
                    v.Email = obj.Email;
                    v.UpdateBy = LoginUserOfficeID;
                    v.UpdateDate = DateTime.UtcNow;
                    isupplierService.Update(v);
                    result = 1;
                    message = "Successfully Update";
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = ex.Message;
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSupplier(int ids,string status)
        {
            string message = "";
            var obj=isupplierService.GetById(ids);
            if (status == "d")
            {
                obj.IsActive = false;
                isupplierService.Update(obj);
                message = "Successfully Delete";
            }
            return Json(new { Records = obj, message= message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllSupplier(int jtStartIndex, int jtPageSize, string jtSorting, string filterColumn, string filterValue)
        {
            var obj = new List<Supplier>();
            try
            {
                obj = isupplierService.GetMany(x => x.OfficeID == LoginUserOfficeID).ToList();
            }
            catch (Exception)
            {

            }
            
            var currentPageRecords = obj.OrderBy(x => x.SupplierID).ToList().Skip(jtStartIndex).Take(jtPageSize);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = obj.Count(), JsonRequestBehavior.AllowGet });
        }
        public JsonResult SupplierAutoComplete(string Term)
        {
            try
            {
                var objLst = isupplierService.GetMany(x => (x.MobileNo.Contains(Term) || x.SupplierCode.Contains(Term) || x.SupplierName.ToLower().Contains(Term.ToLower())))
                    .Select(s => new { s.SupplierID, s.SupplierCode, SupplierName = s.SupplierName + "(" + s.MobileNo + ")" });
                return Json(new { data = objLst }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { data = new List<Supplier>() }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion ajax
    }
}