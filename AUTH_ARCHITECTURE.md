# Authentication & Authorization Architecture

## Overview

This document explains the authentication and authorization system for the Event Ticketing Platform, implementing a production-grade RBAC (Role-Based Access Control) system with permission-based authorization.

---

## Core Concepts

### 1. Permission-Based Authorization (Not Role Checks)

**Key Principle**: We check **permissions**, not roles directly.

**Why?**
- **Flexibility**: Roles can be changed without code changes
- **Granularity**: Fine-grained access control
- **Maintainability**: Permissions are centralized and versioned
- **Scalability**: Easy to add new permissions without modifying code

**Example:**
```csharp
// ❌ BAD: Direct role check
if (user.Role == "ADMIN") { ... }

// ✅ GOOD: Permission check
if (await _authorizationService.HasPermissionAsync(user, "events.approve")) { ... }
```

### 2. Permission Registry

A **central registry** of all permissions in the system:

```csharp
public static class Permissions
{
    // Events
    public const string EventsRead = "events.read";
    public const string EventsCreate = "events.create";
    public const string EventsUpdate = "events.update";
    public const string EventsDelete = "events.delete";
    public const string EventsApprove = "events.approve";
    
    // Bookings
    public const string BookingsCreate = "bookings.create";
    public const string BookingsReadOwn = "bookings.read.own";
    public const string BookingsReadAll = "bookings.read.all";
    public const string BookingsCancel = "bookings.cancel";
    
    // Organizers
    public const string OrganizersVerify = "organizers.verify";
    public const string OrganizersRead = "organizers.read";
    
    // Analytics
    public const string AnalyticsReadOwn = "analytics.read.own";
    public const string AnalyticsReadGlobal = "analytics.read.global";
    
    // Admin
    public const string AdminFullAccess = "admin.full.access";
    public const string AdminUsersManage = "admin.users.manage";
    public const string AdminRolesManage = "admin.roles.manage";
}
```

### 3. Role-Permission Mapping

Roles are mapped to permissions via database:

```
Role: USER
├── events.read
├── events.create
├── bookings.create
└── bookings.read.own

Role: ORGANIZER
├── events.read
├── events.create
├── events.update
├── events.delete
├── bookings.read.all
└── analytics.read.own

Role: ADMIN
├── [All permissions]

Role: SUB_ADMIN
├── events.read
├── events.approve
├── organizers.verify
└── analytics.read.global
```

### 4. Policy-Based Authorization

ASP.NET Core policies map to permissions:

```csharp
// Policy registration
services.AddAuthorization(options =>
{
    options.AddPolicy("EventsApprove", policy => 
        policy.RequirePermission("events.approve"));
    
    options.AddPolicy("OrganizersVerify", policy => 
        policy.RequirePermission("organizers.verify"));
});

// Usage in controllers
[Authorize(Policy = "EventsApprove")]
public async Task<IActionResult> ApproveEvent(Guid id) { ... }
```

---

## Architecture Layers

### Domain Layer (`Auth.Domain`)

**Entities:**
- `User` - User account entity
- `Role` - Role entity (USER, ORGANIZER, ADMIN, SUB_ADMIN)
- `Permission` - Permission entity (events.read, etc.)
- `RolePermission` - Many-to-many mapping
- `UserRole` - User-Role assignment
- `RefreshToken` - Refresh token entity

**Value Objects:**
- `Email` - Email value object with validation
- `PasswordHash` - Password hash wrapper

**Domain Events:**
- `UserRegisteredEvent`
- `UserLoggedInEvent`
- `RefreshTokenRotatedEvent`

**Interfaces:**
- `IPermissionRegistry` - Permission registry interface
- `IPasswordHasher` - Password hashing interface
- `ITokenGenerator` - Token generation interface

### Application Layer (`Auth.Application`)

**Commands:**
- `RegisterCommand` - User registration
- `LoginCommand` - User login
- `RefreshTokenCommand` - Refresh access token
- `LogoutCommand` - Logout (revoke refresh token)

**Queries:**
- `GetUserPermissionsQuery` - Get user's permissions
- `GetUserRolesQuery` - Get user's roles

**DTOs:**
- `LoginRequestDto`
- `LoginResponseDto` (access token + refresh token)
- `RegisterRequestDto`
- `RegisterResponseDto`
- `RefreshTokenRequestDto`
- `RefreshTokenResponseDto`

**Services:**
- `IAuthorizationService` - Permission checking service
- `IJwtTokenService` - JWT token generation/validation

### Infrastructure Layer (`Auth.Infrastructure`)

**Persistence:**
- `AuthDbContext` - EF Core DbContext (schema: `auth`)
- `UserRepository` - User repository
- `RoleRepository` - Role repository
- `RefreshTokenRepository` - Refresh token repository

**Services:**
- `PasswordHasher` - BCrypt password hashing implementation
- `JwtTokenService` - JWT token generation/validation
- `PermissionRegistry` - Permission registry implementation
- `AuthorizationService` - Permission checking implementation

**Migrations:**
- Initial migration with roles, permissions, and mappings

### API Layer (`Auth.API`)

