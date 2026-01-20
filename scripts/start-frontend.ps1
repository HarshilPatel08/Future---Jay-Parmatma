# PowerShell script to start frontend locally
# Usage: .\scripts\start-frontend.ps1

Write-Host "=== Starting Event Ticketing Platform Frontend ===" -ForegroundColor Green

# Set environment variables
$env:NODE_ENV = "development"
$env:NEXT_PUBLIC_API_URL = "http://localhost:5134"

Write-Host "`nStarting Next.js development server..." -ForegroundColor Green
Write-Host "Frontend will be available at: http://localhost:3000" -ForegroundColor Cyan
Write-Host "API URL: $env:NEXT_PUBLIC_API_URL" -ForegroundColor Cyan
Write-Host "`nPress Ctrl+C to stop" -ForegroundColor Yellow

# Change to frontend directory and run
Set-Location frontend
npm run dev


