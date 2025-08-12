using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.Stock_Out_Details")]
    public class Stock_Out_Details
    {
        [Key]
        public long Id { get; set; }
        public long Stock_Out_Id { get; set; }
        public int ItemID { get; set; }
        public decimal Sale_Price { get; set; } = 0;
        public int Quantity { get; set; }
        public decimal? Discount { get; set; }
        public long? StockInId { get; set; }
    }
}
