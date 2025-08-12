using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.SaleDetail")]
    public class SaleDetail
    {
        [Key]
        public long Id { get; set; }
        public long SaleID { get; set; }
        public int ItemID { get; set; }
        public long PurchaseID { get; set; }
        public int Quantity { get; set; }
        public decimal? SalePrice { get; set; } 
        public decimal? UnitDiscunt { get; set; } = 0;
        public bool IsActive { get; set; }
    }
}
