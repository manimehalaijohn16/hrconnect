# 01 – Complete Application Workflow Inventory

## 1. Application Scope (Verified Counts)
- **Solution:** `Eng360.sln` (ASP.NET MVC 5 / .NET Framework 4.8 / SQL Server)
- **Controllers:** `37` under `WebApplication2/Controllers/`
- **Razor Views:** `323` `.cshtml` files under `WebApplication2/Views/`
- **User Roles (6):** SuperAdmin (`1`), Admin (`5`), HR (`1030`), Reporting Manager (`2`), Employee (`10`), Director/CEO (`1023`)

## 2. Core HRMS & Setup Workflow Inventory
| Workflow ID | Module | Primary Controller(s) | Key Actions & Transitions |
|---|---|---|---|
| WF-001 | Authentication & Password Reset | `LoginController` | `Index` (Login) → `ForgotPassword` → `OTP` → `ResetPassword` → `SignOut` |
| WF-002 | Role-Based Dashboards & Menu | `HomeController` | `Index` (GroupID routing), `LeftMenu` (DB-driven `eng_module`/`eng_permission`) |
| WF-003 | Employee Lifecycle | `EmployeeController` | `Index` → `Create` → `Details` → `Edit` → `Delete` / `EditProfileIndex` / `ProfileImage` / `EmployeeDocDelete` |
| WF-004 | Admin & Setup | `OfficeLocationController`, `ShiftController`, `AttendanceRulesController`, `ClientController`, `UserController` | CRUD + activation/deactivation + `User/CreateMenu` module permissions |
| WF-005 | Leave Management | `SupplierController` | `LeaveMasIndex` → `LeaveApply` → Pending → `LeaveMasApproveConfirmed` / `LeaveMasRejectConfirmed` → `LeaveReportIndex` / `LeaveReportIndividual` |
| WF-006 | Timesheet Management | `SupplierController`, `TimeEntryController` | `IndexTENEW` (Save Draft / Submit Final) → `TimeIndex` → `TimeEntryApproveConfirmed` / `TimeEntryRejectConfirmed` → `EditTimeEntry` |
| WF-007 | Payroll & Payslips | `SupplierController` | `EmployeeSalaryIndex` → Payroll processing → `PayslipReport` / `PayslipReportEMP` → `DownloadPdf` |
| WF-008 | Claim Management | `SupplierController` | `ExpenseIndex` → `ExpenseCreate` → Approval/Rejection → `ExpenseReportIndex` |
| WF-009 | Asset Management | `SupplierController` | `AssetInventoryIndex` (`AssetCreate`/`AssetEdit`/`AssetDetails`) → `AssetInventoryReportIndex` → `AssetHistoryIndex` |
| WF-010 | Offboarding & Exit Feedback | `SupplierController` | `OffboardingIndex` (Asset Clearance) → `ExitFeedbackIndex` → Completion |
| WF-011 | Experience & Relieving Letters | `ExperienceLetterController`, `RelievingLetterController` | `Index` → `PreviewExperience`/`PreviewRelieving` → `DownloadExperiencePDF`/`DownloadRelievingPDF` → `SendExperienceEmail`/`SendRelievingEmail` |
