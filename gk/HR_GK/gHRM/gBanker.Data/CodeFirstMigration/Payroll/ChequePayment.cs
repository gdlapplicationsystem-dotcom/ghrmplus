using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.Payroll
{
    [Table("prl.ChequePayment")]
    public class ChequePayment
    {
        [Key]
        public long ChequePaymentId { get; set; }
        public long EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public int BankId { get; set; }
        public string BranchName { get; set; }
        public string ChequeNo { get; set; }
        public decimal Amount { get; set; }
        public bool IsActive { get; set; }
        public long CreateUser { get; set; }
        public DateTime CreateDate { get; set; }
        public long? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
