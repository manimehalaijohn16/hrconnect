using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Web.Mvc;

namespace Eng360Web.Models.ViewModel
{
    public class AttendanceRulesViewModel
    {
        public int RuleID { get; set; }

        [Display(Name = "Policy ID (Read-only)")]
        public string PolicyID { get; set; }

        [Required(ErrorMessage = "Policy Name is required")]
        [StringLength(150, ErrorMessage = "Policy Name cannot exceed 150 characters")]
        [Display(Name = "Policy Name")]
        public string PolicyName { get; set; }

        [Display(Name = "Shift Required")]
        public bool ShiftRequired { get; set; }

        public int? LinkedShiftID { get; set; }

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

        // Dropdown data
        public List<SelectListItem> AvailableShifts { get; set; }

        public AttendanceRulesViewModel()
        {
            PolicyID = "AR01002";
            PolicyName = "Standard Attendance Policy";
            ShiftRequired = true;
            LinkedShift = "Regular Shift";
            GracePeriodMinutes = 15;
            MinWorkHours = "08:00 Hrs";
            HalfDayHours = "04:00 Hrs";
            OvertimeStartsAfter = "09:00 Hrs";
            GpsRequired = true;
            GeofenceRequired = false;
            PhotoRequired = true;
            AllowWorkFromHome = false;
            AutoCheckout = true;
            NormalCheckIn = "09:00 AM";
            NormalCheckOut = "06:00 PM";
            IsActive = 1;
            AvailableShifts = new List<SelectListItem>();
        }

        // Helper to parse duration strings like "08:00 Hrs", "8", "08:00", "8.5" into total minutes
        public static bool TryParseDurationToMinutes(string text, out double totalMinutes)
        {
            totalMinutes = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string cleaned = text.Replace("Hrs", "").Replace("hrs", "").Replace("HR", "").Replace("hr", "").Replace("Hours", "").Replace("hours", "").Trim();

            // Try HH:mm format
            if (cleaned.Contains(":"))
            {
                var parts = cleaned.Split(':');
                double h;
                double m;
                if (parts.Length >= 2 && double.TryParse(parts[0], out h) && double.TryParse(parts[1], out m))
                {
                    totalMinutes = (h * 60.0) + m;
                    return true;
                }
            }

            // Try decimal hours format (e.g. "8" or "8.5")
            double hoursVal;
            if (double.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out hoursVal))
            {
                totalMinutes = hoursVal * 60.0;
                return true;
            }

            return false;
        }

        // Helper to parse clock time like "09:00 AM", "18:00", "9:00"
        public static bool TryParseClockTime(string text, out TimeSpan time)
        {
            time = TimeSpan.Zero;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string[] formats = new string[] {
                "h:mm tt", "hh:mm tt", "H:mm", "HH:mm", "h:mmtt", "hh:mmtt",
                "h tt", "hh tt", "htt", "h", "H"
            };

            DateTime dt;
            if (DateTime.TryParseExact(text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                time = dt.TimeOfDay;
                return true;
            }

            if (DateTime.TryParse(text.Trim(), out dt))
            {
                time = dt.TimeOfDay;
                return true;
            }

            return false;
        }

        // Business rule validation
        public bool ValidateBusinessRules(out string error)
        {
            error = null;

            if (string.IsNullOrWhiteSpace(PolicyName))
            {
                error = "Policy Name is mandatory.";
                return false;
            }

            if (ShiftRequired && string.IsNullOrWhiteSpace(LinkedShift))
            {
                error = "A linked shift must be selected when 'Shift Required' is enabled.";
                return false;
            }

            if (!GracePeriodMinutes.HasValue || GracePeriodMinutes.Value < 0)
            {
                error = "Grace Period must be a non-negative number of minutes.";
                return false;
            }

            double minWorkMins;
            if (!TryParseDurationToMinutes(MinWorkHours, out minWorkMins) || minWorkMins <= 0)
            {
                error = "Min Work Hours must be a valid positive duration (e.g. 08:00 Hrs).";
                return false;
            }

            double halfDayMins;
            if (!TryParseDurationToMinutes(HalfDayHours, out halfDayMins) || halfDayMins <= 0)
            {
                error = "Half Day Hours must be a valid positive duration (e.g. 04:00 Hrs).";
                return false;
            }

            if (halfDayMins > minWorkMins)
            {
                error = string.Format("Half Day Hours ({0}) cannot exceed Min Work Hours ({1}).", HalfDayHours, MinWorkHours);
                return false;
            }

            double otMins;
            if (!TryParseDurationToMinutes(OvertimeStartsAfter, out otMins) || otMins < 0)
            {
                error = "Overtime threshold must be a valid non-negative duration (e.g. 09:00 Hrs).";
                return false;
            }

            TimeSpan checkInTime;
            if (!TryParseClockTime(NormalCheckIn, out checkInTime))
            {
                error = "Normal Check-in must be a valid clock time (e.g. 09:00 AM).";
                return false;
            }

            TimeSpan checkOutTime;
            if (!TryParseClockTime(NormalCheckOut, out checkOutTime))
            {
                error = "Normal Check-out must be a valid clock time (e.g. 06:00 PM).";
                return false;
            }

            return true;
        }
    }

    public class SavePolicyResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int RuleId { get; set; }

        public SavePolicyResult() { }

        public SavePolicyResult(bool success, string message, int ruleId = 0)
        {
            Success = success;
            Message = message;
            RuleId = ruleId;
        }
    }

    public class AttendanceCheckInRequest
    {
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public int? ShiftID { get; set; }
        public string ShiftName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string PhotoBase64 { get; set; }
        public string PhotoUrl { get; set; }
        public bool IsWorkFromHome { get; set; }
        public DateTime? CheckInTime { get; set; }
    }

    public class AttendanceCheckInResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Status { get; set; } // "On-Time", "Grace Period", "Late", "Rejected"
        public int LateMinutes { get; set; }
        public string ShiftName { get; set; }
        public string MatchedOfficeLocation { get; set; }
        public double? DistanceToOfficeMeters { get; set; }
        public DateTime CheckInTimestamp { get; set; }
        public string PolicyID { get; set; }
        public bool AutoCheckoutEnabled { get; set; }
    }
}
