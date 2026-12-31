
using System;

using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;

using System.Linq;

using System.Web;
 
namespace Eng360Web.Models.ViewModel

{

    public class ExpenseViewModel

    {

        public int ExpenseID { get; set; }

        [Display(Name = "Expense Type"), Required]

        public string Expense_type { get; set; }

        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Please enter a valid non-negative amount (up to 2 decimal places).")]
        [Display(Name = "Amount"), Required(ErrorMessage = "Amount is required.")]

        public string Expense_amount { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; }

        [Required]

        public string Status { get; set; }

        [RegularExpression(@"^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/\d{4}$", ErrorMessage = "Please enter the date in DD/MM/YYYY format.")]

        [Display(Name = "Date"), Required(ErrorMessage = "The Date field is required.")]

        public string Expense_Date { get; set; }

        public int Expense_status { get; set; }

        [Display(Name = "Upload Bills")]

        public List<HttpPostedFileBase> files { get; set; }

        public string Bill_path { get; set; }

        public Nullable<DateTime> CreatedDate { get; set; }

        public Nullable<DateTime> UpdatedDate { get; set; }

        public Nullable<int> CreatedBy { get; set; }

        public Nullable<int> UpdatedBy { get; set; }

        public string ApprovalRemarks { get; set; }

        public string RejectedRemarks { get; set; }

        public string ApprovalDate { get; set; }

        public int ApprovedBy { get; set; }

        public int RejectedBy { get; set; }

        public string RejectedDate { get; set; }

        public Nullable<DateTime> SubmittedDate { get; set; }

        public int SubmittedBy { get; set; }

        [Display(Name = "Employee Name")]
        public string EmployeeName { get; set; }
       
    }

}