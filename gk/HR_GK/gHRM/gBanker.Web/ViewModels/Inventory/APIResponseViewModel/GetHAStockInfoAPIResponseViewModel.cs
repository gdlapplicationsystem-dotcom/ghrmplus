using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gHRM.Web.ViewModels.Inventory.APIResponseViewModel
{
    public class GetHAStockInfoAPIResponseViewModel : BaseAPIResponseViewModel
    {
        public GetHAStockInfoAPIResponseViewModel()
        {
            data = new List<GetHAStockInfoAPIResponseViewModel_Item>();
        }
        public List<GetHAStockInfoAPIResponseViewModel_Item> data { get; set; }
    }

    public class GetHAStockInfoAPIResponseViewModel_Item
    {
        public int id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public int qty { get; set; }
        public double salePrice { get; set; }
        public long healthId { get; set; }
    }

    public class PatientServiceDetail
    {
        public DateTime CreatedAt { get; set; }
        public int DiscountAmount { get; set; }
        public int ServiceAmount { get; set; }
        public int PayableAmount { get; set; }
        public bool ReportGenerated { get; set; }
        // Add other properties as needed
    }

    public class PatientInvoice
    {
        public DateTime CreatedAt { get; set; }
        public int DiscountAmount { get; set; }
        public int DueAmount { get; set; }
        public int ServiceAmount { get; set; }
        public int PayableAmount { get; set; }
        public List<PatientServiceDetail> PatientServiceDetails { get; set; }
        // Add other properties as needed
    }

    public class PatientRegistration
    {
        public bool Active { get; set; }
        public string CardNumber { get; set; }
        public DateTime ExpiredDate { get; set; }
        public bool Refunded { get; set; }
        public DateTime StartDate { get; set; }
        public int ValidityDuration { get; set; }
        public Patient Patient { get; set; }
        public List<Member> Members { get; set; }
        // Add other properties as needed
    }

    public class Patient
    {
        public string FullName { get; set; }
        public string Pid { get; set; }
        public bool Gb { get; set; }
        public int Id { get; set; }
        // Add other properties as needed
    }

    public class Member
    {
        public string AgeMonth { get; set; }
        public string AgeDays { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public PatientRegistration CardRegistration { get; set; }
        public string Age { get; set; }
        public DateTime Dob { get; set; }
        public Patient Patient { get; set; }
        public string RelationWithPatient { get; set; }
        public int Id { get; set; }
        // Add other properties as needed
    }

    public class PatientData
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public Patient Patient { get; set; }
        public List<PatientInvoice> PatientInvoices { get; set; }
    }

    public class pidList
    {
        public string pid { get; set; }
        public string fullName { get; set; }
    }
}