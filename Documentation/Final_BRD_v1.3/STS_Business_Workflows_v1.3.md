# STS Web Application (HR Connect) – Business Workflows Specification

**Document Basis:** Verified against controllers, services, repositories, Razor views, and SQL Server (`Eng360server`).  
**Scope:** 10 Core Verified Workflows (`WF-001`–`WF-010`) + 6 Additional Discovered Operational Workflows (`WF-011`–`WF-016`).

---

## Workflow Index

| Workflow ID | Workflow Name | Primary Module | Primary Actors |
|---|---|---|---|
| **WF-001** | User Authentication & OTP Password Reset | Authentication | All Users |
| **WF-002** | Role-Based Navigation & Dashboard Loading | DashBoard / Navigation | Admin (5), Employee (10), HR (1030), Manager (2), CEO (1023), Supervisor (3) |
| **WF-003** | Employee Creation, Directory & Profile Self-Service | Employee Master / Self-Service | Admin (5), HR (1030), Employee (10) |
| **WF-004** | Office Location, Shift & Attendance Rules | Setup (Module 11) | Admin (5), SuperAdmin (1) |
| **WF-005** | Monthly Timesheet Submission & Manager Approval | Time Sheet Management (1014/1018/1025) | Employee (10), Manager (2), HR (1030), CEO (1023) |
| **WF-006** | Leave Application, Balance & Approval | Leave Management (1014/1018/1025) | Employee (10), Manager (2), HR (1030), CEO (1023) |
| **WF-007** | Payroll, Salary Administration & Payslips | Payroll Management & Report (1020/1021) | HR (1030), Employee (10), Manager (2) |
| **WF-008** | Claim & Expense Management | Claim Management (1035) | Employee (10), HR (1030), CEO (1023) |
| **WF-009** | Asset Inventory & History | Asset Inventory Management (1032) | HR (1030), CEO (1023) |
| **WF-010** | Employee Offboarding, Exit Feedback & Letters | Offboarding (1033/1034), Letters (1036) | HR (1030), Exiting Employee |
| **WF-011** | Holiday Administration | ERP Master (2) | Admin (5), HR (1030) |
| **WF-012** | Client Management | ERP Master (2) | Admin (5), HR (1030) |
| **WF-013** | Project & Employee Project Mapping | ERP Master (2) | Admin (5), HR (1030) |
| **WF-014** | User Group & Menu Permission Configuration | ERP Master (2) | Admin (5), HR (1030) |
| **WF-015** | Leave Settings Configuration | ERP Master (2) | Admin (5), HR (1030) |
| **WF-016** | Employee Document & Activation Status Management | Employee Master | Admin (5), HR (1030) |

---

## WF-001: User Authentication & OTP Password Reset

- **Workflow ID:** `WF-001`
- **Workflow Name:** User Authentication & OTP Password Reset
- **Business Objective:** Ensure only active, authenticated users access HR Connect and provide self-service OTP-based password recovery.
- **Description:** Validates user credentials against `eng_users` using symmetric encryption (`Scon.Encrypt`), initializes Forms Authentication and `AppSession`, and handles 10-minute OTP password resets via email.
- **Initiating User:** Any user (Admin, HR, Manager, Employee, Director/CEO).
- **Participating User Roles:** All roles (`AllowAnonymous` on login/OTP endpoints).
- **Preconditions:** Valid `eng_users` record exists; SMTP/SendGrid configured in `Web.config` for OTP delivery.
- **Triggering Event:** User submits `Login/Index` form or clicks "Forgot password?".
- **Detailed Process Steps:**
  1. User enters `UserName` and `Password` on `Login/Index`.
  2. `LoginController.Index(LoginViewModel, returnUrl)` encrypts password via `Scon.Encrypt(PtStK, Password)`.
  3. System queries `eng_users` for matching username and encrypted password.
  4. System checks `IsActive == 1`; if valid, sets `FormsAuthentication.SetAuthCookie` and `AppSession` (`UserID`, `GroupID`, `DisplayName`, `CompanyDetail`).
  5. For Forgot Password: user submits username/email -> system generates numeric OTP (`GetRandomPassword`), saves `Otp` + `Otp_generate_time`, and emails OTP valid for 10 minutes -> `OTP` and `ResetPassword` validate and update encrypted password.
- **System Processing:** Symmetric encryption, FormsAuth cookie issuance, `AppSession` population, OTP generation and timestamp comparison.
- **Database Operations:** `SELECT` on `eng_users`, `eng_company`; `UPDATE` on `eng_users` (`Otp`, `Otp_generate_time`, `Password`).
- **Business Rules:** `BR-001` (PtStK encryption), `BR-002` (`IsActive == 1` required), `BR-003` (10-minute OTP validity).
- **Input and Output:** *Inputs:* Username, Password, RememberMe, OTP, NewPassword. *Outputs:* Auth cookie, `AppSession`, redirect to `Home/Index` or `StatusFlag` (`1`=Invalid, `2`=Inactive).
- **Approval Authority:** System-automated (`eng_users` validation).
- **Success Scenario:** Active user authenticates and lands on role-specific dashboard.
- **Failure Scenarios:** Invalid credentials (`StatusFlag=1`); inactive account (`StatusFlag=2`); expired OTP (>10 mins).
- **Exception Handling:** Caught in `LoginController` / `Global.asax` (`pr_LogException`); safe error message displayed.
- **Postconditions:** Authenticated session active for 180 minutes (`Web.config` timeout).
- **Related Controllers and Actions:** `LoginController.Index` (GET/POST), `SignOut`, `ForgotPassword` (GET/POST), `OTP`, `ResetPassword`.
- **Related Razor Views:** `Views/Login/Index.cshtml`, `ForgotPassword.cshtml`, `OTP.cshtml`, `ResetPassword.cshtml`.
- **Related Database Tables:** `eng_users`, `eng_company`.
- **Functional Requirements:** `AUTH-FR-001`, `AUTH-FR-002`, `AUTH-FR-003`, `AUTH-FR-004`.
- **Acceptance Criteria:** Invalid/inactive users are blocked; valid users reach `Home/Index`; OTP expires after 10 minutes.

```mermaid
flowchart TD
    A["Login/Index: Enter Username & Password"] --> B["LoginController.Index POST"]
    B --> C["Encrypt Password: Scon.Encrypt(PtStK)"]
    C --> D{"Match in eng_users?"}
    D -- "No" --> E["StatusFlag = 1: Invalid Credentials"]
    D -- "Yes, IsActive != 1" --> F["StatusFlag = 2: Account Inactive"]
    D -- "Yes, IsActive == 1" --> G["Set FormsAuth Cookie + AppSession"]
    G --> H["Redirect to Home/Index"]
    A --> I["ForgotPassword -> Generate OTP (10m)"]
    I --> J["Email OTP -> Verify OTP -> ResetPassword"]
```

---

## WF-002: Role-Based Navigation & Dashboard Loading

- **Workflow ID:** `WF-002`
- **Workflow Name:** Role-Based Navigation & Dashboard Loading
- **Business Objective:** Deliver tailored KPIs, calendars, and permitted menu items per user role.
- **Description:** `HomeController.Index()` renders the role-specific dashboard in `Views/Home/Index.cshtml` and `HomeController.LeftMenu()` loads permitted modules/screens from `eng_permission`.
- **Initiating User:** Authenticated user (`GroupID` in `1, 2, 3, 5, 10, 1023, 1030`).
- **Participating User Roles:** Admin (`5`), Employee (`10`), HR (`1030`), Manager (`2`), Director/CEO (`1023`), SuperAdmin (`1`), Supervisor (`3`).
- **Preconditions:** Valid authenticated session (`AppSession.GetCurrentUserId() > 0`).
- **Triggering Event:** Navigation to `Home/Index` or clicking any sidebar/quick-action link.
- **Detailed Process Steps:**
  1. `HomeController.Index()` populates `IndexViewModel` (counts, holidays, operations).
  2. `Views/Home/Index.cshtml` renders the matching `@if (GetCurrentUserGroup() == ...)` block.
  3. `Home/LeftMenu` checks `eng_offboarding` (`AssetClearance == true`) to compute `offboardingflag`, then calls `userService.GetModuleNames(userid, offboardingflag)`.
  4. `LeftMenu.cshtml` renders Lucide SVG icons and `nav-second-level` items.
  5. Clicking a menu link triggers jQuery `$.get(...)` to load the partial view into `#page-wrapper`.
  6. For HR (`1030`) and Director (`1023`), `HomeController.GetHrDashboardData` loads live analytics donuts via AJAX.
