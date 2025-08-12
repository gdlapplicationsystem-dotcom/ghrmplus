using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory
{
    public class PurchaseViewModel
    {
        public long Id { get; set; }
        public int OfficeID { get; set; }
        public int? SupplierID { get; set; }
        public string MRR { get; set; }
        public string ReceiveNumber { get; set; }
        public string ReceiveDate { get; set; }
        public string ReferenceNo { get; set; }
        public string ReferenceDate { get; set; }
        public string Description { get; set; }
        public decimal SubTotal { get; set; }
        public decimal CarryingCost { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal Paid { get; set; }
        public string Remark { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }


       
    }
}