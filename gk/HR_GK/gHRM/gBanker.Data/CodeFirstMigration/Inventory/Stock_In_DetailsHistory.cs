using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.Stock_In_DetailsHistory")]
    public class Stock_In_DetailsHistory
    {
        [Key]
        public long HistoryEntryId { get; set; }
        public long Id { get; set; }
        public int ItemID { get; set; }
        public long Stock_In_Id { get; set; }
        public long Store_Id { get; set; }
        public long Store_Desk_Id { get; set; }
        public int Stock_Quantity { get; set; }
        public int? Out_Quantity { get; set; }
        public int? Current_Quantity { get; set; }
        public DateTime? Expired_Date { get; set; }
        public DateTime? Manufacturing_Date { get; set; }
        public decimal? Regular_Price { get; set; }
        public decimal? Buy_Discunt { get; set; }
        public decimal? Buy_Price { get; set; }
        public decimal? Sale_Price { get; set; }
        public decimal? Total_Price { get; set; }
        public decimal? Carrying_Cost_Per_Unit { get; set; }
        public bool IsActive { get; set; }
        public DateTime HistoryEntryTime { get; set; }
    }
}
