using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace gHRM.Web.ViewModels
{
    public class SaleDetailViewModel
    {
        public long Id { get; set; }
        public int ItemID { get; set; }
        public int Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? Total { get; set; }
       
    }
    public class SaleDetailCommonViewModel
    {
        public long PurchaseID { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? CurrentQuantity { get; set; }
    }
}