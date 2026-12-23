using System;
using System.ComponentModel.DataAnnotations;

namespace Eng360Web.Models.ViewModel
{
    public class ShiftViewModel
    {
        public int ShiftID { get; set; }

        [Display(Name = "Policy ID (Read-only)")]
        public string PolicyID { get; set; }

        [Required(ErrorMessage = "Policy Name is required")]
        [Display(Name = "Policy Name")]
        public string PolicyName { get; set; }

        [Display(Name = "Shift Required")]
        public bool ShiftRequired { get; set; }

        [Required(ErrorMessage = "Link Shift Dropdown is required")]
        [Display(Name = "Link Shift Dropdown")]
        public string LinkedShift { get; set; }

        [Required(ErrorMessage = "Grace Period is required")]
        [Display(Name = "Grace Period (Minutes)")]
        [Range(0, 180, ErrorMessage = "Grace period must be between 0 and 180 minutes")]
        public int? GracePeriodMinutes { get; set; }

        [Required(ErrorMessage = "Min Work Hours is required")]
        [Display(Name = "Min Work Hours")]
        public string MinWorkHours { get; set; }

        [Required(ErrorMessage = "Half Day Hours is required")]
        [Display(Name = "Half Day Hours")]
        public string HalfDayHours { get; set; }

        [Required(ErrorMessage = "Overtime starts after is required")]
        [Display(Name = "Overtime starts after (Hours)")]
        public string OvertimeStartsAfter { get; set; }

        [Display(Name = "GPS Required")]
        public bool GpsRequired { get; set; }

        [Display(Name = "Geofence Required")]
        public bool GeofenceRequired { get; set; }

        [Display(Name = "Photo Required")]
        public bool PhotoRequired { get; set; }

        [Display(Name = "Allow Work From Home")]
        public bool AllowWorkFromHome { get; set; }

        [Display(Name = "Auto Checkout")]
        public bool AutoCheckout { get; set; }

        [Required(ErrorMessage = "Normal Check-in is required")]
        [Display(Name = "Normal Check-in")]
        public string NormalCheckIn { get; set; }

        [Required(ErrorMessage = "Normal Check-out is required")]
        [Display(Name = "Normal Check-out")]
        public string NormalCheckOut { get; set; }

        public int IsActive { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
