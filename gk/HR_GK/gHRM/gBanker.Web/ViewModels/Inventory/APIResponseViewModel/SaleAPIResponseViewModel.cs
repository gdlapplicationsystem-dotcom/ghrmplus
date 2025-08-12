using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory.APIResponseViewModel
{
    public class SaleRequest
    {
        public long? officeId { get; set; }
        public DateTime fromDate { get; set; }
        public DateTime toDate { get; set; }
    }

    public class SaleResponseJson
    {
        public int status { get; set; }
        public SaleResponseJsonBody objects{ get; set; }
    }
    public class SaleResponseJsonBody
    {
        public decimal amount { get; set; }
    }

    public class SaleResponseJsonBodyByCenter
    {
        public int apiOfficeId { get; set; }
        public decimal amount { get; set; }
    }
}