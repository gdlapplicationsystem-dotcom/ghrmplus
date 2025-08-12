using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration
{
    [Table("inv.MultiCategory")]
    public class MultiCategory
    {
        [Key]
        public int MultiCategoryID { get; set; }
        public int? ParentID { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public int LebelNo { get; set; }
        public int? SortOrder { get; set; }
        public bool IsActive { get; set; }
        public int? CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