- **System Processing:** Server-side DB role/permission resolution via `AuthorizationService.GetCurrentContext()`, partial view rendering.
- **Database Operations:** `SELECT` on `eng_users`, `eng_permission`, `eng_module`, `eng_screens`, `eng_offboarding`, `eng_holiday`, plus dashboard SPs (`DB_Emp`, `DB_Operation`).
- **Business Rules:** `BR-004` (Server-side DB `GroupID` enforced), `BR-005` (`offboardingflag` unlocks Exit Feedback).
- **Input and Output:** *Inputs:* Session `UserID`/`GroupID`, optional dashboard filters. *Outputs:* Role dashboard HTML, `#leftMenu`, `#page-wrapper` partial HTML.
- **Approval Authority:** `eng_permission` configuration managed by Admin/HR.
- **Success Scenario:** User sees only their role dashboard and permitted sidebar modules.
- **Failure Scenarios:** Session expired -> `401` JSON (AJAX) or redirect to `Login/Index`; unauthorized role -> `403 Forbidden`.
- **Exception Handling:** AJAX error banners in HR/Director dashboards (`#stsHrErrorText`).
- **Postconditions:** Workspace ready for module operations.
- **Related Controllers and Actions:** `HomeController.Index`, `HomeController.LeftMenu`, `HomeController.GetHrDashboardData`.
- **Related Razor Views:** `Views/Shared/_Layout.cshtml`, `Views/Home/Index.cshtml`, `Views/Home/LeftMenu.cshtml`.
- **Related Database Tables:** `eng_users`, `eng_usergroup`, `eng_permission`, `eng_module`, `eng_screens`, `eng_offboarding`, `eng_holiday`.
- **Functional Requirements:** `NAV-FR-001`, `NAV-FR-002`, `NAV-FR-003`.
- **Acceptance Criteria:** Each of the 5 active roles sees its exact dashboard and permitted sidebar items.

```mermaid
flowchart TD
    A["HomeController.Index"] --> B["AuthorizationService.GetCurrentContext()"]
    B --> C{"Active User & Valid Session?"}
    C -- "No" --> D["Redirect Login/Index or 401"]
    C -- "Yes" --> E["Home/LeftMenu: Query eng_permission + offboardingflag"]
    E --> F{"GroupID Branch"}
    F -- "1 / 5" --> G["Admin Dashboard"]
    F -- "10" --> H["Employee Dashboard"]
    F -- "1030" --> I["HR Dashboard + GetHrDashboardData"]
    F -- "2" --> J["Manager Dashboard"]
    F -- "1023" --> K["Director Dashboard + GetHrDashboardData"]
    G & H & I & J & K --> L["Click Menu -> AJAX $.get into #page-wrapper"]
```

---

## WF-003: Employee Creation, Directory & Profile Self-Service

- **Workflow ID:** `WF-003`
- **Workflow Name:** Employee Creation, Directory & Profile Self-Service
- **Business Objective:** Maintain accurate employee master records and allow employees to self-manage personal/contact/emergency details and passwords.
- **Description:** Covers Admin/HR employee CRUD (`Employee/Index`, `EmployeeForm.cshtml`) and Employee self-service (`EditProfileIndex`, `ChangePassword`).
- **Initiating User:** Admin (`5`) / HR (`1030`) for Directory; Any authenticated user for Self-Service Profile.
- **Participating User Roles:** Admin (`5`), HR (`1030`), Employee (`10`), Manager (`2`), CEO (`1023`).
- **Preconditions:** Authenticated user; `SuperAdmin`/`Admin`/`HR` required for Create/Edit/Delete/Activate/Deactivate.
- **Triggering Event:** Admin/HR clicks "Add Employee" or table actions; User clicks "Profile" or "Change Password" in top-right header dropdown.
- **Detailed Process Steps:**
  1. `EmployeeController.Index` lists active/all employees with DataTables search & Copy/CSV/Excel/PDF/Print export.
  2. Admin/HR opens `Employee/Create` or `Employee/Edit(id)` (`EmployeeForm.cshtml`) and submits `EmployeeViewModel`.
  3. `EmployeeController` persists `eng_employee_profile` and `eng_address_master` via `employeeService`.
  4. For self-service, user opens `Employee/EditProfileIndex` -> updates Personal (`EditProfile`), Contact (`EditContactDetails`), Emergency (`EditProfileEmergencyDetails`), Photo (`ProfileImage`), or Password (`Supplier/ChangePassword`).
- **System Processing:** Model validation, file upload handling for profile images/documents, DataTables export synchronization.
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_employee_profile`, `eng_address_master`, `eng_users`.
- **Business Rules:** `BR-006` (Employee `IsActive` status controls directory/login eligibility), `BR-007` (`Report_Manager` links employee to Reporting Manager).
- **Input and Output:** *Inputs:* Employee profile, address, contact, emergency, photo, password fields. *Outputs:* Saved profile, updated directory, exported files.
- **Approval Authority:** Admin (`5`) / HR (`1030`) for master employee records; Self-service for own profile.
- **Success Scenario:** Employee created/updated and appears in directory; self-service updates reflect immediately.
- **Failure Scenarios:** Validation errors on required fields; unauthorized access to Admin actions (`403`).
- **Exception Handling:** Try/catch with `pr_LogException` and JSON/alert feedback.
- **Postconditions:** Employee record persisted with audit fields.
- **Related Controllers and Actions:** `EmployeeController.Index`, `Create`, `Edit`, `Details`, `EditProfileIndex`, `EditProfile`, `EditContactDetails`, `EditProfileEmergencyDetails`, `ProfileImage`; `SupplierController.ChangePassword`.
- **Related Razor Views:** `Employee/Index.cshtml`, `EmployeeForm.cshtml`, `Details.cshtml` (Legacy), `EditProfileIndex.cshtml`, `EditProfile.cshtml`, `EditContactDetails.cshtml` (Legacy), `EditProfileEmergencyDetails.cshtml`, `ProfileImage.cshtml`, `Supplier/ChangePassword.cshtml`.
- **Related Database Tables:** `eng_employee_profile`, `eng_address_master`, `eng_users`.
- **Functional Requirements:** `EMP-FR-001` through `EMP-FR-006`.
- **Acceptance Criteria:** Admin/HR can create/edit/export employees; users can update profile and password.

```mermaid
flowchart TD
    A["Employee Directory (Admin/HR)"] --> B["Create / Edit (EmployeeForm.cshtml)"]
    B --> C{"ModelState Valid?"}
    C -- "No" --> D["Show Validation Errors"]
    C -- "Yes" --> E["Save eng_employee_profile & eng_address_master"]
    F["Header Dropdown (Any User)"] --> G["EditProfileIndex / ChangePassword"]
    G --> H["Edit Personal / Contact / Emergency / Photo"]
    H --> I["POST Update eng_employee_profile / eng_users"]
