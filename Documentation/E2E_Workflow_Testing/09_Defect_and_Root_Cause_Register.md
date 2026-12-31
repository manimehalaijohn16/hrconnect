# 09 – Defect and Root Cause Register

No new defects were discovered during this E2E pass because authenticated role sessions were unavailable (`BLOCKED`). Prior session fixes verified in the current codebase (`Eng360Web.dll` compiled cleanly):
- **Asset Inventory (`CreateAsset`, `AssetInventoryIndex`, `AssetInventoryReportIndex`, `AssetHistoryIndex`):** Fixed Add Asset modal spinner/loading handling, DataTable re-init, status dropdown sizing, auto-filtering, and removal of `In-Stock Only` / `Generate Report` controls.
- **Payslip Report (`PayslipReport`):** Fixed `MonthYear` timestamp parsing and added auto-filtering on Employee/Year/Month change.
- **Security Hardening (`VULN-001`–`VULN-011`):** Remediated in source and verified via MSBuild + unauthenticated live IIS Express checks.
