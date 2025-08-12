using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.Stock_Transfer_Details")]
    public class Stock_Transfer_Details
    {
        [Key]
        public long Id { get; set; }
        public int ItemID { get; set; }
        public long Stock_Transfer_Id { get; set; }
        public long Stock_Ins_Details_Id { get; set; } 
        public bool IsActive { get; set; }

        [Display(Name = "Create User")]
        public long? CreateUser { get; set; }

        [Display(Name = "Create Date")]
        public DateTime? CreateDate { get; set; }

        [Display(Name = "Update User")]
        public long? UpdateUser { get; set; }

        [Display(Name = "Update Date")]
        public DateTime? UpdateDate { get; set; }

        public int? From_Store_Id { get; set; }

        public int? To_Store_id { get; set; }

        public int? From_OfficeId { get; set; }
        public int? To_OfficeId { get; set; }
    }
}
