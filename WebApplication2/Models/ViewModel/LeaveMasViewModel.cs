using System;
using System.ComponentModel.DataAnnotations;



namespace Eng360Web.Models.ViewModel
{
    public class LeaveMasViewModel
    {
        public int LeaveMasId { get; set; }
        public string Leave_filter { get; set; }


        [Display(Name = "Leave Code")]
        public string LeaveMasCode { get; set; }

        public string date { get; set; }


        [Display(Name = "Leave Type"), Required]
        public int LeaveMasType { get; set; }



        [Display(Name = "From Date"), Required]
        public string FromDate { get; set; }



        [Display(Name = "To Date"), Required]
        public string ToDate { get; set; }



        [Display(Name = "Number of days")]
        public decimal NoOfDays { get; set; }

        [Display(Name = "No of days Leave Taken")]
        public decimal LeaveTaken { get; set; }


        [Display(Name = "Remaining Days")]
        public decimal RemainingLeaves { get; set; }

        [Display(Name = "Remaining Days")]
        public string RLeaves { get; set; }

        [Display(Name = "Leave Reason"), Required, StringLength(250)]
        public string LeaveReason { get; set; }



        [Display(Name = "Half Day")]
        public string HalfDay { get; set; }

        [Display(Name = "AM / PM"),Required(ErrorMessage = "Please select AM or PM.")]
        public string Meridiem { get; set; }

        [Required]
        public Nullable<int> LeaveId { get; set; }
        public string LeaveName { get; set; }


        [Display(Name = "Created Date")]
        public Nullable<DateTime> CreatedDate { get; set; }
        [Display(Name = "Updated Date")]
        public Nullable<DateTime> UpdatedDate { get; set; }
        [Display(Name = "Created By")]
        public Nullable<int> CreatedBy { get; set; }
        [Display(Name = "Updated sBy")]
        public Nullable<int> UpdatedBy { get; set; }
        public Nullable<int> IsActive { get; set; }
        public int EmpID { get; set; }
        [Display(Name = "Employee Name ")]



        public string EmployeeName { get; set; }
        [Display(Name = "Employee Code :")]



        public string EmployeeCode { get; set; }



        [Display(Name = "Total Leave Hour")]



        public int TotalLeaveHour { get; set; }

        [Display(Name = "Report Manager :")]



        public string ReportManager { get; set; }
        public string Month { get; set; }



        public int ManagerID { get; set; }
        public int check { get; set; }
        public int status { get; set; }
        public string ClientID { get; set; }


        public string ApprovalRemarks { get; set; }



        public string RejectedRemarks { get; set; }



        public string ApprovalDate { get; set; }


        public string DOJ { get; set; }
        public int ApprovedBy { get; set; }
        public int RejectedBy { get; set; }
        public string SubmittedDate { get; set; }



        public int SubmittedBy { get; set; }
        public string RejectedDate { get; set; }




        public LeaveSettingViewModel eng_leave_settings { get; set; }



        public EmployeeViewModel eng_employee_profile { get; set; }





    }
}