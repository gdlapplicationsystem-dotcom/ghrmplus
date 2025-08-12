using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels.WelfareFund.StaffWelfareFundConfiguration
{
    public class StaffWelfareFundConfigurationViewModel
    {
        public int StaffWelfareFundConfigurationId { get; set; }

        [Display(Name ="Year")]
        [Required(ErrorMessage ="{0} is Required")]
        public int CollectionYear { get; set; }

        [Display(Name = "Year")]
        [Required(ErrorMessage = "{0} is Required")]
        public int CollectionMonth { get; set; }

        [Display(Name = "Staff Welfare Fund Setting")]
        [Required(ErrorMessage = "{0} is Required")]
        public int StaffWelfareFundSettingId { get; set; }

        public long CreateUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreateDate { get; set; }

        public IEnumerable<SelectListItem> YearList { get; set; }
        public IEnumerable<SelectListItem> MonthList { get; set; }
        public IEnumerable<SelectListItem> StaffWelfareFundSettingList { get; set; }
    }
}