
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
    [Table("inv.Customer")]
    public class Customer
    {
        [Key]
        public long Id { get; set; }
        
        public string PID { get; set; }
        [Required(ErrorMessage = "{0} is Required")]
        [StringLength(100, ErrorMessage = "Maximum length is {1}")]
        public string Name { get; set; }
        [StringLength(20, ErrorMessage = "Maximum length is {1}")]
        public string Contact_Number { get; set; }
        [StringLength(200, ErrorMessage = "Maximum length is {1}")]
        public string Contact_Address { get; set; }
        [StringLength(50, ErrorMessage = "Maximum length is {1}")]
        public string Contact_Email { get; set; }
        public long? CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public long? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string CardNumber { get; set; }
        public int? Age { get; set; }
        public string Gender { get; set; }
    }
}
