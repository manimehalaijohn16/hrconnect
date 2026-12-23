using System;
using System.ComponentModel.DataAnnotations;

namespace Eng360Web.Models.ViewModel
{
    public class OffboardingViewModel
    {

        public int OffboardingID { get; set; }
        public int EmpID { get; set; }
        public Nullable<int> IsActive { get; set; }
        public bool AssetClearance { get; set; }

        [Display(Name = "Employee Name"), StringLength(50)]
        [Required(ErrorMessage = "Please select an option.")]
        public string EmployeeName { get; set; }
        [Display(Name = "Consultant/Client details "), StringLength(50)]
        public string ConsultantDetails { get; set; }
        [Display(Name = "Resignation Mail Date"), StringLength(50), Required]
        public string ResignationDate { get; set; }
        [Display(Name = "Reason For Resignation"), StringLength(50), Required]
        public string Reason { get; set; }
        [Display(Name = "Notice Period Duration"), StringLength(50), Required]
        public string NoticePeriod { get; set; }
        [Display(Name = "Salary Clearance Date"), Required]
        public string SalaryClearance { get; set; }
        [Display(Name = "Session Description"), StringLength(1500)]
        public string KTDescription { get; set; }

        [Display(Name = "Asset List")]
        public string AssetList { get; set; }

        public string Groupname { get; set; }

        public string Feedback { get; set; }

        public string ProjectDoc { get; set; }

        public string Status { get; set; }


        public Nullable<DateTime> CreatedDate { get; set; }
        public Nullable<DateTime> UpdatedDate { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> UpdatedBy { get; set; }
    }
}