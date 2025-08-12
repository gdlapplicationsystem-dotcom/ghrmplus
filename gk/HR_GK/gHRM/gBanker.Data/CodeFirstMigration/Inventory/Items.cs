using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.Items")]
    public class Items
    {
        [Key]
        [Display(Name = "Id")]
        [Required(ErrorMessage = "{0} is Required")]
        public int Id { get; set; }

        [Display(Name = "Category Id")]
        [Required(ErrorMessage = "{0} is Required")]
        public int CategoryId { get; set; }

        [Display(Name = "Sub Category Id")]
        [Required(ErrorMessage = "{0} is Required")]
        public int SubCategoryId { get; set; }

        [Display(Name = "Manufacturer Id")]
        [Required(ErrorMessage = "{0} is Required")]
        public int ManufacturerId { get; set; }

        [Display(Name = "Group Id")]
        [Required(ErrorMessage = "{0} is Required")]
        public int GroupId { get; set; }

        [Display(Name = "Type Id")]
        [Required(ErrorMessage = "{0} is Required")]
        public int TypeId { get; set; }

        [Display(Name = "Unit Id")]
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
        [Required(ErrorMessage = "{0} is Required")]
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

        [Display(Name = "Is Active")]
        [Required(ErrorMessage = "{0} is Required")]
        public bool IsActive { get; set; }

        [Display(Name = "Create By")]
        public int CreateBy { get; set; }

        [Display(Name = "Create Date")]
        public DateTime CreateDate { get; set; }

        [Display(Name = "Update By")]
        public int? UpdateBy { get; set; }

        [Display(Name = "Update Date")]
        public DateTime? UpdateDate { get; set; }
        public long? HealthID { get; set; }
    }
}
