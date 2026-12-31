# 06 – Offboarding and Letter Workflow Testing

| Test Case ID | Module | User Role | Preconditions | Test Steps | Expected Result | Actual Result | Status | Defect ID | Evidence Reference |
|---|---|---|---|---|---|---|---|---|---|
| E2E-OFF-001 | Offboarding & Exit Feedback | HR / Employee | Authenticated HR & exiting Employee | HR initiates offboarding, verifies asset clearance, Employee submits Exit Feedback, HR completes offboarding | Dependency between Asset Clearance & Exit Feedback enforced; final status saved | Approved credentials not provided | **BLOCKED** | — | Credentials required |
| E2E-LTR-001 | Experience & Relieving Letters | HR | Authenticated HR | Select employee, preview & download Experience Letter and Relieving Letter PDFs; verify restricted access for Employee role | PDFs render accurate employee dates/details; Employee direct access returns `403`/redirect | Approved credentials not provided (unauthenticated `302 -> /Login/Index` verified live) | **BLOCKED** | — | Credentials required |
| E2E-SET-001 | Admin & Setup | Admin | Authenticated Admin | CRUD + activation/deactivation on `OfficeLocation`, `AttendanceRules`, and `Shift` | Records persist and govern attendance workflows | Approved Admin credentials not provided | **BLOCKED** | — | Credentials required |
