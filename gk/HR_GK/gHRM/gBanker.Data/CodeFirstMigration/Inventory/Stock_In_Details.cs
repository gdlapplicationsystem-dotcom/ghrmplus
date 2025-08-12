using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.Stock_In_Details")]
    public class Stock_In_Details
    {
        [Key]
        public long Id { get; set; }
        public int ItemID { get; set; }
        public long Stock_In_Id { get; set; }
        public long Store_Id { get; set; } //officeid
        //[DefaultValue(1)]
        public long Store_Desk_Id { get; set; } = 0;
        public int Stock_Quantity { get; set; }
        public int? Out_Quantity { get; set; } = 0;
        public int? Current_Quantity { get; set; } // = Stock_Quantity;
        public DateTime? Expired_Date { get; set; }
        public DateTime? Manufacturing_Date { get; set; }
        public decimal? Regular_Price { get; set; } // MRP
        public decimal? Buy_Discunt { get; set; } = 0;
        public decimal? Buy_Price { get; set; } //Regular_Price 
        public decimal? Sale_Price { get; set; } = 0; // if Sale_Price = 0, then regular price, 
        public decimal? Total_Price { get; set; } // Buy_Price * Stock_Quantity
        public decimal? Carrying_Cost_Per_Unit { get; set; } = 0;
        public bool IsActive { get; set; }
    }
}
