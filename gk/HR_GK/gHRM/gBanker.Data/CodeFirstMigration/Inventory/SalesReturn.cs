using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.SalesReturn")]
    public class SalesReturn
    {
        [Key]
        public long Id { get; set; }
        public int StoreId { get; set; }
        public string SalesReturnNo { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public long StockInId { get; set; }
        public long StockOutToBeReturnedId { get; set; }
        public long? ExchangeStockOutId { get; set; }
        public bool IsActive { get; set; }
        public long CreateUser { get; set; }
        public DateTime CreateDate { get; set; }
        public long? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}