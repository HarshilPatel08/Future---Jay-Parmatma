# PowerShell script to set up local development environment
# Usage: .\scripts\setup-local.ps1

Write-Host "=== Setting Up Local Development Environment ===" -ForegroundColor Green

# Check if Docker is installed
Write-Host "`nChecking Docker..." -ForegroundColor Yellow
try {
    docker --version | Out-Null
    Write-Host "Docker is installed" -ForegroundColor Green
} catch {
    Write-Host "ERROR: Docker is not installed!" -ForegroundColor Red
    Write-Host "Please install Docker Desktop: https://www.docker.com/products/docker-desktop" -ForegroundColor Yellow
    exit 1
}

# Check if Docker is running
try {
    docker ps | Out-Null
    Write-Host "Docker is running" -ForegroundColor Green
} catch {
    Write-Host "ERROR: Docker is not running!" -ForegroundColor Red
    Write-Host "Please start Docker Desktop" -ForegroundColor Yellow
    exit 1
}

# Start PostgreSQL
Write-Host "`nStarting PostgreSQL..." -ForegroundColor Yellow
$pgContainer = docker ps -a --filter "name=event-ticketing-postgres" --format "{{.Names}}"
if ($pgContainer) {
    Write-Host "PostgreSQL container exists, starting..." -ForegroundColor Cyan
    docker start event-ticketing-postgres
} else {
    Write-Host "Creating PostgreSQL container..." -ForegroundColor Cyan
    docker run -d `
        --name event-ticketing-postgres `
        -p 5432:5432 `
        -e POSTGRES_USER=postgres `
        -e POSTGRES_PASSWORD=postgres `
        -e POSTGRES_DB=EventTicketingPlatform `
        postgres:15-alpine
}

# Wait for PostgreSQL to be ready
Write-Host "Waiting for PostgreSQL to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 5
$maxAttempts = 30
$attempt = 0
while ($attempt -lt $maxAttempts) {
    try {
        $result = docker exec event-ticketing-postgres pg_isready -U postgres
        if ($result -match "accepting connections") {
            Write-Host "PostgreSQL is ready!" -ForegroundColor Green
            break
        }
    } catch {
        # Continue waiting
    }
    $attempt++
    Start-Sleep -Seconds 1
}

if ($attempt -eq $maxAttempts) {
    Write-Host "WARNING: PostgreSQL may not be ready yet" -ForegroundColor Yellow
}

# Start Redis
Write-Host "`nStarting Redis..." -ForegroundColor Yellow
$redisContainer = docker ps -a --filter "name=event-ticketing-redis" --format "{{.Names}}"
if ($redisContainer) {
    Write-Host "Redis container exists, starting..." -ForegroundColor Cyan
    docker start event-ticketing-redis
} else {
    Write-Host "Creating Redis container..." -ForegroundColor Cyan
    docker run -d `
        --name event-ticketing-redis `
        -p 6379:6379 `
        redis:7-alpine
}

# Wait for Redis to be ready
Write-Host "Waiting for Redis to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 3
$maxAttempts = 10
$attempt = 0
while ($attempt -lt $maxAttempts) {
    try {
        $result = docker exec event-ticketing-redis redis-cli ping
        if ($result -eq "PONG") {
            Write-Host "Redis is ready!" -ForegroundColor Green
            break
        }
    } catch {
        # Continue waiting
    }
    $attempt++
    Start-Sleep -Seconds 1
}

if ($attempt -eq $maxAttempts) {
    Write-Host "WARNING: Redis may not be ready yet" -ForegroundColor Yellow
}

Write-Host "`n=== Setup Complete ===" -ForegroundColor Green
Write-Host "PostgreSQL: localhost:5432" -ForegroundColor Cyan
Write-Host "Redis: localhost:6379" -ForegroundColor Cyan
Write-Host "`nYou can now run:" -ForegroundColor Yellow
Write-Host "  Backend:  .\scripts\start-backend.ps1" -ForegroundColor White
Write-Host "  Frontend: .\scripts\start-frontend.ps1" -ForegroundColor White


