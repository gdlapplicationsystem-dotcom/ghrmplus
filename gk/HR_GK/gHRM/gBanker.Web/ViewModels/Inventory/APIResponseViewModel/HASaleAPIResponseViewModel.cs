using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory.APIResponseViewModel
{
    public class HASaleAPIResponseViewModel
    {
        public long employeeId { get; set; }
        public string invoiceNo { get; set; }
        public string saleDate { get; set; }
        public double disc { get; set; }
        public double paid { get; set; }
        public List<HASaleAPIResponseViewModel_Item> items { get; set; }
    }

    public class HASaleAPIResponseViewModel_Item
    {
        public int id { get; set; }
        public int qty { get; set; }
        public double salePrice { get; set; }
        public int disc { get; set; }
    }
}