using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory
{
    public class StockInViewModel
    {

        public long Purchase_Order_Id { get; set; } = 1;
        public string Receive_Number { get; set; } //auto generate open        
        public DateTime? Receive_Date { get; set; }
        public string ReceiveDate { get; set; }
        public string Receive_Reference { get; set; } // dropdown -> chalan
        public string Receive_Reference_Number { get; set; } // chalan        
        public DateTime? Receive_Reference_Date { get; set; }
        public string ReceiveReferenceDate { get; set; }

        //public string ReceiveReferenceDate
        //{
        //    get
        //    {
        //        var dateTime = "";
        //        if (Receive_Reference_Date != null)
        //            dateTime = Convert.ToDateTime(Receive_Reference_Date).ToString("dd-MMM-yyyy");
        //        return dateTime;
        //    }            
        //}

        public decimal? Carrying_Cost { get; set; } // hide
        public decimal? Buy_Price_Total { get; set; } // hide
        public DateTime? Store_Receive_Date { get; set; }

        public long Id { get; set; }
        public int ItemID { get; set; }
        public long Stock_In_Id { get; set; }
        public long Store_Id { get; set; } //officeid
        //[DefaultValue(1)]
        public long Store_Desk_Id { get; set; } = 0;
        public int Stock_Quantity { get; set; }
        public int? Out_Quantity { get; set; } = 0;
        public int? Current_Quantity { get; set; } // = Stock_Quantity;
        public DateTime? Expired_Date { get; set; }

        public string ExpiredDate { get; set; }

        public DateTime? Manufacturing_Date { get; set; }
        public string ManufacturingDate { get; set; }
        public decimal? Regular_Price { get; set; } // MRP
        public decimal? Buy_Discunt { get; set; } = 0;
        public decimal? Buy_Price { get; set; } //Unit Price
        public decimal? Sale_Price { get; set; } = 0; // if Sale_Price = 0, then regular price, 
        public decimal? Total_Price { get; set; } // Buy_Price * Stock_Quantity
        public decimal? Carrying_Cost_Per_Unit { get; set; } = 0;

        public string ItemName { get; set;  }
    }
}