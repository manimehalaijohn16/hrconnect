using Eng360Web.Models.Domain;
using Eng360Web.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;

namespace Eng360Web.Models.Service.Imp
{
    public class HrDashboardService
    {
        public HrDashboardViewModel GetDashboardData(int? clientId = null, int? month = null, int? year = null)
        {
            using (var db = new Eng360DemoEntities())
            {
                return BuildDashboard(db, clientId, month, year, DateTime.Now);
            }
        }

        public static HrDashboardViewModel BuildDashboard(
            Eng360DemoEntities db,
            int? clientId,
            int? month,
            int? year,
            DateTime now)
        {
            var today = now.Date;
            int targetYear = year.HasValue && year.Value > 0 ? year.Value : today.Year;
            int targetMonth = month.HasValue && month.Value >= 1 && month.Value <= 12 ? month.Value : 0;

            var vm = new HrDashboardViewModel
            {
                GeneratedAt = now.ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture),
                SelectedPeriodLabel = targetMonth > 0
                    ? new DateTime(targetYear, targetMonth, 1).ToString("MMM yyyy", CultureInfo.InvariantCulture)
                    : (year.HasValue && year.Value > 0 ? targetYear.ToString(CultureInfo.InvariantCulture) : "All Periods")
            };

            // 1. Companies for filter dropdown
            vm.Companies = db.eng_client_master
                .AsNoTracking()
                .Where(c => c.IsActive == 1)
                .OrderBy(c => c.Company_Name)
                .Select(c => new HrCompanyOption
                {
                    ClientId = c.ClientID,
                    CompanyName = c.Company_Name
                })
                .ToList();

            // 2. Employee projections (only required columns, no full entity graphs)
            var empBase = db.eng_employee_profile.AsNoTracking().AsQueryable();
            if (clientId.HasValue && clientId.Value > 0)
            {
                empBase = empBase.Where(e => e.ClientID == clientId.Value);
            }

            var empRows = empBase.Select(e => new
            {
                e.UserID,
                e.FirstName,
                e.LastName,
                e.Designation,
                e.IsActive,
                e.DoJ,
                e.DoB,
                e.CreatedDate,
                e.UpdatedDate
            }).ToList();

            var filteredEmpIds = new HashSet<int>(empRows.Select(e => e.UserID));
            var activeEmpIds = new HashSet<int>(empRows.Where(e => e.IsActive == 1).Select(e => e.UserID));

            int joinYear = targetYear;
            int joinMonth = targetMonth > 0 ? targetMonth : today.Month;

            vm.EmployeeOverview.TotalEmployees = empRows.Count;
            vm.EmployeeOverview.ActiveEmployees = empRows.Count(e => e.IsActive == 1);
            vm.EmployeeOverview.InactiveEmployees = empRows.Count(e => e.IsActive != 1);
            vm.EmployeeOverview.NewJoiners = empRows.Count(e =>
                e.IsActive == 1 && e.DoJ.HasValue && e.DoJ.Value.Year == joinYear && e.DoJ.Value.Month == joinMonth);

            // 3. Leaves
            var leaveQuery = db.eng_leave_master.AsNoTracking().AsQueryable();
            if (clientId.HasValue && clientId.Value > 0)
            {
                leaveQuery = leaveQuery.Where(l => l.EmpID.HasValue && filteredEmpIds.Contains(l.EmpID.Value));
            }
            if (targetMonth > 0)
            {
                leaveQuery = leaveQuery.Where(l => l.FromDate.HasValue && l.FromDate.Value.Year == targetYear && l.FromDate.Value.Month == targetMonth);
            }
            else if (year.HasValue && year.Value > 0)
            {
                leaveQuery = leaveQuery.Where(l => l.FromDate.HasValue && l.FromDate.Value.Year == targetYear);
            }

            var leaveRows = leaveQuery.Select(l => new
            {
                l.LeaveMasId,
                l.EmpID,
                l.status,
                l.FromDate,
                l.ToDate,
                l.NoOfDays,
                l.LeaveReason,
                l.CreateDate,
                l.ApprovalDate
            }).ToList();

