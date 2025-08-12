using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels.Inventory
{
    public class Inv_Acc_RequestViewModel
    {
        [Display(Name = "Mode")]
        [Required(ErrorMessage = "{0} is Required")]
        public string SendMode { get; set; }
        [Display(Name = "Date")]
        [Required(ErrorMessage = "{0} is Required")]
        [StringLength(100, ErrorMessage = "Maximum length is {1}")]
        public string SendDate { get; set; }
        [Display(Name = "Mode Amount")]
        [StringLength(20, ErrorMessage = "Maximum length is {1}")]
        public decimal? ModeAmount { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
        public IEnumerable<SelectListItem> ModeLst { get; set; }
    }
}