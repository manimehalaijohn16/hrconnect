# Document 4: Button and Action Testing Report — HR Connect

| Screen | Button / Icon | Expected Action | Actual Action / Verification | Status |
|---|---|---|---|---|
| `Login/Index` | Show/Hide Password toggle | Toggles password field visibility (`password` <-> `text`) | Verified live in Chrome | **Passed (Live Browser)** |
| `Login/Index` | `Login` button (empty form) | Prevents submit and shows required field validation | Verified live in Chrome | **Passed (Live Browser)** |
| `Login/Index` | `Forgot password?` button | Navigates to `/Login/ForgotPassword/` | Verified live in Chrome | **Passed (Live Browser)** |
| `Employee/Index` | View (Eye), Edit (Pencil), Deactivate/Activate (Ban/Check) | Opens read-only/edit modal or toggles status with confirmation | Code-audited; follows `View -> Edit -> Deactivate/Activate` | **Blocked (Live Role Sign-In Required)** |
| `Client/Index` | View (Eye), Edit (Pencil), Info, Delete (Trash) | Opens Client modals or delete confirmation | Code-audited; follows `View -> Edit -> Info -> Delete` | **Blocked (Live Role Sign-In Required)** |
| `OfficeLocation/Index`, `Shift/Index`, `ProjectIndex`, `GroupIndex`, `HolidayIndex`, `LevIndex` | View (Eye), Edit (Pencil), Delete (Trash) | Opens Setup/Master modals or delete confirmation | Code-audited; follows `View -> Edit -> Delete` | **Blocked (Live Role Sign-In Required)** |
| `AssetInventoryIndex` | View (Eye), Edit (Pencil) | Opens Asset Details or Edit Asset modal | Reordered from `Edit -> View` to `View -> Edit` inside `.sts-act-row`; MSBuild passed | **Fixed (Pending Live UAT)** |
| `OffboardingIndex` | View (Eye), Edit (Pencil), Approve/Reject | Opens Offboarding Details/Edit or Approve/Reject workflow | Reordered from `Edit -> View` to `View -> Edit` inside `.sts-act-row`; MSBuild passed | **Fixed (Pending Live UAT)** |
| `ExpenseIndex`, `LeaveMasIndex`, `TimeIndex` | View (Eye), Edit (Pencil, Rejected), Approve (Check), Reject (Times) | Opens Details/Edit or Approve/Reject confirmation | Standardized icon styling via `sts-module-theme.css?v=7`; MSBuild passed | **Fixed (Pending Live UAT)** |
| `EmployeeSalaryIndex` | View (Eye), Delete (Trash), Generate Slip | Opens Salary Details, Delete confirmation, or Payslip | Preserved existing 2-icon `View -> Delete` workflow | **Blocked (Live Role Sign-In Required)** |
| `Employee/documentIndex` | Download, Delete (Trash) | Downloads file or confirms document deletion | Preserved 2-icon `Download -> Delete`; `EmployeeDocDeleteConfirmed` secured | **Blocked (Live Role Sign-In Required)** |
| `LeaveMasCreate` (`Home/Index`) | Submit Leave (Maternity `LeaveId == 3`) | Shows `confirmDialogYesorNo` instead of native `confirm()` | Replaced native `confirm()` with `confirmDialogYesorNo()`; MSBuild passed | **Fixed (Pending Live UAT)** |
