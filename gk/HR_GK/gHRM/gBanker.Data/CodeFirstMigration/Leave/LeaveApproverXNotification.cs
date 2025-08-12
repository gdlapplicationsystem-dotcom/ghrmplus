using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration
{
    [Table("leave.LeaveApproverXNotification")]
    public class LeaveApproverXNotification
    {
        [Key]
        public long Id { get; set; }
        public long NotificationId { get; set; }
        public string ApproverEmployeeIds { get; set; }
        public int ApprovalLevel { get; set; }
        public string ApprovalStatus { get; set; }
        public bool IsApproved { get; set; }
    }
}
