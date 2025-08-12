using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.Purchase")]
    public class Purchase
    {
        [Key]
        public long Id { get; set; }
        public int OfficeID { get; set; }
        public int? SupplierID { get; set; }
        public string MRR { get; set; }
        public string ReceiveNumber { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public string ReferenceNo { get; set; }
        public DateTime? ReferenceDate { get; set; }
        public string Description { get; set; }
        public decimal SubTotal { get; set; }
        public decimal CarryingCost { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal Paid { get; set; }
        public string Remark { get; set; }
        public bool IsActive { get; set; }
        public int? CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}