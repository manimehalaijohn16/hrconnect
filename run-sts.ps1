# Script to build and run Smart Time Sheet (STS) locally
param(
    [switch]$NoBuild,
    [int]$Port = 60477
)

$ErrorActionPreference = "Stop"
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$SolutionPath = Join-Path $ScriptDir "Eng360.sln"
$ProjectPath = Join-Path $ScriptDir "WebApplication2"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Starting Smart Time Sheet (STS)..." -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# 1. Check & Build Solution
if (-not $NoBuild) {
    Write-Host "`n[1/3] Building solution..." -ForegroundColor Yellow
    $msbuildPaths = @(
        "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
    )

    $msbuild = $msbuildPaths | Where-Object { Test-Path $_ } | Select-Object -First 1

    if ($msbuild) {
        Write-Host "Using MSBuild: $msbuild" -ForegroundColor Gray
        & $msbuild $SolutionPath /p:Configuration=Debug /t:Build /m /nologo /verbosity:minimal
        if ($LASTEXITCODE -ne 0) {
            Write-Host "Build failed! Please resolve compiler errors before running." -ForegroundColor Red
            exit $LASTEXITCODE
        }
        Write-Host "Build succeeded!" -ForegroundColor Green
    } else {
        Write-Host "MSBuild not found in standard paths, skipping build step." -ForegroundColor Yellow
    }
} else {
    Write-Host "`n[1/3] Skipping build step (-NoBuild specified)." -ForegroundColor Yellow
}

# 2. Check IIS Express
Write-Host "`n[2/3] Checking IIS Express on port $Port..." -ForegroundColor Yellow
$iisExpressPath = "C:\Program Files\IIS Express\iisexpress.exe"
if (-not (Test-Path $iisExpressPath)) {
    $iisExpressPath = "C:\Program Files (x86)\IIS Express\iisexpress.exe"
}

if (-not (Test-Path $iisExpressPath)) {
    Write-Host "Error: IIS Express not found!" -ForegroundColor Red
    exit 1
}

$portInUse = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue
if ($portInUse) {
    Write-Host "IIS Express is already running on port $Port." -ForegroundColor Green
} else {
    Write-Host "Starting IIS Express on port $Port..." -ForegroundColor Gray
    Start-Process -FilePath $iisExpressPath -ArgumentList "/path:`"$ProjectPath`" /port:$Port /clr:v4.0" -WindowStyle Minimized
    
    # Wait up to 10 seconds for IIS Express to begin listening on the port
    $timeoutSeconds = 10
    $startTime = Get-Date
    $running = $false
    while ((Get-Date) -lt $startTime.AddSeconds($timeoutSeconds)) {
        if (Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue) {
            $running = $true
            break
        }
        Start-Sleep -Milliseconds 500
    }

    if ($running) {
        Write-Host "IIS Express started and listening on port $Port!" -ForegroundColor Green
    } else {
        Write-Host "Error: IIS Express failed to start on port $Port." -ForegroundColor Red
        exit 1
    }
}

# 3. Launch Browser
$url = "http://localhost:$Port/"
Write-Host "`n[3/3] Launching STS in browser at $url..." -ForegroundColor Yellow
Start-Process $url

Write-Host "`n========================================" -ForegroundColor Green
Write-Host " STS application is running at:" -ForegroundColor Green
Write-Host " $url" -ForegroundColor Cyan
Write-Host "`n Login Credentials (Password: abcd1234 for all):" -ForegroundColor Yellow
Write-Host "   Admin:    admin (or admin@cybervault.in / admin001)" -ForegroundColor Gray
Write-Host "   Manager:  manager (or manager@cybervault.in / Mng 001)" -ForegroundColor Gray
Write-Host "   HR:       hr (or hr@cybervault.in / HR 01)" -ForegroundColor Gray
Write-Host "   Employee: employee (or employee@cybervault.in / EMP 02)" -ForegroundColor Gray
Write-Host "========================================`n" -ForegroundColor Green
