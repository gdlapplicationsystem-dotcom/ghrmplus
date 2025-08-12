using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.ItemGroups")]
    public class ItemGroups
    {
        [Key]
        [Display(Name = "Id")]
        [Required(ErrorMessage = "{0} is Required")]
        public int Id { get; set; }

        [Display(Name = "Code")]
        [Required(ErrorMessage = "{0} is Required")]
        [StringLength(50, ErrorMessage = "Maximum length is {1}")]
        public string Code { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "{0} is Required")]
        [StringLength(500, ErrorMessage = "Maximum length is {1}")]
        public string Name { get; set; }

        [Display(Name = "Description")]
        [StringLength(500, ErrorMessage = "Maximum length is {1}")]
        public string Description { get; set; }

        [Display(Name = "Keywords")]
        [StringLength(150, ErrorMessage = "Maximum length is {1}")]
        public string Keywords { get; set; }

        [Display(Name = "Image")]
        [StringLength(150, ErrorMessage = "Maximum length is {1}")]
        public string Image { get; set; }

        [Display(Name = "Sort Order")]
        //[Required(ErrorMessage = "{0} is Required")]
        public int? SortOrder { get; set; }

        [Display(Name = "Status")]
        //[Required(ErrorMessage = "{0} is Required")]
        public byte? Status { get; set; }
        public bool IsActive { get; set; }

        [Display(Name = "Create User")]
        public int? CreateUser { get; set; }

        [Display(Name = "Create Date")]
        public DateTime? CreateDate { get; set; }

        [Display(Name = "Update User")]
        public int? UpdateUser { get; set; }

        [Display(Name = "Update Date")]
        public DateTime? UpdateDate { get; set; }
        public long? HealthID { get; set; }

    }
}
