# HR Connect – Security Retest & UAT Evidence Report (Phase 6)

## 1. Live HTTP Security Test Cases (IIS Express on `http://localhost:60489`)

| Test Case ID | Role | Scenario | Expected Result | Actual Result | Status |
|---|---|---|---|---|---|
| TC-SEC-001 | Unauthenticated | `GET /Login/Index` headers & cookies (`VULN-008`, `VULN-011`) | `200 OK` with `X-Content-Type-Options: nosniff`, `Referrer-Policy`, `Cache-Control`, `HttpOnly`, and no `X-AspNetMvc-Version`/`X-Powered-By` | `200 OK`; all headers & `HttpOnly` verified; `X-AspNetMvc-Version` & `X-Powered-By` empty | **PASS** |
| TC-SEC-002 | Unauthenticated | `POST /Login/ResetPassword` with valid CSRF token, no verified OTP session (`VULN-001`) | Rejected and redirected to `/Login/ForgotPassword` | `302 Loc=/Login/ForgotPassword` | **PASS** |
| TC-SEC-003 | Unauthenticated | `POST /Login/Index` without `__RequestVerificationToken` (`VULN-007`) | Rejected (CSRF validation) | `302 Loc=/Login/Index` | **PASS** |
| TC-SEC-004 | Unauthenticated | `GET /ExperienceLetter/Index` (`VULN-002`) | Redirect to `/Login/Index` | `302 Loc=/Login/Index` | **PASS** |
| TC-SEC-005 | Unauthenticated | `GET /Calendar/GetEvents` (`VULN-003`) | Redirect to `/Login/Index` | `302 Loc=/Login/Index` | **PASS** |
| TC-SEC-006 | Unauthenticated | `GET /api/employees` (`VULN-004`) | `401 Unauthorized` | `401` | **PASS** |
| TC-SEC-007 | Unauthenticated | `GET /Supplier/TimeEntryDetails/1` (`VULN-010`) | Redirect to `/Login/Index` | `302 Loc=/Login/Index` | **PASS** |
| TC-SEC-008 | Unauthenticated | `POST /PTW/Create` (`VULN-007`) | Redirect to `/Login/Index` | `302 Loc=/Login/Index` | **PASS** |
| TC-SEC-009 | Unauthenticated | `POST /RA/CreateRA` (`VULN-007`) | Redirect to `/Login/Index` | `302 Loc=/Login/Index` | **PASS** |
| TC-SEC-010 | Unauthenticated | `POST /User/CreateMenu` (`VULN-007`) | Redirect to `/Login/Index` | `302 Loc=/Login/Index` | **PASS** |

## 2. Authenticated Security & UAT Test Cases

| Test Case ID | Role | Scenario | Expected Result | Actual Result | Status |
|---|---|---|---|---|---|
| TC-SEC-011 | SuperAdmin (`GroupID=1`) | Login, dashboard, setup, user management | Authorized access | No active SuperAdmin account exists | **BLOCKED** |
| TC-SEC-012 | Admin (`GroupID=5`) | Login, dashboard, role-boundary & setup checks | Permitted Admin access only | Approved credentials not provided | **BLOCKED** |
| TC-SEC-013 | HR (`GroupID=1030`) | Login, payroll, letters, offboarding, asset & leave checks | Permitted HR access only | Approved credentials not provided | **BLOCKED** |
| TC-SEC-014 | Reporting Manager (`GroupID=2`) | Direct-report vs unrelated employee access | Scoped to direct reports | Approved credentials not provided | **BLOCKED** |
| TC-SEC-015 | Employee (`GroupID=10`) x2 | Cross-user IDOR across profile, docs, payslips, timesheets, leave, claims | Cross-user access denied (`403`) | Approved credentials not provided | **BLOCKED** |
| TC-SEC-016 | Director/CEO (`GroupID=1023`) | Login, executive dashboard, reports | Permitted Director access only | Approved credentials not provided | **BLOCKED** |
| TC-SEC-017 | Authenticated Session | Authenticated CSRF (valid/missing/invalid token), SQLi filter execution, malicious file upload, and full module UAT | Valid succeeds; invalid/malicious rejected; all workflows pass | Approved credentials not provided | **BLOCKED** |
