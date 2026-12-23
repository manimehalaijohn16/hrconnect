using System;
using System.Collections.Generic;

namespace Eng360Web.Models.ViewModel
{
    public class HrDashboardViewModel
    {
        public string GeneratedAt { get; set; }
        public string SelectedPeriodLabel { get; set; }
        public List<HrCompanyOption> Companies { get; set; } = new List<HrCompanyOption>();
        public HrEmployeeOverview EmployeeOverview { get; set; } = new HrEmployeeOverview();
        public HrAttendanceNotice AttendanceOverview { get; set; } = new HrAttendanceNotice();
        public HrLeaveOverview LeaveOverview { get; set; } = new HrLeaveOverview();
        public HrPendingActions PendingActions { get; set; } = new HrPendingActions();
        public HrPayrollOverview PayrollOverview { get; set; } = new HrPayrollOverview();
        public HrClaimOverview ClaimOverview { get; set; } = new HrClaimOverview();
        public HrAssetOverview AssetOverview { get; set; } = new HrAssetOverview();
        public HrOffboardingOverview OffboardingOverview { get; set; } = new HrOffboardingOverview();
        public HrUpcomingActivities UpcomingActivities { get; set; } = new HrUpcomingActivities();
        public List<HrRecentActivityItem> RecentActivities { get; set; } = new List<HrRecentActivityItem>();
    }

    public class HrCompanyOption
    {
        public int ClientId { get; set; }
        public string CompanyName { get; set; }
    }

    public class HrEmployeeOverview
    {
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int InactiveEmployees { get; set; }
        public int NewJoiners { get; set; }
        public int EmployeesOnLeaveToday { get; set; }
        public int EmployeesExiting { get; set; }
    }

    public class HrAttendanceNotice
    {
        public bool IsDailyAttendanceConfigured { get; set; }
        public string Notice { get; set; }
        public int ApprovedLeaveToday { get; set; }
        public int CompanyHolidaysToday { get; set; }
        public int PendingTimesheets { get; set; }
        public int ApprovedTimesheets { get; set; }
        public int RejectedTimesheets { get; set; }
    }

    public class HrLeaveOverview
    {
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public int CurrentlyOnLeave { get; set; }
        public int UpcomingApprovedLeaves { get; set; }
    }

    public class HrPendingActions
    {
        public int PendingLeaves { get; set; }
        public int PendingTimesheets { get; set; }
        public int PendingClaims { get; set; }
        public int ActiveOffboarding { get; set; }
        public int TotalPending => PendingLeaves + PendingTimesheets + PendingClaims + ActiveOffboarding;
    }

    public class HrPayrollOverview
    {
        public int EmployeesWithSalary { get; set; }
        public int EmployeesMissingSalary { get; set; }
        public string LatestPayrollPeriod { get; set; }
        public int PayslipsInLatestPeriod { get; set; }
        public decimal TotalNetSalaryLatestPeriod { get; set; }
    }

    public class HrClaimOverview
    {
        public int TotalClaims { get; set; }
        public int PendingClaims { get; set; }
        public int ApprovedClaims { get; set; }
        public int RejectedClaims { get; set; }
        public decimal TotalClaimedAmount { get; set; }
        public decimal TotalApprovedAmount { get; set; }
    }

    public class HrAssetOverview
    {
        public int TotalAssets { get; set; }
        public int AssignedAssets { get; set; }
        public int AvailableAssets { get; set; }
        public int AssetsWithExitingEmployees { get; set; }
    }

    public class HrOffboardingOverview
    {
        public int ActiveOffboarding { get; set; }
        public int PendingExitProcess { get; set; }
        public int CompletedOffboarding { get; set; }
        public int ExitFeedbackCount { get; set; }
    }

    public class HrUpcomingActivities
    {
        public List<HrEventItem> Birthdays { get; set; } = new List<HrEventItem>();
        public List<HrEventItem> Anniversaries { get; set; } = new List<HrEventItem>();
        public List<HrEventItem> Holidays { get; set; } = new List<HrEventItem>();
        public List<HrEventItem> ApprovedLeaves { get; set; } = new List<HrEventItem>();
    }

    public class HrEventItem
    {
        public int? RefId { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string DateLabel { get; set; }
        public string Tag { get; set; }
    }

    public class HrRecentActivityItem
    {
        public string Category { get; set; }
        public string Description { get; set; }
        public string TimestampLabel { get; set; }
        public DateTime SortDate { get; set; }
    }
}
