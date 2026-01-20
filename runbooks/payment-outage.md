# Payment Outage Runbook

## Severity
**CRITICAL**

## Symptoms
- Payment failure rate > 5%
- Payment success rate < 95%
- Stripe API errors
- Webhook processing failures
- Users unable to complete bookings

## Detection
- Alert: `PaymentFailureRateHigh`
- Alert: `PaymentSuccessRateLow`
- Dashboard: Payment Metrics Dashboard
- Logs: Payment API error logs

## Immediate Actions

### 1. Verify Payment Gateway Status
```bash
# Check Stripe status page
curl https://status.stripe.com/api/v2/status.json

# Test Stripe API connectivity
curl https://api.stripe.com/v1/charges \
  -u ${STRIPE_SECRET_KEY}:
```

### 2. Check Payment API Health
```bash
# Check health endpoint
curl https://api.eventticketingplatform.com/api/payments/health

# Check logs
kubectl logs -f deployment/payments-api -n event-ticketing-production --tail=100
```

### 3. Verify Database Connectivity
```bash
# Check database connections
kubectl exec -it deployment/payments-api -n event-ticketing-production -- \
  dotnet ef dbcontext info

# Check connection pool
kubectl exec -it deployment/payments-api -n event-ticketing-production -- \
  psql $DATABASE_CONNECTION -c "SELECT count(*) FROM pg_stat_activity;"
```

### 4. Check Redis Connectivity
```bash
# Test Redis connection
kubectl exec -it deployment/payments-api -n event-ticketing-production -- \
  redis-cli -h redis ping
```

## Mitigation Steps

### Scenario 1: Stripe API Outage
1. **Verify Stripe Status**: Check https://status.stripe.com
2. **Enable Maintenance Mode**: Notify users of payment processing delays
3. **Monitor**: Watch for Stripe recovery
4. **Resume**: Once Stripe is back, verify payment processing

### Scenario 2: Payment API Failure
1. **Check Pod Status**:
   ```bash
   kubectl get pods -n event-ticketing-production -l app=payments-api
   kubectl describe pod <pod-name> -n event-ticketing-production
   ```

2. **Check Resource Usage**:
   ```bash
   kubectl top pod -n event-ticketing-production -l app=payments-api
   ```

3. **Restart Pods** (if needed):
   ```bash
   kubectl rollout restart deployment/payments-api -n event-ticketing-production
   ```

4. **Scale Up** (if needed):
   ```bash
   kubectl scale deployment/payments-api --replicas=5 -n event-ticketing-production
   ```

### Scenario 3: Database Connection Issues
1. **Check Database Status**:
   ```bash
   kubectl exec -it deployment/postgres -n event-ticketing-production -- \
     pg_isready
   ```

2. **Check Connection Pool**:
   ```bash
   # Increase connection pool size in ConfigMap
   kubectl edit configmap app-config -n event-ticketing-production
   ```

3. **Restart Payment API**:
   ```bash
   kubectl rollout restart deployment/payments-api -n event-ticketing-production
   ```

### Scenario 4: Webhook Processing Failure
1. **Check Webhook Logs**:
   ```bash
   kubectl logs -f deployment/payments-api -n event-ticketing-production | grep webhook
   ```

2. **Verify Webhook Secret**:
   ```bash
   kubectl get secret stripe-secrets -n event-ticketing-production -o jsonpath='{.data.webhook-secret}'
   ```

3. **Replay Failed Webhooks** (if needed):
   - Use Stripe Dashboard to replay webhooks
   - Monitor for duplicate processing

## Recovery Verification

1. **Check Payment Success Rate**:
   ```bash
   # Should be > 95%
   curl https://api.eventticketingplatform.com/metrics | grep payment_success_rate
   ```

2. **Test Payment Flow**:
   - Create test booking
   - Complete payment
   - Verify webhook processing

3. **Monitor Dashboard**:
   - Payment Metrics Dashboard
   - Verify metrics return to normal

## Post-Incident

1. **Document Incident**:
   - Root cause
   - Timeline
   - Actions taken
   - Lessons learned

2. **Review**:
   - Alert thresholds
   - Monitoring coverage
   - Runbook completeness

3. **Improvements**:
   - Update runbook if needed
   - Add additional monitoring
   - Improve alerting

## Escalation

If issue persists > 15 minutes:
- Escalate to Engineering Lead
- Consider rolling back recent deployments
- Enable maintenance mode

## Contacts

- **On-Call Engineer**: Check PagerDuty
- **Payment Team**: payments-team@eventticketingplatform.com
- **Stripe Support**: https://support.stripe.com


