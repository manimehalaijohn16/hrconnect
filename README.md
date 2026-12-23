# HR Connect

**HR Connect** is an enterprise Human Resource Management System (HRMS) built on ASP.NET MVC 5 and .NET Framework 4.8, featuring role-based dashboards and workflows for **Admin**, **HR**, **Reporting Manager**, **Employee**, and **Director / CEO**.

---

## Technology Stack

- **Framework:** ASP.NET MVC 5 (.NET Framework 4.8)
- **Language:** C#
- **ORM & Data Access:** Entity Framework 6, SQL Server
- **Frontend:** Razor Views (`.cshtml`), Bootstrap 3, jQuery, DataTables, Font Awesome, Leaflet (Office Location geofencing)
- **PDF & Reporting:** Rotativa, iTextSharp, Syncfusion PDF
- **Theme:** HR Connect Navy (`#00307B`) with Light (`sts-logo.png`) and Dark (`hr-connect-logo-dark.png`) logo variants

---

## Prerequisites

- **Windows 10 / 11** or Windows Server
- **Visual Studio 2019 / 2022** with the **ASP.NET and web development** workload
- **.NET Framework 4.8** Developer Pack / Targeting Pack
- **SQL Server** (e.g., SQL Server Express `localhost\SQLEXPRESS` or LocalDB)
- **NuGet Package Manager** (built into Visual Studio)

---

## Setup & Configuration

### 1. Clone the Repository

```bash
git clone https://github.com/manimehalaijohn16/hrconnect.git
cd hrconnect
```

### 2. Restore NuGet Packages

Open `Eng360.sln` in Visual Studio and restore NuGet packages:
- Right-click the solution in **Solution Explorer** → **Restore NuGet Packages**, or
- Run in **Package Manager Console** / **Developer PowerShell**:
  ```powershell
  nuget restore Eng360.sln
  ```

### 3. Configure Connection Strings & Mail Settings

`WebApplication2/Web.config` contains safe placeholder values for SMTP credentials, and `WebApplication2/Web.template.config` is provided as a clean configuration reference.

Update `WebApplication2/Web.config` for your local environment:
1. Verify `<connectionStrings>` points to your local SQL Server instance (default configured for `localhost\SQLEXPRESS`, database `Eng360server` with Windows Authentication `Integrated Security=True`).
2. If email notifications are needed locally, update `<mailSettings>` (`host`, `port`, `userName`, `password`) with your own SMTP credentials. **Never commit real credentials to Git.**

### 4. Database Setup

1. Ensure your SQL Server instance (`localhost\SQLEXPRESS` or your configured server) is running.
2. Restore or attach the `Eng360server` database schema and seed data (`eng_usergroup`, `eng_users`, `eng_module`, `eng_screens`, `eng_permission`, etc.).

---

## Build & Run

1. Open `Eng360.sln` in **Visual Studio**.
2. Set **`Eng360Web`** (`WebApplication2\Eng360Web.csproj`) as the Startup Project.
3. Press **`F5`** (Debug) or **`Ctrl + F5`** (Start Without Debugging) to launch IIS Express (default configured port: `http://localhost:60477/`).

---

## Troubleshooting

- **SQL Server connection failure:** Confirm the SQL Server (`SQLEXPRESS`) service is running and matches the `data source` in `WebApplication2/Web.config`.
- **Missing NuGet assemblies on build:** Run **Restore NuGet Packages** on `Eng360.sln` and rebuild the solution (`Ctrl + Shift + B`).
- **Cached CSS or old logo in browser:** Press **`Ctrl + F5`** for a hard refresh after pulling frontend updates.
