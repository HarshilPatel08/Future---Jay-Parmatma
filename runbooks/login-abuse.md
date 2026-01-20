# Login Abuse Runbook

## Severity
**WARNING**

## Symptoms
- High login failure rate
- Account lockout spike
- Rate limit abuse
- Brute force attempts

## Detection
- Alert: `HighLoginFailureRate`
- Alert: `AccountLockoutSpike`
- Alert: `RateLimitAbuse`
- Dashboard: Security Metrics Dashboard
- Logs: Auth API logs

## Immediate Actions

### 1. Check Login Failure Rate
```bash
# View current failure rate
curl https://api.eventticketingplatform.com/metrics | grep login_failures

# Check logs for failed logins
kubectl logs -f deployment/auth-api -n event-ticketing-production | grep "login.*failed"
```

### 2. Check Account Lockouts
```bash
# View lockout rate
curl https://api.eventticketingplatform.com/metrics | grep account_lockouts

# Check locked accounts
kubectl logs -f deployment/auth-api -n event-ticketing-production | grep "account.*locked"
```

### 3. Check Rate Limit Hits
```bash
# View rate limit hits
curl https://api.eventticketingplatform.com/metrics | grep rate_limit_hits

# Check rate limit logs
kubectl logs -f deployment/auth-api -n event-ticketing-production | grep "rate.*limit"
```

## Mitigation Steps

### Scenario 1: Brute Force Attack
1. **Identify Attack Source**:
   ```bash
   # Check logs for repeated failed attempts from same IP
   kubectl logs -f deployment/auth-api -n event-ticketing-production | \
     grep "login.*failed" | awk '{print $NF}' | sort | uniq -c | sort -rn | head -20
   ```

2. **Block Attacking IPs** (if needed):
   ```bash
   # Add to rate limiting blacklist
   kubectl edit configmap app-config -n event-ticketing-production
   # Add IPs to blacklist
   ```

3. **Increase Rate Limits** (temporarily):
   ```bash
   # Reduce login attempts per IP
   kubectl edit configmap app-config -n event-ticketing-production
   # Update RateLimiting.LoginEndpoints.PerIp.PermitLimit
   ```

4. **Enable CAPTCHA** (if configured):
   - Verify CAPTCHA is enabled for login
   - Check CAPTCHA service status

### Scenario 2: Credential Stuffing
1. **Identify Pattern**:
   ```bash
   # Check for multiple accounts from same IP
   kubectl logs -f deployment/auth-api -n event-ticketing-production | \
     grep "login.*failed" | grep -oE "[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}" | \
     sort | uniq -c | sort -rn | head -20
   ```

2. **Block IPs**:
   ```bash
   # Add to blacklist
   kubectl edit configmap app-config -n event-ticketing-production
   ```

3. **Notify Affected Users**:
   - Check for accounts with multiple failed attempts
   - Send security notifications

### Scenario 3: Legitimate User Issues
1. **Check for Service Issues**:
   ```bash
   # Verify auth API is healthy
   curl https://api.eventticketingplatform.com/api/auth/health
   
   # Check database connectivity
   kubectl exec -it deployment/auth-api -n event-ticketing-production -- \
     dotnet ef dbcontext info
   ```

2. **Check Password Reset Functionality**:
   ```bash
   # Verify password reset is working
   kubectl logs -f deployment/auth-api -n event-ticketing-production | grep "password.*reset"
   ```

3. **Review Account Lockout Settings**:
   ```bash
   # Check lockout threshold
   kubectl get configmap app-config -n event-ticketing-production -o yaml | grep lockout
   ```

### Scenario 4: Rate Limit Misconfiguration
1. **Review Rate Limit Settings**:
   ```bash
   kubectl get configmap app-config -n event-ticketing-production -o yaml | grep rate_limit
   ```

2. **Adjust Rate Limits**:
   ```bash
   kubectl edit configmap app-config -n event-ticketing-production
   # Update rate limit thresholds
   ```

3. **Restart Auth API**:
   ```bash
   kubectl rollout restart deployment/auth-api -n event-ticketing-production
   ```

## Recovery Verification

1. **Check Login Failure Rate**:
   ```bash
   # Should be < 25%
   curl https://api.eventticketingplatform.com/metrics | grep login_failure_rate
   ```

2. **Check Account Lockouts**:
   ```bash
   # Should be < 5/sec
   curl https://api.eventticketingplatform.com/metrics | grep account_lockouts
   ```

3. **Test Login Flow**:
   - Attempt legitimate login
   - Verify rate limiting works
   - Verify account lockout works

## Post-Incident

1. **Review**:
   - Attack patterns
   - Affected accounts
   - Rate limit effectiveness
   - Account lockout settings

2. **Improvements**:
   - Adjust rate limits
   - Improve IP blocking
   - Enhance monitoring
   - Add CAPTCHA if needed

3. **Security Audit**:
   - Review failed login attempts
   - Check for compromised accounts
   - Notify affected users

## Escalation

If attack persists > 30 minutes:
- Escalate to Security Team
- Consider enabling maintenance mode
- Review security policies

## Contacts

- **On-Call Engineer**: Check PagerDuty
- **Security Team**: security@eventticketingplatform.com
- **Auth Team**: auth-team@eventticketingplatform.com


