# Alerting Documentation

This document describes all alerts configured for the Event Ticketing Platform.

## Alert Severity Levels

- **CRITICAL**: Immediate action required, service impact
- **WARNING**: Attention needed, potential service impact
- **INFO**: Informational, no immediate action required

## Alert Routing

### Critical Alerts
- **Channels**: Slack `#critical-alerts`, Email `oncall@`, PagerDuty
- **Response Time**: Immediate (< 5 minutes)
- **Examples**: Payment failures, Database down, Service unhealthy

### Warning Alerts
- **Channels**: Slack `#alerts`, Email `ops-team@`
- **Response Time**: < 15 minutes
- **Examples**: High latency, Booking conflicts, Rate limit abuse

### Info Alerts
- **Channels**: Slack `#alerts`
- **Response Time**: < 1 hour
- **Examples**: Admin actions, Deployment notifications

## API Alerts

### HighErrorRate
- **Severity**: CRITICAL
- **Threshold**: Error rate > 5% for 5 minutes
- **Action**: Check service health, review error logs
- **Runbook**: See Infrastructure Dashboard

### HighLatencyP95
- **Severity**: WARNING
- **Threshold**: P95 latency > 2s for 5 minutes
- **Action**: Check resource usage, review slow queries
- **Runbook**: See Infrastructure Dashboard

### HighLatencyP99
- **Severity**: WARNING
- **Threshold**: P99 latency > 5s for 5 minutes
- **Action**: Check resource usage, review slow queries
- **Runbook**: See Infrastructure Dashboard

## Booking Alerts

### HighBookingConflictRate
- **Severity**: WARNING
- **Threshold**: Booking conflicts > 5/sec for 5 minutes
- **Action**: Check Redis lock contention, review popular events
- **Runbook**: `runbooks/booking-conflicts-spike.md`

### RedisLockContentionHigh
- **Severity**: WARNING
- **Threshold**: Lock contention > 10/sec for 5 minutes
- **Action**: Check Redis performance, review lock duration
- **Runbook**: `runbooks/booking-conflicts-spike.md`

### RedisLockWaitTimeHigh
- **Severity**: WARNING
- **Threshold**: P95 lock wait time > 2s for 5 minutes
- **Action**: Check Redis performance, review lock duration
- **Runbook**: `runbooks/booking-conflicts-spike.md`

## Payment Alerts

### PaymentFailureRateHigh
- **Severity**: CRITICAL
- **Threshold**: Payment failure rate > 5% for 5 minutes
- **Action**: Check Stripe status, review payment API logs
- **Runbook**: `runbooks/payment-outage.md`

### PaymentSuccessRateLow
- **Severity**: CRITICAL
- **Threshold**: Payment success rate < 95% for 10 minutes
- **Action**: Check Stripe status, review payment API logs
- **Runbook**: `runbooks/payment-outage.md`

### WebhookReplayDetected
- **Severity**: WARNING
- **Threshold**: Webhook replay attempts > 1/sec for 2 minutes
- **Action**: Check webhook replay protection, review logs
- **Runbook**: `runbooks/payment-outage.md`

## Security Alerts

### HighLoginFailureRate
- **Severity**: WARNING
- **Threshold**: Login failure rate > 25% for 5 minutes
- **Action**: Check for brute force attacks, review logs
- **Runbook**: `runbooks/login-abuse.md`

### AccountLockoutSpike
- **Severity**: WARNING
- **Threshold**: Account lockouts > 5/sec for 2 minutes
- **Action**: Check for brute force attacks, review lockout settings
- **Runbook**: `runbooks/login-abuse.md`

### RateLimitAbuse
- **Severity**: WARNING
- **Threshold**: Rate limit hits > 50/sec for 5 minutes
- **Action**: Check for abuse, review rate limit settings
- **Runbook**: `runbooks/login-abuse.md`

## Infrastructure Alerts

### HighCPUUsage
- **Severity**: WARNING
- **Threshold**: CPU usage > 90% for 10 minutes
- **Action**: Check resource usage, consider scaling
- **Runbook**: See Infrastructure Dashboard

### HighMemoryUsage
- **Severity**: CRITICAL
- **Threshold**: Memory usage > 95% for 5 minutes
- **Action**: Check resource usage, restart pod if needed
- **Runbook**: See Infrastructure Dashboard

