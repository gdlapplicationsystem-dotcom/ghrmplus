using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels
{
    public class OfficeNevigationPartialViewModel
    {
        [Display(Name = "Office Type (অফিসের ধরণ)")]
        public int OfficeTypeId { get; set; }
        [Display(Name = "Head Office (প্রধান কার্য্যালয়)")]
        public string PVHeadOfficeId { get; set; }
        [Display(Name = "Project Office (প্রোজেক্ট অফিস)")]
        public string PVProjectId { get; set; }
        
        public string DepartmentId { get; set; }
        [Display(Name = "Zone Name (যোনের নাম)")]
        public string ZoneId { get; set; }
        [Display(Name = "Region Name (অঞ্চলের নাম)")]
        public string AreaId { get; set; }
        [Display(Name = "Health Center Name (স্বাস্থ্য কেন্দ্রের নাম)")]//"Branch Name (শাখার নাম)"
        public string UnitId { get; set; }
        public int ParentOfficeId { get; set; } 
        public IEnumerable<SelectListItem> OfficeTypeList { get; set; }
        public IEnumerable<SelectListItem> DepartmentList { get; set; }
        public IEnumerable<SelectListItem> ZoneList { get; set; }
        public IEnumerable<SelectListItem> AreaList { get; set; }
        public IEnumerable<SelectListItem> UnitList { get; set; }

      
    }
}