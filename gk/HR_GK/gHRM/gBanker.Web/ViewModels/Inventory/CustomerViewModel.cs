using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels.Inventory
{
    public class CustomerViewModel
    {
        public long Id { get; set; }
        [Display(Name = "Patient")]
        [Required(ErrorMessage = "{0} is Required")]
        public string PID { get; set; }
        [Display(Name = "Name")]
        [Required(ErrorMessage = "{0} is Required")]
        [StringLength(100, ErrorMessage = "Maximum length is {1}")]
        public string Name { get; set; }
        [Display(Name = "Contact Number")]
        [StringLength(20, ErrorMessage = "Maximum length is {1}")]
        public string Contact_Number { get; set; }
        [Display(Name = "Address")]
        [StringLength(200, ErrorMessage = "Maximum length is {1}")]
        public string Contact_Address { get; set; }
        [Display(Name = "Email")]
        [StringLength(50, ErrorMessage = "Maximum length is {1}")]
        public string Contact_Email { get; set; }
        public IEnumerable<SelectListItem> PatentList { get; set; }
    }
}