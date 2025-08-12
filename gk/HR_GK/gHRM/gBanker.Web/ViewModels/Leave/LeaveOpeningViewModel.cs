using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels
{
    public class LeaveOpeningViewModel
    {
        public int rowSl { get; set; }

        public int TotalDays { get; set; }

        public int TotalRemainingDays { get; set; }

        public string LeaveTypeName { get; set; }

        public string EmployeeCode { get; set; }

        public string EmployeeName { get; set; }

        public string StatusName { get; set; }

        public int ELFull { get; set; }

        public int EnjoyFull { get; set; }

        public int BalanceFull { get; set; }

        public int BalanceHalf { get; set; }

        public string LastSaleDate { get; set; }
    }

    public class StoreOutInvoiceReportViewModel
    {
        public decimal? Adjustment_Amount { get; set; }

        public decimal? Balance { get; set; }

        public decimal? Dues_Amount { get; set; }

        public string Invoice_Number { get; set; }

        public decimal? Less_Amount { get; set; }

        public decimal? Paid_Amount { get; set; }

        public decimal? Payable_Amount { get; set; }

        public decimal? Return_Amount { get; set; }

        public DateTime? Store_Out_Date { get; set; }

        public decimal? Sub_Total { get; set; }

        public decimal? Subtotal_Discount { get; set; }

        public string CustomerName { get; set; }

        public string Contact_Number { get; set; }

        public string ItemName { get; set; }


        public string ItemCode { get; set; }

        public decimal? Discount { get; set; }

        public int? Quantity { get; set; }


        public decimal? Sale_Price { get; set; }

        public string CardNumber { get; set; }

        public int? Age { get; set; }

        public string Gender { get; set; }

        public string PID { get; set; }


        public DateTime CreateDate { get; set; }

        public int? ItemID { get; set; }

        public long? Stock_Out_Id { get; set; }
       


     

    }
}