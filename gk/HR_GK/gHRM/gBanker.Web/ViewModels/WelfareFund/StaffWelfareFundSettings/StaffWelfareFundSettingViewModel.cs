using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.WelfareFund.StaffWelfareFundSettings
{
    public class StaffWelfareFundSettingViewModel
    {
        public int StaffWelfareFundSettingId { get; set; }

        [Display(Name = "Deduction Amount")]
        [Required(ErrorMessage = "{0} is Required")]
        public decimal DeductionAmount { get; set; }

        [Display(Name = "Is Percentage")]
        [Required(ErrorMessage = "{0} is Required")]
        public bool IsPercentage { get; set; }     
    }
}