```

---

## WF-004: Office Location, Shift & Attendance Rules

- **Workflow ID:** `WF-004`
- **Workflow Name:** Office Location, Shift & Attendance Rules
- **Business Objective:** Configure geofenced office/client locations, shift schedules, and attendance check-in validation policies.
- **Description:** Admin configures locations with Leaflet maps (`OfficeLocationController`), shifts (`ShiftController`), and global attendance policy + `ValidateCheckIn` (`AttendanceRulesController`).
- **Initiating User:** Admin (`5`) / SuperAdmin (`1`).
- **Participating User Roles:** Admin (`5`), SuperAdmin (`1`) *(Gap `GAP-001`: controllers use `[AccessDeniedAuthorize]` with `AllowedGroups = null`, so authentication and `IsActive == 1` ARE enforced, but any authenticated active user is not blocked by role at controller level)*.
- **Preconditions:** Authenticated session.
- **Triggering Event:** Admin opens `Setup -> Office Location`, `Shift Master`, or `Attendance Rules`.
- **Detailed Process Steps:**
  1. **Office Location:** Admin opens `OfficeLocation/Create` (default `AllowedRadius = 100`), selects `Office` or `Client`, enters address or imports WhatsApp/Google Maps URL (`ExtractLocation`), geocodes (`ForwardGeocode`/`ReverseGeocode`), sets radius (`10–5000m`), and saves (`IsDuplicate` check).
  2. **Shift Master:** Admin creates/edits shifts (`GenerateNextPolicyId()`, `ShiftRequired`, `GPSRequired`) via `ShiftController`.
  3. **Attendance Rules:** Admin loads `AttendanceRules/Index`, updates policy (`Save`), and system exposes `ValidateCheckIn(AttendanceCheckInRequest)` and `GetShifts()`.
- **Attendance Implementation Separation (Verified):**
  - **(A) Existing Web Configuration:** `OfficeLocationController`, `ShiftController`, and `AttendanceRulesController` (`Save`, `GetPolicy`).
  - **(B) Existing Server-Side Validation:** `AttendanceRulesController.ValidateCheckIn(AttendanceCheckInRequest)` evaluates shift & geofence rules.
  - **(C) Employee-Facing Web Attendance UI:** *Not Identified in Current Web Views* (no employee Check-In / Check-Out or Attendance History screen exists in `LeftMenu`).
  - **(D) Unavailable / Unverified in Repository:** External mobile check-in/check-out client and attendance persistence UI (`GAP-012`, `TBC`).
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_office_location`, `eng_shift_master`, `eng_attendance_rules`.
- **Business Rules:** `BR-008` (LocationType: `Office`/`Client`), `BR-009` (Geofence radius `10–5000m`, default `100m`), `BR-010` (`ShiftRequired` & `GPSRequired` flags).
- **Input and Output:** *Inputs:* LocationName, Type, Lat/Lng, AllowedRadius, AttendanceEnabled, Shift times, Policy rules. *Outputs:* Saved configuration, `AttendanceCheckInResult` JSON.
- **Approval Authority:** Admin (`5`).
- **Success Scenario:** Location, shift, and attendance rules saved and active for `ValidateCheckIn`.
- **Failure Scenarios:** Duplicate location name; invalid radius outside `10–5000m`; geocoding failure.
- **Exception Handling:** JSON `{ success: false, message }` with NLog error logging.
- **Postconditions:** Setup tables updated for attendance validation.
- **Related Controllers and Actions:** `OfficeLocationController.*`, `ShiftController.*`, `AttendanceRulesController.Index/GetPolicy/Save/ValidateCheckIn/GetShifts`.
- **Related Razor Views:** `OfficeLocation/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`; `Shift/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`; `AttendanceRules/Index.cshtml`.
- **Related Database Tables:** `eng_office_location`, `eng_shift_master`, `eng_attendance_rules`.
- **Functional Requirements:** `ATT-FR-001` through `ATT-FR-006`.
- **Acceptance Criteria:** Geofence map renders cleanly; radius `10–5000m` enforced; shifts and attendance policy persist.

```mermaid
flowchart TD
    A["Setup Menu (Admin)"] --> B["OfficeLocation: Create/Edit Modal"]
    B --> C["Leaflet Map / ExtractLocation / Geocode"]
    C --> D{"Duplicate Name or Radius <10 / >5000?"}
    D -- "Yes" --> E["Validation Error"]
    D -- "No" --> F["Save eng_office_location"]
    A --> G["ShiftController: Create/Edit eng_shift_master"]
    A --> H["AttendanceRulesController.Save -> eng_attendance_rules"]
    H --> I["ValidateCheckIn(request) Evaluates Shift & GPS"]
```

---

## WF-005: Monthly Timesheet Submission & Manager Approval

- **Workflow ID:** `WF-005`
- **Workflow Name:** Monthly Timesheet Submission & Manager Approval
- **Business Objective:** Capture monthly employee working hours per project and enforce manager/HR review before payroll.
- **Description:** Employees/Managers/HR enter daily hours in `IndexTENEW`, submit for approval, and Managers (`Report_Manager` scope), HR, or CEO approve or reject via `TimeIndex` using the STS Rejection Modal.
- **Initiating User:** Employee (`10`), Manager (`2`), HR (`1030`).
- **Participating User Roles:** Employee (`10`), Manager (`2`), HR (`1030`), Director/CEO (`1023`).
- **Preconditions:** Employee assigned to active projects; valid authenticated session.
- **Triggering Event:** User opens `TimeEntryNew` (`IndexTENEW`) or approver opens `SubTime` (`TimeIndex`).
- **Detailed Process Steps:**
  1. User selects month in `IndexTENEW`, enters daily hours, and clicks **Save Draft** or **Submit Final**.
  2. System validates integer hours and daily hour rules, saving to `eng_time_entry_master`, `eng_time_entry_grid`, and `eng_time_entry_submit`.
  3. Approver opens `TimeIndex` (`Pending`, `Approved`, `Rejected` tabs). `SupplierRepository.getAllTimeEntry(actualempid, groupid)` filters team records for `GroupID = 2` via `Report_Manager`.
  4. Approver views details (`TimeEntryDetails`), clicks **Approve** (`TimeEntryApproveConfirmed(id)`) or **Reject** -> enters mandatory remark in STS Rejection Modal -> `TimeEntryRejectConfirmed(id, remark)`.
  5. Rejected entries can be edited and resubmitted by the employee via `EditTimeEntry` / `EditTimeEntrySubmit`.
- **System Processing:** GroupID-scoped repository filtering, status transitions, mandatory remark validation.
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_time_entry_master`, `eng_time_entry_grid`, `eng_time_entry_submit`.
- **Business Rules:** `BR-011` (`GroupID 2` scoped by `Report_Manager`), `BR-012` (Integer & 4/8/12-hour checks), `BR-013` (Mandatory rejection remark).
- **Input and Output:** *Inputs:* Month, Project, Daily Hours, Rejection Remark. *Outputs:* Submitted/Approved/Rejected timesheet records.
- **Approval Authority:** Reporting Manager (`2`), HR (`1030`), Director/CEO (`1023`).
- **Success Scenario:** Timesheet submitted, approved by Manager, and moved to `Approved` tab.
- **Failure Scenarios:** Non-integer or invalid daily hours; empty rejection remark blocked in UI.
- **Exception Handling:** AJAX error alerts; `EditTimeEntry` allows correction after rejection.
- **Postconditions:** Approved timesheet locked; rejected timesheet editable.
- **Related Controllers and Actions:** `SupplierController.IndexTENEW`, `TimeIndex`, `TimeEntryDetails`, `EditTimeEntry`, `EditTimeEntrySubmit`, `TimeEntryEdit`, `TimeEntryApproveConfirmed`, `TimeEntryRejectConfirmed`.
- **Related Razor Views:** `Supplier/IndexTENEW.cshtml`, `TimeIndex.cshtml`, `TimeEntryDetails.cshtml`, `EditTimeEntry.cshtml`, `EditTimeEntrySubmit.cshtml`, `TimeEntryEdit.cshtml`.
- **Related Database Tables:** `eng_time_entry_master`, `eng_time_entry_grid`, `eng_time_entry_submit`, `eng_project_master`.
- **Functional Requirements:** `TIME-FR-001` through `TIME-FR-005`.
- **Acceptance Criteria:** Manager sees only direct reports' timesheets; rejection requires remarks; resubmission works.

```mermaid
flowchart TD
    A["IndexTENEW: Select Month & Enter Hours"] --> B{"Valid Integer Hours?"}
    B -- "No" --> C["Validation Alert"]
    B -- "Yes" --> D["Save Draft / Submit Final (eng_time_entry_submit)"]
    D --> E["TimeIndex: Pending Tab (Scoped by GroupID)"]
    E --> F{"Approver Decision"}
    F -- "Approve" --> G["TimeEntryApproveConfirmed -> Approved"]
    F -- "Reject" --> H["STS Reject Modal (Remark Required)"]
    H --> I["TimeEntryRejectConfirmed -> Rejected"]
    I --> J["Employee Edits via EditTimeEntry & Resubmits"]
