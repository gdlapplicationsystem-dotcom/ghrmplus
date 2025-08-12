using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.View
{
    [Table("leave.vw_PackageConfig")]
    public class vw_PackageConfig
    {
        public int PackageID { get; set; }
        public int LayerNo { get; set; }
        public string LayerStatus { get; set; }
        public int MinimumDay { get; set; }
        public int MaximumDay { get; set; }
        public int? ApprovalOfficeTypeID { get; set; }
        public string ApprovalOfficeDesignation { get; set; }
        public int? ApplicantOfficeTypeID { get; set; }
        public string ApplicantOfficeDesignation { get; set; }
        public string LeaveTypes { get; set; }
    }
}
