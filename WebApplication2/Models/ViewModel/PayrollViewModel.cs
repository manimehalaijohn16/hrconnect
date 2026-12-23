using System;
using System.ComponentModel.DataAnnotations;


namespace Eng360Web.Models.ViewModel
{
    public class PayrollViewModel
    {
        public int PayrollID { get; set; }


        public string CompanyName { get; set; }
        [Display(Name = "MonthYear"), StringLength(50)]
        public string MonthYear { get; set; }
        [Display(Name = "Attendence"), StringLength(50)]
        public string Attendence { get; set; }
        [Display(Name = "Pay Date"), StringLength(50)]
        public string PayDate { get; set; }
        [Display(Name = "Start Date"), StringLength(50)]
        public string StartDate { get; set; }
        [Display(Name = "End Date"), StringLength(50)]
        public string EndDate { get; set; }
        public int IsEmployee { get; set; }
        [Display(Name = "Paid Days")]
        public string PaidDays { get; set; }
        [Display(Name = "ALTaken")]
        public string ALTaken { get; set; }
        [Display(Name = "MLTaken")]
        public string MLTaken { get; set; }
        [Display(Name = "LOP Days")]
        public string LOPDays { get; set; }
        [Display(Name = "EmpID")]
        public Nullable<int> EmpID { get; set; }
        public Nullable<int> IsActive { get; set; }
        [Display(Name = "Currency Type")]
        public int CurrencyType { get; set; }
        public string doj { get; set; }

        public string CurrencySymbol { get; set; }
        public string Groupname { get; set; }

        public string NetSalary { get; set; }
        public string ClientID { get; set; }
        public string EarningAmount1 { get; set; }
        public string EarningAmount2 { get; set; }
        public string EarningAmount3 { get; set; }
        public string EarningYTD1 { get; set; }
        public string EarningYTD2 { get; set; }
        public string EarningYTD3 { get; set; }
        public string DeductionAmount1 { get; set; }
        public string DeductionAmount2 { get; set; }
        public string DeductionAmount3 { get; set; }
        public string DeductionYTD1 { get; set; }
        public string DeductionYTD2 { get; set; }
        public string DeductionYTD3 { get; set; }
        public string ReimbursementAmount1 { get; set; }
        public string ReimbursementAmount2 { get; set; }
        public string ReimbursementYTD1 { get; set; }
        public string ReimbursementYTD2 { get; set; }
        public EmployeeViewModel eng_employee_profile { get; set; }
        public EmployeeViewModel eng_employee_profile1 { get; set; }
        public EmployeeViewModel eng_employee_profile2 { get; set; }
        public CurrencyViewModel eng_currency { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> UpdatedBy { get; set; }

    }
}