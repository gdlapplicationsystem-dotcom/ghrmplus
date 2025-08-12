using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory
{
    public class PostAutoVoucherViewModel
    {
        public string status { get; set; }
        public Postvoucher objects { get; set; }
    }

    public class Postvoucher
    {
        public long id { get; set; }
        public string voucherNo { get; set; }
        public DateTime voucherDate { get; set; }
        public string note { get; set; }
        public PostvoucherType voucherType { get; set; }
    }
    public class PostvoucherType
    {
        public long id { get; set; }
        public string name { get; set; }
        public string alias { get; set; }
        public string voucherTypeCode { get; set; }
        public string voucherNumberType { get; set; }
        public string numberPrefix { get; set; }
        public string description { get; set; }
        public string moduleName { get; set; }
    }
}