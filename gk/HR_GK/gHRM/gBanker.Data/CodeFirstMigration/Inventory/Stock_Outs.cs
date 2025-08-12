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
    [Table("inv.Stock_Outs")]
    public class Stock_Outs
    {
        [Key]
        public long Id { get; set; }
        public long Store_Id { get; set; }
        public string Entry_Type { get; set; }
        public string Invoice_Number { get; set; }
        public long Customer_Id { get; set; } = 0;
        public decimal? Sub_Total { get; set; }
        public decimal? Less_Amount { get; set; }
        public decimal? Subtotal_Discount { get; set; }
        public decimal? Payable_Amount { get; set; }
        public decimal? Adjustment_Amount { get; set; }
        public decimal? Paid_Amount { get; set; }
        public decimal? Return_Amount { get; set; }
        public decimal? Dues_Amount { get; set; }
        public decimal? Balance { get; set; }
        public DateTime? Store_Out_Date { get; set; }
        public string Submit_Type { get; set; }
        public byte? status { get; set; }
        public string Payment_Status { get; set; }
        public string Payment_Type { get; set; }
        public bool? IsPosted { get; set; }
        public long? CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public long? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string VoucherNo { get; set; }
    }
}
