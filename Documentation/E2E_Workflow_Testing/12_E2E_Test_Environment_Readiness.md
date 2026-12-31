# 12 – E2E Test Environment Readiness & Workflow Preparation (Phase 12)

**Readiness Status:** **READY FOR AUTHENTICATED E2E EXECUTION (Pending Approved Test Credentials)**

## 1. Environment Readiness Verification
- **Application Build:** `WebApplication2\bin\Eng360Web.dll` present and compiled cleanly (`Eng360.sln`, MSBuild exit code `0`).
- **IIS Express:** Verified startup and HTTP responses on `http://localhost:60489` (`200 OK` on `/Login/Index`, `/Login/ForgotPassword`, `/Login/OTP`).
- **SQL Server Connectivity:** **CONNECTED** to `localhost\SQLEXPRESS` (`Eng360server` database online).
- **Email Configuration:** `Web.config` uses placeholder SMTP (`smtp.example.com` / `noreply@example.com`), preventing accidental external email delivery during local testing.
- **File Upload & Download Directories:**
  - `WebApplication2\UploadedFiles`: **Exists**
  - `WebApplication2\Documents`: **Exists**
  - `WebApplication2\Asset`: **Exists**

## 2. Test Account Availability by Role (Read-Only Count Check)
| Role | GroupID | Active Accounts in DB | Approved Credentials Available | Status |
|---|---:|---:|---|---|
| SuperAdmin | 1 | 0 | No | **No Active Account** |
| Reporting Manager | 2 | 8 | No | **Account Exists / Credentials Required** |
| Admin | 5 | 1 | No | **Account Exists / Credentials Required** |
| Employee | 10 | 39 | No | **Accounts Exist / Credentials Required** |
| Director / CEO | 1023 | 2 | No | **Accounts Exist / Credentials Required** |
| HR | 1030 | 5 | No | **Accounts Exist / Credentials Required** |

## 3. Workflow Test Data Matrix & Execution Steps (WF-001 to WF-011)
| Workflow | Required Roles & Data | Exact UI / Action Flow | DB / Status Verification | Safe Cleanup / Rollback |
|---|---|---|---|---|
| **WF-001** Employee Lifecycle | Admin (`5`) or HR (`1030`), new Test Employee (`10`) | `Employee/Index` → Add Employee → Personal, Emergency, Bank, Login → Save → Edit → Deactivate | Verify `eng_employee_profile` & `eng_users` (`IsActive`, `GroupID`) | Deactivate test employee (`IsActive = 0`) |
| **WF-002** Leave Management | Employee (`10`) + assigned `Report_Manager` (`2`) + HR (`1030`) | `LeaveMasIndex` → Apply Leave → Manager Approve & Reject (with remarks) → `LeaveReportIndex` | Verify status transitions (`1` Pending → `2` Approved / `3` Rejected) & balance | Use isolated test leave; revert/cancel test entry |
| **WF-003** Timesheet | Employee (`10`) + `Report_Manager` (`2`) + HR (`1030`) | `IndexTENEW` (Save Draft / Submit Final) → `TimeIndex` (`TimeEntryApproveConfirmed` / `RejectConfirmed`) → `EditTimeEntry` | Verify `eng_time_entry` & `eng_time_entry_master` status & hours | Use future/isolated test month or test employee |
| **WF-004** Claims | Employee (`10`) + Manager/HR | `ExpenseIndex` → `ExpenseCreate` (with valid attachment) → Approve/Reject → `ExpenseReportIndex` | Verify `eng_claim` amount, attachment path & status | Use small test claim on test employee |
| **WF-005** Payroll & Payslips | HR (`1030`) + Employee (`10`) | `EmployeeSalaryIndex` → `PayslipReport` filters → `PayslipReportEMP` → `DownloadPdf` | Verify `eng_payroll` & PDF output match (no real payments) | Read-only verification on existing/test records |
| **WF-006** Asset Management | HR (`1030`) | `AssetInventoryIndex` (`CreateAsset` / `AssetEdit`) → `AssetInventoryReportIndex` → `AssetHistoryIndex` | Verify `eng_asset_inventory` & `eng_asset_history` assignment/In-Stock | Reassign test asset back to In-Stock |
| **WF-007 / WF-008** Offboarding & Exit Feedback | HR (`1030`) + exiting Test Employee (`10`) | `OffboardingIndex` (Asset Clearance) → `ExitFeedbackIndex` → Complete | Verify `eng_offboarding` clearance flag & feedback dependency | Execute only on disposable test employee |
| **WF-009** Employee Letters | HR (`1030`) | `ExperienceLetter/Index` & `RelievingLetter/Index` → Preview → Download PDF | Verify PDF details & Employee `403` restriction | Do not send external emails |
| **WF-010** Admin & Setup | Admin (`5`) | `OfficeLocation`, `AttendanceRules`, `Shift`, `User/CreateMenu` CRUD | Verify `eng_office_location`, `eng_attendance_rules`, `eng_shift` | Deactivate/delete test setup records |
| **WF-011** Cross-Module Integration | All active roles | Execute `E2E-INT-001`–`E2E-INT-007` across dependent screens | Verify downstream reports, balances, and queues update | Clean up test records after verification |

## 4. Outstanding Dependencies & Safe Testing Recommendations
- **Ready Now:** IIS Express, SQL Server (`Eng360server`), compiled `Eng360Web.dll`, upload/download folders, placeholder SMTP, and unauthenticated route/security checks.
- **Unavailable:** Approved test credentials for the 5 active roles (`GroupID` `2`, `5`, `10`, `1023`, `1030`) and any active SuperAdmin account (`GroupID = 1`, `0` active in DB).
- **Recommendation:** Provision dedicated non-production test credentials (two Employee accounts mapped to a Reporting Manager, plus HR, Admin, and Director accounts) to execute all 24 blocked E2E cases safely.
