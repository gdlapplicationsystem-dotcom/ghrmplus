using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.ItemStoreSummary")]
    public class ItemStoreSummary
    {
        [Key]
        [Display(Name = "Id")]
        [Required(ErrorMessage = "{0} is Required")]
        public Int64 Id { get; set; }

        [Display(Name = "Item I D")]
        [Required(ErrorMessage = "{0} is Required")]
        public int ItemID { get; set; }

        [Display(Name = "Store_ Id")]
        [Required(ErrorMessage = "{0} is Required")]
        public int Store_Id { get; set; }

        [Display(Name = "Stock_ Quantity")]
        [Required(ErrorMessage = "{0} is Required")]
        public int Stock_Quantity { get; set; }
        public bool IsActive { get; set; }

    }
}
