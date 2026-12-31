using System;
using System.ComponentModel.DataAnnotations;


namespace Eng360Web.Models.ViewModel
{
    public class PayrollViewModel
    {
        public int PayrollID { get; set; }


        public string CompanyName { get; set; }
        [Display(Name = "MonthYear"), Required(ErrorMessage = "Month & Year is required."), StringLength(50)]
        public string MonthYear { get; set; }
        [Display(Name = "Attendence"), StringLength(50)]
        public string Attendence { get; set; }
        [Display(Name = "Pay Date"), Required(ErrorMessage = "Pay Date is required."), StringLength(50)]
        public string PayDate { get; set; }
        [Display(Name = "Start Date"), StringLength(50)]
        public string StartDate { get; set; }
        [Display(Name = "End Date"), StringLength(50)]
        public string EndDate { get; set; }
        public int IsEmployee { get; set; }
        [Display(Name = "Paid Days"), RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Paid Days must be a valid non-negative number.")]
        public string PaidDays { get; set; }
        [Display(Name = "ALTaken"), RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "AL Taken must be a valid non-negative number.")]
        public string ALTaken { get; set; }
        [Display(Name = "MLTaken"), RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "ML Taken must be a valid non-negative number.")]
        public string MLTaken { get; set; }
        [Display(Name = "LOP Days"), RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "LOP Days must be a valid non-negative number.")]
        public string LOPDays { get; set; }
        [Display(Name = "EmpID"), Required(ErrorMessage = "Please select an employee."), Range(1, int.MaxValue, ErrorMessage = "Please select an employee.")]
        public Nullable<int> EmpID { get; set; }
        public Nullable<int> IsActive { get; set; }
        [Display(Name = "Currency Type"), Required(ErrorMessage = "Please select a currency."), Range(1, int.MaxValue, ErrorMessage = "Please select a currency.")]
        public int CurrencyType { get; set; }
        public string doj { get; set; }

        public string CurrencySymbol { get; set; }
        public string Groupname { get; set; }

        [Display(Name = "Net Salary"), RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Net Salary must be a valid non-negative number.")]
        public string NetSalary { get; set; }
        public string ClientID { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount must be a valid non-negative number.")]
        public string EarningAmount1 { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount must be a valid non-negative number.")]
        public string EarningAmount2 { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount must be a valid non-negative number.")]
        public string EarningAmount3 { get; set; }
        public string EarningYTD1 { get; set; }
        public string EarningYTD2 { get; set; }
        public string EarningYTD3 { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount must be a valid non-negative number.")]
        public string DeductionAmount1 { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount must be a valid non-negative number.")]
        public string DeductionAmount2 { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount must be a valid non-negative number.")]
        public string DeductionAmount3 { get; set; }
        public string DeductionYTD1 { get; set; }
        public string DeductionYTD2 { get; set; }
        public string DeductionYTD3 { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount must be a valid non-negative number.")]
        public string ReimbursementAmount1 { get; set; }
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount must be a valid non-negative number.")]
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