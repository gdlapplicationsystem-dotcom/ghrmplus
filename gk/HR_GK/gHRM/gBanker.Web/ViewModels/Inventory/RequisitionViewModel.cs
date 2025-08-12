using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels
{
    public class RequisitionViewModel
    {
        public string RequisitionNo { get; set; }
        public string RequisitionDate { get; set; }
        public List<RequisitionViewModel_RDetail> RDList { get; set; }
    }

    public class RequisitionViewModel_RDetail
    {
        public int RowNo { get; set; }
        public int ItemId { get; set; }
        public int Qty { get; set; }
        public string Remark { get; set; }
    }
}