```

---

## WF-006: Leave Application, Balance & Approval

- **Workflow ID:** `WF-006`
- **Workflow Name:** Leave Application, Balance & Approval
- **Business Objective:** Enable structured leave requests across leave categories with balance visibility and manager/HR approval.
- **Description:** Users apply for Annual, Medical, Maternity, or Flexi leave (`LeaveMasIndex` / `LeaveMasCreate`), and Managers/HR/CEO approve or reject with remarks; HR/CEO view Leave Reports.
- **Initiating User:** Employee (`10`), Manager (`2`), HR (`1030`), CEO (`1023`).
- **Participating User Roles:** Employee (`10`), Manager (`2`), HR (`1030`), Director/CEO (`1023`).
- **Preconditions:** Leave types configured in `eng_leave_settings`.
- **Triggering Event:** User opens `LeaveMas` (`LeaveMasIndex`) or clicks "Apply Leave" on dashboard.
- **Detailed Process Steps:**
  1. User opens `LeaveMasIndex` and clicks a leave category (`Annual`, `Medical`, `Maternity`, `Flexi`, `Calendar`) or `LeaveMasCreate`.
  2. User selects Leave Type, From/To dates, and Reason; for Maternity Leave, confirms the 84-day continuous leave rule.
  3. System saves request to `eng_leave_master` in Pending status.
  4. Approver (Manager/HR/CEO) reviews in `LeaveMasIndex`, clicks **Approve** (`LeaveApproveConfirmed(id)`) or **Reject** -> STS Reject Modal -> `LeaveRejectConfirmed(id, remark)`.
  5. HR/CEO generate filtered reports via `LeaveReportIndex` and `LeaveReportIndividual`.
- **System Processing:** Leave day calculation, category filtering, role-scoped approval list, rejection remark capture.
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_leave_master`, `eng_leave_settings`, `eng_holiday`.
- **Business Rules:** `BR-013` (Mandatory rejection remark), `BR-014` (Maternity Leave 84-day continuous confirmation), `BR-015` (Leave eligibility & balance from `eng_leave_settings`).
- **Input and Output:** *Inputs:* LeaveId, FromDate, ToDate, Reason, Rejection Remark. *Outputs:* Leave status (`Pending`/`Approved`/`Rejected`), Leave Reports.
- **Approval Authority:** Reporting Manager (`2`), HR (`1030`), Director/CEO (`1023`).
- **Success Scenario:** Leave applied, approved, and reflected in Leave Balance and Leave Report.
- **Failure Scenarios:** Missing dates/reason; Maternity confirmation cancelled; empty rejection remark.
- **Exception Handling:** Validation messages and STS alert dialogs.
- **Postconditions:** Leave status persisted; balance updated.
- **Related Controllers and Actions:** `SupplierController.LeaveMasIndex`, `LeaveMasCreate`, `LeaveApplyDetails`, `LeaveApplyEdit`, `LeaveApproveConfirmed`, `LeaveRejectConfirmed`, `LeaveReportIndex`, `LeaveReportIndividual`.
- **Related Razor Views:** `Supplier/LeaveMasIndex.cshtml`, `LeaveMasCreate.cshtml`, `LeaveApplyDetails.cshtml`, `LeaveApplyEdit.cshtml`, `AnnualLeaveIndex.cshtml`, `MedicalLeaveIndex.cshtml`, `MaternityLeaveIndex.cshtml`, `FlexiLeaveIndex.cshtml`, `CalendarLeaveIndex.cshtml`, `LeaveReportIndex.cshtml`, `LeaveReportIndividual.cshtml`.
- **Related Database Tables:** `eng_leave_master`, `eng_leave_settings`, `eng_holiday`.
- **Functional Requirements:** `LEAVE-FR-001` through `LEAVE-FR-005`.
- **Acceptance Criteria:** All 4 leave categories load; Maternity prompt enforces 84-day rule; approvals/rejections update status.

```mermaid
flowchart TD
    A["LeaveMasIndex: Select Category / Apply Leave"] --> B{"Maternity Leave?"}
    B -- "Yes" --> C["Confirm 84 Days Continuous Rule"]
    B -- "No" --> D["Submit LeaveMasCreate -> eng_leave_master (Pending)"]
    C -- "Confirmed" --> D
    D --> E["Approver Reviews in LeaveMasIndex"]
    E --> F{"Decision"}
    F -- "Approve" --> G["LeaveApproveConfirmed -> Approved"]
    F -- "Reject" --> H["STS Reject Modal -> LeaveRejectConfirmed -> Rejected"]
    G & H --> I["Reflected in LeaveReportIndex / LeaveReportIndividual"]
```

---

## WF-007: Payroll, Salary Administration & Payslips

- **Workflow ID:** `WF-007`
- **Workflow Name:** Payroll, Salary Administration & Payslips
- **Business Objective:** Maintain employee salary structures and generate, download, and email monthly PDF payslips.
- **Description:** HR (`1030`) configures employee salary records (`EmployeeSalaryIndex`) and manages monthly payslips (`PayslipReport`, `DownloadPdf`, `SendMailPayroll`), while Employees (`10`) and Managers (`2`) access personal payslips (`PayslipReportEMP`).
- **Initiating User:** HR (`1030`) for Salary & Payroll Report; Employee (`10`), Manager (`2`), HR (`1030`) for My Payslips.
- **Participating User Roles:** HR (`1030`), Employee (`10`), Manager (`2`).
- **Preconditions:** Active employee in `eng_employee_profile`; payroll record in `eng_payroll`.
- **Triggering Event:** HR opens `EmployeeSalary` or `PayslipReport`; Employee/Manager opens `PayslipReportEMP`.
- **Detailed Process Steps:**
  1. HR opens `EmployeeSalaryIndex` and creates/edits/views salary structures (`EmployeeSalaryCreate`, `EmployeeSalaryEdit`, `EmployeeSalaryDetails`).
  2. HR opens `PayslipReport`, views individual `Payslip(id)`, downloads PDF (`DownloadPdf(id)` via Rotativa `PayslipPDF.cshtml`), or emails payslip (`SendMailPayroll(id)`).
  3. Employee/Manager opens `PayslipReportEMP`, selects Year & Month, and clicks Generate (`GeneratePayslipEmp(yearMonth)`) to view/download personal PDF payslip.
