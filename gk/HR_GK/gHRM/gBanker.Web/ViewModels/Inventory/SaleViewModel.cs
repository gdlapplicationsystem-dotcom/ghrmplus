using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace gHRM.Web.ViewModels
{
    public class SaleViewModel
    {
        public long Id { get; set; }
        public int OfficeID { get; set; }
        [Display(Name = "Qty")]
        public int? Quantity { get; set; }
        public int? CustomerID { get; set; }
        public string InvoiceNo { get; set; }
        [Display(Name = "Date")]
        public string InvoiceDate { get; set; } = DateTime.Now.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
       public string Description { get; set; }
        public decimal SubTotal { get; set; }
        [Display(Name = "Discount")]
        public decimal SubtotalDiscount { get; set; }
        [Display(Name = "Adjustment")]
        public decimal AdjustmentAmount { get; set; }
        [Display(Name = "Payable")]
        public decimal PayableAmount { get; set; }
        [Display(Name = "Paid")]
        public decimal PaidAmount { get; set; }
        [Display(Name = "Return")]
        public decimal ReturnAmount { get; set; }
        [Display(Name = "Is Service")]
        public bool IsService { get; set; } = true;
        public bool? IsActive { get; set; }
        public bool? IsPosted { get; set; }
        public int? ItemID { get; set; }
        [Display(Name ="Item")]
        public string ItemCode { get; set; }
        [Display(Name = "")]
        public string ItemName { get; set; }
        [Display(Name = "Unit")]
        public decimal UnitPrice  { get; set; }
        [Display(Name = "Sale")]
        public decimal SalePrice { get; set; }
        public string CustomerCode { get; set; }
        [Display(Name = "Name")]
        public string CustomerName { get; set; }
        [Display(Name = "Contact No.")]
        public string Contact_Number { get; set; }
        [Display(Name = "Address")]
        public string Contact_Address { get; set; }

        [Display(Name = "Vehicle No.")]
        public string VehicleNo { get; set; }
        [Display(Name = "Job Card")]
        public string JobCard { get; set; }
    }
}