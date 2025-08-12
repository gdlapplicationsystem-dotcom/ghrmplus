using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory
{
    public class PurchaseAdjustmentViewModel
    {
        public int ItemId { get; set; }
        public string AdjType { get; set; }
        public int AdjQty { get; set; }
    }
}