- **System Processing:** Salary persistence in `eng_payroll`, Rotativa HTML-to-PDF conversion, MailKit/SMTP email dispatch.
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_payroll`, `eng_employee_profile`, `eng_currency`.
- **Business Rules:** `BR-016` (Personal payslip access scoped to authenticated user's `EmpID`), `BR-017` (Salary calculation formulas — `TBC`).
- **Input and Output:** *Inputs:* Salary components, CurrencyType, YearMonth, PayrollID. *Outputs:* Saved salary record, PDF payslip, email confirmation.
- **Approval Authority:** HR (`1030`).
- **Success Scenario:** HR saves salary, generates PDF payslip, and emails employee; employee downloads own payslip.
- **Failure Scenarios:** Missing Year/Month selection; missing payroll record for selected month; email SMTP failure.
- **Exception Handling:** Validation alerts and exception logging (`pr_LogException`).
- **Postconditions:** Payroll record stored and PDF generated on demand.
- **Related Controllers and Actions:** `SupplierController.EmployeeSalaryIndex/Create/Edit/Details`, `PayslipReport`, `Payslip`, `DownloadPdf`, `SendMailPayroll`, `PayslipReportEMP`, `GeneratePayslipEmp`.
- **Related Razor Views:** `Supplier/EmployeeSalaryIndex.cshtml`, `EmployeeSalaryCreate.cshtml`, `EmployeeSalaryEdit.cshtml` (Legacy panel), `EmployeeSalaryDetails.cshtml`, `PayslipReport.cshtml`, `Payslip.cshtml`, `PayslipPDF.cshtml`, `PayslipReportEMP.cshtml`.
- **Related Database Tables:** `eng_payroll`, `eng_employee_profile`, `eng_currency`.
- **Functional Requirements:** `PAY-FR-001` through `PAY-FR-004`.
- **Acceptance Criteria:** HR can CRUD salary and download/email PDF; Employees/Managers can only access own payslips.

```mermaid
flowchart TD
    A["HR: EmployeeSalaryIndex"] --> B["Create / Edit / Details -> eng_payroll"]
    B --> C["HR: PayslipReport"]
    C --> D["Payslip(id) / DownloadPdf(id) via Rotativa"]
    C --> E["SendMailPayroll(id) via Email"]
    F["Employee / Manager: PayslipReportEMP"] --> G["Select Year & Month -> GeneratePayslipEmp"]
    G --> H["View / Download Personal Payslip PDF"]
```

---

## WF-008: Claim & Expense Management

- **Workflow ID:** `WF-008`
- **Workflow Name:** Claim & Expense Management
- **Business Objective:** Allow employees to submit expense claims and enable HR/CEO to review, approve/reject, and report on claims.
- **Description:** Users submit claims (`ExpenseIndex` / `CreateExpense`), approvers run `ExpenseApprove` / `ExpenseReject`, and `ExpenseReportIndex` provides filtered claim reporting.
- **Initiating User:** Employee (`10`), HR (`1030`), CEO (`1023`).
- **Participating User Roles:** Employee (`10`), HR (`1030`), Director/CEO (`1023`).
- **Preconditions:** Authenticated user in Group `10`, `1030`, or `1023`.
- **Triggering Event:** User clicks `Claim` or `Claim Report` in sidebar/dashboard.
- **Detailed Process Steps:**
  1. User opens `ExpenseIndex` and clicks Add (`CreateExpense`).
  2. User enters claim details/amount and submits; record saved to `eng_expense`.
  3. HR/CEO reviews in `ExpenseIndex`, views `ExpenseDetails`, and clicks Approve (`ExpenseApprove`) or Reject (`ExpenseReject` with remark).
  4. Users run filtered `ExpenseReportIndex` with DataTables export.
- **System Processing:** Anti-forgery protected AJAX POSTs (`confirmDialogYesorNo`), status updates on `eng_expense`.
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_expense`.
- **Business Rules:** `BR-018` (Claim approval confirmation & rejection remark).
- **Input and Output:** *Inputs:* Claim fields, ExpenseID, Rejection remark. *Outputs:* Saved/Approved/Rejected claim, Claim Report.
- **Approval Authority:** HR (`1030`), Director/CEO (`1023`).
- **Success Scenario:** Claim submitted, approved, and reflected in Claim Report.
- **Failure Scenarios:** Missing required claim fields; failed AJAX report post.
- **Exception Handling:** `confirmDialogYesorNo` and `alertDialog` feedback.
- **Postconditions:** Expense status persisted in `eng_expense`.
- **Related Controllers and Actions:** `SupplierController.ExpenseIndex`, `CreateExpense`, `EditExpense`, `ExpenseDetails`, `ExpenseApprove`, `ExpenseReject`, `ExpenseReportIndex`.
- **Related Razor Views:** `Supplier/ExpenseIndex.cshtml`, `CreateExpense.cshtml`, `EditExpense.cshtml`, `ExpenseDetails.cshtml`, `ExpenseReportIndex.cshtml`.
- **Related Database Tables:** `eng_expense`.
- **Functional Requirements:** `CLM-FR-001` through `CLM-FR-003`.
- **Acceptance Criteria:** Claims can be submitted, viewed, approved/rejected, and exported.

```mermaid
flowchart TD
    A["ExpenseIndex: CreateExpense"] --> B["Save to eng_expense (Pending)"]
    B --> C{"HR / CEO Action"}
    C -- "Approve" --> D["confirmDialogYesorNo -> ExpenseApprove"]
    C -- "Reject" --> E["Remark -> ExpenseReject"]
    D & E --> F["ExpenseReportIndex + Export"]
```

---

## WF-009: Asset Inventory & History

- **Workflow ID:** `WF-009`
- **Workflow Name:** Asset Inventory & History
- **Business Objective:** Track company assets, assignments to employees, stock availability by country/type, and full assignment history.
- **Description:** HR (`1030`) and CEO (`1023`) manage assets (`AssetInventoryIndex`), generate filtered reports (`AssetInventoryReportIndex`), and audit history (`AssetHistoryIndex`).
- **Initiating User:** HR (`1030`), Director/CEO (`1023`).
- **Participating User Roles:** HR (`1030`), Director/CEO (`1023`).
- **Preconditions:** Authenticated HR or CEO session.
- **Triggering Event:** User opens `Asset Inventory`, `Asset Inventory Report`, or `Asset History`.
- **Detailed Process Steps:**
  1. User opens `AssetInventoryIndex`, searches/filters by status, and opens `AssetCreate`, `AssetEdit`, or `AssetDetails`.
  2. Assigning/updating an asset updates `eng_asset` and appends an audit entry to `eng_assethistory`.
  3. User opens `AssetInventoryReportIndex`, selects Asset Type (Laptop, Mobile, Printer, etc.), Country, and `In-Stock Only` checkbox, and exports via Copy/CSV/Excel/PDF/Print.
  4. User opens `AssetHistoryIndex` to inspect assignment/return history and export.
