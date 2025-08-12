using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace gHRM.Web.ViewModels.Payroll
{
    public class OvertimeHourEmployeeViewModel
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; }
        public int Year { get; set; }
        public string Month { get; set; }
        public decimal TotalWorkHour { get; set; }
        public decimal TotalOTHour { get; set; }
        public decimal TotalOTAmount { get; set; }
        public bool IsActive { get; set; }
        public bool IsSendForApproval { get; set; }

        public List<SelectListItem> MonthList { get; set; }
        public List<SelectListItem> YearList { get; set; }
    }

    public class OvertimeHourPayEmployeeViewModel
    {
        public long Id { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public int Year { get; set; }
        public byte Month { get; set; }
        public decimal GrossSalary { get; set; }
        public decimal WorkingHour { get; set; }
        public decimal HoursDue { get; set; }

        public decimal RateInHours { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Revenue { get; set; }

        public decimal TotalAmountWithRevenue { get; set; }

        public bool IsActive { get; set; }      

        public string IssueDate { get; set; }
        public string PaymentDate { get; set; }

        public List<SelectListItem> MonthList { get; set; }
        public List<SelectListItem> YearList { get; set; }
    }
}