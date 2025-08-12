using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory
{
    public class GetAutoVoucherViewModel
    {
        public int status { get; set; }
        public List<DetailsBody> collection { get; set; }
    }

    public class DetailsBody
    {
        public string moduleName { get; set; }
        public Header drHeader { get; set; }
        public Header crHeader { get; set; }
        public string alias { get; set; }
        public string name { get; set; }
        public int id { get; set; }
    }

    public class Header
    {
        public string title { get; set; }
        public int id { get; set; }
    }
    public class voucherType
    {
        public string name { get; set; }
        public int id { get; set; }
    }

    // Post Data
    public class SendVoucher
    {
        public long officeId { get; set; }
        public long officeTypeId { get; set; }
        public string voucherNo { get; set; }
        public string voucherDate { get; set; }
        public decimal totalAmount { get; set; }
        public string alias { get; set; }
        public string note { get; set; }
        public string module { get; set; } = "INVENTORY";
        public string realm { get; set; }
    }
}