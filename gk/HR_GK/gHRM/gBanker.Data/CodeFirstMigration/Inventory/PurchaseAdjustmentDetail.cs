using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.PurchaseAdjustmentDetail")]
    public class PurchaseAdjustmentDetail
    {
        [Key]
        public long Id { get; set; }
        public long PurchaseAdjustmentId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public bool IsAdjTypePlus { get; set; }
    }
}
