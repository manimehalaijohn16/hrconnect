# Script to stop Smart Time Sheet (STS) IIS Express instance
param(
    [int]$Port = 60477
)

Write-Host "Stopping IIS Express..." -ForegroundColor Yellow
$processes = Get-Process iisexpress -ErrorAction SilentlyContinue

if ($processes) {
    $processes | Stop-Process -Force -ErrorAction SilentlyContinue
    Write-Host "IIS Express has been stopped." -ForegroundColor Green
} else {
    Write-Host "IIS Express is not currently running." -ForegroundColor Gray
}
