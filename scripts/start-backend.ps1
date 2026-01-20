# PowerShell script to start backend services locally
# Usage: .\scripts\start-backend.ps1

Write-Host "=== Starting Event Ticketing Platform Backend ===" -ForegroundColor Green

# Check if PostgreSQL is running
Write-Host "`nChecking PostgreSQL..." -ForegroundColor Yellow
$pgRunning = Get-Process -Name "postgres" -ErrorAction SilentlyContinue
if (-not $pgRunning) {
    Write-Host "WARNING: PostgreSQL doesn't appear to be running!" -ForegroundColor Red
    Write-Host "Please start PostgreSQL before continuing." -ForegroundColor Yellow
    Write-Host "You can use Docker: docker run -d -p 5432:5432 -e POSTGRES_PASSWORD=postgres postgres:15-alpine" -ForegroundColor Cyan
    $continue = Read-Host "Continue anyway? (y/n)"
    if ($continue -ne "y") {
        exit 1
    }
}

# Check if Redis is running
Write-Host "`nChecking Redis..." -ForegroundColor Yellow
$redisRunning = Get-Process -Name "redis-server" -ErrorAction SilentlyContinue
if (-not $redisRunning) {
    Write-Host "WARNING: Redis doesn't appear to be running!" -ForegroundColor Red
    Write-Host "Please start Redis before continuing." -ForegroundColor Yellow
    Write-Host "You can use Docker: docker run -d -p 6379:6379 redis:7-alpine" -ForegroundColor Cyan
    $continue = Read-Host "Continue anyway? (y/n)"
    if ($continue -ne "y") {
        exit 1
    }
}

# Set environment variables
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres"
$env:ConnectionStrings__Redis = "localhost:6379"

Write-Host "`nStarting Host API..." -ForegroundColor Green
Write-Host "API will be available at: http://localhost:5134" -ForegroundColor Cyan
Write-Host "Swagger UI will be available at: http://localhost:5134/swagger" -ForegroundColor Cyan
Write-Host "`nPress Ctrl+C to stop" -ForegroundColor Yellow

# Change to Host directory and run
Set-Location src/Host
dotnet run