**Controllers:**
- `AuthController` - Authentication endpoints
  - `POST /api/auth/register` - Register
  - `POST /api/auth/login` - Login
  - `POST /api/auth/refresh` - Refresh token
  - `POST /api/auth/logout` - Logout
  - `GET /api/auth/me` - Get current user

**Middleware:**
- JWT authentication middleware (built-in)
- Custom authorization middleware (if needed)

**Filters:**
- `PermissionAuthorizationFilter` - Permission-based authorization filter

**Policies:**
- All policies registered in `Program.cs`

---

## Token Strategy

### JWT Access Token

**Structure:**
```json
{
  "sub": "user-id",
  "email": "user@example.com",
  "roles": ["USER"],
  "permissions": ["events.read", "events.create"],
  "exp": 1234567890,
  "iat": 1234567890
}
```

**Properties:**
- **Lifetime**: 15 minutes (short-lived)
- **Algorithm**: HS256 (symmetric)
- **Storage**: Memory (not localStorage)
- **Claims**: User ID, Email, Roles, Permissions

### Refresh Token

**Structure:**
- **Type**: Random GUID + User ID + Expiry
- **Lifetime**: 7 days
- **Storage**: HttpOnly cookie (secure)
- **Rotation**: New refresh token on each use
- **Revocation**: Stored in database, can be revoked

**Flow:**
```
1. User logs in → Access Token (15min) + Refresh Token (7 days)
2. Access token expires → Use refresh token to get new access token
3. Refresh token used → New access token + New refresh token (rotation)
4. User logs out → Refresh token revoked in database
```

### Token Rotation

**Why?**
- Security: Limits token reuse window
- Detection: Compromised tokens detected faster

**How:**
1. User sends refresh token
2. Validate refresh token
3. Revoke old refresh token
4. Generate new access token + new refresh token
5. Return both tokens

---

## Password Security

### Hashing Algorithm: BCrypt

**Why BCrypt?**
- Industry standard
- Adaptive (cost factor increases with time)
- Salted automatically
- Resistant to rainbow tables

**Implementation:**
```csharp
// Hash password
string hash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);

// Verify password
bool isValid = BCrypt.Net.BCrypt.Verify(password, hash);
```

**Work Factor**: 12 (good balance of security vs performance)

---

## Database Schema

### Tables (Schema: `auth`)

**Users**
```
- Id (Guid, PK)
- Email (string, unique, indexed)
- PasswordHash (string)
- EmailVerified (bool)
- CreatedAt (DateTime)
- UpdatedAt (DateTime?)
```

**Roles**
```
- Id (Guid, PK)
- Name (string, unique) - USER, ORGANIZER, ADMIN, SUB_ADMIN
- Description (string)
- CreatedAt (DateTime)
```

**Permissions**
```
- Id (Guid, PK)
- Name (string, unique) - events.read, events.create, etc.
- Description (string)
- CreatedAt (DateTime)
```

**RolePermissions** (Many-to-Many)
```
- RoleId (Guid, FK)
- PermissionId (Guid, FK)
- CreatedAt (DateTime)
```

**UserRoles** (Many-to-Many)
```
- UserId (Guid, FK)
- RoleId (Guid, FK)
- CreatedAt (DateTime)
```

**RefreshTokens**
```
- Id (Guid, PK)
- UserId (Guid, FK)
- Token (string, unique, indexed)
- ExpiresAt (DateTime, indexed)
- RevokedAt (DateTime?)
- ReplacedByToken (Guid?, FK) - For rotation tracking
- CreatedAt (DateTime)
```

---

## Authorization Flow

### 1. Permission Check Flow

```
Request → JWT Middleware → Extract Claims → Authorization Middleware
    ↓
Check Permission in Claims → Has Permission? → Allow/Deny
```

### 2. Policy Evaluation

```
[Authorize(Policy = "EventsApprove")]
    ↓
Policy Handler: RequirePermission("events.approve")
    ↓
Check User Claims: permissions.Contains("events.approve")
    ↓
Allow or Deny
```

### 3. Custom Authorization Filter

For complex scenarios:
```csharp
public class PermissionAuthorizationFilter : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        var requiredPermission = GetPermissionFromAttribute(context);
        
        if (!user.HasPermission(requiredPermission))
        {
            context.Result = new ForbidResult();
        }
    }
}
```

---

## Seeding Strategy

### Default Roles & Permissions

**On Application Start:**
1. Check if roles exist
2. If not, seed:
   - Roles: USER, ORGANIZER, ADMIN, SUB_ADMIN
   - Permissions: All permissions from registry
   - Role-Permission mappings: As defined

**Seed Data:**
```csharp
// Roles
USER → [events.read, events.create, bookings.create, bookings.read.own]
ORGANIZER → [events.read, events.create, events.update, events.delete, bookings.read.all, analytics.read.own]
ADMIN → [All permissions]
SUB_ADMIN → [events.read, events.approve, organizers.verify, analytics.read.global]
```

---

## API Endpoints

### Authentication Endpoints

