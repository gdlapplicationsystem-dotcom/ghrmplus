using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.WelfareFund
{
    [Table("StaffWelfareFundSetting")]
    public class StaffWelfareFundSetting
    {
        [Key]
        public int StaffWelfareFundSettingId { get; set; }
        public decimal DeductionAmount { get; set; }
        public bool IsPercentage { get; set; }
        public bool IsActive { get; set; }
        public Nullable<long> CreateUser { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public Nullable<long> UpdateUser { get; set; }
        public Nullable<System.DateTime> UpdateDate { get; set; }

        [NotMapped]
        public string CreateDateInString => CreateDate != null ? ((DateTime)CreateDate).ToString("dd MMM yyyy") : "";
    }
}
