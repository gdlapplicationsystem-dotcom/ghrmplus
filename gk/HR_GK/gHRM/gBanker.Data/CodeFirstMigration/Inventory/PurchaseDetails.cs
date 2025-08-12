using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.PurchaseDetails")]
    public class PurchaseDetails
    {
        [Key]
        public long Id { get; set; }
        public long PurchaseID { get; set; }
        public int ItemID { get; set; }
        public int Quantity { get; set; }
        public int CurrentQuantity { get; set; } 
        public DateTime? ExpiredDate { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public decimal? UnitPrice { get; set; } = 0;
        public decimal? UnitDiscunt { get; set; } = 0;
        public bool IsActive { get; set; }
    }
}
