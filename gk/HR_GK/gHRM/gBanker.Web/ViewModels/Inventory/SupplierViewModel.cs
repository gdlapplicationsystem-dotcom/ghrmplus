using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory
{
    public class SupplierViewModel
    {
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public decimal Balance { get; set; }
        public string ReferenceNo { get; set; }
        public DateTime? TransactionDate { get; set; }
        public decimal? Credit { get; set; }
        public decimal? Debit { get; set; }
	}
}