            vm.LeaveOverview.PendingRequests = leaveRows.Count(l => l.status == 1);
            vm.LeaveOverview.ApprovedRequests = leaveRows.Count(l => l.status == 2);
            vm.LeaveOverview.RejectedRequests = leaveRows.Count(l => l.status == 3);

            // Currently on approved leave today (always evaluated against 'today', scoped by company filter)
            var onLeaveTodayRows = db.eng_leave_master
                .AsNoTracking()
                .Where(l => l.status == 2 && l.FromDate.HasValue && l.ToDate.HasValue
                    && DbFunctions.TruncateTime(l.FromDate.Value) <= today
                    && DbFunctions.TruncateTime(l.ToDate.Value) >= today)
                .Select(l => l.EmpID)
                .ToList()
                .Where(eid => eid.HasValue && (!clientId.HasValue || clientId.Value <= 0 || filteredEmpIds.Contains(eid.Value)))
                .Distinct()
                .Count();

            vm.EmployeeOverview.EmployeesOnLeaveToday = onLeaveTodayRows;
            vm.LeaveOverview.CurrentlyOnLeave = onLeaveTodayRows;

            var upcomingLeavesRaw = db.eng_leave_master
                .AsNoTracking()
                .Where(l => l.status == 2 && l.FromDate.HasValue && DbFunctions.TruncateTime(l.FromDate.Value) > today)
                .OrderBy(l => l.FromDate)
                .Select(l => new
                {
                    l.LeaveMasId,
                    l.EmpID,
                    l.FromDate,
                    l.ToDate,
                    l.NoOfDays
                })
                .Take(20)
                .ToList()
                .Where(l => l.EmpID.HasValue && (!clientId.HasValue || clientId.Value <= 0 || filteredEmpIds.Contains(l.EmpID.Value)))
                .ToList();

            vm.LeaveOverview.UpcomingApprovedLeaves = upcomingLeavesRaw.Count;

            // 4. Timesheets & Attendance Notice
            var teQuery = db.eng_time_entry_master.AsNoTracking().AsQueryable();
            if (clientId.HasValue && clientId.Value > 0)
            {
                teQuery = teQuery.Where(t => t.EmpID.HasValue && filteredEmpIds.Contains(t.EmpID.Value));
            }
            if (targetMonth > 0)
            {
                teQuery = teQuery.Where(t => t.Month.HasValue && t.Month.Value.Year == targetYear && t.Month.Value.Month == targetMonth);
            }
            else if (year.HasValue && year.Value > 0)
            {
                teQuery = teQuery.Where(t => t.Month.HasValue && t.Month.Value.Year == targetYear);
            }

