using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels.Inventory
{
    public class StockOutsViewModel
    {
        public long Id { get; set; }
        [Display(Name = "Type")]
        [Required(ErrorMessage = "{0} is Required")]
        public string Entry_Type { get; set; } = "on";
        [Display(Name = "Invoice No")]
        [Required(ErrorMessage = "{0} is Required")]
        public string Invoice_Number { get; set; }
        [Display(Name = "Customer")]
        public long Customer_Id { get; set; } = 0;
        public string CustomerName { get; set; }
        #region Customer
        [Display(Name = "Name")]
        public string CName { get; set; }
        [Display(Name = "Contact No")]
        public string Contact_Number { get; set; }
        [Display(Name = "Address")]
        public string Contact_Address { get; set; }
        #endregion Customer
        [Display(Name = "Sub Total")]
        [Required(ErrorMessage = "{0} is Required")]
        public decimal? Sub_Total { get; set; } = 0;
        [Display(Name = "Less Amount")]
        public decimal? Less_Amount { get; set; } = 0;
        [Display(Name = "Discount (%)")]
        public decimal? Subtotal_Discount { get; set; } = 0;
        [Display(Name = "Payable Amount")]
        public decimal? Payable_Amount { get; set; } = 0;
        [Display(Name = "Adjustment")]
        public decimal? Adjustment_Amount { get; set; } = 0;
        [Display(Name = "Paid")]
        public decimal? Paid_Amount { get; set; } = 0;
        [Display(Name = "Return")]
        public decimal? Return_Amount { get; set; } = 0;
        [Display(Name = "Dues")]
        public decimal? Dues_Amount { get; set; } = 0;
        [Display(Name = "Balance")]
        public decimal? Balance { get; set; } = 0;
        [Display(Name = "Date")]
        [Required(ErrorMessage = "{0} is Required")]
        public string Store_Out_Datestr { get; set; }
        [Display(Name = "Sale Date")]
        public DateTime? Store_Out_Date { get; set; }
        
        public string Submit_Type { get; set; } = "saved";//draft,deleted,saved
        public byte? status { get; set; } = 1;
        public string Payment_Status { get; set; } = "draft";// paid,unpaid,draft,due,overdue,overpaid
        public string Payment_Type { get; set; } = "Cash";

        public int? CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }


        public IEnumerable<SelectListItem> TypeLst { get; set; }
        public IEnumerable<SelectListItem> CustomerLst { get; set; }
    }

    public class StockOutsViewModel_transfer
    {
        public long Id { get; set; }
        [Display(Name = "Type")]
        [Required(ErrorMessage = "{0} is Required")]
        public string Entry_Type { get; set; } = "on";
        [Display(Name = "Transfer No")]
        [Required(ErrorMessage = "{0} is Required")]
        public string Invoice_Number { get; set; }
        [Display(Name = "Customer")]
        public long Customer_Id { get; set; } = 0;
        public string CustomerName { get; set; }
        #region Customer
        [Display(Name = "Name")]
        public string CName { get; set; }
        [Display(Name = "Contact No")]
        public string Contact_Number { get; set; }
        [Display(Name = "Address")]
        public string Contact_Address { get; set; }
        #endregion Customer
        [Display(Name = "Sub Total")]
        [Required(ErrorMessage = "{0} is Required")]
        public decimal? Sub_Total { get; set; } = 0;
        [Display(Name = "Less Amount")]
        public decimal? Less_Amount { get; set; } = 0;
        [Display(Name = "Discount (%)")]
        public decimal? Subtotal_Discount { get; set; } = 0;
        [Display(Name = "Payable Amount")]
        public decimal? Payable_Amount { get; set; } = 0;
        [Display(Name = "Adjustment")]
        public decimal? Adjustment_Amount { get; set; } = 0;
        [Display(Name = "Transfer Amount")]
        public decimal? Paid_Amount { get; set; } = 0;
        [Display(Name = "Return")]
        public decimal? Return_Amount { get; set; } = 0;
        [Display(Name = "Dues")]
        public decimal? Dues_Amount { get; set; } = 0;
        [Display(Name = "Balance")]
        public decimal? Balance { get; set; } = 0;
        [Display(Name = "Date")]
        [Required(ErrorMessage = "{0} is Required")]
        public string Store_Out_Datestr { get; set; }
        [Display(Name = "Transfer Date")]
        public DateTime? Store_Out_Date { get; set; }

        public string Submit_Type { get; set; } = "req";//draft,deleted,saved
        public byte? status { get; set; } = 1;
        public string Payment_Status { get; set; } = "TR";// paid,unpaid,draft,due,overdue,overpaid
        public string Payment_Type { get; set; } = "Transfer";

        public int? CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public int? UpdateUser { get; set; }
        public DateTime? UpdateDate { get; set; }


        public IEnumerable<SelectListItem> TypeLst { get; set; }
        public IEnumerable<SelectListItem> CustomerLst { get; set; }
    }
}