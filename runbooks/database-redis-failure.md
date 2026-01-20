# Database/Redis Failure Runbook

## Severity
**CRITICAL**

## Symptoms
- Database connection errors
- Redis connection errors
- Service health checks failing
- High error rates across all services

## Detection
- Alert: `DatabaseDown`
- Alert: `RedisDown`
- Alert: `DatabaseConnectionPoolExhausted`
- Alert: `ServiceUnhealthy`
- Dashboard: Infrastructure Dashboard

## Immediate Actions

### 1. Verify Database Status
```bash
# Check database pod status
kubectl get pods -n event-ticketing-production -l app=postgres

# Check database health
kubectl exec -it deployment/postgres -n event-ticketing-production -- pg_isready

# Check database logs
kubectl logs -f deployment/postgres -n event-ticketing-production --tail=100
```

### 2. Verify Redis Status
```bash
# Check Redis pod status
kubectl get pods -n event-ticketing-production -l app=redis

# Check Redis health
kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli ping

# Check Redis logs
kubectl logs -f deployment/redis -n event-ticketing-production --tail=100
```

### 3. Check Service Health
```bash
# Check all service health endpoints
curl https://api.eventticketingplatform.com/health
curl https://api.eventticketingplatform.com/health/ready
```

## Mitigation Steps

### Scenario 1: Database Pod Crash
1. **Check Pod Status**:
   ```bash
   kubectl describe pod <postgres-pod> -n event-ticketing-production
   ```

2. **Check Resource Usage**:
   ```bash
   kubectl top pod -n event-ticketing-production -l app=postgres
   ```

3. **Check Persistent Volume**:
   ```bash
   kubectl get pvc -n event-ticketing-production
   kubectl describe pvc postgres-data -n event-ticketing-production
   ```

4. **Restart Database**:
   ```bash
   kubectl rollout restart statefulset/postgres -n event-ticketing-production
   ```

5. **Verify Recovery**:
   ```bash
   kubectl rollout status statefulset/postgres -n event-ticketing-production
   kubectl exec -it deployment/postgres -n event-ticketing-production -- pg_isready
   ```

### Scenario 2: Database Connection Pool Exhausted
1. **Check Active Connections**:
   ```bash
   kubectl exec -it deployment/postgres -n event-ticketing-production -- \
     psql -c "SELECT count(*) FROM pg_stat_activity;"
   ```

2. **Identify Long-Running Queries**:
   ```bash
   kubectl exec -it deployment/postgres -n event-ticketing-production -- \
     psql -c "SELECT pid, now() - pg_stat_activity.query_start AS duration, query \
     FROM pg_stat_activity WHERE state = 'active' ORDER BY duration DESC;"
   ```

3. **Terminate Long-Running Queries** (if needed):
   ```bash
   kubectl exec -it deployment/postgres -n event-ticketing-production -- \
     psql -c "SELECT pg_terminate_backend(pid) FROM pg_stat_activity \
     WHERE state = 'active' AND now() - pg_stat_activity.query_start > interval '5 minutes';"
   ```

4. **Increase Connection Pool**:
   ```bash
   # Update ConfigMap
   kubectl edit configmap app-config -n event-ticketing-production
   # Increase MaxPoolSize
   ```

5. **Restart Services**:
   ```bash
   kubectl rollout restart deployment/auth-api -n event-ticketing-production
   kubectl rollout restart deployment/events-api -n event-ticketing-production
   kubectl rollout restart deployment/bookings-api -n event-ticketing-production
   ```

### Scenario 3: Redis Pod Crash
1. **Check Pod Status**:
   ```bash
   kubectl describe pod <redis-pod> -n event-ticketing-production
   ```

2. **Check Resource Usage**:
   ```bash
   kubectl top pod -n event-ticketing-production -l app=redis
   ```

3. **Check Redis Memory**:
   ```bash
   kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli info memory
   ```

4. **Restart Redis**:
   ```bash
   kubectl rollout restart deployment/redis -n event-ticketing-production
   ```

5. **Verify Recovery**:
   ```bash
   kubectl rollout status deployment/redis -n event-ticketing-production
   kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli ping
   ```

### Scenario 4: Redis Memory Exhausted
1. **Check Memory Usage**:
   ```bash
   kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli info memory
   ```

2. **Clear Old Keys** (if needed):
   ```bash
   # Find and clear expired locks
   kubectl exec -it deployment/redis -n event-ticketing-production -- \
     redis-cli --scan --pattern "booking:lock:*" | \
     xargs -I {} redis-cli TTL {} | grep -v -1
   ```

3. **Increase Redis Memory**:
   ```bash
   kubectl edit deployment/redis -n event-ticketing-production
   # Increase memory limits
   ```

4. **Restart Redis**:
   ```bash
   kubectl rollout restart deployment/redis -n event-ticketing-production
   ```

### Scenario 5: Network Issues
1. **Check Network Policies**:
   ```bash
   kubectl get networkpolicies -n event-ticketing-production
   ```

2. **Test Connectivity**:
   ```bash
   kubectl exec -it deployment/auth-api -n event-ticketing-production -- \
     curl http://postgres:5432
   kubectl exec -it deployment/bookings-api -n event-ticketing-production -- \
     redis-cli -h redis ping
   ```

3. **Check Service Endpoints**:
   ```bash
   kubectl get endpoints -n event-ticketing-production
   ```

## Recovery Verification

1. **Database**:
   ```bash
   kubectl exec -it deployment/postgres -n event-ticketing-production -- pg_isready
   kubectl exec -it deployment/postgres -n event-ticketing-production -- \
     psql -c "SELECT count(*) FROM pg_stat_activity;"
   ```

2. **Redis**:
   ```bash
   kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli ping
   kubectl exec -it deployment/redis -n event-ticketing-production -- redis-cli info memory
   ```

3. **Services**:
   ```bash
   curl https://api.eventticketingplatform.com/health
   curl https://api.eventticketingplatform.com/health/ready
   ```

4. **Test Functionality**:
   - Test API endpoints
   - Test booking creation
   - Test payment processing

## Post-Incident

1. **Review**:
   - Resource limits
   - Connection pool settings
   - Network policies
   - Backup status

2. **Improvements**:
   - Adjust resource limits
   - Optimize connection pools
   - Improve monitoring
   - Add redundancy

## Escalation

If issue persists > 15 minutes:
- Escalate to Engineering Lead
- Consider failover to backup database
- Enable maintenance mode

## Contacts

- **On-Call Engineer**: Check PagerDuty
- **Database Team**: db-team@eventticketingplatform.com
- **Infrastructure Team**: infra@eventticketingplatform.com


