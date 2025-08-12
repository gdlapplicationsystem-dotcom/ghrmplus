using AutoMapper;
using gHRM.Core.Utilities;
using gHRM.Core.Utilities.Constants;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Inventory;
using gHRM.Data.DBDetailModels;
using gHRM.DataDBDetailModels;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Web.ViewModels.Inventory;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers.Inventory
{
    public class CommonController : BaseController
    {
        #region Variables
        private readonly IInv_CategoryOrSubCategoryService iCateService;
        private readonly IInv_ItemsService iITemService;
        private readonly IInv_ItemPriceDetailsService iItemPriceService;
        private readonly IInvWarehouseService iInvWarehouseService;
        private readonly IOfficeService iIOfficeService;
        private readonly IInvStoreService iInvStoreService;
        private readonly IInv_VendorService iInv_VendorService;
        private readonly IEmployeeService iEmployeeService;
        private readonly IItemManufacturersService iItemManufacturersService;
        private readonly IItemGroupsService iItemGroupsService;
        private readonly IItemTypesService iItemTypesService;
        private readonly IItemUnitsService iItemUnitsService;
        private readonly IItemsService itemsService;
        private readonly IMultiCategoryService multiCategoryService;
        private readonly IEmployeeSPService spService;
        public CommonController
            (IInv_CategoryOrSubCategoryService iCateService
            , IInv_ItemsService iITemService
            , IInv_ItemPriceDetailsService iItemPriceService
            , IInvWarehouseService iInvWarehouseService
            , IOfficeService iIOfficeService
            , IInvStoreService iInvStoreService
            , IInv_VendorService iInvVendorService
            , IEmployeeService iEmployeeService
            , IItemManufacturersService iItemManufacturersService
            , IItemGroupsService iItemGroupsService
            , IItemTypesService iItemTypesService
            , IItemUnitsService iItemUnitsService
            , IItemsService itemsService
            , IMultiCategoryService multiCategoryService
            , IEmployeeSPService spService
            )
        {
            this.iCateService = iCateService;
            this.iITemService = iITemService;
            this.iItemPriceService = iItemPriceService;
            this.iInvWarehouseService = iInvWarehouseService;
            this.iIOfficeService = iIOfficeService;
            this.iInvStoreService = iInvStoreService;
            this.iInv_VendorService = iInvVendorService;
            this.iEmployeeService = iEmployeeService;
            this.iItemManufacturersService = iItemManufacturersService;
            this.iItemGroupsService = iItemGroupsService;
            this.iItemTypesService = iItemTypesService;
            this.iItemUnitsService = iItemUnitsService;
            this.itemsService = itemsService;
            this.multiCategoryService = multiCategoryService;
            this.spService = spService;
        }
        #endregion Variables

        #region Events

        [HttpGet]
        public ActionResult Category()
        {
            return View();
        }

        [HttpGet]
        public ActionResult SubCategory()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Items()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Vendor()
        {
            return View();
        }
        public ActionResult ItemManufacturers()
        {
            return View();
        }

        public ActionResult Manufacturers()
        {
            return View();
        }

        public ActionResult ItemTypes()
        {
            return View();
        }
        public ActionResult ItemUnits()
        {
            return View();
        }
        public ActionResult ItemGroups()
        {
            return View();
        }


        #region    MultilebelCategory table  
        [HttpGet]
        public ActionResult ProductType()
        {
            return View();
        }
        [HttpGet]
        public ActionResult ProductCategory()
        {
            return View();
        }

        [HttpGet]
        public ActionResult ProductSubCategory()
        {
            return View();
        }


        #endregion  MultilebelCategory table 
        #endregion

        #region Ajax Call
        #region Category
        public JsonResult CategorySetup(Inv_CategoryOrSubCategory obj, string status, bool isAutoGenerate)
        {
            var result = 0;
            var message = "";
            try
            {
                var c = iCateService.GetAll().ToList();
                if (c.Any())
                    c = c.Where(x => x.ParentCategoryID == null).ToList();
                if (status == "I")
                {
                    bool ins = false;

                    if (c.Any())
                    {
                        if (c.Where(x => x.CategorySubCategoryName == obj.CategorySubCategoryName && x.IsActive == true).Any())
                        { result = 0; message = "Category Name Already Exists"; }
                        else
                            ins = true;
                    }
                    else
                        ins = true;
                    if (ins)
                    {
                        int count = c.Count() + 1;
                        if (isAutoGenerate)
                            obj.CateorSubCateCode = count < 10 ? "0" + count.ToString() : count.ToString();
                        else if (string.IsNullOrEmpty(obj.CateorSubCateCode)) obj.CateorSubCateCode = c.Count() < 10 ? "0" + (c.Count() + 1).ToString() : (c.Count() + 1).ToString();

                        if (c.Where(x => x.CateorSubCateCode == obj.CateorSubCateCode && x.IsActive == true).Any())
                        { result = 0; message = "Category OR Subcategory Code Already Exists"; }
                        else
                        {
                            if (0 == obj.ParentCategoryID) obj.ParentCategoryID = null;
                            obj.CreateBy = LoggedInEmployeeId ?? 0;
                            obj.CreateDate = DateTime.UtcNow;
                            obj.IsActive = true;
                            iCateService.Create(obj);
                            result = 1;
                            message = "Data Saved Successfully";
                        }
                    }
                }
                else if (status == "U")
                {
                    if (c.Where(x => x.CategorySubCategoryName == obj.CategorySubCategoryName && x.NameInBangla == obj.NameInBangla && x.IsActive == true).Any())
                    { result = 0; message = "Category Name Already Exists"; }
                    else
                    {
                        var cata = iCateService.GetById(obj.CategorySubCategoryID);
                        cata.CategorySubCategoryName = obj.CategorySubCategoryName;
                        cata.NameInBangla = obj.NameInBangla;
                        cata.UpdateBy = LoggedInEmployeeId ?? 0;
                        cata.UpdateDate = DateTime.UtcNow;
                        cata.IsActive = true;
                        iCateService.Update(cata);
                        result = 1;
                        message = "Update Success";
                    }
                }

            }
            catch (Exception ex)
            {
                message = CommonHelper.GetError(ex);
                if (message.Contains("UK_CategoryOrSubCategory_CateorSubCateCode"))
                {
                    message = "Category OR Subcategory Code Already Exists";
                }
                else if (message.Contains("UK_CategoryOrSubCategory_CategorySubCategoryName"))
                {
                    message = "Category Name Already Exists";
                }
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllCategory()
        {
            var cateList = iCateService.GetAll().ToList();
            if (cateList.Any())
                cateList = cateList.Where(x => x.IsActive == true && x.ParentCategoryID == null).ToList();
            else
                cateList = new List<Inv_CategoryOrSubCategory>();
            var currentPageRecords = Mapper.Map<IEnumerable<Inv_CategoryOrSubCategory>, IEnumerable<Inv_CategoryOrSubCategory>>(cateList);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = cateList.Count() }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetByCategoryID(int ids, string status)
        {
            if (status == "u")
            {
                var cata = iCateService.GetById(ids);
                return Json(new { Result = "OK", Records = cata }, JsonRequestBehavior.AllowGet);
            }
            else if (status == "d")
            {
                iCateService.Delete(ids);
                return Json(new { message = "Delete Successfull" }, JsonRequestBehavior.AllowGet);
            }
            else
                return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
        }
        #endregion Category

        #region SubCategory
        public JsonResult SubCategorySetup(Inv_CategoryOrSubCategory obj, string status, bool isAutoGenerate)
        {
            var result = 0;
            var message = "";
            try
            {
                var c = iCateService.GetAll().ToList();
                if (c.Any())
                    c = c.Where(x => x.ParentCategoryID > 0).ToList();
                if (status == "I")
                {
                    bool ins = false;
                    if (c.Any())
                    {
                        if (c.Where(x => x.CategorySubCategoryName == obj.CategorySubCategoryName && x.IsActive == true).Any())
                        { result = 0; message = "Subcategory Name Already Exists"; }
                        else
                            ins = true;
                    }
                    else
                        ins = true;
                    if (ins)
                    {
                        int count = c.Count() + 1;
                        if (isAutoGenerate)
                            obj.CateorSubCateCode = count < 10 ? "0" + count.ToString() : count.ToString();
                        else if (string.IsNullOrEmpty(obj.CateorSubCateCode)) obj.CateorSubCateCode = c.Count() < 10 ? "0" + (c.Count() + 1).ToString() : (c.Count() + 1).ToString();

                        if (c.Where(x => x.CateorSubCateCode == obj.CateorSubCateCode && x.IsActive == true).Any())
                        { result = 0; message = "Category OR Subcategory Code Already Exists"; }
                        else
                        {
                            obj.CreateBy = LoggedInEmployeeId ?? 0;
                            obj.CreateDate = DateTime.UtcNow;
                            obj.IsActive = true;
                            iCateService.Create(obj);
                            result = 1;
                            message = "Data Saved Successfully";
                        }
                    }
                }
                else if (status == "U")
                {
                    if (c.Where(x => x.CategorySubCategoryName == obj.CategorySubCategoryName && x.NameInBangla == obj.NameInBangla && x.IsActive == true).Any())
                    { result = 0; message = "Subcategory Name Already Exists"; }
                    else
                    {
                        var cata = iCateService.GetById(obj.CategorySubCategoryID);
                        cata.ParentCategoryID = obj.ParentCategoryID;
                        cata.CategorySubCategoryName = obj.CategorySubCategoryName;
                        cata.NameInBangla = obj.NameInBangla;
                        cata.UpdateBy = LoggedInEmployeeId ?? 0;
                        cata.UpdateDate = DateTime.UtcNow;
                        cata.IsActive = true;
                        iCateService.Update(cata);
                        result = 1;
                        message = "Update Success";
                    }
                }
            }
            catch (Exception ex)
            {
                message = CommonHelper.GetError(ex);
                if (message.Contains("UK_CategoryOrSubCategory_CateorSubCateCode"))
                {
                    message = "Category OR Subcategory Code Already Exists";
                }
                else if (message.Contains("UK_CategoryOrSubCategory_CategorySubCategoryName"))
                {
                    message = "Category Name Already Exists";
                }
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllSubCategory()
        {
            var param = new { @isactive = true };
            var subList = iCateService.GetAllSubCategory(param);
            var currentPageRecords = Mapper.Map<IEnumerable<Inv_SubcategoryViewModel>, IEnumerable<Inv_SubcategoryViewModel>>(subList);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = subList.Count() }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBySubCategoryID(int ids, string status)
        {
            if (status == "u")
            {
                var cata = iCateService.GetById(ids);
                return Json(new { Result = "OK", Records = cata }, JsonRequestBehavior.AllowGet);
            }
            else if (status == "d")
            {
                iCateService.Delete(ids);
                return Json(new { message = "Delete Successfull" }, JsonRequestBehavior.AllowGet);
            }
            else
                return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
        }
        // Category ID wise Subcategory Load 
        public JsonResult GetSubCategoryXCategory(int cID)
        {
            var cate = iCateService.GetAll();
            if (cate.Any())
                cate = cate.Where(x => x.IsActive == true && x.ParentCategoryID == cID);
            var currentPageRecords = Mapper.Map<IEnumerable<Inv_CategoryOrSubCategory>, IEnumerable<Inv_CategoryOrSubCategory>>(cate);
            return Json(new { Result = "OK", Records = currentPageRecords }, JsonRequestBehavior.AllowGet);
        }
        #endregion SubCategory

        #region Item
        public JsonResult AddUpdateItem(Inv_Items obj, bool isAutoGenerate)
        {
            var result = 0;
            var message = "";
            try
            {
                // Update
                if (obj.ItemID > 0)
                {
                    var itemObj = iITemService.GetById(obj.ItemID);
                    itemObj.ItemName = obj.ItemName;
                    itemObj.ItemNameInBangle = obj.ItemNameInBangle;
                    itemObj.ItemShortName = obj.ItemShortName;
                    itemObj.SubCatagoryID = obj.SubCatagoryID;
                    itemObj.CategoryID = obj.CategoryID;
                    itemObj.ItemDetails = obj.ItemDetails;
                    itemObj.Unit = obj.Unit;
                    itemObj.UpdateBy = LoginUserOfficeID;
                    itemObj.UpdateDate = DateTime.UtcNow;
                    itemObj.MinStockLevel = obj.MinStockLevel;
                    iITemService.Update(itemObj);
                    result = 1;
                    message = "Update Success";

                }
                // Insert
                else
                {
                    var itemList = iITemService.GetAll();
                    string code = ""; bool s = false;
                    if (obj.CategoryID > 0)
                    {
                        string c = iCateService.GetById(obj.CategoryID.Value).CateorSubCateCode;
                        code = (string.IsNullOrEmpty(c) ? "00" : c);
                    }

                    if (obj.SubCatagoryID > 0)
                    {
                        string c = iCateService.GetById(obj.SubCatagoryID.Value).CateorSubCateCode;
                        code += (string.IsNullOrEmpty(c) ? "00" : c);
                    }

                    if (itemList.Any())
                        s = true;
                    else
                        s = true;
                    if (s)
                    {
                        int count = itemList.Count() + 1;
                        if (isAutoGenerate)
                            obj.ItemCode = code + (count < 10 ? "00" + count.ToString() : count < 100 ? "0" + count.ToString() : count.ToString());
                        else if (string.IsNullOrEmpty(obj.ItemCode))
                            obj.ItemCode = code + (count < 10 ? "00" + count.ToString() : count < 100 ? "0" + count.ToString() : count.ToString());
                    }
                    obj.CreateBy = LoginUserOfficeID;
                    obj.CreateDate = DateTime.UtcNow;
                    iITemService.Create(obj);
                    result = 1;
                    message = "Data Saved Successfully";
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetByItemID(int itemID, string status)
        {
            var item = iITemService.GetById(itemID);
            if (status == "u")
                return Json(new { Result = "OK", Records = item }, JsonRequestBehavior.AllowGet);
            else if (status == "d")
            {
                item.IsActive = false;
                iITemService.Update(item);
                return Json(new { message = "Delete Successfull" }, JsonRequestBehavior.AllowGet);
            }
            else
                return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllItem(int? jtStartIndex = null, int? jtPageSize = null, string jtSorting = null)
        {
            var param = new { @itemID = 0 };
            var objList = iITemService.GetAllItems(param).OrderBy(x => x.ItemID).ToList();
            var filterList = new List<Inv_ItemViewModel>();
            if (jtStartIndex.HasValue && jtPageSize.HasValue)
                filterList = objList.Skip(jtStartIndex.Value).Take(jtPageSize.Value).ToList();
            else
                filterList = objList;

            var currentPageRecords = Mapper.Map<IEnumerable<Inv_ItemViewModel>, IEnumerable<Inv_ItemViewModel>>(filterList);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = objList.Count() }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetItemXQty(int itemid, int wid, int qty)
        {
            try
            {
                var sqty = iInvStoreService.GetMany(x => x.WarehouseID == wid && x.StockType == "I" && x.ItemID == itemid && x.StockBalance > 0).Sum(x => x.StockBalance);

                if (sqty >= qty)
                    return Json(new { Msg = 1 }, JsonRequestBehavior.AllowGet);
                else
                    return Json(new { Msg = 0 }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { Msg = 0 }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetItemXCategory(int categoryid)
        {
            var itemList = iITemService.GetMany(x => x.CategoryID == categoryid);

            return Json(new { Result = "OK", Records = itemList }, JsonRequestBehavior.AllowGet);
        }

        #region Unit Price
        public JsonResult AddUnitPrice(Inv_ItemPriceDetails obj)
        {
            var result = 0;
            var message = "";
            try
            {
                obj.OfficeID = LoginUserOfficeID;
                obj.ChangeBy = LoginUserOfficeID;
                obj.ChangeDate = DateTime.UtcNow;
                var hasvalue = iItemPriceService.GetMany(x => x.OfficeID == obj.OfficeID && x.ItemID == obj.ItemID
                  && DbFunctions.TruncateTime(x.EffectiveDate) == DbFunctions.TruncateTime(obj.EffectiveDate));
                if (hasvalue.Any())
                {
                    foreach (var d in hasvalue)
                        iItemPriceService.Delete(d.ItemPriceSetID);
                }
                iItemPriceService.Create(obj);
                result = 1;
                message = "Price Add Successfully";
            }
            catch (Exception ex)
            {
                result = 0;
                message = ex.Message;
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }
        #endregion Unit Price
        #endregion Item

        #region Vendor
        public JsonResult VendorSetup(Inv_Vendor obj, string status)
        {
            var result = 0;
            var message = "";
            try
            {
                if (status == "I")
                {
                    var v = iInv_VendorService.GetMany(x => x.VendorName == obj.VendorName && x.OfficeID == LoginUserOfficeID);

                    if (v.Any())
                    {
                        result = 0; message = "Vendor Name Already Exists";
                    }
                    else
                    {
                        obj.OfficeID = (LoginUserOfficeID ?? 1);
                        obj.CreateBy = LoginUserOfficeID;
                        obj.CreateDate = DateTime.UtcNow;
                        iInv_VendorService.Create(obj);
                        result = 1;
                        message = "Data Saved Successfully";
                    }
                }
                else if (status == "U")
                {
                    var v = iInv_VendorService.GetById(obj.VendorID);
                    v.IsActive = obj.IsActive;
                    v.Address = obj.Address;
                    v.MobileNo = obj.MobileNo;
                    v.VendorName = obj.VendorName;
                    v.UpdateBy = LoginUserOfficeID;
                    v.UpdateDate = DateTime.UtcNow;
                    iInv_VendorService.Update(v);
                    result = 1;
                    message = "Update Success";
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = ex.Message;
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllVendor()
        {
            List<VendorViewModel> objList = new gHRMDBContext().Database.SqlQuery<VendorViewModel>(
                "SELECT v.*,o.OfficeName FROM inv.Vendor v " +
                "INNER JOIN dbo.Office o ON v.OfficeID=o.OfficeID " +
                "WHERE v.IsActive=1 AND o.OfficeID={0}"
                , LoginUserOfficeID).ToList();
            var currentPageRecords = Mapper.Map<IEnumerable<VendorViewModel>, IEnumerable<VendorViewModel>>(objList);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = objList.Count() }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetByVendorID(int ids, string status)
        {
            var v = iInv_VendorService.GetById(ids);
            if (status == "u")
                return Json(new { Result = "OK", Records = v }, JsonRequestBehavior.AllowGet);
            else if (status == "d")
            {
                if (v.Balance > 0)
                    return Json(new { message = "Balance has been found" }, JsonRequestBehavior.AllowGet);
                else
                {
                    v.IsActive = false;
                    iInv_VendorService.Update(v);
                    return Json(new { message = "Delete Successfull" }, JsonRequestBehavior.AllowGet);
                }
            }
            else
                return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
        }



        #region MultilebelCategory table 
        public JsonResult ProductType(MultiCategory obj, string status, bool isAutoGenerate)
        {
            var result = 0;
            var message = "";
            try
            {
                var c = multiCategoryService.GetMany(x => x.LebelNo == 1).ToList();
                if (status == "I")
                {
                    bool ins = false;

                    if (c.Any())
                    {
                        if (c.Where(x => x.CategoryName == obj.CategoryName).Any())
                        { result = 0; message = "Name Already Exists"; }
                        else
                            ins = true;
                    }
                    else
                        ins = true;
                    if (ins)
                    {
                        int count = multiCategoryService.GetManyWithActiveInActive(x => x.LebelNo == 1).Count() + 1;
                        if (isAutoGenerate)
                            obj.CategoryCode = count < 10 ? "0" + count.ToString() : count.ToString();
                        else if (string.IsNullOrEmpty(obj.CategoryCode))
                            obj.CategoryCode = count < 10 ? "0" + count.ToString() : count.ToString();
                        if (c.Where(x => x.CategoryCode == obj.CategoryCode).Any())
                        { result = 0; message = "Type Code Already Exists"; }
                        else
                        {
                            obj.CreateBy = LoginUserOfficeID;
                            obj.CreateDate = DateTime.UtcNow;
                            obj.IsActive = true;
                            obj.LebelNo = 1;
                            multiCategoryService.Create(obj);
                            result = 1;
                            message = "Successfully Saved";
                        }
                    }
                }
                else if (status == "U")
                {
                    if (c.Where(x => x.CategoryName == obj.CategoryName).Any())
                    { result = 0; message = "Type Name Already Exists"; }
                    else
                    {
                        var cata = multiCategoryService.GetById(obj.MultiCategoryID);
                        cata.CategoryName = obj.CategoryName;
                        cata.UpdateBy = LoginUserOfficeID;
                        cata.UpdateDate = DateTime.UtcNow;
                        cata.IsActive = true;
                        multiCategoryService.Update(cata);
                        result = 1;
                        message = "Successfully Updated";
                    }
                }

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTypeXByID(int ids, string status)
        {
            var cata = multiCategoryService.GetById(ids);
            if (status == "u")
                return Json(new { Result = "OK", Records = cata }, JsonRequestBehavior.AllowGet);
            else if (status == "d")
            {
                cata.IsActive = false;
                multiCategoryService.Update(cata);
                return Json(new { message = "Delete Successfull" }, JsonRequestBehavior.AllowGet);
            }
            else
                return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllProductLebelWise(int lebelNo, int parentID)
        {
            var objLst = multiCategoryService.GetMany(x => x.LebelNo == lebelNo && x.ParentID == (parentID == 0 ? x.ParentID : parentID)).ToList();
            if (!objLst.Any())
                objLst = new List<MultiCategory>();
            return Json(new { Result = "OK", Records = objLst, TotalRecordCount = objLst.Count() }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ProductCategory(MultiCategory obj, string status, bool isAutoGenerate)
        {
            var result = 0;
            var message = "";
            if (obj.ParentID.HasValue)
            {
                try
                {
                    var c = multiCategoryService.GetMany(x => x.LebelNo == 2).ToList();
                    if (status == "I")
                    {
                        bool ins = false;
                        if (c.Any())
                        {
                            if (c.Where(x => x.CategoryName == obj.CategoryName).Any())
                            { result = 0; message = "Name Already Exists"; }
                            else
                                ins = true;
                        }
                        else
                            ins = true;
                        if (ins)
                        {

                            var typeObj = multiCategoryService.GetById(obj.ParentID ?? 0);
                            int count = multiCategoryService.GetManyWithActiveInActive(x => x.LebelNo == 2).Count() + 1;
                            if (isAutoGenerate)
                                obj.CategoryCode = typeObj.CategoryCode + (count < 10 ? "0" + count.ToString() : count.ToString());
                            else if (string.IsNullOrEmpty(obj.CategoryCode))
                                obj.CategoryCode = count < 10 ? "0" + count.ToString() : count.ToString();
                            if (c.Where(x => x.CategoryCode == obj.CategoryCode).Any())
                            { result = 0; message = "Category OR Subcategory Code Already Exists"; }
                            else
                            {
                                obj.CreateBy = LoginUserOfficeID;
                                obj.CreateDate = DateTime.UtcNow;
                                obj.IsActive = true;
                                obj.LebelNo = 2;
                                multiCategoryService.Create(obj);
                                result = 1;
                                message = "Successfully Saved";
                            }
                        }
                    }
                    else if (status == "U")
                    {
                        if (c.Where(x => x.CategoryName == obj.CategoryName).Any())
                        { result = 0; message = "Category Name Already Exists"; }
                        else
                        {
                            var cata = multiCategoryService.GetById(obj.MultiCategoryID);
                            cata.CategoryName = obj.CategoryName;
                            cata.UpdateBy = LoginUserOfficeID;
                            cata.UpdateDate = DateTime.UtcNow;
                            cata.IsActive = true;
                            multiCategoryService.Update(cata);
                            result = 1;
                            message = "Successfully Updated";
                        }
                    }
                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
            else message = "Type not found";
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllProductCategory(int jtStartIndex, int jtPageSize, string jtSorting, string filterColumn, string filterValue)
        {
            gHRMDBContext db = new gHRMDBContext();
            var obj = (from tp in db.MultiCategorys
                       join cat in db.MultiCategorys on tp.MultiCategoryID equals cat.ParentID
                       where tp.LebelNo == 1 && tp.IsActive == true && cat.IsActive == true && cat.LebelNo == 2
                       select new { cat.MultiCategoryID, TypeCode = tp.CategoryCode, TypeName = tp.CategoryName, CategoryCode = cat.CategoryCode, CategoryName = cat.CategoryName });

            int count = obj.Count();
            var currentPageRecords = obj.OrderBy(x => x.MultiCategoryID).ToList().Skip(jtStartIndex).Take(jtPageSize);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = count, JsonRequestBehavior.AllowGet });
        }
        #endregion MultilebelCategory table 

        public JsonResult ProductSubCategory(MultiCategory obj, string status, bool isAutoGenerate)
        {
            var result = 0;
            var message = "";
            if (obj.ParentID.HasValue)
            {
                try
                {
                    var c = multiCategoryService.GetMany(x => x.LebelNo == 3).ToList();
                    if (status == "I")
                    {
                        bool ins = false;

                        if (c.Any())
                        {
                            if (c.Where(x => x.CategoryName == obj.CategoryName).Any())
                            { result = 0; message = "Name Already Exists"; }
                            else
                                ins = true;
                        }
                        else
                            ins = true;
                        if (ins)
                        {

                            var cateObj = multiCategoryService.GetById(obj.ParentID ?? 0);
                            var type = multiCategoryService.GetById(cateObj.ParentID ?? 0);
                            int count = multiCategoryService.GetManyWithActiveInActive(x => x.LebelNo == 3).Count() + 1;
                            if (isAutoGenerate)
                                obj.CategoryCode = type.CategoryCode + cateObj.CategoryCode + (count < 10 ? "0" + count.ToString() : count.ToString());
                            else if (string.IsNullOrEmpty(obj.CategoryCode))
                                obj.CategoryCode = count < 10 ? "0" + count.ToString() : count.ToString();
                            if (c.Where(x => x.CategoryCode == obj.CategoryCode).Any())
                            { result = 0; message = "Category OR Subcategory Code Already Exists"; }
                            else
                            {
                                obj.CreateBy = LoginUserOfficeID;
                                obj.CreateDate = DateTime.UtcNow;
                                obj.IsActive = true;
                                obj.LebelNo = 3;
                                multiCategoryService.Create(obj);
                                result = 1;
                                message = "Successfully Saved";
                            }

                        }
                    }
                    else if (status == "U")
                    {
                        if (c.Where(x => x.CategoryName == obj.CategoryName).Any())
                        { result = 0; message = "Subcategory Name Already Exists"; }
                        else
                        {
                            var cata = multiCategoryService.GetById(obj.MultiCategoryID);
                            cata.CategoryName = obj.CategoryName;
                            cata.ParentID = obj.ParentID;
                            cata.UpdateBy = LoginUserOfficeID;
                            cata.UpdateDate = DateTime.UtcNow;
                            cata.IsActive = true;
                            multiCategoryService.Update(cata);
                            result = 1;
                            message = "Successfully Updated";
                        }
                    }

                }
                catch (Exception ex)
                {
                    message = ex.Message;
                }
            }
            else message = "Category not found";
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllProductSubCategory(int jtStartIndex, int jtPageSize, string jtSorting, string filterColumn, string filterValue)
        {
            gHRMDBContext db = new gHRMDBContext();
            var obj = (from tp in db.MultiCategorys
                       join cat in db.MultiCategorys on tp.MultiCategoryID equals cat.ParentID
                       join subcat in db.MultiCategorys on cat.MultiCategoryID equals subcat.ParentID
                       where tp.IsActive == true && cat.IsActive == true && subcat.IsActive == true
                       && tp.LebelNo == 1 && cat.LebelNo == 2 && subcat.LebelNo == 3
                       select new
                       {
                           subcat.MultiCategoryID,
                           TypeCode = tp.CategoryCode,
                           TypeName = tp.CategoryName,
                           CategoryCode = cat.CategoryCode,
                           CategoryName = cat.CategoryName,
                           SubcategoryCode = subcat.CategoryCode,
                           SubcategoryName = subcat.CategoryName
                       });

            int count = obj.Count();
            var currentPageRecords = obj.OrderBy(x => x.MultiCategoryID).ToList().Skip(jtStartIndex).Take(jtPageSize);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = count, JsonRequestBehavior.AllowGet });
        }
        #endregion Vendor

        #region Item Manufacturers
        [HttpPost]
        public async Task<ActionResult> ItemManufacturers(ItemManufacturersViewModel model)
        {
            if (string.IsNullOrEmpty(model.Code))
            {
                return Json(new { Result = "ERROR", Message = "Code is required" });
            }
            else if (string.IsNullOrEmpty(model.Name))
            {
                return Json(new { Result = "ERROR", Message = "Name is required" });
            }
            try
            {
                var entity = new ItemManufacturers();
                entity.Code = model.Code;
                entity.Name = model.Name;
                entity.Description = model.Description;
                entity.IsActive = true;
                entity.CreateUser = (int?)LoggedInEmployeeId;
                entity.CreateDate = DateTime.UtcNow;
                iItemManufacturersService.Create(entity);

                await PostItemManufacturer(entity);

                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                string Message = CommonHelper.GetError(ex);
                if (Message.Contains("UK_ItemManufacturers_Code"))
                {
                    Message = "Manufacturer Code already exists";
                }
                else if (Message.Contains("UK_ItemManufacturers_Name"))
                {
                    Message = "Manufacturer name already exists";
                }
                return Json(new { Result = "ERROR", Message = Message });
            }
        }

        [HttpPost]
        public ActionResult Manufacturers(ItemManufacturersViewModel model)
        {
            //ModelState.Remove("Id");
            //if (ModelState.IsValid)
            //{
            var checkduplicate = iItemManufacturersService.GetMany(x => x.Code == model.Code || x.Name == model.Name);

            if (checkduplicate.Any())
                return GetErrorMessageResult("Manufacturer name already exists");
            else
            {
                using (TransactionScope ts = new TransactionScope())
                {
                    try
                    {
                        var entity = new ItemManufacturers();
                        entity.Code = model.Code;
                        entity.Name = model.Name;
                        entity.Description = model.Description;
                        entity.IsActive = true;
                        entity.CreateUser = (int?)LoggedInEmployeeId;
                        entity.CreateDate = DateTime.UtcNow;
                        iItemManufacturersService.Create(entity);

                        ts.Complete();
                        ts.Dispose();
                        return GetSuccessMessageResult();
                    }
                    catch (Exception ex)
                    {
                        ts.Dispose();
                        return Json(new { Result = "ERROR", Message = ex.Message });
                    }
                }
            }
            //}
            //else return GetErrorMessageResult("Checked All");
        }
        public JsonResult GetAllManufacturers(int jtStartIndex, int jtPageSize, string jtSorting, string filterColumn, string filterValue)
        {
            var manufacturerlist = iItemManufacturersService.GetMany(t => t.IsActive == true);

            var currentPageRecords = manufacturerlist.Skip(jtStartIndex).Take(jtPageSize);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = manufacturerlist.LongCount(), JsonRequestBehavior.AllowGet });
        }
        public JsonResult GetByManufacturerID(int ids, string status)
        {
            if (status == "u")
            {
                var v = iItemManufacturersService.GetById(ids);
                return Json(new { Result = "OK", Records = v }, JsonRequestBehavior.AllowGet);
            }
            else if (status == "d")
            {
                iItemManufacturersService.Delete(ids);
                return Json(new { message = "Delete Successfull" }, JsonRequestBehavior.AllowGet);
            }
            else
                return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateItemManufacturer(ItemManufacturersViewModel model)
        {
            int result = 1;
            var message = "";
            try
            {
                if (ModelState.IsValid)
                {
                    var entity = iItemManufacturersService.GetById(model.Id);
                    entity.Code = model.Code;
                    entity.Name = model.Name;
                    entity.IsActive = true;
                    entity.UpdateUser = (int?)LoggedInEmployeeId;
                    entity.UpdateDate = DateTime.UtcNow;
                    iItemManufacturersService.Update(entity);
                    result = 1;
                    message = "Updated Successfully";
                    return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                message = CommonHelper.GetError(ex);
                if (message.Contains("UK_ItemManufacturers_Code"))
                {
                    message = "Manufacturer Code already exists";
                }
                else if (message.Contains("UK_ItemManufacturers_Name"))
                {
                    message = "Manufacturer name already exists";
                }
                return Json(new { result = 0, message = message });
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Item Types

        [HttpPost]
        public ActionResult ItemTypes(ItemTypesViewModel model)
        {

            try
            {
                ModelState.Remove("Id");
                if (ModelState.IsValid)
                {
                    var checkduplicate = iItemTypesService.GetMany(x => x.Name == model.Name);

                    if (checkduplicate.Any())
                    {
                        return GetErrorMessageResult("Item type already exists");
                    }
                    else
                    {
                        var entity = new ItemTypes();
                        entity.Name = model.Name;
                        entity.Description = model.Description;
                        entity.IsActive = true;
                        entity.CreateUser = (int?)LoggedInEmployeeId;
                        entity.CreateDate = DateTime.UtcNow;
                        iItemTypesService.Create(entity);
                        return GetSuccessMessageResult();
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
            return GetSuccessMessageResult();
        }

        public JsonResult GetAllItemTypes(int jtStartIndex, int jtPageSize, string jtSorting, string filterColumn, string filterValue)
        {
            var itemTypeslist = iItemTypesService.GetMany(t => t.IsActive == true);

            var currentPageRecords = itemTypeslist.Skip(jtStartIndex).Take(jtPageSize);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = itemTypeslist.LongCount(), JsonRequestBehavior.AllowGet });
        }
        public JsonResult GetByItemTypeID(int ids, string status)
        {
            var v = iItemTypesService.GetById(ids);
            if (status == "u")
                return Json(new { Result = "OK", Records = v }, JsonRequestBehavior.AllowGet);
            else if (status == "d")
            {
                v.IsActive = false;
                iItemTypesService.Update(v);
                return Json(new { message = "Delete Successfull" }, JsonRequestBehavior.AllowGet);
            }
            else
                return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateItemTypes(ItemTypesViewModel model)
        {
            int result = 1;
            var message = "";
            try
            {
                if (ModelState.IsValid)
                {
                    var checkduplicate = iItemTypesService.GetMany(x => x.Id != model.Id && x.Name == model.Name);

                    if (checkduplicate.Any())
                    {
                        return GetErrorMessageResult("Item Types already exists");
                    }
                    else
                    {
                        var entity = iItemTypesService.GetById(model.Id);
                        entity.Name = model.Name;
                        entity.Description = model.Description;
                        entity.IsActive = true;
                        entity.UpdateUser = (int?)LoggedInEmployeeId;
                        entity.UpdateDate = DateTime.UtcNow;
                        iItemTypesService.Update(entity);
                        result = 1;
                        message = "Updated Successfully";
                        return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region ItemUnits

        [HttpPost]
        public ActionResult ItemUnits(ItemUnitsViewModel model)
        {

            try
            {
                ModelState.Remove("Id");
                if (ModelState.IsValid)
                {
                    var checkduplicate = iItemUnitsService.GetMany(x => x.Name == model.Name);

                    if (checkduplicate.Any())
                    {
                        return GetErrorMessageResult("Item Unit already exists");
                    }
                    else
                    {
                        var entity = new ItemUnits();
                        entity.Name = model.Name;
                        entity.ShortName = model.ShortName;
                        entity.IsActive = true;
                        entity.CreateUser = (int?)LoggedInEmployeeId;
                        entity.CreateDate = DateTime.UtcNow;
                        iItemUnitsService.Create(entity);
                        return GetSuccessMessageResult();
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
            return GetSuccessMessageResult();
        }

        public JsonResult GetAllItemUnits(int jtStartIndex, int jtPageSize, string jtSorting, string filterColumn, string filterValue)
        {
            var itemUnitsList = iItemUnitsService.GetMany(t => t.IsActive == true);

            var currentPageRecords = itemUnitsList.Skip(jtStartIndex).Take(jtPageSize);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = itemUnitsList.LongCount(), JsonRequestBehavior.AllowGet });
        }
        public JsonResult GetByItemUnitID(int ids, string status)
        {
            var v = iItemUnitsService.GetById(ids);
            if (status == "u")
                return Json(new { Result = "OK", Records = v }, JsonRequestBehavior.AllowGet);
            else if (status == "d")
            {
                v.IsActive = false;
                iItemUnitsService.Update(v);
                return Json(new { message = "Delete Successfull" }, JsonRequestBehavior.AllowGet);
            }
            else
                return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult UpdateItemUnits(ItemUnitsViewModel model)
        {
            int result = 1;
            var message = "";
            try
            {
                if (ModelState.IsValid)
                {
                    var checkduplicate = iItemUnitsService.GetMany(x => x.Id != model.Id && x.Name == model.Name && x.ShortName == model.ShortName);

                    if (checkduplicate.Any())
                    {
                        return GetErrorMessageResult("Item Units already exists");
                    }
                    else
                    {
                        var entity = iItemUnitsService.GetById(model.Id);
                        entity.Name = model.Name;
                        entity.ShortName = model.ShortName;
                        entity.IsActive = true;
                        entity.UpdateUser = (int?)LoggedInEmployeeId;
                        entity.UpdateDate = DateTime.UtcNow;
                        iItemUnitsService.Update(entity);
                        result = 1;
                        message = "Updated Successfully";
                        return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
            return Json(new { result = result, message = message }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Item Groups

        [HttpPost]
        public async Task<ActionResult> ItemGroups(ItemGroupsViewModel model)
        {
            ModelState.Remove("Id");
            if (ModelState.IsValid)
            {
                var checkduplicateCode = iItemGroupsService.GetMany(x => x.Code == model.Code);
                var checkduplicateName = iItemGroupsService.GetMany(x => x.Name == model.Name);
                if (checkduplicateCode.Any() && checkduplicateName.Any())
                    return GetErrorMessageResult("Item group Code and Name already exists");
                //else if (checkduplicateName.Any())
                //    return GetErrorMessageResult("Item group Name already exists");
                else
                {
                    //using (TransactionScope ts = new TransactionScope())
                    //{
                    try
                    {
                        var entity = new ItemGroups();
                        entity.Code = model.Code;
                        entity.Name = model.Name;
                        entity.Description = model.Description;
                        entity.IsActive = true;
                        entity.CreateUser = (int?)LoggedInEmployeeId;
                        entity.CreateDate = DateTime.UtcNow;

                        iItemGroupsService.Create(entity);
                        await PostItemGroups(entity);
                        //ts.Complete();
                        //ts.Dispose();
                        return GetSuccessMessageResult();
                    }
                    catch (Exception ex)
                    {
                        // ts.Dispose();
                        return Json(new { Result = "ERROR", Message = ex.Message });
                    }
                    //}
                }
            }
            else return GetErrorMessageResult("Checked All");
        }
        public JsonResult GetAllItemGroups(int jtStartIndex, int jtPageSize, string jtSorting, string filterColumn, string filterValue)
        {
            var itemGroupList = iItemGroupsService.GetMany(t => t.IsActive == true);

            var currentPageRecords = itemGroupList.Skip(jtStartIndex).Take(jtPageSize);

            return Json(new { Result = "OK", Records = currentPageRecords, TotalRecordCount = itemGroupList.LongCount(), JsonRequestBehavior.AllowGet });
        }
        public JsonResult GetByItemGroupID(int ids, string status)
        {
            var v = iItemGroupsService.GetById(ids);
            if (status == "u")
                return Json(new { Result = "OK", Records = v }, JsonRequestBehavior.AllowGet);
            else if (status == "d")
            {
                v.IsActive = false;
                iItemGroupsService.Update(v);
                return Json(new { message = "Delete Successfull" }, JsonRequestBehavior.AllowGet);
            }
            else
                return Json(new { message = "" }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetByItemGroupCode()
        {
            var autoCode = spService.GetDataWithoutParameter("inv.GetItemGroupCode");
            object v = null;
            if (autoCode.Tables.Count>0)
            {
                v = autoCode.Tables[0].Rows[0]["Code"].ToString();
            }

          
            return Json(new { Result = "OK", Records = v }, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult UpdateItemGroup(ItemGroupsViewModel model)
        {
            int result = 1;
            var message = "";
            try
            {
                if (ModelState.IsValid)
                {
                    var checkduplicate = iItemGroupsService.GetMany(x => x.Id != model.Id && (x.Code == model.Code && x.Name == model.Name));

                    if (checkduplicate.Any())
                    {
                        return GetErrorMessageResult("Item group already exists");
                    }
                    else
                    {
                        var entity = iItemGroupsService.GetById(model.Id);
                        entity.Code = model.Code;
                        entity.Name = model.Name;
                        entity.IsActive = true;
                        entity.UpdateUser = (int?)LoggedInEmployeeId;
                        entity.UpdateDate = DateTime.UtcNow;
                        iItemGroupsService.Update(entity);
                        result = 1;
                        message = "Updated Successfully";
                        return Json(new { Result = result, Message = message }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
            return Json(new { Result = result, Message = message }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult LoadManufacturers([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var List_ViewModel = iItemManufacturersService.GetMany(x => x.IsActive)
                    .Select(x => new {
                        Id = x.Id,
                        Code = x.Code,
                        Name = x.Name,
                        Description = x.Description
                    }).ToList();
                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public JsonResult LoadItemGroups([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var List_ViewModel = iItemGroupsService.GetMany(x => x.IsActive)
                    .Select(x => new {
                        Id = x.Id,
                        Code = x.Code,
                        Name = x.Name,
                        Description = x.Description
                    }).ToList();
                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public JsonResult LoadCategories([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var List_ViewModel = iCateService.GetMany(x => x.IsActive && x.ParentCategoryID == null)
                    .Select(x => new {
                        CategorySubCategoryID = x.CategorySubCategoryID,
                        CateorSubCateCode = x.CateorSubCateCode,
                        CategorySubCategoryName = x.CategorySubCategoryName,
                        NameInBangla = x.NameInBangla
                    }).ToList();
                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public JsonResult LoadSubCategories([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                gHRMDBContext DB = new gHRMDBContext();
                var List_ViewModel = (from SC in DB.InvCategoryOrSubCategory
                        join C in DB.InvCategoryOrSubCategory on SC.ParentCategoryID equals C.CategorySubCategoryID
                        where SC.IsActive
                        select new {
                            CategorySubCategoryID = SC.CategorySubCategoryID,
                            CateorSubCateCode = SC.CateorSubCateCode,
                            CategorySubCategoryName = SC.CategorySubCategoryName,
                            NameInBangla = SC.NameInBangla,
                            CategoryName = null == C ? "" : C.CategorySubCategoryName
                        }).ToList();
                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        #endregion

        #endregion Ajax Call

        #region Common Methods
        public JsonResult GetAllEmployeeCodeXMaping(string empcode)
        {
            List<int> officeArr = new List<int>();
            IEnumerable<string> empCodeArr;
            int officeID = (LoginUserOfficeID ?? 0);
            if (officeID == 1)
                empCodeArr = iEmployeeService.GetMany(x => x.IsActive == true && x.EmployeeCode.Contains(empcode)).Select(x => x.EmployeeCode);
            else
            {
                officeArr.Add((LoginUserOfficeID ?? 0));
                empCodeArr = iEmployeeService.GetMany(x => x.IsActive == true && x.EmployeeCode.Contains(empcode) && officeArr.Contains(x.OfficeId.Value)).Select(x => x.EmployeeCode);
            }

            return Json(new { Result = "OK", Records = empCodeArr }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllBranch(string officeCode)
        {
            string msg = "";
            var offList = new List<string>();
            try
            {
                int officeID = (LoginUserOfficeID ?? 0);
                if (officeID == 0)
                    msg = "LogOut";
                else
                {
                    if (string.IsNullOrEmpty(officeCode) | string.IsNullOrWhiteSpace(officeCode))
                        msg = "";
                    else
                    {
                        if (officeCode.Length > 1)
                        {
                            var office = iIOfficeService.GetById(officeID);
                            if (office.OfficeLevel == 1)
                                offList = iIOfficeService.GetMany(x => (x.OfficeLevel == 1 || x.OfficeLevel == 2 || x.OfficeLevel == 4)
                                && x.FirstLevel == office.OfficeCode
                                && (x.OfficeCode.ToLower().Contains(officeCode.ToLower())
                                || x.OfficeName.ToLower().Contains(officeCode.ToLower()))
                                ).Select(x => x.OfficeCode + '-' + x.OfficeName).ToList();
                            else if (office.OfficeLevel == 2)
                            {
                                offList = iIOfficeService.GetMany(x => x.OfficeLevel == 4
                                && x.SecondLevel == office.OfficeCode
                                && (x.OfficeCode.ToLower().Contains(officeCode.ToLower())
                                || x.OfficeName.ToLower().Contains(officeCode.ToLower()))
                                ).Select(x => x.OfficeCode + '-' + x.OfficeName).ToList();
                                offList.Add(office.OfficeCode + '-' + office.OfficeName);
                            }
                            else
                            {
                                offList.Add(office.OfficeCode + '-' + office.OfficeName);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                offList = new List<string>();
            }

            return Json(new { Message = msg, Records = offList }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUpperOffice()
        {
            if (LoginUserOfficeID.HasValue)
            {
                var off = iIOfficeService.GetById(LoginUserOfficeID.Value);
                string offLabel = (off.OfficeLevel == 3 ? off.SecondLevel : off.OfficeLevel == 2 ? off.FirstLevel : "");
                off = iIOfficeService.GetByOfficeCode(offLabel);
                if (off != null)
                {
                    List<InvWarehouse> wObj = iInvWarehouseService.GetMany(x => x.OfficeID == off.OfficeId).ToList();
                    return Json(new { Result = "OK", Records = wObj }, JsonRequestBehavior.AllowGet);
                }

                else
                    return Json(new { Result = "Error", Message = "This is not Valid Office" }, JsonRequestBehavior.AllowGet);
            }
            else return Json(new { Result = "Relogin" }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllZoneOffice()
        {
            var zone = iIOfficeService.GetAllZoneOffice("", CompanyID ?? 0);
            if (LoginUserOfficeID > 1)
            {
                if (zone.Where(x => x.OfficeID == LoginUserOfficeID).Any())
                    zone = zone.Where(x => x.OfficeID == LoginUserOfficeID);
            }
            var sl = zone.Select(s => new SelectListItem() { Value = s.OfficeID.ToString(), Text = string.Format("{0} - {1}", s.OfficeCode, s.OfficeName) }).ToList();
            return Json(sl, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemSearchXCategory(int categoryID, string item)
        {
            string msg = "";
            var objList = new List<string>();
            try
            {
                int officeID = (LoginUserOfficeID ?? 0);
                if (officeID == 0)
                    msg = "LogOut";
                else
                {
                    if (string.IsNullOrEmpty(item) | string.IsNullOrWhiteSpace(item))
                        msg = "";
                    else
                    {
                        if (categoryID > 0)
                        {
                            if (item.Length > 1)
                                objList = iITemService.GetMany(x => x.CategoryID == categoryID
                                && (x.ItemName.ToLower().Contains(item.ToLower()) || x.ItemCode.Contains(item)))
                                .Select(s => s.ItemCode + "~" + s.ItemName).ToList();
                        }
                    }
                }
            }
            catch (Exception)
            {
                objList = new List<string>();
            }

            return Json(new { Message = msg, Records = objList }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemWisePriceAndQty(int categoryID, string itemCode, string itemName)
        {
            string msg = "";
            List<InvStoreExistPriceViewModel> obj = new List<InvStoreExistPriceViewModel>();
            try
            {
                int officeID = (LoginUserOfficeID ?? 0);
                if (officeID == 0)
                    msg = "LogOut";
                else
                {
                    if (categoryID > 0)
                    {
                        if (string.IsNullOrEmpty(itemCode) | string.IsNullOrWhiteSpace(itemCode) | categoryID == 0)
                            msg = "Data Not Complete";
                        else
                            obj = new gHRMDBContext().Database.SqlQuery<InvStoreExistPriceViewModel>("exec inv_sp_storePriceXItem " + officeID + ",'" + itemCode + "','" + itemName + "'," + categoryID + "").ToList();

                    }
                }
            }
            catch (Exception)
            {
                obj = new List<InvStoreExistPriceViewModel>();
            }
            if (obj == null) obj = new List<InvStoreExistPriceViewModel>();
            return Json(new { Message = msg, Records = obj }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult NoGenerate(string prefix)
        {
            if (LoginUserOfficeID.HasValue)
            {
                using (gHRMDBContext db = new gHRMDBContext())
                {
                    var req = db.Database.SqlQuery<string>("exec inv.sp_Inv_NoGenerate {0},'" + prefix + "'", (LoginUserOfficeID ?? 0)).ToList();
                    return Json(new { status = 1, Result = req.First() }, JsonRequestBehavior.AllowGet);
                }
            }
            else return Json(new { status = 0 }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemSearchXCategory_New(int categoryID, string item)
        {
            string msg = "";
            var objList = new List<string>();
            try
            {
                int officeID = (LoginUserOfficeID ?? 0);
                if (officeID == 0)
                    msg = "LogOut";
                else
                {
                    if (string.IsNullOrEmpty(item) | string.IsNullOrWhiteSpace(item))
                        msg = "";
                    else
                    {
                        if (categoryID > 0)
                        {
                            if (item.Length > 1)
                                objList = itemsService.GetMany(x => x.CategoryId == categoryID
                                && (x.ItemName.ToLower().Contains(item.ToLower()) || x.ItemCode.Contains(item))).Take(20)
                                .Select(s => s.ItemCode + "~" + s.ItemName).ToList(); //s.ItemCode + "~" +
                        }
                    }
                }
            }
            catch (Exception)
            {
                objList = new List<string>();
            }

            return Json(new { Message = msg, Records = objList }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemSearchXCategory_Update(int categoryID, string item)
        {
            string msg = "";
            var objList = new List<Items>();
            try
            {
                int officeID = (LoginUserOfficeID ?? 0);
                if (officeID == 0)
                    msg = "LogOut";
                else
                {
                    if (string.IsNullOrEmpty(item) | string.IsNullOrWhiteSpace(item))
                        msg = "";
                    else
                    {
                        if (categoryID > 0)
                        {
                            if (item.Length > 1)
                                objList = itemsService.GetMany(x => x.CategoryId == categoryID
                                && (x.ItemName.ToLower().Contains(item.ToLower()) || x.ItemCode.Contains(item))).Take(20).ToList(); //s.ItemCode + "~" +
                        }
                    }
                }
            }
            catch (Exception)
            {
                objList = new List<Items>();
            }

            return Json(new { Message = msg, Records = objList }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemIDXCategoryANDItemInfo_New(int categoryID, string itemCode, string itemName)
        {
            string msg = "";
            Items obj = new Items();
            try
            {
                int officeID = (LoginUserOfficeID ?? 0);
                if (officeID == 0)
                    msg = "LogOut";
                else
                {
                    if (categoryID > 0)
                    {
                        if (string.IsNullOrEmpty(itemCode) | string.IsNullOrWhiteSpace(itemCode) | categoryID == 0)
                            msg = "Data Not Complete";
                        else
                            obj = itemsService.GetMany(x => x.CategoryId == categoryID && x.ItemCode == itemCode && x.ItemName == itemName).First();

                    }
                }
            }
            catch (Exception)
            {
                obj = new Items();
            }
            if (obj == null) obj = new Items();
            return Json(new { Message = msg, Records = obj }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region    API
        private async Task PostItemManufacturer(ItemManufacturers obj)
        {
            var json = "{\"id\":null,\"name\":\"" + obj.Name + "\",\"status\":true ,\"inventoryId\":" + obj.Id + "}"; //new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(obj);

            string token = "";
            HttpCookie cookie = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"];

            if (Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"] != null)
                token = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"].Value;
            string responseResult;
            var hostURI = $"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/medicine-brand/add";

            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers["Authorization"] = $"Bearer {token}";
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                await streamWriter.WriteAsync(json);
                streamWriter.Flush();
                streamWriter.Close();
            }

            using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
            {
                Stream dataStream = httpWebResponse.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                responseResult = await reader.ReadToEndAsync();
                var arr = responseResult.Replace("{", "").Replace("}", "").Split(',');
                arr = arr[1].Split(':');
                //   Health Refference ID restore
                long healthID = 0;
                long.TryParse(arr[2], out healthID);

                if (healthID > 0)
                    new gHRMDBContext().Database.ExecuteSqlCommand("Update [inv].[ItemManufacturers] SET IsActive=1,HealthID=" + healthID + " WHERE Id=" + obj.Id + "");
                reader.Close();
                dataStream.Close();
            }
        }
        private async Task PostItemGroups(ItemGroups obj)
        {

            var json = "{\"id\":null,\"name\":\"" + obj.Name + "\",\"status\":true,\"inventoryId\":" + obj.Id + "}"; //new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(obj);

            string token = "";
            HttpCookie cookie = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"];

            if (Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"] != null)
                token = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"].Value;
            string responseResult;
            var hostURI = $"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/medicine-group/add";

            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers["Authorization"] = $"Bearer {token}";
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                await streamWriter.WriteAsync(json);
                streamWriter.Flush();
                streamWriter.Close();
            }

            using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
            {
                Stream dataStream = httpWebResponse.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                responseResult = await reader.ReadToEndAsync();
                var arr = responseResult.Replace("{", "").Replace("}", "").Split(',');
                arr = arr[1].Split(':');
                //   Health Refference ID restore
                long healthID = 0;
                long.TryParse(arr[2], out healthID);

                if (healthID > 0)
                    new gHRMDBContext().Database.ExecuteSqlCommand("Update [inv].[ItemGroups] SET IsActive=1,HealthID=" + healthID + " WHERE Id=" + obj.Id + "");
                reader.Close();
                dataStream.Close();
            }


        }
        #endregion API
    }
}