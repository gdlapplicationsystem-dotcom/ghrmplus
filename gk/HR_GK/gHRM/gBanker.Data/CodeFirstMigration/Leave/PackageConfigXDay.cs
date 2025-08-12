
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration
{
    [Table("leave.PackageConfigXDay")]
    public partial class PackageConfigXDay
    {
        [Key]
        public int id { get; set; }
        public int PackageID { get; set; }
        public int MinimumDay { get; set; }
        public int MaximumDay { get; set; }
        public int LayerNo { get; set; }
        public string LayerStatus { get; set; }
        public bool? IsActive { get; set; }
        public long? CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public long? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
