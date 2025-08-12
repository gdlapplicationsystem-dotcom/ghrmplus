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
    [Table("inv.Stock_Transfer")]
    public class Stock_Transfer
    {
        [Key]
        public long Id { get; set; }
        //[DefaultValue(1)]
        public long Stock_Ins_Id { get; set; } 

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

        public string Invoice_Number { get; set; }

        public long? Stock_Out_Id { get; set; }

    }
}