- **System Processing:** Combined multi-filter report binding, DataTables export buttons, history logging.
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_asset`, `eng_assethistory`.
- **Business Rules:** `BR-019` (In-Stock Only filters unassigned/available stock; combined filters apply via AND logic).
- **Input and Output:** *Inputs:* Asset details, Employee assignment, Type/Country/In-Stock filters. *Outputs:* Asset records, filtered reports, history log, exports.
- **Approval Authority:** HR (`1030`), Director/CEO (`1023`).
- **Success Scenario:** Asset created/assigned, history recorded, and report filters/exports work accurately.
- **Failure Scenarios:** Missing required asset fields; empty filter results.
- **Exception Handling:** Validation alerts and DataTables empty-state handling.
- **Postconditions:** `eng_asset` and `eng_assethistory` synchronized.
- **Related Controllers and Actions:** `SupplierController.AssetInventoryIndex`, `AssetCreate`, `AssetEdit`, `AssetDetails`, `AssetInventoryReportIndex`, `AssetHistoryIndex`.
- **Related Razor Views:** `Supplier/AssetInventoryIndex.cshtml`, `AssetCreate.cshtml`, `AssetEdit.cshtml`, `AssetDetails.cshtml`, `AssetInventoryReportIndex.cshtml`, `AssetHistoryIndex.cshtml`.
- **Related Database Tables:** `eng_asset`, `eng_assethistory`, `eng_employee_profile`.
- **Functional Requirements:** `AST-FR-001` through `AST-FR-004`.
- **Acceptance Criteria:** Asset CRUD, combined report filters, export dropdowns, and history tracking all function.

```mermaid
flowchart TD
    A["AssetInventoryIndex"] --> B["AssetCreate / AssetEdit / AssetDetails"]
    B --> C["Update eng_asset + Log eng_assethistory"]
    A --> D["AssetInventoryReportIndex: Type + Country + In-Stock Only"]
    D --> E["Generate Filtered Report & Export (Copy/CSV/Excel/PDF)"]
    A --> F["AssetHistoryIndex -> Audit Trail & Export"]
```

---

## WF-010: Employee Offboarding, Exit Feedback & Letters

- **Workflow ID:** `WF-010`
- **Workflow Name:** Employee Offboarding, Exit Feedback & Letters
- **Business Objective:** Manage employee exit clearances, handover documents, account deactivation, exit feedback, and Experience/Relieving Letter issuance.
- **Description:** HR (`1030`) manages offboarding records (`OffboardingIndex`), approves/deactivates or rejects offboarding, collects Exit Feedback (`ExitFeedbackIndex`), and generates/emails PDF Experience and Relieving Letters (`ExperienceLetterController`, `RelievingLetterController`).
- **Initiating User:** HR (`1030`) (and cleared exiting employee for Exit Feedback).
- **Participating User Roles:** HR (`1030`), Exiting Employee (for Exit Feedback when `AssetClearance == true`), Admin/SuperAdmin (controller-level on Letters).
- **Preconditions:** Active employee in `eng_employee_profile`.
- **Triggering Event:** HR opens `OffboardingProcess`, `ExperienceLetter`, or `RelievingLetter`.
- **Detailed Process Steps:**
  1. HR creates/edits offboarding (`OffboardingCreate`, `OffboardingEdit`), uploads handover document (`DownloadOffboarding`), and views details (`OffboardingDetails` popup).
  2. HR approves/deactivates (`DeactivateConfirmed`) or rejects (`RejectOffboarding`).
  3. When `AssetClearance == true`, `LeftMenu` sets `offboardingflag = 1`, enabling Exit Feedback (`ExitFeedbackIndex` / `ExitFeedbackCreate`).
  4. HR opens `ExperienceLetter/Index` or `RelievingLetter/Index`, selects employee and dates, previews letter (`PreviewExperience` / `PreviewRelieving`), downloads PDF via Rotativa (`DownloadExperiencePDF` / `DownloadRelievingPDF`), or emails via MailKit (`SendExperienceEmail` / `SendRelievingEmail`).
- **System Processing:** Handover file upload/download, `offboardingflag` menu unlock, Rotativa PDF rendering, MailKit email dispatch.
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_offboarding`, `eng_exitfeedback`, `eng_employee_profile`.
- **Business Rules:** `BR-005` (`AssetClearance == true` sets `offboardingflag = 1`), `BR-020` (Letter controllers enforce `[AccessDeniedAuthorize(SuperAdmin, Admin, HR)]`).
- **Input and Output:** *Inputs:* Offboarding dates, handover file, clearance flags, feedback, letter dates. *Outputs:* Offboarding status, PDF letters, sent emails.
- **Approval Authority:** HR (`1030`).
- **Success Scenario:** Employee offboarded cleanly, feedback recorded, Experience & Relieving PDFs downloaded/emailed.
- **Failure Scenarios:** Invalid date format (`TryParseExperienceDate` / `TryParseRelievingDate`); SMTP failure.
- **Exception Handling:** Validation messages and `alertDialog` feedback.
- **Postconditions:** Offboarding closed and letters issued.
- **Related Controllers and Actions:** `SupplierController.OffboardingIndex/Create/Edit/Details/DownloadOffboarding/DeactivateConfirmed/RejectOffboarding/ExitFeedbackIndex/ExitFeedbackCreate`; `ExperienceLetterController.*`; `RelievingLetterController.*`.
- **Related Razor Views:** `Supplier/Offboarding*.cshtml`, `ExitFeedback*.cshtml`, `Experience/*.cshtml`, `Relieving/*.cshtml`.
- **Related Database Tables:** `eng_offboarding`, `eng_exitfeedback`, `eng_employee_profile`.
- **Functional Requirements:** `OFF-FR-001` through `OFF-FR-005`.
- **Acceptance Criteria:** Offboarding CRUD, handover download, Exit Feedback, and PDF/email letter generation work end-to-end.

```mermaid
flowchart TD
    A["HR: OffboardingIndex"] --> B["OffboardingCreate / Edit + Handover Doc"]
    B --> C{"HR Decision"}
    C -- "Approve/Deactivate" --> D["DeactivateConfirmed -> Employee Deactivated"]
    C -- "Reject" --> E["RejectOffboarding"]
    D --> F{"AssetClearance == true?"}
    F -- "Yes" --> G["LeftMenu offboardingflag=1 -> ExitFeedbackCreate"]
    A --> H["ExperienceLetter / RelievingLetter"]
    H --> I["Preview -> Download PDF (Rotativa) / Send Email (MailKit)"]
```

---

## WF-011: Holiday Administration

- **Workflow ID:** `WF-011`
- **Workflow Name:** Holiday Administration
- **Business Objective:** Maintain the organization's official holiday calendar so all role dashboards and leave/timesheet workflows reflect company holidays.
- **Description:** Admin (`5`) and HR (`1030`) create, edit, view, and delete holiday records (`eng_holiday`) via `SupplierController`.
- **Initiating User:** Admin (`5`), HR (`1030`).
- **Participating User Roles:** Admin (`5`), HR (`1030`).
- **Preconditions:** Authenticated Admin or HR session with ERP Master (`ModuleID = 2`) access.
- **Triggering Event:** User opens `Holiday Settings` (`SCREEN_ID = 33`).
- **Detailed Process Steps:**
  1. User opens `Supplier/HolidayIndex` to view configured holidays.
  2. User clicks Add (`HolidayCreate`) or Edit (`HolidayEdit`), enters Holiday Date and Description, and submits.
  3. System saves to `eng_holiday` via `supplierService`.
  4. User can view details (`HolidayDetails`) or delete (`HolidayDeleteConfirmed`).
- **System Processing:** Date validation, CRUD persistence, and automatic serialization into `Model.eng_holiday` on `Home/Index`.
- **Database Operations:** `INSERT`/`UPDATE`/`DELETE`/`SELECT` on `eng_holiday`.
- **Business Rules:** `BR-021` (Active holidays automatically render on all 5 role dashboard calendars).
- **Input and Output:** *Inputs:* Holiday Date, Description. *Outputs:* Saved holiday record, updated dashboard calendars.
- **Approval Authority:** Admin (`5`) / HR (`1030`).
- **Success Scenario:** Holiday saved and highlighted on all role dashboard calendars.
- **Failure Scenarios:** Invalid date or missing description.
- **Exception Handling:** ModelState validation and `alertDialog` error feedback.
- **Postconditions:** `eng_holiday` updated.
- **Related Controllers and Actions:** `SupplierController.HolidayIndex`, `HolidayCreate`, `HolidayEdit`, `HolidayDetails`, `HolidayDelete`, `HolidayDeleteConfirmed`.
- **Related Razor Views:** `Supplier/HolidayIndex.cshtml`, `HolidayCreate.cshtml`, `HolidayEdit.cshtml`, `HolidayDetails.cshtml`.
- **Related Database Tables:** `eng_holiday`.
- **Functional Requirements:** `ADM-FR-001`.
- **Acceptance Criteria:** Holidays can be created, edited, deleted, and appear on dashboard calendars.

