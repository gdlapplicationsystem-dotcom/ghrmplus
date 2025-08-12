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
    [Table("inv.Stock_Ins")]
    public class Stock_Ins
    {
        [Key]
        public long Id { get; set; }
        //[DefaultValue(1)]
        public long Purchase_Order_Id { get; set; } = 1;
        public string Receive_Number { get; set; } //auto generate open
        public DateTime? Receive_Date { get; set; }
        public string Receive_Reference { get; set; } // dropdown -> chalan
        public string Receive_Reference_Number { get; set; } // chalan
        public DateTime? Receive_Reference_Date { get; set; }
        public decimal? Carrying_Cost { get; set; } // hide
        public decimal? Buy_Price_Total { get; set; } // hide
        public DateTime? Store_Receive_Date { get; set; }
        public bool IsActive { get; set; }

        [Display(Name = "Create User")]
        public long? CreateUser { get; set; }

        [Display(Name = "Create Date")]
        public DateTime? CreateDate { get; set; }

        [Display(Name = "Update User")]
        public long? UpdateUser { get; set; }

        [Display(Name = "Update Date")]
        public DateTime? UpdateDate { get; set; }
    }
}
