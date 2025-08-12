using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory
{
    public class StockOutCustomerViewModel
    {
        public bool IsPatient { get; set; }
        public long CustomerId { get; set; }
        public string PID { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string CardNumber { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
    }
}