**POST /api/auth/register**
```json
Request:
{
  "email": "user@example.com",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}

Response:
{
  "userId": "guid",
  "email": "user@example.com",
  "message": "Registration successful"
}
```

**POST /api/auth/login**
```json
Request:
{
  "email": "user@example.com",
  "password": "SecurePassword123!"
}

Response:
{
  "accessToken": "jwt-token",
  "refreshToken": "refresh-token",
  "expiresIn": 900, // seconds
  "user": {
    "id": "guid",
    "email": "user@example.com",
    "roles": ["USER"]
  }
}
```

**POST /api/auth/refresh**
```json
Request:
{
  "refreshToken": "refresh-token"
}

Response:
{
  "accessToken": "new-jwt-token",
  "refreshToken": "new-refresh-token",
  "expiresIn": 900
}
```

**POST /api/auth/logout**
```json
Request:
{
  "refreshToken": "refresh-token"
}

Response:
{
  "message": "Logged out successfully"
}
```

**GET /api/auth/me**
```json
Response:
{
  "id": "guid",
  "email": "user@example.com",
  "roles": ["USER"],
  "permissions": ["events.read", "events.create"]
}
```

---

## Frontend Architecture

### Auth Service

**Location**: `frontend/src/lib/auth/auth-service.ts`

**Methods:**
- `login(email, password)` - Login and store tokens
- `logout()` - Clear tokens and redirect
- `refreshToken()` - Refresh access token
- `getAccessToken()` - Get current access token
- `isAuthenticated()` - Check if user is authenticated
- `getUserRoles()` - Get user roles from token

### Token Storage Strategy

**Access Token:**
- Stored in memory (React state)
- Not in localStorage (XSS protection)
- Sent in Authorization header

**Refresh Token:**
- Stored in HttpOnly cookie (set by backend)
- Not accessible via JavaScript (XSS protection)
- Sent automatically with requests

### Route Protection

**Middleware**: `frontend/src/middleware.ts`
- Check authentication
- Redirect to login if not authenticated
- Check role-based access

**Protected Routes:**
```typescript
// app/(user)/dashboard/page.tsx
export default function UserDashboard() {
  // Protected by middleware
}

// app/(organizer)/dashboard/page.tsx
export default function OrganizerDashboard() {
  // Protected by middleware + role check
}
```

### Login Page

**Location**: `frontend/app/(public)/login/page.tsx`
- Email/password form
- Error handling
- Redirect after login

---

## Security Considerations

### 1. Password Security
- ✅ BCrypt hashing (work factor 12)
- ✅ Password strength requirements
- ✅ No password in logs/errors

### 2. Token Security
- ✅ Short-lived access tokens (15 min)
- ✅ Refresh token rotation
- ✅ HttpOnly cookies for refresh tokens
- ✅ Token revocation on logout
- ✅ Secure token storage

### 3. API Security
- ✅ HTTPS only (production)
- ✅ CORS configuration
- ✅ Rate limiting (future)
- ✅ Input validation
- ✅ SQL injection protection (EF Core)

### 4. Authorization Security
- ✅ Permission-based (not role checks)
- ✅ Centralized permission registry
- ✅ Policy-based authorization
- ✅ Claims-based authentication

---

## Implementation Plan

### Phase 1: Domain Layer
1. Create entities (User, Role, Permission, etc.)
2. Create value objects (Email, PasswordHash)
3. Create domain events
4. Create domain interfaces

### Phase 2: Application Layer
1. Create commands (Register, Login, Refresh, Logout)
2. Create queries (GetUserPermissions, etc.)
3. Create DTOs
4. Create validators
5. Create AutoMapper profiles

### Phase 3: Infrastructure Layer
1. Create DbContext
2. Create repositories
3. Implement password hasher (BCrypt)
4. Implement JWT token service
5. Implement permission registry
6. Implement authorization service
7. Create migrations
8. Create seed data

### Phase 4: API Layer
1. Create AuthController
2. Register JWT authentication
3. Register authorization policies
4. Create authorization filters
5. Configure CORS

### Phase 5: Frontend
1. Create auth service
2. Create login page
3. Create route protection middleware
4. Update dashboard routing

---

## Testing Strategy

### Unit Tests
- Password hashing/verification
- Token generation/validation
- Permission checking
- Command/Query handlers

### Integration Tests
- Register flow
- Login flow
- Refresh token flow
- Logout flow
- Permission-based authorization

### E2E Tests
- Complete auth flow
- Role-based routing
- Permission-based access

---

## Summary

This architecture provides:

✅ **Permission-Based Authorization**: Check permissions, not roles  
✅ **Central Permission Registry**: Single source of truth  
✅ **Policy-Based Authorization**: ASP.NET Core policies  
✅ **Secure Token Strategy**: JWT + Refresh tokens with rotation  
✅ **Password Security**: BCrypt hashing  
✅ **Clean Architecture**: Strict layer separation  
✅ **Production-Ready**: Industry-standard security practices  

---

**Ready to implement?** This architecture ensures:
- No cross-module dependencies
- Clean separation of concerns
- Scalable permission system
- Secure authentication flow
- Production-grade security


