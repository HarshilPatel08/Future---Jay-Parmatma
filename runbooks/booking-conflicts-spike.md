# Booking Conflicts Spike Runbook

## Severity
**WARNING**

## Symptoms
- High rate of 409 Conflict responses
- Users unable to book seats
- Redis lock contention
- High lock wait times

## Detection
- Alert: `HighBookingConflictRate`
- Alert: `RedisLockContentionHigh`
- Alert: `RedisLockWaitTimeHigh`
- Dashboard: Booking Metrics Dashboard

## Immediate Actions

### 1. Check Booking Conflict Rate
```bash
# View current conflict rate
curl https://api.eventticketingplatform.com/metrics | grep booking_conflicts

# Check logs for conflicts
kubectl logs -f deployment/bookings-api -n event-ticketing-production | grep "409"
```

### 2. Check Redis Lock Metrics
```bash
# Check lock wait time
curl https://api.eventticketingplatform.com/metrics | grep redis_lock_wait

# Check lock contention
curl https://api.eventticketingplatform.com/metrics | grep redis_lock_contention
```

### 3. Verify Redis Health
```bash
# Check Redis status
kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli ping

# Check Redis memory
kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli info memory

# Check active locks
kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli keys "booking:lock:*" | wc -l
```

## Mitigation Steps

### Scenario 1: High Concurrency on Popular Event
1. **Verify Event Popularity**:
   ```bash
   # Check which events have high booking rates
   kubectl logs -f deployment/bookings-api -n event-ticketing-production | grep "eventId"
   ```

2. **Increase Redis Resources** (if needed):
   ```bash
   kubectl edit deployment/redis -n event-ticketing-production
   # Increase memory limits
   ```

3. **Optimize Lock Duration**:
   - Review seat lock duration (default: 15 minutes)
   - Consider reducing for high-traffic events

### Scenario 2: Redis Performance Issues
1. **Check Redis Memory**:
   ```bash
   kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli info memory
   ```

2. **Clear Stale Locks** (if needed):
   ```bash
   # Find locks older than 20 minutes
   kubectl exec -it deployment/redis -n event-ticketing-production -- \
     redis-cli --scan --pattern "booking:lock:*" | \
     xargs -I {} redis-cli TTL {} | grep -v -1
   ```

3. **Restart Redis** (last resort):
   ```bash
   kubectl rollout restart deployment/redis -n event-ticketing-production
   ```

### Scenario 3: Booking API Performance Issues
1. **Check API Latency**:
   ```bash
   curl https://api.eventticketingplatform.com/metrics | grep booking_latency
   ```

2. **Scale Booking API**:
   ```bash
   kubectl scale deployment/bookings-api --replicas=5 -n event-ticketing-production
   ```

3. **Check Database Performance**:
   ```bash
   kubectl exec -it deployment/postgres -n event-ticketing-production -- \
     psql -c "SELECT * FROM pg_stat_activity WHERE state = 'active';"
   ```

### Scenario 4: Lock Contention on Specific Seats
1. **Identify Hot Seats**:
   ```bash
   kubectl logs -f deployment/bookings-api -n event-ticketing-production | \
     grep "booking:lock" | sort | uniq -c | sort -rn | head -20
   ```

2. **Consider Seat Grouping**:
   - Review if specific seats are too popular
   - Consider implementing seat grouping for high-demand events

## Recovery Verification

1. **Check Conflict Rate**:
   ```bash
   # Should be < 5/sec
   curl https://api.eventticketingplatform.com/metrics | grep booking_conflicts
   ```

2. **Check Lock Wait Time**:
   ```bash
   # P95 should be < 2s
   curl https://api.eventticketingplatform.com/metrics | grep redis_lock_wait
   ```

3. **Test Booking Flow**:
   - Attempt to book seats
   - Verify no conflicts for available seats
   - Verify conflicts only for locked seats

## Post-Incident

1. **Review**:
   - Lock duration settings
   - Redis performance
   - Booking API performance
   - Popular events

2. **Optimizations**:
   - Adjust lock duration if needed
   - Optimize Redis configuration
   - Consider implementing seat queuing

## Escalation

If conflicts persist > 30 minutes:
- Escalate to Engineering Lead
- Consider implementing seat queuing system
- Review event capacity planning

## Contacts

- **On-Call Engineer**: Check PagerDuty
- **Engineering Team**: engineering@eventticketingplatform.com


