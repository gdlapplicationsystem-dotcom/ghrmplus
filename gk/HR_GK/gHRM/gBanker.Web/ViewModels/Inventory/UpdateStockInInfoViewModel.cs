using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory
{
    public class UpdateStockInInfoViewModel
    {
        public int ItemId { get; set; }
        public decimal RegularPrice { get; set; }
        public decimal SalePrice { get; set; }
        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiredDate { get; set; }
    }


    public class TransferStockInInfoViewModel
    {
        public int ItemId { get; set; }
        public int? Stock_Quantity { get; set; }
        public int? Out_Quantity { get; set; }
        public int? Current_Quantity { get; set; }
        public int? Transfer_Quantity { get; set; }

        public DateTime? ExpiredDate { get; set; }


    }

}