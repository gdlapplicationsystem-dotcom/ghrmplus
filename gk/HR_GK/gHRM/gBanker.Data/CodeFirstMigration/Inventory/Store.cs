using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration
{
    [Table("inv.Store")]
    public class Store
    {
        [Key]
        public int StoreId { get; set; }
        public int OfficeId { get; set; }
        public string Type { get; set; }
        public long TypeId { get; set; }
        public string StoreName { get; set; }
        public string StoreStatus { get; set; }
        public bool IsActive { get; set; }
        public long CreateUser { get; set; }
        public DateTime CreateDate { get; set; }
    }
}