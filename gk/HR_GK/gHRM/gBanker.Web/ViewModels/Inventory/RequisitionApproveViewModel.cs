using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels
{
    public class RequisitionApproveViewModel
    {
        public int Id { get; set; }
        public List<RequisitionApproveViewModel_Detail> DList { get; set; }
    }

    public class RequisitionApproveViewModel_Detail
    {
        public int Id { get; set; }
        public int ApprQty { get; set; }
        public bool IsRejected { get; set; }
    }
}