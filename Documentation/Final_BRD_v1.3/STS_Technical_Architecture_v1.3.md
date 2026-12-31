# STS Web Application (HR Connect) – Technical Architecture

**Document Status:** Evidence-Based As-Is Architecture (Read-Only Inspection)  
**Solution:** `Eng360.sln` | **Web Project:** `WebApplication2\Eng360Web.csproj`  
**Target Framework:** .NET Framework 4.8 (`ASP.NET MVC 5.2.3`, `ASP.NET Web API 5.3.0`)  

---

## 1. High-Level Layered Architecture

The application follows a classic **N-tier ASP.NET MVC 5** architecture with **Ninject** dependency injection (`NinjectWebCommon.cs`, `NinjectDependencyResolver.cs`), **Service + Repository** abstraction, and **Entity Framework 6.1.3** Database-First (`.edmx`) plus **ADO.NET / Stored Procedures** for reporting and dashboards.

```mermaid
flowchart TB
    subgraph Client["Client Tier (Browser)"]
        UI["Razor Views (.cshtml) + Bootstrap 3 + jQuery"]
        DT["DataTables + Export (Copy/CSV/Excel/PDF/Print)"]
        MAP["Leaflet.js + OpenStreetMap / Geolocation API"]
        CAL["FullCalendar 5.11.3 / Custom JS Calendars"]
    end

    subgraph Web["Presentation & API Tier (IIS Express / ASP.NET MVC 5)"]
        AUTH["Forms Authentication + AppSession"]
        SEC["AccessDeniedAuthorizeAttribute & AuthorizationService"]
        CTRL["37 MVC / Web API Controllers"]
        AJAX["Partial Views loaded dynamically into #page-wrapper"]
    end

    subgraph App["Business & Data Access Tier"]
        SVC["24 Service Interfaces & Implementations"]
        REPO["23 Repository Interfaces & Implementations"]
        PDF["Rotativa (wkhtmltopdf) / iTextSharp / Syncfusion PDF"]
        MAIL["SMTP / SendGrid Email Helper (AppSettings.cs)"]
        BG["Hangfire 1.8.21 (SQL Server Storage)"]
    end

    subgraph DB["Data Tier (SQL Server - Eng360server)"]
        EF["Entity Framework 6 (Eng360DemoEntities / Eng360Entities)"]
        SP["15 Stored Procedures (DB_Emp, DB_Operation, TimeEntry, etc.)"]
        TBL["110+ Tables (eng_users, eng_employee_profile, eng_payroll, etc.)"]
    end

    Client --> Web
    AUTH --> SEC --> CTRL
    CTRL --> SVC --> REPO
    CTRL --> PDF
    CTRL --> MAIL
    REPO --> EF --> TBL
    REPO --> SP --> TBL
    BG --> TBL
```

---

## 2. Solution & Project Structure

