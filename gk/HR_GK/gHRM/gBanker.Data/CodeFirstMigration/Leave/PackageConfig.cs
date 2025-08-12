
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration
{
    [Table("leave.PackageConfig")]
    public partial class PackageConfig
    {
        [Key]
        public int PackageID { get; set; }
        [StringLength(150)]
        public string PackageName { get; set; }
        public int? ApprovalOfficeTypeID { get; set; }
        [StringLength(50)]
        public string ApprovalOfficeDesignation { get; set; }
        public int? ApplicantOfficeTypeID { get; set; }
        [StringLength(500)]
        public string ApplicantOfficeDesignation  { get; set; }
        [StringLength(100)]
        public string LeaveTypes { get; set; }
        public bool? IsActive { get; set; }
        public long? CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public long? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
