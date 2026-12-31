# HR Connect – Authentication & Authorization Report (Phase 4)

## 1. Live Unauthenticated & Security Control Verification (IIS Express)
- `GET /Login/ForgotPassword` -> `200 OK`
- `POST /Login/Index` (missing `__RequestVerificationToken`) -> `302 -> /Login/Index` (**VULN-007 Fixed and Live Retested**)
- `POST /Login/ResetPassword` (valid CSRF token, no verified OTP session) -> `302 -> /Login/ForgotPassword` (**VULN-001 Fixed and Live Retested**)
- `GET /Login/ResetPassword` (no verified OTP session) -> `302 -> /Login/ForgotPassword` (**Fixed and Live Retested**)
- `GET /ExperienceLetter/Index` & `DownloadExperiencePDF` -> `302 -> /Login/Index` (**VULN-002 Fixed and Live Retested**)
- `GET /Calendar/GetEvents` -> `302 -> /Login/Index` (**VULN-003 Fixed and Live Retested**)
- `GET /api/employees` -> `401 Unauthorized` (**VULN-004 Fixed and Live Retested**)
- `GET /Supplier/TimeEntryDetails/1` -> `302 -> /Login/Index` (**VULN-010 Fixed and Live Retested**)

## 2. Six-Role Live Security Testing Matrix
| Role | GroupID | Source-Code Controls | Live Authenticated Status |
|---|---|---|---|
| SuperAdmin | 1 | `[AccessDeniedAuthorize]` | **Blocked – No Active Account** |
| Admin | 5 | `[AccessDeniedAuthorize]` | **Blocked – Credentials Required** |
| HR | 1030 | `[AccessDeniedAuthorize]` | **Blocked – Credentials Required** |
| Reporting Manager | 2 | `AuthorizationService` scoped | **Blocked – Credentials Required** |
| Employee | 10 | `AuthorizationService` self-service scoped | **Blocked – Credentials Required** |
| Director / CEO | 1023 | `[AccessDeniedAuthorize]` | **Blocked – Credentials Required** |
