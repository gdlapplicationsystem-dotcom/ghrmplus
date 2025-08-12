
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels
{
    public class PackageConfigViewModel : BaseModel
    {
        public int PackageID { get; set; }
        [StringLength(150)]
        public string PackageName { get; set; }
        [Display(Name = "Approval Office Type")]
        public int? ApprovalOfficeTypeID { get; set; }
        [StringLength(50)]
        public string ApprovalOfficeDesignation { get; set; }
        [Display(Name = "Applicant Office Type")]
        public int? ApplicantOfficeTypeID { get; set; }
        [StringLength(500)]
        public string ApplicantOfficeDesignation { get; set; }
        [StringLength(100)]
        public string LeaveTypes { get; set; }
        public IEnumerable<SelectListItem> ApprovalOfficeTypeist { get; set; }
        public IEnumerable<SelectListItem> ApplicantOfficeTypeList { get; set; }
        public string ApprovalOfficeType { get; set; }
        public string ApplicantOfficeType { get; set; }


    }
}