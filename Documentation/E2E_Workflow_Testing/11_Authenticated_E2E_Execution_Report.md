# 11 – Authenticated E2E Execution Report (Phase 11)

**Execution Status:** **BLOCKED – Approved Test Credentials Required**  
**Build Status:** `Eng360.sln` MSBuild `/t:Clean,Build` succeeded with exit code `0` (`Eng360Web.dll`).

## 1. Summary Metrics
- **Total Test Cases Mapped:** `27` (`3` unauthenticated/build + `24` authenticated)
- **Executed Tests (Live):** `3` (`E2E-ROLE-001`, `E2E-UI-001`, `E2E-UI-002`)
- **Passed Tests:** `3`
- **Failed Tests:** `0`
- **Blocked Tests:** `24` (awaiting approved test credentials for Employee, Reporting Manager, HR, Admin, and Director/CEO; SuperAdmin `GroupID=1` has no active account)
- **Completed Approval Workflows:** `0` (Blocked)
- **Completed Cross-Module Workflows:** `0` (Blocked)
- **Defects Fixed / Pending:** `0` new defects in Phase 11 (`0` pending code defects; all Phase 1–6 fixes compiled)

## 2. Blocked Authenticated Workflow Matrix (WF-001 to WF-011)

| Test Case ID | Workflow ID | User Role | Test Account Identifier | Steps / Scope | Expected Result | Actual Result | DB Verification | Status | Evidence Reference |
|---|---|---|---|---|---|---|---|---|---|
| E2E-EMP-001 | WF-001 | Admin / HR | Not Provided | Create employee → Directory → Login → Edit | Employee lifecycle persists | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-EMP-002 | WF-001 | Employee | Not Provided | Profile, Emergency Details, Profile Image, Change Password | Self-service updates persist | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-LV-001..004 | WF-002 | Employee / Manager / HR | Not Provided | Apply leave → Manager approve/reject → Balance & `LeaveReportIndex` | Status & balance transition accurately | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-TS-001..004 | WF-003 | Employee / Manager / HR | Not Provided | Save/Submit timesheet → Manager approve/reject → `TimeIndex` | Status & hours reflected in reports | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-CLM-001 | WF-004 | Employee / Manager / HR | Not Provided | Submit claim → Approve/reject → `ExpenseReportIndex` | Amounts & status sync | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-PAY-001..002 | WF-005 | HR / Employee | Not Provided | Salary setup → Payroll → `PayslipReport` → Employee PDF download | Filters & PDF match DB | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-AST-001 | WF-006 | HR | Not Provided | Add asset → Assign → Inventory/Report/History filters → Return | Inventory & history stay synced | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-OFF-001 | WF-007 / WF-008 | HR / Employee | Not Provided | Initiate offboarding → Asset clearance → Exit feedback → Complete | Clearance dependency enforced | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-LTR-001 | WF-009 | HR | Not Provided | Experience & Relieving Letter preview, download, email | Accurate PDF & restricted access | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-SET-001 | WF-010 | Admin | Not Provided | `OfficeLocation`, `AttendanceRules`, `Shift` CRUD & dependent screens | Setup changes propagate | Not executed | Not executed | **BLOCKED** | Credentials required |
| E2E-INT-001..007 | WF-011 | Cross-Role | Not Provided | 7 cross-module integration scenarios | Downstream modules reflect upstream changes | Not executed | Not executed | **BLOCKED** | Credentials required |

## 3. Required Action to Unblock
Provide approved local test credentials for **Employee (x2)**, **Reporting Manager**, **HR**, **Admin**, and **Director/CEO** to execute live authenticated workflows and database persistence checks.