```mermaid
flowchart TD
    A["HolidayIndex (Admin/HR)"] --> B["HolidayCreate / HolidayEdit"]
    B --> C{"Valid Date & Desc?"}
    C -- "No" --> D["Validation Error"]
    C -- "Yes" --> E["Save eng_holiday -> Refresh Dashboard Calendars"]
```

---

## WF-012: Client Management

- **Workflow ID:** `WF-012`
- **Workflow Name:** Client Management
- **Business Objective:** Maintain active client master records, contacts, and client reports for project allocation.
- **Description:** Admin (`5`) and HR (`1030`) manage client master records (`eng_client_master`), contacts (`eng_client_contact`), and exports via `ClientController`.
- **Initiating User:** Admin (`5`), HR (`1030`).
- **Participating User Roles:** Admin (`5`), HR (`1030`).
- **Preconditions:** Authenticated Admin/HR session (`ERP Master` / `ERP Reports`).
- **Triggering Event:** User opens `Client` (`SCREEN_ID = 2`) or `Client Report` (`SCREEN_ID = 4`).
- **Detailed Process Steps:**
  1. User opens `Client/Index` listing active clients (`IsActive == 1`).
  2. User creates (`Client/Create`), edits (`Client/Edit`), or views (`Client/Details`) client records and addresses.
  3. Admin runs filtered `Client/ReportIndex` and exports via DataTables (Copy/CSV/Excel/PDF/Print).
- **System Processing:** Client & address persistence via `ClientServices` / `ClientRepository`, DataTables export.
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_client_master`, `eng_client_contact`, `eng_address_master`.
- **Business Rules:** `BR-022` (Only active clients `IsActive == 1` appear in active client directory).
- **Input and Output:** *Inputs:* Client name, industry, functionality, address, contacts. *Outputs:* Saved client record, Client Report export.
- **Approval Authority:** Admin (`5`) / HR (`1030`).
- **Success Scenario:** Client created/updated and available for project mapping.
- **Failure Scenarios:** Missing required client fields; failed report AJAX post.
- **Exception Handling:** Validation summary and `alertDialog` feedback.
- **Postconditions:** Client master persisted.
- **Related Controllers and Actions:** `ClientController.Index`, `Create`, `Edit`, `Details`, `ReportIndex`.
- **Related Razor Views:** `Client/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `ReportIndex.cshtml`.
- **Related Database Tables:** `eng_client_master`, `eng_client_contact`, `eng_address_master`.
- **Functional Requirements:** `ADM-FR-002`.
- **Acceptance Criteria:** Client CRUD and Client Report export work without errors.

```mermaid
flowchart TD
    A["Client/Index (Admin/HR)"] --> B["Create / Edit / Details"]
    B --> C["Save eng_client_master & eng_address_master"]
    A --> D["Client/ReportIndex -> Filter & Export"]
```

---

## WF-013: Project & Employee Project Mapping

- **Workflow ID:** `WF-013`
- **Workflow Name:** Project & Employee Project Mapping
- **Business Objective:** Configure active projects and map employees to projects so timesheets can be recorded accurately.
- **Description:** Admin (`5`) and HR (`1030`) manage projects (`ProjectIndex`) and assign employees to projects (`ProjectMapping` / `eng_project_permission`), plus run Project Reports (`ProjectNewReportIndex`).
- **Initiating User:** Admin (`5`), HR (`1030`).
- **Participating User Roles:** Admin (`5`), HR (`1030`).
- **Preconditions:** Active clients and employees exist.
- **Triggering Event:** User opens `Project` (`SCREEN_ID = 32`), `Project Mapping` (`SCREEN_ID = 34`), or `Project Report` (`SCREEN_ID = 41`).
- **Detailed Process Steps:**
  1. User opens `Supplier/ProjectIndex` and creates/edits/views projects (`ProjectCreate`, `ProjectEdit`, `ProjectDetails`).
  2. User opens `Project Mapping` (`IndexMenu`) to assign employees to projects in `eng_project_permission`.
  3. Admin runs filtered `ProjectNewReportIndex` with DataTables export.
- **System Processing:** Project CRUD and employee-project permission mapping via `supplierService`.
- **Database Operations:** `INSERT`/`UPDATE`/`DELETE`/`SELECT` on `eng_project_master`, `eng_project_permission`.
- **Business Rules:** `BR-023` (Projects link to `eng_client_master` and `eng_project_permission` governs employee project access).
- **Input and Output:** *Inputs:* Project name, client, status, mapped EmployeeIDs. *Outputs:* Saved project, employee mapping, Project Report.
- **Approval Authority:** Admin (`5`) / HR (`1030`).
- **Success Scenario:** Project created, employees mapped, and available in timesheet entry.
- **Failure Scenarios:** Missing project name/client; duplicate mapping.
- **Exception Handling:** Validation messages and error logging.
- **Postconditions:** `eng_project_master` and `eng_project_permission` updated.
- **Related Controllers and Actions:** `SupplierController.ProjectIndex`, `ProjectCreate`, `ProjectEdit`, `ProjectDetails`, `ProjectDeleteConfirmed`, `ProjectNewReportIndex`.
- **Related Razor Views:** `Supplier/ProjectIndex.cshtml`, `ProjectCreate.cshtml`, `ProjectEdit.cshtml`, `ProjectDetails.cshtml`, `ProjectNewReportIndex.cshtml`.
- **Related Database Tables:** `eng_project_master`, `eng_project_permission`.
- **Functional Requirements:** `ADM-FR-003`.
- **Acceptance Criteria:** Projects and employee mappings persist and drive timesheet project dropdowns.

```mermaid
flowchart TD
    A["ProjectIndex (Admin/HR)"] --> B["ProjectCreate / Edit -> eng_project_master"]
    B --> C["Project Mapping -> eng_project_permission"]
    A --> D["ProjectNewReportIndex -> Filter & Export"]
```

---

## WF-014: User Group & Menu Permission Configuration

- **Workflow ID:** `WF-014`
- **Workflow Name:** User Group & Menu Permission Configuration
- **Business Objective:** Define role groups and configure module-level access permissions controlling sidebar visibility.
- **Description:** Admin (`5`) and HR (`1030`) manage user groups (`GroupIndex`) and assign `eng_module` permissions (`eng_permission`) via `IndexMenu` / `User/CreateMenu`.
- **Initiating User:** Admin (`5`), HR (`1030`).
- **Participating User Roles:** Admin (`5`), HR (`1030`).
- **Preconditions:** Authenticated Admin/HR session.
- **Triggering Event:** User opens `User Group` (`SCREEN_ID = 31`).
- **Detailed Process Steps:**
  1. User opens `Supplier/GroupIndex` to list active groups (`IsActive == 1`).
  2. User creates (`GroupCreate`) or edits (`GroupEdit`) group names with duplicate-name validation.
  3. User opens menu permissions (`IndexMenu`), selects a `GroupID`, checks permitted modules, and posts to `User/CreateMenu`.
  4. System updates `eng_permission` (`Access = 1/0`), immediately affecting `Home/LeftMenu`.