| Path | Purpose | Count / Key Artifacts |
|---|---|---|
| `Eng360.sln` | Visual Studio Solution | References `WebApplication2\Eng360Web.csproj` |
| `WebApplication2\Controllers\` | MVC & Web API Controllers | `37` controller files (`HomeController`, `LoginController`, `EmployeeController`, `ClientController`, `SupplierController`, `OfficeLocationController`, `ShiftController`, `AttendanceRulesController`, `ExperienceLetterController`, `RelievingLetterController`, `ApiController`, `MobileLoginController`, etc.) |
| `WebApplication2\Models\Domain\` | EF6 `.edmx` & Entities | `Eng360DB.edmx` / `Eng360sts.edmx` (`Eng360DemoEntities`) |
| `WebApplication2\Models\Security\` | Authorization Layer | `AccessDeniedAuthorizeAttribute.cs`, `AuthorizationService.cs` (`SecurityRoles`) |
| `WebApplication2\Models\Service\` | Business Services | `24` service interfaces & implementations |
| `WebApplication2\Models\Repository\` | Data Repositories | `23` repository interfaces & implementations |
| `WebApplication2\Models\ViewModel\` | UI & Form ViewModels | `EmployeeViewModel`, `PayrollViewModel`, `OfficeLocationViewModel`, `ShiftViewModel`, `AttendanceRulesViewModel`, `HrDashboardViewModel`, `IndexViewModel`, etc. |
| `WebApplication2\Models\Utility\` | Cross-Cutting Helpers | `AppSession.cs`, `AppSettings.cs`, `EmailHelper.cs`, `Scon` (encryption) |
| `WebApplication2\Views\` | Razor Views & Partials | `323` `.cshtml` files across `36` folders; dynamic `#page-wrapper` SPA-like partial loading |
| `WebApplication2\Content\` | Stylesheets | `bootstrap.css`, `sb-admin-2.css`, `sts-module-theme.css`, `leaflet.css`, DataTables CSS |
| `WebApplication2\Scripts\` | Client Scripts & Assets | `jQuery 1.12.4`, `jQuery.Validation 1.16.0`, `leaflet.js`, `pdfmake`, `jszip`, `MessageBoxs.js`, Login/Logo assets |

---

## 3. Security & Authorization Architecture

1. **Authentication:** ASP.NET **Forms Authentication** (`~/Login` loginUrl, 180-minute session & forms timeout in `Web.config`). Passwords are encrypted via `Scon.Encrypt(sKey, password)` using `PtStK` in `Web.config` before matching against `eng_users`.
2. **Session State:** `AppSession` stores `UserID`, `GroupID`, `UserName` (DisplayName), and `CompanyDetail`.
3. **Server-Side Authorization (`AccessDeniedAuthorizeAttribute` + `AuthorizationService`):**
   - Validates `HttpContext.User.Identity.IsAuthenticated` and queries `eng_users` in `Eng360DemoEntities` to verify `IsActive == 1` and resolve server-side `GroupID` and `EmpID`.
   - Enforces `AllowedGroups` (from `SecurityRoles`: `SuperAdmin=1`, `ReportingManager=2`, `OperationsManager=3`, `Admin=5`, `Employee=10`, `Director=1023`, `HR=1030`) and optional `RequireDbPermission` against `eng_permission` + `eng_module` + `eng_screens`.
   - Returns HTTP `401 Unauthorized` / `403 Forbidden` JSON for AJAX requests and `RedirectResult("~/Login/Index")` or `403` status for full-page requests.
   - **Audit Note:** Setup controllers (`OfficeLocationController`, `ShiftController`, `AttendanceRulesController`) and `EmployeeController` class-level attribute use `[AccessDeniedAuthorize]` without `AllowedGroups` or `RequireDbPermission = true`, meaning any authenticated active user is permitted unless restricted at action level.

---

## 4. Database Architecture & Core ER Diagram

- **Database Engine:** Microsoft SQL Server (`localhost\SQLEXPRESS`, database `Eng360server` in local config)
- **Schema Scope:** `110+` base tables and `15` stored procedures (`DB_Company`, `DB_Director_Project`, `DB_Emp`, `DB_Operation`, `DB_Payable`, `DB_Receivable`, `DB_SVMan_*`, `getProjectReport`, `GetStock`, `getTimeReport`, `pr_LogException`, `TimeEntry`), plus Hangfire tables (`Job`, `State`, `Server`, etc.).

```mermaid
erDiagram
    eng_usergroup ||--o{ eng_users : "assigns GroupID"
    eng_usergroup ||--o{ eng_permission : "grants access"
    eng_module ||--o{ eng_permission : "controls ModuleID"
    eng_module ||--o{ eng_screens : "contains screens"
    eng_employee_profile ||--o{ eng_users : "linked via EmpID"
    eng_employee_profile ||--o{ eng_employee_profile : "Report_Manager"
    eng_address_master ||--o{ eng_employee_profile : "AddressID"
    eng_address_master ||--o{ eng_client_master : "AddressID"
    eng_project_master ||--o{ eng_project_permission : "ProjectID"
    eng_employee_profile ||--o{ eng_project_permission : "EmployeeID"
    eng_employee_profile ||--o{ eng_leave_master : "EmpID"
    eng_leave_settings ||--o{ eng_leave_master : "LeaveId"
    eng_employee_profile ||--o{ eng_time_entry_master : "EmpID"
    eng_employee_profile ||--o{ eng_time_entry_submit : "Employee"
    eng_project_master ||--o{ eng_time_entry_submit : "ProjectName"
    eng_employee_profile ||--o{ eng_payroll : "EmpID"
    eng_asset ||--o{ eng_assethistory : "AssetID"
```

---

## 5. Integrations & External Dependencies

| Integration / Library | Purpose | Implementation Evidence |
|---|---|---|
| **SQL Server + EF6 + ADO.NET** | Primary persistence, LINQ queries, and SP execution | `Eng360DemoEntities`, `Eng360Web.csproj` |
| **Rotativa (`wkhtmltopdf.exe`)** | HTML-to-PDF generation for Payslips, Experience & Relieving Letters | `WebApplication2\Rotativa\`, `ExperienceLetterController`, `RelievingLetterController`, `SupplierController` |
| **iTextSharp & Syncfusion PDF** | Additional PDF/HTML conversion & document generation | `AppSettings.cs`, `bin/itextsharp.dll`, `packages.config` |
| **Leaflet.js + Nominatim / OSM** | Interactive map picker, forward/reverse geocoding, geofence circle | `OfficeLocationController.cs` (`ExtractLocation`, `ReverseGeocode`, `ForwardGeocode`), `OfficeLocation/*.cshtml` |
| **SMTP / SendGrid** | OTP reset emails, Payslip emails, Experience & Relieving letter emails | `LoginController.cs`, `AppSettings.cs`, `EmailHelper.cs` |
| **Hangfire 1.8.21** | Background job SQL storage (`UseSqlServerStorage("HangfireConnection")`); `RecurringJob.AddOrUpdate` is **commented out** (inactive) | `Global.asax.cs` (Commented Out / `TBC`) |
| **DataTables + JSZip + pdfmake** | Client-side search, pagination, Copy/CSV/Excel/PDF/Print exports | `_Layout.cshtml`, `Employee/Index.cshtml`, `AssetInventoryIndex.cshtml`, etc. |
| **Mobile / Web API (`ApiController`, `MobileLoginController`)** | Minimal stub endpoints (`AddEmployee`); external mobile app repository **not present** in workspace | `Controllers/ApiController.cs`, `MobileLoginController.cs` (Unverified External Repo) |
