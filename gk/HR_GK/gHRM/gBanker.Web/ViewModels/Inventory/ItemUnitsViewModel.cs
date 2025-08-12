using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory
{
    public class ItemUnitsViewModel
    {
        public int Id { get; set; }        

        [Display(Name = "Name")]
        [Required(ErrorMessage = "{0} is Required")]
        [StringLength(100, ErrorMessage = "Maximum length is {1}")]
        public string Name { get; set; }

        [Display(Name = "Short Name")]
        [StringLength(500, ErrorMessage = "Maximum length is {1}")]
        public string ShortName { get; set; }
    }
}