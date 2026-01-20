# Quick Start Guide

Simple commands to run the project locally.

## Prerequisites

- .NET 8 SDK installed
- Node.js 18+ installed
- Docker Desktop installed and running

## Quick Commands

### 1. Setup Infrastructure (PostgreSQL + Redis)

**Windows (PowerShell):**
```powershell
.\scripts\setup-local.ps1
```

**Linux/Mac (Bash):**
```bash
chmod +x scripts/*.sh
./scripts/setup-local.sh
```

**Or manually with Docker:**
```bash
# PostgreSQL
docker run -d --name event-ticketing-postgres -p 5432:5432 -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=EventTicketingPlatform postgres:15-alpine

# Redis
docker run -d --name event-ticketing-redis -p 6379:6379 redis:7-alpine
```

### 2. Start Backend

**Windows (PowerShell):**
```powershell
.\scripts\start-backend.ps1
```

**Linux/Mac (Bash):**
```bash
./scripts/start-backend.sh
```

**Or manually:**
```powershell
# Windows PowerShell
cd src/Host
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run
```

```bash
# Linux/Mac Bash
cd src/Host
export ASPNETCORE_ENVIRONMENT=Development
dotnet run
```

**Backend runs at:** `http://localhost:5134`
**Swagger UI:** `http://localhost:5134/swagger`

### 3. Start Frontend

**Windows (PowerShell):**
```powershell
.\scripts\start-frontend.ps1
```

**Linux/Mac (Bash):**
```bash
./scripts/start-frontend.sh
```

**Or manually:**
```powershell
# Windows PowerShell
cd frontend
$env:NEXT_PUBLIC_API_URL="http://localhost:5134"
npm run dev
```

```bash
# Linux/Mac Bash
cd frontend
export NEXT_PUBLIC_API_URL=http://localhost:5134
npm run dev
```

**Frontend runs at:** `http://localhost:3000`

## All-in-One Commands

### Windows (PowerShell) - Run in separate terminals:

**Terminal 1 - Backend:**
```powershell
cd src/Host; $env:ASPNETCORE_ENVIRONMENT="Development"; dotnet run
```

**Terminal 2 - Frontend:**
```powershell
cd frontend; $env:NEXT_PUBLIC_API_URL="http://localhost:5134"; npm run dev
```

### Linux/Mac (Bash) - Run in separate terminals:

**Terminal 1 - Backend:**
```bash
cd src/Host && export ASPNETCORE_ENVIRONMENT=Development && dotnet run
```

**Terminal 2 - Frontend:**
```bash
cd frontend && export NEXT_PUBLIC_API_URL=http://localhost:5134 && npm run dev
```

## Verify Setup

1. **Check PostgreSQL:**
   ```bash
   docker exec -it event-ticketing-postgres psql -U postgres -d EventTicketingPlatform -c "SELECT 1;"
   ```

2. **Check Redis:**
   ```bash
   docker exec -it event-ticketing-redis redis-cli ping
   ```

3. **Check Backend:**
   ```bash
   curl http://localhost:5134/health
   ```

4. **Check Frontend:**
   ```bash
   curl http://localhost:3000
   ```

## Troubleshooting

### Port Already in Use

**Backend (change port):**
Edit `src/Host/Properties/launchSettings.json` and change the port.

**Frontend (change port):**
```bash
cd frontend
npm run dev -- -p 3001
```

### Database Connection Error

Make sure PostgreSQL is running:
```bash
docker ps | grep postgres
docker start event-ticketing-postgres
```

### Redis Connection Error

Make sure Redis is running:
```bash
docker ps | grep redis
docker start event-ticketing-redis
```

## Stop Services

- **Backend/Frontend**: Press `Ctrl+C` in terminal
- **Docker Containers**: `docker stop event-ticketing-postgres event-ticketing-redis`


