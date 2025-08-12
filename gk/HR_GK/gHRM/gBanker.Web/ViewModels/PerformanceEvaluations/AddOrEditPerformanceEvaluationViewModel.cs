using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels.PerformanceEvaluations
{
    public class AddOrEditPerformanceEvaluationViewModel
    {
        public int PerformanceEvaluationId { get; set; }
        public Int64 EmployeeId { get; set; }

        [Display(Name = "Employee Code")]
        [Required(ErrorMessage = "{0} is Required")]
        public string EmployeeCode { get; set; }
        
        [Display(Name = "Evaluation Year")]
        [Required(ErrorMessage = "{0} is Required")]
        public int EvaluationYear { get; set; }

        [Display(Name = "Evaluation Month")]
        [Required(ErrorMessage = "{0} is Required")]
        public int EvaluationMonth { get; set; }

        [Display(Name = "Total Samity")]
        [Required(ErrorMessage = "{0} is Required")]
        public int TotalSamity { get; set; }

        [Display(Name = "Total Member")]
        [Required(ErrorMessage = "{0} is Required")]
        public int TotalMember { get; set; }

        [Display(Name = "Total Loanee")]
        [Required(ErrorMessage = "{0} is Required")]
        public int TotalLoanee { get; set; }

        [Display(Name = "OSP")]
        [Required(ErrorMessage = "{0} is Required")]
        public decimal OSP { get; set; }

        [Display(Name = "Special Savings")]
        [Required(ErrorMessage = "{0} is Required")]
        public decimal SpecialSavings { get; set; }

        [Display(Name = "General Savings")]
        [Required(ErrorMessage = "{0} is Required")]
        public decimal GeneralSavings { get; set; }

        [Display(Name = "Loan Disburse")]
        [Required(ErrorMessage = "{0} is Required")]
        public decimal LoanDisburse { get; set; }

        [Display(Name = "Loan Repaid")]
        [Required(ErrorMessage = "{0} is Required")]
        public decimal LoanRepaid { get; set; }

        [Display(Name = "Loan Outstanding")]
        [Required(ErrorMessage = "{0} is Required")]
        public decimal LoanOutstanding { get; set; }

        [Display(Name = "Current Due No")]
        public int? CurrentDueNo { get; set; }

        [Display(Name = "Due Current")]
        public decimal? CurrentDue { get; set; }

        [Display(Name = "Over Due No")]
        public int? OverDueNo { get; set; }

        [Display(Name = "Over Due")]
        public decimal? OverDue { get; set; }


        //additional
        public List<SelectListItem> Years { get; set; }
        public List<SelectListItem> Months { get; set; }

        [Display(Name = "Employee Name")]
        public string EmployeeName { get; set; }

        [Display(Name = "Department")]
        public string EmployeeDepartment { get; set; }

        [Display(Name = "Designation Status")]
        public string EmployeeDesignationStatus { get; set; }

        [Display(Name = "Employee Status")]
        public string EmployeeEmployeeStatus { get; set; }
    }
}