- **System Processing:** Duplicate group name check, `eng_permission` bulk update, dynamic `LeftMenu` refresh.
- **Database Operations:** `INSERT`/`UPDATE`/`SELECT` on `eng_usergroup`, `eng_permission`, `eng_module`.
- **Business Rules:** `BR-004` (`eng_permission.Access = 1` controls `LeftMenu` visibility; `AuthorizationService` validates server-side).
- **Input and Output:** *Inputs:* GroupName, GroupID, ModuleID list. *Outputs:* Saved user group, updated `eng_permission` rows.
- **Approval Authority:** Admin (`5`) / HR (`1030`).
- **Success Scenario:** Group created and module permissions saved; sidebar reflects changes.
- **Failure Scenarios:** Duplicate group name; `groupid == 0` selection.
- **Exception Handling:** Validation alerts and `ShowGroupMenu` refresh.
- **Postconditions:** `eng_usergroup` and `eng_permission` updated.
- **Related Controllers and Actions:** `SupplierController.GroupIndex/Create/Edit/Details/DeleteConfirmed`, `UserController.CreateMenu`.
- **Related Razor Views:** `Supplier/GroupIndex.cshtml`, `GroupCreate.cshtml`, `GroupEdit.cshtml`, `GroupDetails.cshtml`, `Supplier/IndexMenu.cshtml`.
- **Related Database Tables:** `eng_usergroup`, `eng_permission`, `eng_module`, `eng_screens`.
- **Functional Requirements:** `ADM-FR-004`.
- **Acceptance Criteria:** Groups CRUD and module permission assignment persist and update `LeftMenu`.

```mermaid
flowchart TD
    A["GroupIndex (Admin/HR)"] --> B["GroupCreate / GroupEdit (Duplicate Check)"]
    B --> C["Save eng_usergroup"]
    A --> D["IndexMenu: Select GroupID & Modules"]
    D --> E["POST User/CreateMenu -> Update eng_permission"]
```

---

## WF-015: Leave Settings Configuration

- **Workflow ID:** `WF-015`
- **Workflow Name:** Leave Settings Configuration
- **Business Objective:** Configure organization leave types and annual leave entitlements used in leave applications and balance tracking.
- **Description:** Admin (`5`) and HR (`1030`) create, edit, view, and delete leave types in `eng_leave_settings` via `SupplierController`.
- **Initiating User:** Admin (`5`), HR (`1030`).
- **Participating User Roles:** Admin (`5`), HR (`1030`).
- **Preconditions:** Authenticated Admin/HR session.
- **Triggering Event:** User opens `Leave Settings` (`SCREEN_ID = 30`).
- **Detailed Process Steps:**
  1. User opens `Supplier/LevIndex` listing active leave settings (`IsActive == 1`).
  2. User clicks Add (`LevCreate`) or Edit (`LevEdit`), enters Leave Name and entitlement days, and submits.
  3. System checks for duplicate leave names (`getAllLeaveSettings()`) and saves to `eng_leave_settings`.
  4. User can view details (`LevDetails`) or delete (`LevDeleteConfirmed`).
- **System Processing:** Duplicate leave name validation, entitlement persistence via `supplierService`.
- **Database Operations:** `INSERT`/`UPDATE`/`DELETE`/`SELECT` on `eng_leave_settings`.
- **Business Rules:** `BR-015` (`eng_leave_settings` defines eligible leave types and entitlements; duplicate leave names rejected).
- **Input and Output:** *Inputs:* LeaveName, Entitlement days. *Outputs:* Saved leave setting available in `LeaveMasCreate`.
- **Approval Authority:** Admin (`5`) / HR (`1030`).
- **Success Scenario:** Leave type created/updated and selectable in Leave Application.
- **Failure Scenarios:** Duplicate leave name; invalid numeric days.
- **Exception Handling:** Validation messages in modal form.
- **Postconditions:** `eng_leave_settings` updated.
- **Related Controllers and Actions:** `SupplierController.LevIndex`, `LevCreate`, `LevEdit`, `LevDetails`, `LevDelete`, `LevDeleteConfirmed`.
- **Related Razor Views:** `Supplier/LevIndex.cshtml`, `LevCreate.cshtml`, `LevEdit.cshtml`, `LevDetails.cshtml`.
- **Related Database Tables:** `eng_leave_settings`.
- **Functional Requirements:** `ADM-FR-005`.
- **Acceptance Criteria:** Leave types CRUD works and updates `LeaveMasCreate` options.

```mermaid
flowchart TD
    A["LevIndex (Admin/HR)"] --> B["LevCreate / LevEdit"]
    B --> C{"Duplicate Leave Name?"}
    C -- "Yes" --> D["Validation Error"]
    C -- "No" --> E["Save eng_leave_settings"]
```

---

## WF-016: Employee Document & Activation Status Management

- **Workflow ID:** `WF-016`
- **Workflow Name:** Employee Document & Activation Status Management
- **Business Objective:** Manage employee uploaded documents (offer letters, IDs) and control employee active/inactive lifecycle status.
- **Description:** Admin (`5`) and HR (`1030`) view/download/delete employee documents (`documentIndex`, `DownloadDoc`, `EmployeeDocDeleteConfirmed`) and activate/deactivate/delete employee accounts (`ActivateConfirmed`, `DeactivateConfirmed`, `DeleteConfirmed`).
- **Initiating User:** Admin (`5`), HR (`1030`).
- **Participating User Roles:** Admin (`5`), HR (`1030`), SuperAdmin (`1`).
- **Preconditions:** Employee record exists in `eng_employee_profile`.
- **Triggering Event:** Admin/HR clicks Document, Activate, Deactivate, or Delete action icons in `Employee/Index`.
- **Detailed Process Steps:**
  1. **Documents:** User opens `Employee/documentIndex(id)`, downloads files (`DownloadDoc`, `DownloadOffer`), or deletes a document (`EmployeeDocDelete` -> `EmployeeDocDeleteConfirmed`).
  2. **Status:** User clicks Activate (`ActivateConfirmed`), Deactivate (`DeactivateConfirmed`), or Delete (`DeleteConfirmed`) with confirmation modal.
  3. System updates `IsActive` in `eng_employee_profile` (and linked user status).
- **System Processing:** File stream download, confirmation dialog, `IsActive` flag update *(Gap `GAP-002`: `EmployeeDocDeleteConfirmed` POST lacks `[AccessDeniedAuthorize]` role attribute)*.
- **Database Operations:** `SELECT`/`UPDATE`/`DELETE` on `eng_employee_profile`, `eng_users`.
- **Business Rules:** `BR-006` (Employee `IsActive` status controls directory visibility and login eligibility).
- **Input and Output:** *Inputs:* Employee ID, Document ID. *Outputs:* Downloaded file stream, updated `IsActive` status.
- **Approval Authority:** Admin (`5`), HR (`1030`).
- **Success Scenario:** Document downloaded/deleted; employee activated/deactivated cleanly.
- **Failure Scenarios:** Missing file on disk; unauthorized access.
- **Exception Handling:** Confirmation dialogs and exception logging.
- **Postconditions:** Employee document list or `IsActive` status updated.
- **Related Controllers and Actions:** `EmployeeController.documentIndex`, `DownloadDoc`, `DownloadOffer`, `EmployeeDocDelete`, `EmployeeDocDeleteConfirmed`, `ActivateConfirmed`, `DeactivateConfirmed`, `DeleteConfirmed`.
- **Related Razor Views:** `Employee/Index.cshtml`, `Employee/documentIndex.cshtml` (Legacy panel).
- **Related Database Tables:** `eng_employee_profile`, `eng_users`.
- **Functional Requirements:** `EMP-FR-005`, `EMP-FR-006`.
- **Acceptance Criteria:** Admin/HR can manage employee documents and toggle active/inactive status.

```mermaid
flowchart TD
    A["Employee/Index Action Icons"] --> B["documentIndex(id) -> DownloadDoc / DeleteDoc"]
    A --> C["Activate / Deactivate / Delete Modal"]
    C --> D["POST ActivateConfirmed / DeactivateConfirmed -> Update IsActive"]
```
