# 05 – Payroll, Claims, and Asset Workflow Testing

| Test Case ID | Module | User Role | Preconditions | Test Steps | Expected Result | Actual Result | Status | Defect ID | Evidence Reference |
|---|---|---|---|---|---|---|---|---|---|
| E2E-PAY-001 | Payroll & Payslip Report | HR | Authenticated HR | Configure Employee Salary, process payroll, filter `PayslipReport` by Employee/Year/Month | Filtered records, net salary KPIs, and PDF match DB | Approved HR credentials not provided (controller date parsing & auto-filter verified in source) | **BLOCKED** | — | Credentials required |
| E2E-PAY-002 | Employee Payslip Download | Employee | Authenticated Employee | Open `PayslipReportEMP`, select Year/Month, download PDF | Own payslip PDF downloads; other employees blocked | Approved Employee credentials not provided | **BLOCKED** | — | Credentials required |
| E2E-CLM-001 | Claims End-to-End | Employee / Manager / HR | Authenticated accounts | Submit claim with attachment, approve/reject, check `ExpenseReportIndex` | Status & amounts consistent across roles | Approved credentials not provided | **BLOCKED** | — | Credentials required |
| E2E-AST-001 | Asset Inventory, Report & History | HR | Authenticated HR | Open `AssetInventoryIndex`, click Add Asset (`CreateAsset`), filter Status/Search; open `AssetInventoryReportIndex` & `AssetHistoryIndex` and test auto-filters | Add Asset modal opens; all 3 sub-screen filters & exports work | Approved HR credentials not provided (modal & filter fixes verified in source/build) | **BLOCKED** | — | Credentials required |
