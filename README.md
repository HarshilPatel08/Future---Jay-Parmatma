# Event Ticketing Platform

Enterprise-grade event & ticketing platform built with Clean Architecture and Modular Monolith patterns.

## Architecture Overview

📖 **For detailed architecture documentation, see [ARCHITECTURE.md](./ARCHITECTURE.md)**

### Backend (.NET 8)

**Architecture Pattern:** Clean Architecture + Modular Monolith

**Key Principles:**
- **Schema-per-module:** Each module has its own DbContext and database schema
- **No cross-module database access:** Modules communicate via events/APIs only
- **Dependency Inversion:** Dependencies point inward (API → Application → Domain)
- **Future microservice-ready:** Modules can be extracted independently

### Project Structure

```
EventTicketingPlatform/
├── src/
│   ├── Modules/                    # Business modules (self-contained)
│   │   ├── Auth/                   # Authentication & Authorization
│   │   │   ├── Auth.Domain/        # Domain entities, value objects, domain events
│   │   │   ├── Auth.Application/   # Use cases, CQRS (MediatR), DTOs, mappings
│   │   │   ├── Auth.Infrastructure/# DbContext, repositories, external services
│   │   │   └── Auth.API/           # Controllers, API endpoints
│   │   ├── Users/                  # User management
│   │   ├── Events/                 # Event management
│   │   ├── Bookings/               # Booking management
│   │   ├── Payments/                # Payment processing
│   │   ├── Notifications/          # Notification service
│   │   ├── Analytics/              # Analytics & reporting
│   │   └── Admin/                  # Admin operations
│   ├── Shared/                     # Shared projects
│   │   ├── SharedKernel/           # Base entities, interfaces, common types
│   │   ├── Infrastructure/          # Cross-cutting infrastructure (Redis, etc.)
│   │   └── Observability/          # Logging, tracing abstractions
│   └── Host/                       # API Gateway / Composition Root
├── tests/                          # Test projects
└── frontend/                       # Next.js frontend application
```

### Module Structure (Each Module)

Each module follows Clean Architecture layers:

1. **Domain Layer** (`*.Domain`)
   - Entities (inherit from `BaseEntity`)
   - Value Objects
   - Domain Events (implement `IDomainEvent`)
   - Domain interfaces
   - **No dependencies** (except SharedKernel)

2. **Application Layer** (`*.Application`)
   - Commands & Queries (CQRS via MediatR)
   - Command/Query Handlers
   - DTOs
   - AutoMapper profiles
   - FluentValidation validators
   - **Dependencies:** Domain, SharedKernel

3. **Infrastructure Layer** (`*.Infrastructure`)
   - DbContext (schema-per-module)
   - Repository implementations
   - Unit of Work implementation
   - External service integrations
   - **Dependencies:** Domain, Application, SharedKernel, Infrastructure (shared)

4. **API Layer** (`*.API`)
   - Controllers
   - API endpoints
   - Request/Response models
   - **Dependencies:** Application, Infrastructure, Domain, SharedKernel

### Database Strategy

- **PostgreSQL** as the primary database
- **Schema-per-module:** Each module uses its own schema (e.g., `auth`, `users`, `events`)
- **EF Core** for standard operations
- **Dapper** for hot paths and performance-critical queries
- **No cross-module database access:** Modules communicate via events/APIs

### Technology Stack

**Backend:**
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8.0
- PostgreSQL (Npgsql)
- Dapper
- MediatR (CQRS)
- AutoMapper
- FluentValidation
- Redis (abstractions ready)

**Frontend:**
- Next.js 14 (App Router)
- TypeScript
- Tailwind CSS

### Key Patterns

1. **CQRS:** Commands and Queries separated via MediatR
2. **Repository Pattern:** Data access abstraction
3. **Unit of Work:** Transaction management
4. **Result Pattern:** Operation outcomes
5. **Domain Events:** Inter-module communication
6. **Dependency Injection:** Throughout all layers

### Getting Started

#### Backend

```bash
# Restore packages
dotnet restore

# Build solution
dotnet build

# Run Host project
cd src/Host
dotnet run
```

#### Frontend

```bash
cd frontend
npm install
npm run dev
```

### Health Checks

The Host project includes health check endpoints:
- `/health` - Overall health status

### Next Steps

1. Implement domain entities for each module
2. Set up database migrations
3. Configure Redis connection
4. Implement authentication/authorization
5. Add global exception handling middleware
6. Set up logging and tracing

### Module Communication

Modules communicate via:
1. **Domain Events** (in-process)
2. **API calls** (HTTP)
3. **Message queues** (future)

### Future Microservice Extraction

Each module is designed to be extracted as a microservice:
- Independent database schema
- Self-contained domain logic
- Clear API boundaries
- No direct database dependencies on other modules

---

**Note:** This is a skeleton structure. Business logic, entities, and implementations will be added in subsequent steps.

