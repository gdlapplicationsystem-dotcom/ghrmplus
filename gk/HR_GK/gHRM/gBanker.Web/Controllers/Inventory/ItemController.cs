using AutoMapper;
using gHRM.Core.Utilities;
using gHRM.Core.Utilities.Constants;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Inventory;
using gHRM.Service;
using gHRM.Service.StoreProcedure;
using gHRM.Web.ViewModels;
using gHRM.Web.ViewModels.Inventory;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers.Inventory
{
    public class ItemController : BaseController
    {
        public readonly IItemsService itemsService;
        private readonly IInv_CategoryOrSubCategoryService iCateService;
        private readonly IItemManufacturersService iItemManufacturersService;
        private readonly IItemGroupsService iItemGroupsService;
        private readonly IItemTypesService iItemTypesService;
        private readonly IItemUnitsService iItemUnitsService;
        private readonly IEmployeeSPService employeeSPService;
        private readonly IMultiCategoryService multiCategoryService;
        private readonly IStoreService storeService;
        public ItemController(IItemsService itemsService, IInv_CategoryOrSubCategoryService iCateService, IItemManufacturersService iItemManufacturersService
            , IItemGroupsService iItemGroupsService, IItemTypesService iItemTypesService, IItemUnitsService iItemUnitsService
            , IEmployeeSPService employeeSPService, IMultiCategoryService multiCategoryService, IStoreService storeService)
        {
            this.itemsService = itemsService;
            this.iCateService = iCateService;
            this.iItemManufacturersService = iItemManufacturersService;
            this.iItemGroupsService = iItemGroupsService;
            this.iItemTypesService = iItemTypesService;
            this.iItemUnitsService = iItemUnitsService;
            this.employeeSPService = employeeSPService;
            this.multiCategoryService = multiCategoryService;
            this.storeService = storeService;
        }

        #region Events
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult ItemDetails()
        {
            return View();
        }
        public ActionResult ItemEntry()
        {
            var model = new ItemsViewModel();
            GetCategory(model);
            GetManufacturer(model);
            GetGroup(model);
            GetType(model);
            GetUnit(model);
            return View(model);
        }

        public ActionResult ItemAdd()
        {
            var model = new ItemsViewModel();

            GetMultiCategoryXLebel(model, 0, 1, 0);
            GetMultiCategoryXLebel(model, 0, 2, 0);
            GetMultiCategoryXLebel(model, 0, 3, 0);
            GetManufacturer(model);
            GetUnit(model);
            return View(model);
        }

        public ActionResult DuplicateGroups()
        {

            gHRMDBContext db = new gHRMDBContext();
            var groupid = 0;
            var groupAllMedicine = db.ItemGroups.Where(z => z.IsActive).ToList();
            foreach(var group in groupAllMedicine)
            {
                var duplicateGroups = db.ItemGroups.Where(k => k.Name == group.Name).ToList();
                if(duplicateGroups.Count>1)
                {                   
                    foreach(var duplicate in duplicateGroups)
                    {                        
                        if (duplicate == duplicateGroups.FirstOrDefault())
                        {
                            groupid = duplicate.Id;
                        }
                        else
                        {
                            // update in groups table to inactive one 
                            var updategroups = db.ItemGroups.Find(duplicate.Id);
                            updategroups.IsActive = false;
                            db.SaveChanges();
                        }
                        var item_in_duplicate_groups = db.Items.Where(z => z.GroupId == duplicate.Id).ToList();
                        foreach (var item in item_in_duplicate_groups)
                        {
                            var update = db.Items.Find(item.Id);
                            update.GroupId = groupid;
                            db.SaveChanges();
                        }
                       
                    }
                }
            }

            return null;
        }

        #endregion

        #region Common Methods
        private void GetCategory(ItemsViewModel model)
        {
            var categoryList = iCateService.GetMany(x => x.IsActive == true && x.ParentCategoryID == null).ToList();
            var view_categoryList = categoryList.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.CategorySubCategoryName,
                Value = p.CategorySubCategoryID.ToString()
            }).ToList();
            var catList = new List<SelectListItem>();
            catList.Add(new SelectListItem { Text = "Please Select", Value = "" });
            catList.AddRange(view_categoryList);
            model.CategoryList = catList;

            //List<Inv_CategoryOrSubCategory> subCategory;
            //subCategory = iCateService.GetMany(x => x.IsActive == true && x.ParentCategoryID != 0).ToList();
            //var view_SubCategoryList = subCategory.AsEnumerable().Select(p => new SelectListItem()
            //{
            //    Text = p.CategorySubCategoryName,
            //    Value = p.CategorySubCategoryID.ToString()
            //}).ToList();
            var subCatList = new List<SelectListItem>();
            subCatList.Add(new SelectListItem { Text = "Please Select", Value = "" });
            //subCatList.AddRange(view_SubCategoryList);
            model.SubCategoryList = subCatList;
        }
        public JsonResult GetSubCategory(int catId)
        {
            List<Inv_CategoryOrSubCategory> subCategory;
            subCategory = iCateService.GetMany(x => x.IsActive == true && x.ParentCategoryID != null && x.ParentCategoryID == catId).ToList();
            var view_SubCategoryList = subCategory.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.CategorySubCategoryName,
                Value = p.CategorySubCategoryID.ToString()
            }).ToList();
            //var subCatList = new List<SelectListItem>();
            //subCatList.Add(new SelectListItem { Text = "Please Select", Value = "" });
            //subCatList.AddRange(view_SubCategoryList);
            //model.SubCategoryList = subCatList;
            return Json(view_SubCategoryList, JsonRequestBehavior.AllowGet);
        }
        private void GetManufacturer(ItemsViewModel model)
        {
            var manufacturerList = iItemManufacturersService.GetMany(x => x.IsActive == true);
            var view_manufacturerList = manufacturerList.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.Name,
                Value = p.Id.ToString()
            }).ToList();
            var manuList = new List<SelectListItem>();
            manuList.Add(new SelectListItem { Text = "Please Select", Value = "" });
            manuList.AddRange(view_manufacturerList);
            model.ManufacturerList = manuList;
        }
        private void GetGroup(ItemsViewModel model)
        {
            var groupList = iItemGroupsService.GetMany(x => x.IsActive == true);
            var view_groupList = groupList.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.Name,
                Value = p.Id.ToString()
            }).OrderBy(z=>z.Text).ToList();
            var grpList = new List<SelectListItem>();
            grpList.Add(new SelectListItem { Text = "Please Select", Value = "" });
            grpList.AddRange(view_groupList);
            model.ItemGroupList = grpList;
        }
        private void GetType(ItemsViewModel model)
        {
            var typeList = iItemTypesService.GetMany(x => x.IsActive == true);
            var view_typeList = typeList.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.Name,
                Value = p.Id.ToString()
            }).ToList();
            var tpList = new List<SelectListItem>();
            tpList.Add(new SelectListItem { Text = "Please Select", Value = "" });
            tpList.AddRange(view_typeList);
            model.ItemTypeList = tpList;
        }
        private void GetUnit(ItemsViewModel model)
        {
            var unitList = iItemUnitsService.GetMany(x => x.IsActive == true);
            var view_unitList = unitList.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.Name,
                Value = p.Id.ToString()
            }).ToList();
            var unList = new List<SelectListItem>();
            unList.Add(new SelectListItem { Text = "Please Select", Value = "" });
            unList.AddRange(view_unitList);
            model.ItemUnitList = unList;
        }

        private void GetMultiCategoryXLebel(ItemsViewModel model, int id, int lebel, int lastParentID)
        {
            var lst = new List<SelectListItem>();
            lst.Add(new SelectListItem { Text = "Please Select", Value = "" });
            if (lebel == 1)
            {
                var typeLst = multiCategoryService.GetMany(x => x.LebelNo == lebel).Select(p => new SelectListItem()
                {
                    Text = p.CategoryName,
                    Value = p.MultiCategoryID.ToString(),
                    Selected = (id == p.MultiCategoryID ? true : false)
                }).ToList();

                if (typeLst.Any())
                    lst.AddRange(typeLst);
                model.ItemTypeList = lst;
            }
            else if (lebel == 2 || lebel == 3)
            {
                if (id > 0)
                {
                    var objLst = multiCategoryService.GetMany(x => x.LebelNo == lebel && x.ParentID == (lastParentID > 0 ? lastParentID : x.ParentID)).Select(p => new SelectListItem()
                    {
                        Text = p.CategoryName,
                        Value = p.MultiCategoryID.ToString(),
                        Selected = (id == p.MultiCategoryID ? true : false)
                    }).ToList();
                    lst.AddRange(objLst);
                }

                if (lebel == 2)
                    model.CategoryList = lst;
                else if (lebel == 3)
                    model.SubCategoryList = lst;
            }
        }


        #endregion Common Methods

        #region Ajax Call
        [HttpPost]
        public async Task<ActionResult> ItemEntry(ItemsViewModel model)
        {
            if (!ModelState.IsValid)
                return GetErrorMessageResult();
            else
            {
                var mappedData = Mapper.Map<ItemsViewModel, Items>(model);
                if (!itemsService.GetMany(x => x.ItemName == mappedData.ItemName).Any())
                {
                    //using (TransactionScope ts = new TransactionScope())
                    //{
                    try
                    {
                        mappedData.ItemCode = itemsService.AutoGenerateCode();
                        mappedData.IsActive = true;
                        mappedData.CreateBy = (int)LoggedInEmployeeId;
                        mappedData.CreateDate = DateTime.Now;
                        itemsService.Create(mappedData);
                        await PostItem(mappedData);
                        return GetSuccessMessageResult(mappedData.ItemCode);
                        //ts.Complete();
                        //ts.Dispose();
                    }
                    catch (Exception ex)
                    {
                        return GetErrorMessageResult(ex.Message);
                    }
                    //}

                    //if (healthID > 0)
                    //{
                    //    var item = itemsService.GetMany(x => x.Id == mappedData.Id).FirstOrDefault();
                    //    if (item != null)
                    //    {
                    //        item.HealthID = healthID;
                    //        if (msg != "")
                    //            item.IsActive = false;
                    //        itemsService.Update(item);
                    //    }
                    //}
                    //else
                    //{
                    //    var item = itemsService.GetMany(x => x.Id == mappedData.Id).FirstOrDefault();
                    //    if (msg == "")
                    //        msg = "Update Fail";
                    //    if (item != null)
                    //    {
                    //        item.IsActive = false;
                    //        itemsService.Update(item);
                    //    }
                    //}
                    //if (msg != "")
                    //    return GetErrorMessageResult(msg);
                    //else return GetSuccessMessageResult();
                }
                else
                    return GetErrorMessageResult("Duplicate Item found");
            }
        }

        [HttpPost]
        public ActionResult ItemAdd(ItemsViewModel model)
        {

            var mappedData = Mapper.Map<ItemsViewModel, Items>(model);

            try
            {
                var NoOfItem = new gHRMDBContext().Database.SqlQuery<int>("SELECT COUNT(*) NoOfItem FROM inv.Items").First() + 1;

                mappedData.ItemCode = (NoOfItem <= 9 ? "100" + NoOfItem.ToString() : NoOfItem > 9 && NoOfItem <= 99 ? "10" + NoOfItem.ToString()
                        : NoOfItem > 99 && NoOfItem <= 999 ? "1" + NoOfItem.ToString() : NoOfItem.ToString());
                mappedData.IsActive = true;
                mappedData.CreateBy = (int)LoggedInEmployeeId;
                mappedData.CreateDate = DateTime.Now;
                itemsService.Create(mappedData);


                return GetSuccessMessageResult();
            }
            catch (Exception ex)
            {
                return GetErrorMessageResult(ex.Message);
            }
            //}
        }

        public JsonResult LoadItemTypes([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var itemList = employeeSPService.GetDataWithoutParameter("inv.LoadItemTypes");
                var List_ViewModel = itemList.Tables[0].AsEnumerable()
                    .Select(row => new ItemsViewModel()
                    {
                        //rowSl = row.Field<string>("rowSl"),
                        Id = row.Field<int>("Id"),
                        CategoryName = row.Field<string>("CategoryName"),
                        SubCategoryName = row.Field<string>("SubCategoryName"),
                        ManufacturerName = row.Field<string>("ManufacturerName"),
                        GroupName = row.Field<string>("GroupName"),
                        TypeName = row.Field<string>("TypeName"),
                        UnitName = row.Field<string>("UnitName"),
                        ItemName = row.Field<string>("ItemName"),
                        ItemCode = row.Field<string>("ItemCode"),
                    }).ToList();

                DataSourceResult result = List_ViewModel.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }

        public JsonResult LoadItemDetails([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                gHRMDBContext db = new gHRMDBContext();
                var obj = (from itm in db.Items
                           join tp in db.MultiCategorys on itm.TypeId equals tp.MultiCategoryID
                           join cat in db.MultiCategorys on itm.CategoryId equals cat.MultiCategoryID
                           join subcat in db.MultiCategorys on itm.SubCategoryId equals subcat.MultiCategoryID
                           join brand in db.ItemManufacturers on itm.ManufacturerId equals brand.Id
                           join unit in db.ItemUnits on itm.UnitId equals unit.Id
                           where itm.IsActive == true
                           select new
                           {
                               itm.Id,
                               TypeCode = tp.CategoryCode,
                               TypeName = tp.CategoryName,
                               CategoryCode = cat.CategoryCode,
                               CategoryName = cat.CategoryName,
                               SubcategoryCode = subcat.CategoryCode,
                               SubcategoryName = subcat.CategoryName,
                               ItemCode = itm.ItemCode,
                               ItemName = itm.ItemName,
                               SalePrice = itm.SalePrice,
                               ManufacturerName = brand.Name,
                               UnitName = unit.Name
                           });

                DataSourceResult result = obj.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        public ActionResult Edit(int id)
        {
            var itemData = itemsService.GetById(Convert.ToInt32(id));
            var model = Mapper.Map<Items, ItemsViewModel>(itemData);
            GetCategory(model);
            GetManufacturer(model);
            GetGroup(model);
            GetType(model);
            GetUnit(model);

            List<Inv_CategoryOrSubCategory> subCategory;
            subCategory = iCateService.GetMany(x => x.IsActive == true && x.ParentCategoryID != null && x.ParentCategoryID == model.CategoryId).ToList();
            var view_SubCategoryList = subCategory.AsEnumerable().Select(p => new SelectListItem()
            {
                Text = p.CategorySubCategoryName,
                Value = p.CategorySubCategoryID.ToString()
            }).ToList();
            var subCatList = new List<SelectListItem>();
            subCatList.Add(new SelectListItem { Text = "Please Select", Value = "" });
            subCatList.AddRange(view_SubCategoryList);
            model.SubCategoryList = subCatList;
            return View(model);
        }

        public ActionResult EditItem(int id)
        {
            var itemData = itemsService.GetById(Convert.ToInt32(id));
            var model = Mapper.Map<Items, ItemsViewModel>(itemData);
            GetMultiCategoryXLebel(model, itemData.TypeId, 1, 0);
            GetMultiCategoryXLebel(model, itemData.CategoryId, 2, itemData.TypeId);
            GetMultiCategoryXLebel(model, itemData.SubCategoryId, 3, itemData.CategoryId);
            GetManufacturer(model);
            GetUnit(model);
            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(ItemsViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return GetErrorMessageResult();
                else
                {
                    var mappedData = Mapper.Map<ItemsViewModel, Items>(model);
                    mappedData.IsActive = true;
                    mappedData.UpdateBy = (int)LoggedInEmployeeId;
                    mappedData.UpdateDate = DateTime.Now;
                    itemsService.Update(mappedData);
                    return GetSuccessMessageResult();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ActionResult ItemDelete(int itemId)
        {
            try
            {
                int result = 0;
                var message = "";
                var entity = itemsService.GetById(itemId);
                entity.IsActive = false;
                entity.UpdateBy = (int)LoggedInEmployeeId;
                entity.UpdateDate = DateTime.Now;
                itemsService.Update(entity);
                result = 1;
                message = "Deleted Successfully";
                return Json(new { result = result, message = message, JsonRequestBehavior.AllowGet });
            }
            catch (Exception ex)
            {
                return Json(new { result = 0, message = ex.Message, JsonRequestBehavior.AllowGet });
            }
        }

        public JsonResult GetSearchInItemXStore(string prefix)
        {
            try
            {
                var obj = new gHRMDBContext().Database.SqlQuery<ItemXStoreSearchViewModel>("exec [inv].[sp_StoreXItem] "
                + (LoginUserOfficeID ?? 0) + ",'" + prefix + "'").ToList();

                return Json(obj, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new List<ItemXStoreSearchViewModel>(), JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult AutocompleteItem(string Term)
        {
            
                var itemObj = itemsService.GetMany(x => x.ItemCode.StartsWith(Term) || x.ItemName.StartsWith(Term))
                    .Select(s=>new { s.Id, ItemName = s.ItemCode+" - "+s.ItemName});
                return Json(new { data = itemObj }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult AutocompleteItemXCode(string Term)
        {

            var itemObj = itemsService.GetMany(x => x.ItemCode.StartsWith(Term) || x.ItemName.StartsWith(Term))
                .Select(s=>new { Id = s.Id,ItemCodeName=s.ItemCode+" - "+s.ItemName, ItemCode=s.ItemCode, ItemName=s.ItemName });
            return Json(new { data = itemObj }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AutocompleteItemForGJapan(string Term)
        {
            gHRMDBContext db = new gHRMDBContext();
            var obj = (from i in db.Items
                       join sobcat in db.MultiCategorys on i.SubCategoryId equals sobcat.MultiCategoryID
                       where i.IsActive == true && (i.ItemCode.StartsWith(Term) || i.ItemName.StartsWith(Term))
                       select new { i.Id, ItemName = sobcat.CategoryName + "->" + i.ItemCode + "-" + i.ItemName });

            return Json(new { data = obj }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult AutocompleteItemXCodeForGJapan(string Term)
        {
            gHRMDBContext db = new gHRMDBContext();
            var obj = (from i in db.Items
                       join sobcat in db.MultiCategorys on i.SubCategoryId equals sobcat.MultiCategoryID
                       where i.IsActive == true && (i.ItemCode.StartsWith(Term) || i.ItemName.StartsWith(Term))
                       select new { i.Id, ItemCodeName = sobcat.CategoryName + "->" + i.ItemCode + " - " + i.ItemName, i.ItemCode, i.ItemName });
            return Json(new { data = obj }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AutocompleteItemXStore(string Term)
        {
            try
            {
                if (!string.IsNullOrEmpty(Term))
                {
                    int StoreId = storeService.GetOfficeStoreId(LoginUserOfficeID.Value);
                    var obj = new gHRMDBContext().Database.SqlQuery<ItemXStoreSearchViewModel>("exec [inv].[sp_StoreXItem] "
                    + StoreId + ",'" + Term + "'")
                        .Select(x => new
                        {
                            Id = x.ItemID,
                            Name = x.ItemXInfo,
                            Qty = x.Qty
                        }).ToList();
                    return Json(new { data = obj }, JsonRequestBehavior.AllowGet);
                }
            }
            catch { }
            return Json(new { data = new string[] { } }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UnitPrice(int itemID)
        {
            decimal untiPrice = 0;
            try
            {
                int StoreId = storeService.GetOfficeStoreId(LoginUserOfficeID.Value);
                var obj = new gHRMDBContext().Database.SqlQuery<decimal>("SELECT TOP 1 Sale_Price FROM [inv].[Stock_In_Details] WHERE IsActive=1 and Store_Id=" +
              StoreId + " and ItemID=" + itemID + " and Current_Quantity>0 ORDER BY ID").ToList();
                if (obj.Any())
                    untiPrice = obj.First();
            }
            catch (Exception ex)
            {

            }
            return Json(untiPrice, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UnitPriceXCurrentQuantity(int itemid) 
        {
            var obj = new List<UnitPriceXCurrentQuantityViewModel>();
            try
            {
                obj= new gHRMDBContext().Database.SqlQuery<UnitPriceXCurrentQuantityViewModel>("inv.sp_UnitPriceXCurrentQuantity " + LoggedInOfficeID + "," + itemid + "").ToList();
            }
            catch (Exception)
            {
            }
            return Json(obj, JsonRequestBehavior.AllowGet);
        }

        public JsonResult LoadItemTypeForGrid([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var List_ViewModel = iItemTypesService.GetMany(x => x.IsActive)
                    .Select(x => new
                    {
                        Id = x.Id,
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
        #endregion

        #region    API
        private async Task PostItem(Items obj)
        {
            var mObj = new ItemManufacturers();
            var gObj = new ItemGroups();
            var tObj = new ItemTypes();
            if (obj.ManufacturerId > 0)
                mObj = iItemManufacturersService.GetById(obj.ManufacturerId);
            if (obj.GroupId > 0)
                gObj = iItemGroupsService.GetById(obj.GroupId);
            if (obj.TypeId > 0)
                tObj = iItemTypesService.GetById(obj.TypeId);
            var json = "{\"id\":null,\"name\":\"" + obj.ItemName + "\",\"medicineBrand\":{\"id\":" + mObj.HealthID +
               ",\"name\":\"" + mObj.Name + "\"},\"medicineGroup\":{\"id\":" + (gObj.HealthID ?? 0) + ",\"name\":\"" + gObj.Name + "\"},\"medicineType\":{\"id\":" + (tObj.HealthID ?? 0) + ",\"name\":\"" + tObj.Name + "\"},\"active\":true,\"inventoryId\":" + obj.Id + "}";

            string token = "";
            HttpCookie cookie = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"];

            if (Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"] != null)
                token = Request.Cookies["COOKIE_CURRENT_LOGGED_IN_ACCESSTOKEN"].Value;
            string responseResult;
            var hostURI = $"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/medicine/add";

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
                if (!string.IsNullOrEmpty(arr[2]))
                    long.TryParse(arr[2], out healthID);

                if (healthID > 0)
                    new gHRMDBContext().Database.ExecuteSqlCommand("Update [inv].[Items] SET IsActive=1,HealthID=" + healthID + " WHERE Id=" + obj.Id + "");

                reader.Close();
                dataStream.Close();
            }
        }

        #endregion API
    }
}