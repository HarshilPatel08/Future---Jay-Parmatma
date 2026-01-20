# Security, Compliance & Abuse Protection

This document outlines the security measures implemented in the Event Ticketing Platform.

## Security Headers

The platform implements comprehensive security headers via `SecurityHeadersMiddleware`:

- **HSTS (HTTP Strict Transport Security)**: Forces HTTPS connections
- **X-Content-Type-Options**: Prevents MIME type sniffing
- **X-Frame-Options**: Prevents clickjacking attacks
- **X-XSS-Protection**: Legacy XSS protection
- **Referrer-Policy**: Controls referrer information
- **Permissions-Policy**: Restricts browser features
- **Content-Security-Policy**: Controls resource loading

### Configuration

Security headers are configured in `appsettings.json`:

```json
{
  "Security": {
    "Headers": {
      "EnableHsts": true,
      "HstsMaxAge": 31536000,
      "EnableContentSecurityPolicy": true,
      "ContentSecurityPolicy": "default-src 'self'; script-src 'self' 'unsafe-inline'; ..."
    }
  }
}
```

## Input Sanitization

`InputSanitizationMiddleware` sanitizes all POST/PUT/PATCH requests to prevent:
- XSS attacks (script tags, javascript: URLs, event handlers)
- Injection attacks (iframe, object, embed tags)

Dangerous patterns are detected and requests are rejected with HTTP 400.

## Cookie Security

All cookies are configured with:
- `HttpOnly`: Prevents JavaScript access
- `Secure`: Only sent over HTTPS
- `SameSite=Strict`: Prevents CSRF attacks

## CSRF Protection

CSRF protection is implemented via ASP.NET Core Antiforgery middleware for state-changing endpoints.

## Authentication Protection

### Rate Limiting

Login endpoints have strict rate limiting:
- **Per IP**: 5 requests per 15 minutes
- **Per User**: 10 requests per 15 minutes

### Brute Force Protection

`BruteForceProtectionService` tracks failed login attempts:
- **Max Failed Attempts**: 5 (configurable)
- **Lockout Duration**: 30 minutes (configurable)
- **Window**: 15 minutes (configurable)

Failed attempts are tracked in Redis with automatic expiration.

### Account Lockout

When threshold is exceeded:
1. Account is locked for configured duration
2. Security alert is logged
3. All login attempts are rejected

## Admin Audit Log

All admin actions are logged to an immutable audit log:

### Actions Logged
- Event approval/rejection
- User block/unblock
- Payment refunds
- Other administrative actions

### Audit Log Schema

```csharp
public class AdminAuditLog
{
    public Guid ActorId { get; }
    public string ActorEmail { get; }
    public string Action { get; } // approve, reject, block, unblock, refund
    public string TargetType { get; } // Event, User, Payment, Booking
    public Guid TargetId { get; }
    public string? Reason { get; }
    public string? AdditionalData { get; } // JSON
    public string IpAddress { get; }
    public string UserAgent { get; }
    public DateTime Timestamp { get; }
}
```

### Immutability

- Audit logs are stored in a separate database schema (`audit`)
- No update or delete operations are allowed
- Indexed for efficient querying

## Payment Security

### Stripe Webhook Protection

1. **Signature Verification**: All webhooks are verified using Stripe signature
2. **Replay Protection**: Webhook event IDs are tracked to prevent duplicate processing
3. **Idempotency**: All payment operations are idempotent

### Payment Anomaly Detection

- Unusual payment patterns trigger security alerts
- Failed payment attempts are logged
- Refund operations are audited

## Log Redaction

`LogRedactionEnricher` automatically redacts sensitive data from logs:

### Redacted Fields
- Passwords
- Tokens/Secrets
- API Keys
- Credit Card Numbers
- SSN
- Email Addresses (partial)

### Patterns Detected
- Email addresses: `user@example.com` → `[EMAIL_REDACTED]`
- Credit cards: `1234-5678-9012-3456` → `[CARD_REDACTED]`
- SSN: `123-45-6789` → `[SSN_REDACTED]`

## Security Alerts

`SecurityAlertsService` sends alerts for:
- Failed login attempts (threshold exceeded)
- Account lockouts
- Blocked users
- Payment abuse patterns
- Admin actions (critical)

### Alert Destinations
- Application logs (Serilog)
- Email/SMS (configurable)
- SIEM systems (configurable)
- Slack/Discord webhooks (configurable)

## Data & Compliance

### PII Classification

The following are classified as PII:
- Email addresses
- Phone numbers
- Physical addresses
- Payment information
- User IDs

### Data Minimization

- Only necessary data is collected
- Data retention policies enforced
- Automatic cleanup of expired data

### GDPR Readiness

- Data deletion hooks (placeholder)
- Consent tracking (placeholder)
- Right to access/portability (placeholder)

## Configuration

### appsettings.json

```json
{
  "Security": {
    "BruteForceProtection": {
      "MaxFailedAttempts": 5,
      "WindowMinutes": 15,
      "LockoutDurationMinutes": 30
    },
    "RateLimiting": {
      "Login": {
        "PerIp": {
          "PermitLimit": 5,
          "WindowMinutes": 15
        },
        "PerUser": {
          "PermitLimit": 10,
          "WindowMinutes": 15
        }
      }
    }
  }
}
```

## Implementation Notes

### Middleware Order

Security middleware must be registered in the correct order:

1. Correlation ID
2. Global Exception Handler
3. Security Headers
4. Input Sanitization
5. Rate Limiting
6. Authentication
7. Authorization

### Database Migrations

Audit log schema requires migration:

```bash
dotnet ef migrations add AddAdminAuditLog --context AuditDbContext
```

## Monitoring

Security events are monitored via:
- Application logs (structured logging)
- Metrics (Prometheus)
- Distributed tracing (OpenTelemetry)
- Health checks

## Best Practices

1. **Never log sensitive data** - Use log redaction
2. **Always validate input** - Use FluentValidation + sanitization
3. **Use HTTPS everywhere** - HSTS enforces this
4. **Monitor audit logs** - Regular review of admin actions
5. **Rate limit aggressively** - Especially for auth endpoints
6. **Keep dependencies updated** - Regular security patches

## Incident Response

In case of security incident:

1. Check audit logs for suspicious activity
2. Review security alerts
3. Check rate limiting violations
4. Review failed login attempts
5. Check for unusual payment patterns

## Compliance

- **OWASP Top 10**: All vulnerabilities addressed
- **CWE**: Common Weakness Enumeration covered
- **GDPR**: Basic compliance hooks in place
- **PCI DSS**: Payment data handling compliant


