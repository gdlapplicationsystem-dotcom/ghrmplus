using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration
{
    [Table("inv.CategoryOrSubCategory")]
    public class Inv_CategoryOrSubCategory
    {
        [Key]
        public int CategorySubCategoryID { get; set; }
        public int? ParentCategoryID { get; set; }
        public string CateorSubCateCode { get; set; }
        public string CategorySubCategoryName { get; set; }
        public string NameInBangla { get; set; }
        public bool IsActive { get; set; }
        public long? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public long? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
