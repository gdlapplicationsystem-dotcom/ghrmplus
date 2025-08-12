using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels
{
    public class SalesReturnViewModel
    {
        public SalesReturnViewModel()
        {
            ReturnList = new List<SalesReturnViewModel_Detail>();
            ExchangeList = new List<SalesReturnViewModel_Detail>();
        }
        public DateTime Date { get; set; }
        public long StockOutId { get; set; }
        public List<SalesReturnViewModel_Detail> ReturnList { get; set; }
        public List<SalesReturnViewModel_Detail> ExchangeList { get; set; }
    }

    public class SalesReturnViewModel_Detail
    {
        public int ItemId { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
    }
}