# HR Connect – Project Documentation Cleanup Report

## 1. Summary Metrics
1. **Total document files identified (excluding `packages`, `bin`, `obj`, `.vs`, `.git`, `Scripts`, `Content`, `fonts`):** `72`
2. **Total files retained:** `58`
3. **Total duplicate / outdated / superseded BRD files removed:** `14` (`7` in `Documentation/Backup_v1.2/` + `7` unversioned v1.2 root copies in `Documentation/`, including `4` duplicate `.xlsx`, `2` duplicate `.md`, `1` duplicate `.docx` in root + `7` backup copies)
4. **Total files retained for Help screen & application downloads:** `5` (`WebApplication2/Documents/UserManual/*.pdf`) + `23` runtime uploaded employee/offboarding files (`WebApplication2/Documents/Files/**`, `WebApplication2/Offboarding/Documents/**`) + `2` Rotativa help files
5. **Files with uncertain/local status preserved:** `Mail.csv` (`.gitignore` local file), `WebApplication2/Documents/Files/**`, `WebApplication2/Offboarding/Documents/**`

## 2. Exact Deleted Files (`14` Superseded v1.2 BRD & Matrix Files)
- `Documentation\Backup_v1.2\STS_Business_Workflows.md`
- `Documentation\Backup_v1.2\STS_Gap_Analysis.xlsx`
- `Documentation\Backup_v1.2\STS_Module_Inventory.xlsx`
- `Documentation\Backup_v1.2\STS_Requirements_Traceability_Matrix.xlsx`
- `Documentation\Backup_v1.2\STS_Role_Permission_Matrix.xlsx`
- `Documentation\Backup_v1.2\STS_Technical_Architecture.md`
- `Documentation\Backup_v1.2\STS_Web_Application_BRD.docx`
- `Documentation\STS_Business_Workflows.md`
- `Documentation\STS_Gap_Analysis.xlsx`
- `Documentation\STS_Module_Inventory.xlsx`
- `Documentation\STS_Requirements_Traceability_Matrix.xlsx`
- `Documentation\STS_Role_Permission_Matrix.xlsx`
- `Documentation\STS_Technical_Architecture.md`
- `Documentation\STS_Web_Application_BRD.docx`

## 3. Preserved Documentation & Application Resources (`58` Files)
- **Help Screen User Manuals (`5`):** `WebApplication2\Documents\UserManual\User Manual for Admin.pdf`, `User Manual For Director.pdf`, `User Manual For Employee.pdf`, `User Manual for HR.pdf`, `User Manual for Report Manager.pdf`
- **Uploaded Employee & Offboarding Files (`23`):** `WebApplication2\Documents\Files\1\*`, `2060\*`, `5098\*`, `73\*`, `WebApplication2\Offboarding\Documents\5099\*`
- **Authoritative BRD v1.3 (`8`):** `Documentation\Final_BRD_v1.3\*`
- **Security Audit (`8`):** `Documentation\Security_Audit\*`
- **E2E Workflow Testing (`12`):** `Documentation\E2E_Workflow_Testing\*`
- **QA Validation (`7`):** `Documentation\QA_Validation\*`
- **Root & Tooling (`4`):** `README.md`, `Mail.csv`, `WebApplication2\Rotativa\help-wkhtmltoimage.txt`, `WebApplication2\Rotativa\help-wkhtmltopdf.txt`

## 4. Git, Build & Runtime Verification
- **Git Changes:** Only untracked superseded files inside `Documentation/` were removed; no tracked source code, views, configs, or application manuals were deleted. Nothing was committed or pushed.
- **Build Result:** `Eng360.sln` MSBuild `/t:Clean,Build /p:Configuration=Debug` succeeded with exit code `0` (`Eng360Web.dll`).
- **Runtime Verification:** IIS Express started cleanly and `GET /Login/Index` returned `200 OK`.
