# Document 5: Role-Based Access Report — HR Connect

> **Note:** Unauthenticated direct URL access was **Live Verified** in Chrome (`/OfficeLocation/Index`, `/Employee/Index`, `/Supplier/PayslipReport` all redirected to `/Login/Index`). Authenticated role matrix below reflects verified `[AccessDeniedAuthorize]` controller attributes and `AuthorizationService` rules; live authenticated role logins remain **Blocked pending role sign-in**.

| Screen / Controller | SuperAdmin (`1`) | Admin (`5`) | HR (`1030`) | Manager (`2`) | Employee (`10`) | Director/CEO (`1023`) |
|---|---|---|---|---|---|---|
| `Login/Index`, `Login/ForgotPassword` | Allowed | Allowed | Allowed | Allowed | Allowed | Allowed |
| `OfficeLocation/*` (Setup) | Allowed | Allowed | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) |
| `Shift/*` (Setup) | Allowed | Allowed | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) |
| `AttendanceRules/*` (Setup) | Allowed | Allowed | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) |
| `Employee/EmployeeDocDelete` & `EmployeeDocDeleteConfirmed` | Allowed | Allowed | Allowed | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) | GET Allowed / POST Blocked |
| `Employee/ReportIndex` | All Active Employees | All Active Employees | All Active Employees | Direct Reports Only | Direct Reports (Empty/Self) | All Active Employees |
| `Supplier/PayslipReport` | Allowed | Allowed | Allowed | Blocked (`403`/Redirect) | Blocked (`403`/Redirect) | Allowed |
| `Supplier/PayslipReportEMP` | Own Payslips | Own Payslips | Own Payslips | Own Payslips | Own Payslips | Own Payslips |
| `Supplier/ExpenseReportIndex` | Own Claims | Own Claims | All Claims | Own Claims | Own Claims | All Claims |
| `Supplier/LeaveReportIndex` | Allowed | Allowed | Allowed | Allowed | Blocked (`403`/Redirect) | Allowed |
| `Supplier/LeaveReportIndividual` | CanAccessEmployee | CanAccessEmployee | CanAccessEmployee | Direct Reports Only | Own Record Only | CanAccessEmployee |
