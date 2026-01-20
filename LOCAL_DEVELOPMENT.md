# Local Development Guide

Quick guide to run the Event Ticketing Platform locally.

## Prerequisites

- **.NET 8 SDK**: [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+**: [Download](https://nodejs.org/)
- **Docker Desktop**: [Download](https://www.docker.com/products/docker-desktop)
- **PostgreSQL**: Via Docker (recommended) or local installation
- **Redis**: Via Docker (recommended) or local installation

## Quick Start

### Option 1: Automated Setup (Recommended)

**Windows (PowerShell):**
```powershell
# Setup PostgreSQL and Redis
.\scripts\setup-local.ps1

# Start Backend (in new terminal)
.\scripts\start-backend.ps1

# Start Frontend (in new terminal)
.\scripts\start-frontend.ps1
```

**Linux/Mac (Bash):**
```bash
# Make scripts executable
chmod +x scripts/*.sh

# Setup PostgreSQL and Redis
./scripts/setup-local.sh

# Start Backend (in new terminal)
./scripts/start-backend.sh

# Start Frontend (in new terminal)
./scripts/start-frontend.sh
```

### Option 2: Manual Setup

#### 1. Start PostgreSQL and Redis

**Using Docker (Recommended):**
```bash
# PostgreSQL
docker run -d \
  --name event-ticketing-postgres \
  -p 5432:5432 \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=EventTicketingPlatform \
  postgres:15-alpine

# Redis
docker run -d \
  --name event-ticketing-redis \
  -p 6379:6379 \
  redis:7-alpine
```

**Or use Docker Compose:**
```bash
docker-compose up -d postgres redis
```

#### 2. Run Database Migrations

```bash
# Navigate to a module with migrations (e.g., Auth)
cd src/Modules/Auth/Auth.Infrastructure

# Run migrations
dotnet ef database update --project . --startup-project ../Auth.API
```

#### 3. Start Backend

**Windows (PowerShell):**
```powershell
cd src/Host
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres"
$env:ConnectionStrings__Redis="localhost:6379"
dotnet run
```

**Linux/Mac (Bash):**
```bash
cd src/Host
export ASPNETCORE_ENVIRONMENT=Development
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres"
export ConnectionStrings__Redis="localhost:6379"
dotnet run
```

**Backend will be available at:**
- API: `http://localhost:5134`
- Swagger UI: `http://localhost:5134/swagger`

#### 4. Start Frontend

**Windows (PowerShell):**
```powershell
cd frontend
$env:NODE_ENV="development"
$env:NEXT_PUBLIC_API_URL="http://localhost:5134"
npm run dev
```

**Linux/Mac (Bash):**
```bash
cd frontend
export NODE_ENV=development
export NEXT_PUBLIC_API_URL=http://localhost:5134
npm run dev
```

**Frontend will be available at:**
- `http://localhost:3000`

## Running Individual API Services

If you want to run individual API services instead of the Host:

### Auth API
```bash
cd src/Modules/Auth/Auth.API
dotnet run
# Available at: http://localhost:5001
```

### Events API
```bash
cd src/Modules/Events/Events.API
dotnet run
# Available at: http://localhost:5002
```

### Bookings API
```bash
cd src/Modules/Bookings/Bookings.API
dotnet run
# Available at: http://localhost:5003
```

### Payments API
```bash
cd src/Modules/Payments/Payments.API
dotnet run
# Available at: http://localhost:5004
```

### Notifications API
```bash
cd src/Modules/Notifications/Notifications.API
dotnet run
# Available at: http://localhost:5005
```

## Environment Variables

### Backend

Create `src/Host/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres",
    "Redis": "localhost:6379"
  },
  "JWT": {
    "SecretKey": "your-secret-key-here-min-32-characters",
    "Issuer": "EventTicketingPlatform",
    "Audience": "EventTicketingPlatform",
    "ExpirationMinutes": 60
  },
  "Stripe": {
    "SecretKey": "sk_test_your_stripe_key",
    "WebhookSecret": "whsec_your_webhook_secret"
  }
}
```

### Frontend

Create `frontend/.env.local`:
```
NEXT_PUBLIC_API_URL=http://localhost:5134
NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY=pk_test_your_stripe_key
```

## Database Setup

### Create Database
```bash
# Connect to PostgreSQL
docker exec -it event-ticketing-postgres psql -U postgres

# Create database (if not exists)
CREATE DATABASE EventTicketingPlatform;
```

### Run Migrations

For each module with migrations:
```bash
# Auth Module
cd src/Modules/Auth/Auth.Infrastructure
dotnet ef database update --project . --startup-project ../Auth.API

# Events Module
cd src/Modules/Events/Events.Infrastructure
dotnet ef database update --project . --startup-project ../Events.API

# Bookings Module
cd src/Modules/Bookings/Bookings.Infrastructure
dotnet ef database update --project . --startup-project ../Bookings.API

# Payments Module
cd src/Modules/Payments/Payments.Infrastructure
dotnet ef database update --project . --startup-project ../Payments.API

# Notifications Module
cd src/Modules/Notifications/Notifications.Infrastructure
dotnet ef database update --project . --startup-project ../Notifications.API
```

## Troubleshooting

### PostgreSQL Connection Issues

```bash
# Check if PostgreSQL is running
docker ps | grep postgres

# Check PostgreSQL logs
docker logs event-ticketing-postgres

# Test connection
docker exec -it event-ticketing-postgres psql -U postgres -d EventTicketingPlatform
```

### Redis Connection Issues

```bash
# Check if Redis is running
docker ps | grep redis

# Check Redis logs
docker logs event-ticketing-redis

# Test connection
docker exec -it event-ticketing-redis redis-cli ping
```

### Port Already in Use

If ports 5134 or 3000 are already in use:

**Backend (change port):**
```bash
# Edit src/Host/Properties/launchSettings.json
# Change "applicationUrl" to use different port
```

**Frontend (change port):**
```bash
# Run with custom port
cd frontend
npm run dev -- -p 3001
```

### Database Migration Issues

```bash
# Drop and recreate database
docker exec -it event-ticketing-postgres psql -U postgres -c "DROP DATABASE EventTicketingPlatform;"
docker exec -it event-ticketing-postgres psql -U postgres -c "CREATE DATABASE EventTicketingPlatform;"

# Run migrations again
```

## Development Workflow

1. **Start Infrastructure**:
   ```bash
   ./scripts/setup-local.sh  # or .ps1 on Windows
   ```

2. **Start Backend** (Terminal 1):
   ```bash
   ./scripts/start-backend.sh  # or .ps1 on Windows
   ```

3. **Start Frontend** (Terminal 2):
   ```bash
   ./scripts/start-frontend.sh  # or .ps1 on Windows
   ```

4. **Access Applications**:
   - Frontend: http://localhost:3000
   - Backend API: http://localhost:5134
   - Swagger: http://localhost:5134/swagger

## Hot Reload

Both backend and frontend support hot reload:

- **Backend**: Changes to `.cs` files automatically restart the server
- **Frontend**: Changes to `.tsx`, `.ts`, `.css` files automatically refresh the browser

## Stopping Services

**Stop Backend/Frontend**: Press `Ctrl+C` in respective terminals

**Stop Docker Containers**:
```bash
docker stop event-ticketing-postgres event-ticketing-redis
```

**Remove Docker Containers**:
```bash
docker rm event-ticketing-postgres event-ticketing-redis
```

## Next Steps

- Run database migrations
- Seed initial data (if applicable)
- Configure Stripe test keys
- Set up JWT secret key
- Start coding!