            var teStatusCounts = teQuery
                .GroupBy(t => t.status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            int pendingTe = teStatusCounts.Where(x => x.Status == 1).Sum(x => x.Count);
            int approvedTe = teStatusCounts.Where(x => x.Status == 2).Sum(x => x.Count);
            int rejectedTe = teStatusCounts.Where(x => x.Status == 3).Sum(x => x.Count);

            int holidaysToday = db.eng_holiday
                .AsNoTracking()
                .Count(h => DbFunctions.TruncateTime(h.Date) == today);

            vm.AttendanceOverview = new HrAttendanceNotice
            {
                IsDailyAttendanceConfigured = false,
                Notice = "Daily biometric/check-in attendance tracking is not configured in the current database schema. Showing verified leave, holiday, and timesheet statuses.",
                ApprovedLeaveToday = onLeaveTodayRows,
                CompanyHolidaysToday = holidaysToday,
                PendingTimesheets = pendingTe,
                ApprovedTimesheets = approvedTe,
                RejectedTimesheets = rejectedTe
            };

            // 5. Claims (eng_expense)
            var expQuery = db.eng_expense.AsNoTracking().AsQueryable();
            if (clientId.HasValue && clientId.Value > 0)
            {
                expQuery = expQuery.Where(x => x.CreatedBy.HasValue && filteredEmpIds.Contains(x.CreatedBy.Value));
            }
            if (targetMonth > 0)
            {
                expQuery = expQuery.Where(x => x.Expense_Date.HasValue && x.Expense_Date.Value.Year == targetYear && x.Expense_Date.Value.Month == targetMonth);
            }
            else if (year.HasValue && year.Value > 0)
            {
                expQuery = expQuery.Where(x => x.Expense_Date.HasValue && x.Expense_Date.Value.Year == targetYear);
            }

            var expRows = expQuery.Select(x => new
            {
                x.ExpenseID,
                x.Expense_type,
                x.Expense_amount,
                x.Expense_status,
                x.CreateDate,
                x.ApprovalDate
            }).ToList();

            decimal totalClaimAmt = 0m;
            decimal approvedClaimAmt = 0m;
            foreach (var ex in expRows)
            {
                decimal amt;
                if (decimal.TryParse(ex.Expense_amount, NumberStyles.Any, CultureInfo.InvariantCulture, out amt))
                {
                    totalClaimAmt += amt;
                    if (ex.Expense_status == 2) approvedClaimAmt += amt;
                }
            }

            vm.ClaimOverview = new HrClaimOverview
            {
                TotalClaims = expRows.Count,
                PendingClaims = expRows.Count(x => x.Expense_status == 1),
                ApprovedClaims = expRows.Count(x => x.Expense_status == 2),
                RejectedClaims = expRows.Count(x => x.Expense_status == 3),
                TotalClaimedAmount = totalClaimAmt,
                TotalApprovedAmount = approvedClaimAmt
            };

            // 6. Payroll Overview (eng_payroll)
            var payQuery = db.eng_payroll.AsNoTracking().Where(p => p.IsActive == 1);
            if (clientId.HasValue && clientId.Value > 0)
            {
                payQuery = payQuery.Where(p => filteredEmpIds.Contains(p.EmpID));
            }
            if (targetMonth > 0)
            {
                payQuery = payQuery.Where(p => p.MonthYear.Year == targetYear && p.MonthYear.Month == targetMonth);
            }
            else if (year.HasValue && year.Value > 0)
            {
                payQuery = payQuery.Where(p => p.MonthYear.Year == targetYear);
            }

            var payRows = payQuery.Select(p => new
            {
                p.PayrollID,
                p.EmpID,
                p.MonthYear,
                p.NetSalary,
                p.CreatedDate,
                p.UpdatedDate
            }).ToList();

            var empWithSalaryIds = new HashSet<int>(payRows.Select(p => p.EmpID));
            int missingSalary = activeEmpIds.Count(eid => !empWithSalaryIds.Contains(eid));

            string latestPeriod = "No records";
            int payslipsLatest = 0;
            decimal latestNet = 0m;
            if (payRows.Count > 0)
            {
                var maxMonthYear = payRows.Max(p => p.MonthYear);
                latestPeriod = maxMonthYear.ToString("MMM yyyy", CultureInfo.InvariantCulture);
                var latestRows = payRows.Where(p => p.MonthYear.Year == maxMonthYear.Year && p.MonthYear.Month == maxMonthYear.Month).ToList();
                payslipsLatest = latestRows.Count;
                foreach (var pr in latestRows)
                {
                    decimal net;
                    if (decimal.TryParse(pr.NetSalary, NumberStyles.Any, CultureInfo.InvariantCulture, out net))
                    {
                        latestNet += net;
                    }
                }
            }

            vm.PayrollOverview = new HrPayrollOverview
            {
                EmployeesWithSalary = empWithSalaryIds.Count,
                EmployeesMissingSalary = missingSalary,
                LatestPayrollPeriod = latestPeriod,
                PayslipsInLatestPeriod = payslipsLatest,
                TotalNetSalaryLatestPeriod = latestNet
            };

            // 7. Offboarding & Exit Feedback
            var offQuery = db.eng_offboarding.AsNoTracking().Where(o => o.IsActive == 1);
            if (clientId.HasValue && clientId.Value > 0)
            {
                offQuery = offQuery.Where(o => o.EmpID.HasValue && filteredEmpIds.Contains(o.EmpID.Value));
            }
            var offRows = offQuery.Select(o => new
            {
                o.OffboardingID,
                o.EmpID,
                o.EmployeeName,
                o.Status,
                o.CreatedDate,
                o.UpdatedDate
            }).ToList();

            int activeOffCount = offRows.Count(o => !string.Equals(o.Status, "Completed", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(o.Status, "Rejected", StringComparison.OrdinalIgnoreCase));
            int completedOffCount = offRows.Count(o => string.Equals(o.Status, "Completed", StringComparison.OrdinalIgnoreCase));

            var exitingEmpIds = new HashSet<int>(
                offRows.Where(o => o.EmpID.HasValue && !string.Equals(o.Status, "Completed", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(o.Status, "Rejected", StringComparison.OrdinalIgnoreCase))
                    .Select(o => o.EmpID.Value));

            vm.EmployeeOverview.EmployeesExiting = exitingEmpIds.Count;
            vm.OffboardingOverview = new HrOffboardingOverview
            {
                ActiveOffboarding = offRows.Count,
                PendingExitProcess = activeOffCount,
                CompletedOffboarding = completedOffCount,
                ExitFeedbackCount = db.eng_exitfeedback.AsNoTracking().Count()
            };

            // 8. Assets
            var assetRows = db.eng_asset
                .AsNoTracking()
                .Select(a => new
                {
                    a.AssetID,
                    a.AssetCode,
                    a.EmpID,
                    a.CreatedDate,
                    a.UpdatedDate
                })
                .ToList();

            if (clientId.HasValue && clientId.Value > 0)
            {
                assetRows = assetRows.Where(a => a.EmpID.HasValue && filteredEmpIds.Contains(a.EmpID.Value)).ToList();
            }

            vm.AssetOverview = new HrAssetOverview
            {
                TotalAssets = assetRows.Count,
                AssignedAssets = assetRows.Count(a => a.EmpID.HasValue && a.EmpID.Value > 0),
                AvailableAssets = assetRows.Count(a => !a.EmpID.HasValue || a.EmpID.Value <= 0),
                AssetsWithExitingEmployees = assetRows.Count(a => a.EmpID.HasValue && exitingEmpIds.Contains(a.EmpID.Value))
            };

            // 9. Pending HR Actions
            vm.PendingActions = new HrPendingActions
            {
                PendingLeaves = vm.LeaveOverview.PendingRequests,
                PendingTimesheets = pendingTe,
                PendingClaims = vm.ClaimOverview.PendingClaims,
                ActiveOffboarding = activeOffCount
            };

            // 10. Upcoming Activities (Next 30 days)
            var empNameMap = empRows.ToDictionary(e => e.UserID, e => ((e.FirstName ?? "") + " " + (e.LastName ?? "")).Trim());
            var horizon = today.AddDays(30);

            foreach (var e in empRows.Where(x => x.IsActive == 1))
            {
                string fullName = ((e.FirstName ?? "") + " " + (e.LastName ?? "")).Trim();
                if (e.DoB.HasValue)
                {
                    var nextBday = SafeAnnualDate(today.Year, e.DoB.Value.Month, e.DoB.Value.Day);
                    if (nextBday < today) nextBday = SafeAnnualDate(today.Year + 1, e.DoB.Value.Month, e.DoB.Value.Day);
                    if (nextBday >= today && nextBday <= horizon)
                    {
                        vm.UpcomingActivities.Birthdays.Add(new HrEventItem
                        {
                            RefId = e.UserID,
                            Title = fullName,
                            Subtitle = e.Designation ?? "Employee",
                            DateLabel = nextBday.ToString("dd MMM", CultureInfo.InvariantCulture),
                            Tag = nextBday == today ? "Today" : "Birthday"
                        });
                    }
                }

                if (e.DoJ.HasValue)
                {
                    int years = today.Year - e.DoJ.Value.Year;
                    var nextAnniv = SafeAnnualDate(today.Year, e.DoJ.Value.Month, e.DoJ.Value.Day);
                    if (nextAnniv < today)
                    {
                        nextAnniv = SafeAnnualDate(today.Year + 1, e.DoJ.Value.Month, e.DoJ.Value.Day);
                        years++;
                    }
                    if (years >= 1 && nextAnniv >= today && nextAnniv <= horizon)
                    {
                        vm.UpcomingActivities.Anniversaries.Add(new HrEventItem
                        {
                            RefId = e.UserID,
                            Title = fullName,
                            Subtitle = years + (years == 1 ? " Year" : " Years"),
                            DateLabel = nextAnniv.ToString("dd MMM", CultureInfo.InvariantCulture),
                            Tag = "Anniversary"
                        });
                    }
                }
            }

            vm.UpcomingActivities.Holidays = db.eng_holiday
                .AsNoTracking()
                .Where(h => DbFunctions.TruncateTime(h.Date) >= today)
                .OrderBy(h => h.Date)
                .Take(8)
                .ToList()
                .Select(h => new HrEventItem
                {
                    RefId = h.HolidayId,
                    Title = string.IsNullOrWhiteSpace(h.Description) ? "Company Holiday" : h.Description,
                    Subtitle = h.Date.ToString("dddd", CultureInfo.InvariantCulture),
                    DateLabel = h.Date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture),
                    Tag = "Holiday"
                })
                .ToList();

            vm.UpcomingActivities.ApprovedLeaves = upcomingLeavesRaw
                .Take(8)
                .Select(l => new HrEventItem
                {
                    RefId = l.LeaveMasId,
                    Title = l.EmpID.HasValue && empNameMap.ContainsKey(l.EmpID.Value) ? empNameMap[l.EmpID.Value] : "Employee",
                    Subtitle = (l.NoOfDays.HasValue ? l.NoOfDays.Value.ToString("0.#", CultureInfo.InvariantCulture) + " day(s)" : "Approved Leave"),
                    DateLabel = l.FromDate.HasValue ? l.FromDate.Value.ToString("dd MMM", CultureInfo.InvariantCulture) : "",
                    Tag = "Leave"
                })
                .ToList();

            // 11. Recent HR Activities (Strictly real DB timestamps, zero fabricated logs)
            var recent = new List<HrRecentActivityItem>();
            foreach (var e in empRows.Where(x => x.CreatedDate.HasValue).OrderByDescending(x => x.CreatedDate).Take(3))
            {
                recent.Add(new HrRecentActivityItem
                {
                    Category = "Employee",
                    Description = "Employee profile created: " + ((e.FirstName ?? "") + " " + (e.LastName ?? "")).Trim(),
                    TimestampLabel = e.CreatedDate.Value.ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture),
                    SortDate = e.CreatedDate.Value
                });
            }
            foreach (var l in leaveRows.Where(x => x.ApprovalDate.HasValue).OrderByDescending(x => x.ApprovalDate).Take(3))
            {
                string ename = l.EmpID.HasValue && empNameMap.ContainsKey(l.EmpID.Value) ? empNameMap[l.EmpID.Value] : "Employee";
                recent.Add(new HrRecentActivityItem
                {
                    Category = "Leave",
                    Description = "Leave approved for " + ename,
                    TimestampLabel = l.ApprovalDate.Value.ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture),
                    SortDate = l.ApprovalDate.Value
                });
            }
            foreach (var ex in expRows.Where(x => x.CreateDate.HasValue).OrderByDescending(x => x.CreateDate).Take(3))
            {
                recent.Add(new HrRecentActivityItem
                {
                    Category = "Claim",
                    Description = "Expense claim submitted (" + (ex.Expense_type ?? "Claim") + ")",
                    TimestampLabel = ex.CreateDate.Value.ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture),
                    SortDate = ex.CreateDate.Value
                });
            }
            foreach (var o in offRows.Where(x => x.CreatedDate.HasValue).OrderByDescending(x => x.CreatedDate).Take(3))
            {
                recent.Add(new HrRecentActivityItem
                {
                    Category = "Offboarding",
                    Description = "Offboarding record: " + (o.EmployeeName ?? "Employee"),
                    TimestampLabel = o.CreatedDate.Value.ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture),
                    SortDate = o.CreatedDate.Value
                });
            }

            vm.RecentActivities = recent
                .OrderByDescending(r => r.SortDate)
                .Take(8)
                .ToList();

            return vm;
        }

        private static DateTime SafeAnnualDate(int year, int month, int day)
        {
            int maxDay = DateTime.DaysInMonth(year, month);
            return new DateTime(year, month, Math.Min(day, maxDay));
        }
    }
}
