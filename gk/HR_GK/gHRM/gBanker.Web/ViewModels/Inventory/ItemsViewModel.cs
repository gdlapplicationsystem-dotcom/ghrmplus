using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels.Inventory
{
    public class ItemsViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Category")]
        [Required(ErrorMessage = "{0} is Required")]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string ManufacturerName { get; set; }
        public string GroupName { get; set; }
        public string TypeName { get; set; }
        public string UnitName { get; set; }


        [Display(Name = "Sub Category")]
        [Required(ErrorMessage = "{0} is Required")]
        public int SubCategoryId { get; set; }

        [Display(Name = "Manufacturer")]
        [Required(ErrorMessage = "{0} is Required")]
        public int ManufacturerId { get; set; }

        [Display(Name = "Group")]
        [Required(ErrorMessage = "{0} is Required")]
        public int GroupId { get; set; }

        [Display(Name = "Type")]
        [Required(ErrorMessage = "{0} is Required")]
        public int TypeId { get; set; }

        [Display(Name = "Unit")]
        [Required(ErrorMessage = "{0} is Required")]
        public int UnitId { get; set; }

        [Display(Name = "Barcode")]
        public byte? Barcode { get; set; }

        [Display(Name = "Item Name")]
        [Required(ErrorMessage = "{0} is Required")]
        [StringLength(150, ErrorMessage = "Maximum length is {1}")]
        public string ItemName { get; set; }

        [Display(Name = "Item Name Long")]
        [StringLength(250, ErrorMessage = "Maximum length is {1}")]
        public string ItemNameLong { get; set; }

        [Display(Name = "Item Short Name")]
        [StringLength(50, ErrorMessage = "Maximum length is {1}")]
        public string ItemShortName { get; set; }

        [Display(Name = "Item Code")]
        [StringLength(20, ErrorMessage = "Maximum length is {1}")]
        public string ItemCode { get; set; }

        [Display(Name = "Item Details")]
        [StringLength(200, ErrorMessage = "Maximum length is {1}")]
        public string ItemDetails { get; set; }

        [Display(Name = "Stock Quantity")]
        public int? StockQuantity { get; set; }

        [Display(Name = "Min Stock Level")]
        public int? MinStockLevel { get; set; }

        [Display(Name = "Max Stock Level")]
        public int? MaxStockLevel { get; set; }

        [Display(Name = "Re Order Level")]
        public int? ReOrderLevel { get; set; }

        [Display(Name = "Sort Order")]
        public int? SortOrder { get; set; }

        [Display(Name = "Is Show Stock")]
        public bool? IsShowStock { get; set; }

        [Display(Name = "Is Manage Stock")]
        public bool? IsManageStock { get; set; }

        [Display(Name = "Stock Status")]
        public int? StockStatus { get; set; }

        [Display(Name = "Buy Price")]
        public decimal? BuyPrice { get; set; }

        [Display(Name = "Regular Price")]
        public decimal? RegularPrice { get; set; }

        [Display(Name = "Sale Price")]
        public decimal? SalePrice { get; set; }
        public IEnumerable<SelectListItem> CategoryList { get; set; }
        public IEnumerable<SelectListItem> SubCategoryList { get; set; }
        public IEnumerable<SelectListItem> ManufacturerList { get; set; }
        public IEnumerable<SelectListItem> ItemGroupList { get; set; }
        public IEnumerable<SelectListItem> ItemTypeList { get; set; }
        public IEnumerable<SelectListItem> ItemUnitList { get; set; }
    }

    public class UnitPriceXCurrentQuantityViewModel
    {
        public int? CurrentQuantity { get; set; }
        public decimal? UnitPrice { get; set; }
    }
}