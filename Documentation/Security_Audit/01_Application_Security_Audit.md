# HR Connect (STS Web Application) – Application Security Audit (Phase 4)

## 1. Executive Scope & Architecture
- **Application:** HR Connect (STS Web Application)
- **Location:** `D:\STS Files_original relieving letter\STS Files_original\STS Files\STS\WebApplication2`
- **Technology Stack:** ASP.NET MVC 5, .NET Framework 4.8, Entity Framework 6, ADO.NET, Razor Views, jQuery/AJAX, Bootstrap 3, SQL Server.

## 2. Phase 4 Closure Summary
- **SQL Injection (`VULN-005`):** All 10 dynamic-SQL repositories (`EmployeeRepository`, `ClaimRepository`, `TimeEntryRepository`, `InvoiceRepository`, `PoRepository`, `ProductRepository`, `MaterialManagementRepository`, `ProjectReportRepository`, `ProjectRepository`, `QuoteRepository`) parameterized with `SqlParameter`. `SafetyRepository` and `TransportRepository` execute static queries with no user input.
- **CSRF (`VULN-007`):** `[ValidateAntiForgeryToken]` enforced across all web form and AJAX POST actions, including Phase 4 additions in `PTWController`, `RAController`, `SafetyController`, and `UserController` (`CreateMenu` + AJAX token in `Views/Home/Index.cshtml`). Web API (`ApiController.AddEmployee`) and mobile JSON (`PTWController.EditPtw`) endpoints are `Not Applicable` for MVC form anti-forgery.
- **Live HTTP Verification:** Executed on IIS Express (`http://localhost:60489`) after the final Phase 4 MSBuild (`Eng360.sln`, exit code `0`).
- **Authenticated 6-Role, Cross-User IDOR, Authenticated CSRF & Regression Testing:** **Blocked – Credentials Required** (SuperAdmin GroupID 1: **Blocked – No Active Account**).
