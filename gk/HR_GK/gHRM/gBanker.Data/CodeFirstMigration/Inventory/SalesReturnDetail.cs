using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.SalesReturnDetail")]
    public class SalesReturnDetail
    {
        [Key]
        public long Id { get; set; }
        public long SalesReturnId { get; set; }
        public int ItemId { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
    }
}