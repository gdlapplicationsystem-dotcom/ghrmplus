using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.Sale")]
    public class Sale
    {
        [Key]
        public long Id { get; set; }
        public long OfficeID { get; set; }
        public long? CustomerID { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime? InvoiceDate { get; set; }
       public string Description { get; set; }
        public decimal SubTotal { get; set; }
        public decimal SubtotalDiscount { get; set; }
        public decimal AdjustmentAmount { get; set; }
        public decimal PayableAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal ReturnAmount { get; set; }
        public bool IsService { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsPosted { get; set; }
        public int? CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string VehicleNo { get; set; }
        public string JobCard { get; set; }
    }
}