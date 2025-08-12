using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels.PF
{
    public class OrganizationSetupViewModel : PFBaseModel
    {
        public string Id { get; set; }
        [Display(Name = "Org Id")]
        public string OrgId { get; set; }
        [Display(Name = "Org Name")]
        public string OrgName { get; set; }
        public int PFTypeId { get; set; }
        [Display(Name = "PF Type Name")]
        public string PFTypeName { get; set; }
        [Display(Name = "Year Start Date")]
        public string YearStartDate { get; set; }
        [Display(Name = "Year End Date")]
        public string YearEndDate { get; set; }
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
         [Display(Name = "Voucher No")]
        public long VoucherNo { get; set; }
        [Display(Name = "PF Type")]
        public IEnumerable<SelectListItem> PFTypeList { get; set; }
    }
}