### PodRestartLoop
- **Severity**: CRITICAL
- **Threshold**: Pod restarts > 5 in 15 minutes
- **Action**: Check pod logs, review resource limits
- **Runbook**: See Infrastructure Dashboard

### DatabaseConnectionPoolExhausted
- **Severity**: CRITICAL
- **Threshold**: Active connections > 180 for 5 minutes
- **Action**: Check for connection leaks, review pool settings
- **Runbook**: `runbooks/database-redis-failure.md`

### DatabaseSlowQueries
- **Severity**: WARNING
- **Threshold**: P95 query duration > 2s for 10 minutes
- **Action**: Review slow queries, check indexes
- **Runbook**: `runbooks/database-redis-failure.md`

### RedisMemoryHigh
- **Severity**: WARNING
- **Threshold**: Redis memory usage > 90% for 5 minutes
- **Action**: Check Redis memory, clear old keys
- **Runbook**: `runbooks/database-redis-failure.md`

### RedisDown
- **Severity**: CRITICAL
- **Threshold**: Redis unavailable for 1 minute
- **Action**: Check Redis pod status, restart if needed
- **Runbook**: `runbooks/database-redis-failure.md`

### DatabaseDown
- **Severity**: CRITICAL
- **Threshold**: Database unavailable for 1 minute
- **Action**: Check database pod status, restart if needed
- **Runbook**: `runbooks/database-redis-failure.md`

## Health Alerts

### ServiceUnhealthy
- **Severity**: CRITICAL
- **Threshold**: Service down for 2 minutes
- **Action**: Check pod status, review logs
- **Runbook**: See Infrastructure Dashboard

### HealthCheckFailing
- **Severity**: CRITICAL
- **Threshold**: Health check failing for 3 minutes
- **Action**: Check service dependencies, review logs
- **Runbook**: See Infrastructure Dashboard

## Log-Based Alerts

### PaymentFailureDetected
- **Severity**: WARNING
- **Threshold**: Payment failures in logs > 0.1/sec for 2 minutes
- **Action**: Review payment logs, check Stripe status
- **Runbook**: `runbooks/payment-outage.md`

### BookingConflictDetected
- **Severity**: WARNING
- **Threshold**: Booking conflicts in logs > 1/sec for 5 minutes
- **Action**: Review booking logs, check Redis locks
- **Runbook**: `runbooks/booking-conflicts-spike.md`

### WebhookReplayDetected
- **Severity**: WARNING
- **Threshold**: Webhook replays in logs > 0.5/sec for 2 minutes
- **Action**: Review webhook logs, check replay protection
- **Runbook**: `runbooks/payment-outage.md`

### AccountLockoutDetected
- **Severity**: WARNING
- **Threshold**: Account lockouts in logs > 1/sec for 2 minutes
- **Action**: Review auth logs, check for attacks
- **Runbook**: `runbooks/login-abuse.md`

### AdminActionDetected
- **Severity**: INFO
- **Threshold**: Admin actions logged
- **Action**: Review admin audit log
- **Runbook**: See Admin Audit Log

### DatabaseErrorDetected
- **Severity**: CRITICAL
- **Threshold**: Database errors in logs > 0.5/sec for 5 minutes
- **Action**: Review database logs, check connectivity
- **Runbook**: `runbooks/database-redis-failure.md`

### RedisErrorDetected
- **Severity**: CRITICAL
- **Threshold**: Redis errors in logs > 0.5/sec for 5 minutes
- **Action**: Review Redis logs, check connectivity
- **Runbook**: `runbooks/database-redis-failure.md`

## Alert Response Procedures

### 1. Acknowledge Alert
- Acknowledge in AlertManager
- Post in Slack channel
- Assign on-call engineer

### 2. Investigate
- Review alert details
- Check relevant dashboard
- Review logs
- Follow runbook

### 3. Mitigate
- Follow runbook steps
- Document actions taken
- Update alert status

### 4. Resolve
- Verify resolution
- Close alert
- Document incident
- Post-mortem if critical

## Alert Tuning

### Reducing False Positives
- Adjust thresholds based on baseline
- Review alert frequency
- Update runbooks

### Improving Detection
- Add new alerts as needed
- Review missed incidents
- Update thresholds

## Contacts

- **On-Call Engineer**: Check PagerDuty
- **Ops Team**: ops-team@eventticketingplatform.com
- **Engineering Lead**: engineering-lead@eventticketingplatform.com


