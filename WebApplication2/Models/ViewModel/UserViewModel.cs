using System;
using System.ComponentModel.DataAnnotations;

namespace Eng360Web.Models.ViewModel
{
    public class UserViewModel
    {

        public int UserID { get; set; }
        [Display(Name = "User Name"), Required, StringLength(250)]
        public string UserName { get; set; }
        [Display(Name = "Password"), Required, DataType(DataType.Password),
      RegularExpression(@"^(?=.*\d)(?=.*[a-zA-Z]).{8,120}$", ErrorMessage = "Password must be alphanumeric with a minimum of 8 characters in length")]
        public string Password { get; set; }
        [Display(Name = "Display Name"), Required, StringLength(80)]
        public string DisplayName { get; set; }

        [Display(Name = "Employee Name")]
        public string EmployeeName { get; set; }

        public int EmpID { get; set; }

        [Display(Name = "User Group"), Required]
        public Nullable<int> GroupID { get; set; }
        [Display(Name = "User Group"), Required]
        public string Group { get; set; }

        [Display(Name = "Role"), Required]
        public Nullable<int> RoleID { get; set; }
        public string LastLogin { get; set; }
        [Display(Name = "User ID")]
        public string UID { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<int> IsActive { get; set; }
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public int ConfirmationToken { get; set; }
        public string Otp { get; set; }

        public Nullable<DateTime> Otp_generate_time { get; set; }



        public GroupViewModel eng_usergroup { get; set; }

        public EmployeeViewModel eng_employee_profile { get; set; }

        public CompanyViewModel eng_company { get; set; }


    }
}