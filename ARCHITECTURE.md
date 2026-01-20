# Event Ticketing Platform - Architecture Documentation

## Overview

This document provides a comprehensive explanation of the solution structure, architectural decisions, and design patterns used in the Event Ticketing Platform.

## Table of Contents

1. [Architecture Pattern](#architecture-pattern)
2. [Solution Structure](#solution-structure)
3. [Module Structure](#module-structure)
4. [Dependency Flow](#dependency-flow)
5. [Database Strategy](#database-strategy)
6. [Technology Stack](#technology-stack)
7. [Key Patterns](#key-patterns)
8. [Project References](#project-references)
9. [Module Communication](#module-communication)
10. [Future Microservice Extraction](#future-microservice-extraction)

---

## Architecture Pattern

### Modular Monolith + Clean Architecture

The solution follows a **Modular Monolith** pattern combined with **Clean Architecture** principles:

- **Modular Monolith**: All modules run in a single process but are architecturally separated
- **Clean Architecture**: Dependencies point inward (API → Application → Domain)
- **Schema-per-module**: Each module owns its database schema
- **No cross-module database access**: Modules communicate via events/APIs only

### Benefits

1. **Independence**: Each module can be developed, tested, and deployed independently
2. **Future-ready**: Modules can be extracted as microservices without major refactoring
3. **Clear boundaries**: Explicit module boundaries prevent coupling
4. **Testability**: Each layer can be tested in isolation

---

## Solution Structure

```
EventTicketingPlatform/
├── src/
│   ├── Host/                          # API Gateway / Composition Root
│   │   └── Host.csproj                # Main entry point, wires all modules
│   │
│   ├── Modules/                       # Business modules (8 modules)
│   │   ├── Auth/                      # Authentication & Authorization
│   │   ├── Users/                     # User management
│   │   ├── Events/                    # Event management
│   │   ├── Bookings/                  # Booking management
│   │   ├── Payments/                  # Payment processing
│   │   ├── Notifications/             # Notification service
│   │   ├── Analytics/                 # Analytics & reporting
│   │   └── Admin/                     # Admin operations
│   │
│   └── Shared/                        # Shared projects
│       ├── SharedKernel/              # Base entities, interfaces, common types
│       ├── Infrastructure/            # Cross-cutting infrastructure
│       └── Observability/             # Logging, tracing abstractions
│
├── tests/                            # Test projects (to be added)
└── frontend/                          # Next.js frontend application
```

---

## Module Structure

Each module follows the same Clean Architecture structure:

```
ModuleName/
├── ModuleName.Domain/                 # Domain Layer
│   ├── Entities/                     # Domain entities (inherit BaseEntity)
│   ├── ValueObjects/                 # Value objects
│   ├── DomainEvents/                 # Domain events (implement IDomainEvent)
│   └── Interfaces/                   # Domain interfaces
│
├── ModuleName.Application/            # Application Layer
│   ├── Commands/                     # CQRS Commands
│   ├── Queries/                      # CQRS Queries
│   ├── Handlers/                     # Command/Query handlers (MediatR)
│   ├── DTOs/                         # Data Transfer Objects
│   ├── Mappings/                     # AutoMapper profiles
│   └── Validators/                   # FluentValidation validators
│
├── ModuleName.Infrastructure/        # Infrastructure Layer
│   ├── Persistence/                   # DbContext (schema-per-module)
│   ├── Repositories/                 # Repository implementations
│   ├── UnitOfWork/                   # Unit of Work implementation
│   └── ExternalServices/             # External service integrations
│
└── ModuleName.API/                    # API Layer
    ├── Controllers/                   # API controllers
    ├── Program.cs                     # Module-specific configuration
    └── appsettings.json              # Module-specific settings
```

### Layer Responsibilities

#### 1. Domain Layer (`*.Domain`)
- **Purpose**: Core business logic, entities, and domain rules
- **Dependencies**: Only `SharedKernel`
- **Contains**:
  - Entities (inherit from `BaseEntity`)
  - Value Objects
  - Domain Events (implement `IDomainEvent`)
  - Domain interfaces
- **No dependencies** on Application, Infrastructure, or API layers

#### 2. Application Layer (`*.Application`)
- **Purpose**: Use cases, business workflows, orchestration
- **Dependencies**: `Domain`, `SharedKernel`
- **Contains**:
  - Commands & Queries (CQRS via MediatR)
  - Command/Query Handlers
  - DTOs
  - AutoMapper profiles
  - FluentValidation validators
- **No dependencies** on Infrastructure or API layers

#### 3. Infrastructure Layer (`*.Infrastructure`)
- **Purpose**: Data access, external services, technical implementations
- **Dependencies**: `Domain`, `Application`, `SharedKernel`, `Infrastructure` (shared)
- **Contains**:
  - DbContext (schema-per-module)
  - Repository implementations
  - Unit of Work implementation
  - External service integrations
- **Implements** interfaces defined in Domain/Application layers

#### 4. API Layer (`*.API`)
- **Purpose**: HTTP endpoints, request/response handling
- **Dependencies**: `Application`, `Infrastructure`, `Domain`, `SharedKernel`
- **Contains**:
  - Controllers
  - API endpoints
  - Request/Response models
- **Thin layer** that delegates to Application layer

---

## Dependency Flow

```
┌─────────────────────────────────────────────────────────┐
│                      API Layer                          │
│  (Controllers, Endpoints, Request/Response Models)      │
└────────────────────┬────────────────────────────────────┘
                     │ depends on
┌────────────────────▼────────────────────────────────────┐
│                 Application Layer                       │
│  (Commands, Queries, Handlers, DTOs, Validators)       │
└────────────────────┬────────────────────────────────────┘
                     │ depends on
┌────────────────────▼────────────────────────────────────┐
│                    Domain Layer                         │
│  (Entities, Value Objects, Domain Events, Interfaces)  │
└────────────────────┬────────────────────────────────────┘
                     │ depends on
┌────────────────────▼────────────────────────────────────┐
│                  SharedKernel                           │
│  (BaseEntity, IRepository, IUnitOfWork, IDomainEvent)  │
└─────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────┐
│              Infrastructure Layer                       │
│  (DbContext, Repositories, External Services)           │
│  Implements interfaces from Domain/Application          │
└─────────────────────────────────────────────────────────┘
```

**Key Rule**: Dependencies point **inward**. Outer layers depend on inner layers, never the reverse.

---

## Database Strategy

### Schema-per-Module

Each module has its own database schema:

- `auth` - Authentication & authorization data
- `users` - User management data
- `events` - Event management data
- `bookings` - Booking data
- `payments` - Payment data
- `notifications` - Notification data
- `analytics` - Analytics data
- `admin` - Admin operations data

### Technology Choices

- **EF Core**: Standard CRUD operations, migrations, change tracking
- **Dapper**: Hot paths, performance-critical queries, complex SQL
- **PostgreSQL**: Primary database (via Npgsql provider)

### No Cross-Module Database Access

Modules **cannot** directly access other modules' databases. Communication happens via:
1. **Domain Events** (in-process)
2. **API calls** (HTTP)
3. **Message queues** (future)

---

## Technology Stack

### Backend (.NET 8)

| Component | Technology | Purpose |
|-----------|-----------|---------|
| Framework | ASP.NET Core 8.0 | Web API framework |
| ORM | Entity Framework Core 8.0 | Standard data access |
| Database Provider | Npgsql 8.0 | PostgreSQL connectivity |
| Micro-ORM | Dapper 2.1 | Performance-critical queries |
| CQRS | MediatR 12.2 | Command/Query separation |
| Mapping | AutoMapper 13.0 | Object-to-object mapping |
| Validation | FluentValidation 11.9 | Input validation |
| Caching | Redis (StackExchange.Redis) | Distributed caching |
| Health Checks | ASP.NET Core Health Checks | System health monitoring |

### Frontend (Next.js)

| Component | Technology | Purpose |
|-----------|-----------|---------|
| Framework | Next.js 14 (App Router) | React framework |
| Language | TypeScript 5 | Type safety |
| Styling | Tailwind CSS 3.3 | Utility-first CSS |

---

## Key Patterns

### 1. CQRS (Command Query Responsibility Segregation)

- **Commands**: Modify state (Create, Update, Delete)
- **Queries**: Read data (Get, List, Search)
- **Implementation**: MediatR handlers

**Example Structure:**
```
Application/
├── Commands/
│   ├── CreateEvent/
│   │   ├── CreateEventCommand.cs
│   │   ├── CreateEventCommandHandler.cs
│   │   └── CreateEventCommandValidator.cs
│   └── UpdateEvent/
└── Queries/
    ├── GetEventById/
    └── ListEvents/
```

### 2. Repository Pattern

- **Interface**: Defined in Domain or Application layer
- **Implementation**: In Infrastructure layer
- **Purpose**: Abstract data access logic

**Example:**
```csharp
// Domain/Interfaces/IEventRepository.cs
public interface IEventRepository : IRepository<Event>
{
    Task<Event?> GetBySlugAsync(string slug, CancellationToken ct);
}

// Infrastructure/Repositories/EventRepository.cs
public class EventRepository : IEventRepository
{
    // Implementation
}
```

### 3. Unit of Work Pattern

- **Purpose**: Manage transactions across multiple repositories
- **Interface**: `IUnitOfWork` in SharedKernel
- **Implementation**: Per-module in Infrastructure

### 4. Result Pattern

- **Purpose**: Return operation outcomes with success/failure
- **Location**: `SharedKernel/Common/Result.cs`
- **Usage**: Commands/Queries return `Result<T>` instead of throwing exceptions

### 5. Domain Events

- **Purpose**: Inter-module communication (in-process)
- **Interface**: `IDomainEvent` in SharedKernel
- **Implementation**: Domain events in Domain layer

### 6. Dependency Injection

- **Pattern**: Constructor injection throughout
- **Container**: Built-in ASP.NET Core DI
- **Lifetime**: Scoped (per request) for most services

---

## Project References

### Module Dependencies

Each module follows this reference pattern:

```
ModuleName.API
├── → ModuleName.Application
├── → ModuleName.Infrastructure
├── → ModuleName.Domain
└── → SharedKernel

ModuleName.Application
├── → ModuleName.Domain
└── → SharedKernel

ModuleName.Infrastructure
├── → ModuleName.Domain
├── → ModuleName.Application
├── → SharedKernel
└── → Infrastructure (shared)

ModuleName.Domain
└── → SharedKernel (only)
```

### Shared Projects

```
SharedKernel
└── (no dependencies)

Infrastructure
└── → SharedKernel

Observability
└── → SharedKernel

Host
├── → All Module.API projects
└── → Infrastructure (shared)
```

---

## Module Communication

### Current (In-Process)

1. **Domain Events**: Modules publish domain events, other modules subscribe
2. **Direct API Calls**: Modules call other modules' APIs via HTTP

### Future (Microservices)

1. **Message Queues**: RabbitMQ, Azure Service Bus, etc.
2. **Event Bus**: Distributed event publishing
3. **API Gateway**: Centralized routing

---

## Future Microservice Extraction

### Extraction Readiness

Each module is designed to be extracted as a microservice:

✅ **Independent Database Schema**: Each module owns its schema  
✅ **Self-Contained Domain Logic**: No cross-module domain dependencies  
✅ **Clear API Boundaries**: Well-defined API contracts  
✅ **No Direct Database Dependencies**: Modules don't access other modules' databases  
✅ **Event-Driven Communication**: Domain events enable async communication  

### Extraction Steps (Future)

1. Extract module to separate solution
2. Add API Gateway routing
3. Replace in-process events with message queue
4. Deploy as independent service
5. Update other modules to use new service endpoint

---

## Global Exception Handling

### Middleware

- **Location**: `Infrastructure/Middleware/GlobalExceptionHandlerMiddleware.cs`
- **Purpose**: Catch unhandled exceptions and return consistent error responses
- **Registration**: In `Host/Program.cs` via `app.UseGlobalExceptionHandler()`

### Error Response Format

```json
{
  "statusCode": 500,
  "message": "Error message",
  "requestId": "trace-id",
  "timestamp": "2024-01-01T00:00:00Z"
}
```

---

## Health Checks

### Endpoint

- **URL**: `/health`
- **Purpose**: System health monitoring
- **Implementation**: ASP.NET Core Health Checks

### Current Checks

- `self`: Basic application health

### Future Checks

- Database connectivity
- Redis connectivity
- External service health

---

## Next Steps

1. ✅ Solution structure created
2. ✅ Project references configured
3. ✅ Base abstractions in place
4. ⏳ Implement domain entities
5. ⏳ Set up database migrations
6. ⏳ Configure Redis connection
7. ⏳ Implement authentication/authorization
8. ⏳ Add logging and tracing
9. ⏳ Create test projects

---

## Summary

This architecture provides:

- **Modularity**: Clear module boundaries
- **Scalability**: Ready for microservice extraction
- **Maintainability**: Clean separation of concerns
- **Testability**: Each layer can be tested independently
- **Flexibility**: Easy to add new modules or modify existing ones

The structure follows enterprise best practices and is production-ready for gradual feature implementation.


