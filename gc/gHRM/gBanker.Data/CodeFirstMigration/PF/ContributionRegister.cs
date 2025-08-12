using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.PF
{
    [Table("gcpf.ContributionRegister")]
    public partial class ContributionRegister
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ContributionRegisterId { get; set; }

        public long CollectionId { get; set; }

        public int CollectionTypeId { get; set; }

        public long EmployeeId { get; set; }

        //public long VoucherNo { get; set; }
        public string VoucherNo { get; set; }

        public decimal? SelfContribution { get; set; }

        public decimal? OrgContribution { get; set; }

        [Required]
        [StringLength(2)]
        public string TransactionType { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? TransactionDate { get; set; }

        public long CreateUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreateDate { get; set; }

        public long? UpdateUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? UpdateDate { get; set; }

        public bool? IsDeleted { get; set; }

        public long? DeletedUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? DeleteDate { get; set; }

        public virtual TransactionCategory TransactionCategory { get; set; }

        //Old
        //[Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //public long ContributionRegisterId { get; set; }
        //[Required]
        //public long CollectionId { get; set; }
        //[Required]
        //public int CollectionTypeId { get; set; }
        //[Required]
        //public long EmployeeId { get; set; }
        //[Required]
        //public long VoucherNo { get; set; }
        //[Required]
        ////decimal(18, 6)
        //public decimal SelfContribution { get; set; }
        //[Required]
        ////decimal(18, 6)
        //public decimal OrgContribution { get; set; }
        //[Required]
        //[MaxLength(2)]
        //public string TransactionType { get; set; }
        //[DataType("smalldatetime")]
        //public DateTime TransactionDate { get; set; }
       

        //[Required]
        //public long CreateUser { get; set; }
        //[Column(TypeName = "smalldatetime")]
        //public DateTime? CreateDate { get; set; }
        //public long? UpdateUser { get; set; }
        //[Column(TypeName = "smalldatetime")]
        //public DateTime? UpdateDate { get; set; }
        //public bool IsDeleted { get; set; }
        //public long? DeletedUser { get; set; }
        //[Column(TypeName = "smalldatetime")]
        //public DateTime? DeleteDate { get; set; }
    }

    [Table("ContributionRegister", Schema = "pf")]
    public partial class ContributionRegister2
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ContributionRegisterId { get; set; }

        public long EmployeeId { get; set; }

        public decimal SelfContribution { get; set; }

        public decimal OrgContribution { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? TransactionDate { get; set; }

        [Required]
        [StringLength(1)]
        public string TransactionType { get; set; }// I Interest,C=Contribution,D=Delete

        public string Comments { get; set; }
        public long CreateUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreateDate { get; set; }

        public long? UpdateUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? UpdateDate { get; set; }

        public bool? IsDeleted { get; set; }

        public long? DeletedUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? DeleteDate { get; set; }


    }
}
