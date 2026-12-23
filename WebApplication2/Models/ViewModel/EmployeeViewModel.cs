using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;

namespace Eng360Web.Models.ViewModel
{
    public class EmployeeViewModel
    {
        public int UserID { get; set; }

        [Display(Name = "Employee ID"), StringLength(50), Required]
        public string EmpID { get; set; }
        [Display(Name = "Operation Branch"), StringLength(50)]
        public string OpBranch { get; set; }

        [Display(Name = "First Name"), Required, StringLength(50), RegularExpression("^[a-zA-Z,.& ]+$", ErrorMessage = "Only alphabetic characters are allowed.")]

        public string FirstName { get; set; }
        [Display(Name = "Report Manager"), Required(ErrorMessage = "Please select a report manager.")]

        public Nullable<int> Report_Manager { get; set; }

        [Display(Name = "Report Manager"), Required(ErrorMessage = "Please select a report manager.")]
        public  string ReportManager { get; set; }
        public string Select { get; set; }
        [Display(Name = "Job Group"), Required]

        public Nullable<int> GroupID { get; set; }
        public Nullable<int> ClientID { get; set; }

        public string Country { get; set; }
        [Display(Name = "Email"), Required]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "E-mail is not valid")]
        public string Email { get; set; }
        [Display(Name = "Last Name"), Required, StringLength(50), RegularExpression("^[a-zA-Z,.& ]+$", ErrorMessage = "Only alphabetic characters are allowed.")]
        public string LastName { get; set; }
        [Display(Name = "Add Files")]
        public List<HttpPostedFileBase> files { get; set; }
        public int FileFlag { get; set; }
        public Nullable<int> ContactID { get; set; }
        [RegularExpression("^[a-zA-Z,.& ]+$", ErrorMessage = "Only alphabetic characters are allowed.")]

        public string Nationality { get; set; }

        [Display(Name = "Date of Birth"), StringLength(50)]
        [RegularExpression(@"^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/\d{4}$", ErrorMessage = "Please enter the date in DD/MM/YYYY format.")]
        public string DoB { get; set; }

        [Display(Name = "Bank Name")]
        public string BankName { get; set; }
        [Display(Name = "Bank Account NO.")]
        public string AccountNo { get; set; }
        [Display(Name = "IFSC Code")]
        public string IFSCCode { get; set; }
        [Required]
        public Nullable<decimal> Salary { get; set; }
        public Nullable<decimal> Levy { get; set; }


        public Nullable<int> AddressID { get; set; }

        [Display(Name = "Date of Join"), Required, StringLength(50)]
        [RegularExpression(@"^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/\d{4}$", ErrorMessage = "Please enter the date in DD/MM/YYYY format.")]
        public string DoJ { get; set; }

        [Display(Name = "Date of Resignation ")]
        [RegularExpression(@"^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/\d{4}$", ErrorMessage = "Please enter the date in DD/MM/YYYY format.")]
        public string DoR { get; set; }
        [Required, StringLength(50)]
        public string Gender { get; set; }
        [Required, RegularExpression("^[a-zA-Z.,& ]+$", ErrorMessage = "Only alphabetic characters are allowed.")]
        public string Designation { get; set; }
        [Display(Name = "Type of ID"), StringLength(50)]
        public string ID_Type { get; set; }
        [Display(Name = "ID Number"), StringLength(50), Required]
        public string ID_Number { get; set; }
        [Display(Name = "Profile Picture"), StringLength(500)]
        public HttpPostedFileBase Profile_Photo_Path1 { get; set; }
        [Display(Name = "Profile Picture"), StringLength(500)]
        public String Profile_Photo_Path { get; set; }
        [Display(Name = "Licence Class")]
        public Nullable<int> llevel { get; set; }
        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
        public string LastLogin { get; set; }
        [Display(Name = "Passport Number"), StringLength(50)]
        public string Passport_Number { get; set; }

        [Display(Name = "Profile Description"), StringLength(50)]
        public string Profile_Desc { get; set; }

        [Display(Name = "Passport Expiry Date"), StringLength(50)]
        public string Passport_Valid_Till { get; set; }
        [Display(Name = "Permit Number"), StringLength(50)]
        public string Permit_Number { get; set; }
        [Display(Name = "Permit Valid From"), StringLength(50)]
        public string Permit_Valid_From { get; set; }
        [Display(Name = "Permit Valid To"), StringLength(50)]
        public string Permit_Valid_To { get; set; }
        [Display(Name = "Licence Number"), StringLength(50)]
        public string Licence_Number { get; set; }
        [Display(Name = "Licence Expiry Date"), StringLength(50)]
        public string Licence_Valid_Till { get; set; }
        [Display(Name = "Insurance Number"), StringLength(50)]
        public string Insurance_Number { get; set; }
        [Display(Name = "Insurance Expiry Date"), StringLength(50)]
        public string Insurance_Valid_Till { get; set; }
        public Nullable<int> IsActive { get; set; }

        [Display(Name = "Scissor Lift License Number"), StringLength(50)]
        public string License_Scissor_Lift_Number { get; set; }
        [Display(Name = "Scissor Lift Licence Expiry Date"), StringLength(50)]
        public string License_Scissor_Lift_ExpiryDate { get; set; }

        [Display(Name = "Boom Lift License Number"), StringLength(50)]
        public string License_Boom_Lift_Number { get; set; }
        [Display(Name = "Boom Lift Licence Expiry Date"), StringLength(50)]
        public string License_Boom_Lift_ExpiryDate { get; set; }

        [Display(Name = "Work at Height License Number"), StringLength(50)]
        public string License_WorkatHeight_Number { get; set; }
        [Display(Name = "Work at Height Licence Expiry Date"), StringLength(50)]
        public string License_WorkatHeight_ExpiryDate { get; set; }

        [Display(Name = "Island Pass License Number"), StringLength(50)]
        public string License_IslandPass_Number { get; set; }
        [Display(Name = "Island Pass License Expiry Date"), StringLength(50)]
        public string License_IslandPass_ExpiryDate { get; set; }

        [Display(Name = "Skilled Level")]
        public Nullable<int> Skilled_Level { get; set; }

        public string Safety_Supervisor_Name { get; set; }

        [Display(Name = "License/Courses"), StringLength(50)]
        public string License_Course { get; set; }

        [Display(Name = "License/Course Expiry Date"), StringLength(50)]
        public string License_Course_Expiry_Date { get; set; }

        public string FullName { get; set; }

        public string SOC_number { get; set; }
        public string SOC_Issue_Date { get; set; }
        public string SOC_Expiry_Date { get; set; }
        [Display(Name = "Relation Name"), Required]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Only alphabetic characters are allowed.")]
        public string RelName { get; set; }
        [Display(Name = "Relationship"), Required]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Only alphabetic characters are allowed.")]
        public string Relationship { get; set; }
        [Display(Name = "Phone Number"), Required]
        [MaxLength(16, ErrorMessage = " The Number should not exceed 16 digits.")]
        [MinLength(7 , ErrorMessage = " The Number must contain at least 7 digits.")]
        [RegularExpression("^\\+?\\d{1,4}?[-.\\s]?\\(?\\d{1,3}?\\)?[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,9}$", ErrorMessage = "The Phone number is not valid")]

        public string Phone { get; set; }
        [Display(Name = "Alternative Phone"), Required]
        [MaxLength(16, ErrorMessage = " The Alternate Number should not exceed 16 digits.")]
        [MinLength(7, ErrorMessage = " The Alternate Number must contain at least 7 digits.")]
        [RegularExpression("^\\+?\\d{1,4}?[-.\\s]?\\(?\\d{1,3}?\\)?[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,4}[-.\\s]?\\d{1,9}$", ErrorMessage = "The Alternative Phone number is not valid")]

        public string Phone2 { get; set; }
        [Display(Name = "Marital Status")]
        public string MaritalStatus { get; set; }
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [Display(Name = "Password")]
        public string Password { get; set; }
        [Display(Name = "Display Name")]
        public string DisplayName { get; set; }
        [Display(Name = "Login type")]
        public string LoginType { get; set; }
        public List<string> clientname { get; set; }
        public string pjname { get; set; }
        public int fileCount { get; set; }
        public AddressViewModel eng_address_master { get; set; }
        public GroupViewModel eng_usergroup { get; set; }
        public List<HttpPostedFileBase> profile { get; set; }
        public string Image_Path { get; set; }
        public ClientViewModel eng_client { get; set; }
        public ProjectReportFilesViewModel eng_report_files { get; set; }
        public EmployeeImageFilesViewModel eng_employee_image_files { get; set; }
    }
}