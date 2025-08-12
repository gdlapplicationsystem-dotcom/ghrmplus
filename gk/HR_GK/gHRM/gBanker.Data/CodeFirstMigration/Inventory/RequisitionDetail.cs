using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration
{
    [Table("inv.RequisitionDetail")]
    public class RequisitionDetail
    {
        [Key]
        public int RequisitionDetailId { get; set; }
        public int RequisitionId { get; set; }
        public int ItemId { get; set; }
        public int RequestQty { get; set; }
        public int ApprovedQty { get; set; }
        public int IssuedQty { get; set; }
        public string Remarks { get; set; }
        public string ApprovedStatus { get; set; }
        public long? StockOutDetailId { get; set; }
        public long? StockInDetailId { get; set; }
        public int? PaidQty { get; set; }
    }
}