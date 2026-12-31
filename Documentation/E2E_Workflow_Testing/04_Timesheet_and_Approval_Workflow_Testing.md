# 04 – Timesheet and Approval Workflow Testing

| Test Case ID | Module | User Role | Preconditions | Test Steps | Expected Result | Actual Result | Status | Defect ID | Evidence Reference |
|---|---|---|---|---|---|---|---|---|---|
| E2E-TS-001 | Monthly Timesheet | Employee | Authenticated Employee | Open `IndexTENEW`, enter hours, Save Draft, then Submit Final | Draft saved; final submission transitions status for Manager review | Approved Employee credentials not provided | **BLOCKED** | — | Credentials required |
| E2E-TS-002 | Timesheet Approval | Reporting Manager | Submitted timesheet from direct report | Open `TimeIndex`, review `TimeEntryDetails`, approve | Status updates to Approved; hours reflected in reports | Approved Manager credentials not provided | **BLOCKED** | — | Credentials required |
| E2E-TS-003 | Timesheet Rejection & Resubmit | Reporting Manager / Employee | Submitted timesheet | Manager rejects with remarks; Employee edits via `EditTimeEntry` and resubmits | Rejected remarks persisted; resubmission returns to Pending | Approved credentials not provided | **BLOCKED** | — | Credentials required |
| E2E-TS-004 | Timesheet Reports | HR / Manager | Submitted/approved timesheets | Filter `TimeIndex` by month, year, employee, status; export | Filtered records & export match DB | Approved credentials not provided | **BLOCKED** | — | Credentials required |
