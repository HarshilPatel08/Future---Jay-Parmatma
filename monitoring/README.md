# Monitoring & Observability

Complete monitoring, alerting, and incident response setup for the Event Ticketing Platform.

## Overview

This directory contains:
- **Grafana Dashboards**: Pre-configured dashboards for metrics visualization
- **Prometheus Alerts**: Alert rules and AlertManager configuration
- **Loki Configuration**: Log aggregation setup
- **Runbooks**: Incident response procedures
- **Documentation**: Alert and monitoring documentation

## Quick Start

### 1. Deploy Prometheus

```bash
kubectl apply -f monitoring/prometheus/
```

### 2. Deploy Grafana

```bash
kubectl apply -f monitoring/grafana/
```

### 3. Import Dashboards

1. Access Grafana: `https://grafana.eventticketingplatform.com`
2. Import dashboards from `monitoring/grafana/dashboards/`
3. Configure Prometheus data source

### 4. Configure AlertManager

```bash
kubectl apply -f monitoring/prometheus/alertmanager.yml
kubectl apply -f monitoring/prometheus/alerts.yml
```

### 5. Deploy Loki

```bash
kubectl apply -f monitoring/loki/
```

## Dashboards

### API Overview Dashboard
- Request rate and latency
- Error rates (4xx/5xx)
- P50/P95/P99 latency
- **Location**: `monitoring/grafana/dashboards/api-overview.json`

### Booking Metrics Dashboard
- Booking creation rate
- Booking conflicts (409)
- Redis lock metrics
- Lock contention
- **Location**: `monitoring/grafana/dashboards/booking-metrics.json`

### Payment Metrics Dashboard
- Payment success/failure rates
- Payment volume
- Webhook processing
- Webhook replays
- **Location**: `monitoring/grafana/dashboards/payment-metrics.json`

### Security Metrics Dashboard
- Login failures
- Rate limit triggers
- Account lockouts
- Admin actions
- **Location**: `monitoring/grafana/dashboards/security-metrics.json`

### Infrastructure Dashboard
- CPU and memory usage
- Pod restarts
- Database connections
- Redis memory
- **Location**: `monitoring/grafana/dashboards/infrastructure.json`

## Alerts

### Alert Configuration
- **File**: `monitoring/prometheus/alerts.yml`
- **AlertManager**: `monitoring/prometheus/alertmanager.yml`
- **Documentation**: `monitoring/ALERTS.md`

### Alert Categories
1. **API Alerts**: Error rates, latency
2. **Booking Alerts**: Conflicts, lock contention
3. **Payment Alerts**: Failures, webhook replays
4. **Security Alerts**: Login failures, abuse
5. **Infrastructure Alerts**: CPU, memory, pod restarts
6. **Health Alerts**: Service health checks

## Runbooks

### Available Runbooks
1. **Payment Outage** (`runbooks/payment-outage.md`)
   - Payment failure scenarios
   - Stripe API issues
   - Webhook processing failures

2. **Booking Conflicts Spike** (`runbooks/booking-conflicts-spike.md`)
   - High conflict rates
   - Redis lock contention
   - Performance issues

3. **Database/Redis Failure** (`runbooks/database-redis-failure.md`)
   - Database outages
   - Redis failures
   - Connection pool issues

4. **Login Abuse** (`runbooks/login-abuse.md`)
   - Brute force attacks
   - Account lockouts
   - Rate limit abuse

## Logging

### Loki Configuration
- **Loki Config**: `monitoring/loki/loki-config.yml`
- **Promtail Config**: `monitoring/loki/promtail-config.yml`
- **Log Alerts**: `monitoring/loki/log-alerts.yml`

### Log Sources
- Application logs (structured JSON)
- Kubernetes pod logs
- System logs

## Metrics

### Exposed Metrics
- **Prometheus**: `/metrics` endpoint on all services
- **Key Metrics**:
  - Request latency (histogram)
  - Error rates (counter)
  - Redis lock metrics (histogram, counter)
  - Database query metrics (histogram, counter)
  - Payment metrics (counter, histogram)

## Uptime Monitoring

### External Monitoring
- **Documentation**: `monitoring/UPTIME.md`
- **Endpoints**: Health checks, API endpoints
- **SSL Monitoring**: Certificate expiration alerts
- **Domain Monitoring**: Domain expiration alerts

## Alert Routing

### Channels
- **Slack**: `#alerts`, `#critical-alerts`, `#payment-alerts`, `#security-alerts`
- **Email**: `ops-team@`, `oncall@`, `payments-team@`, `security-team@`
- **PagerDuty**: Critical alerts only

### Severity Levels
- **CRITICAL**: Immediate action required
- **WARNING**: Attention needed
- **INFO**: Informational

## Maintenance

### Regular Tasks
1. **Review Alerts**: Weekly review of alert frequency
2. **Update Runbooks**: After incidents
3. **Tune Thresholds**: Based on baseline metrics
4. **Test Alerts**: Monthly alert delivery tests

### Dashboard Updates
- Update dashboards as new metrics are added
- Review dashboard performance
- Optimize queries

## Troubleshooting

### Prometheus Issues
```bash
# Check Prometheus status
kubectl get pods -n monitoring -l app=prometheus

# Check Prometheus logs
kubectl logs -f deployment/prometheus -n monitoring
```

### Grafana Issues
```bash
# Check Grafana status
kubectl get pods -n monitoring -l app=grafana

# Check Grafana logs
kubectl logs -f deployment/grafana -n monitoring
```

### AlertManager Issues
```bash
# Check AlertManager status
kubectl get pods -n monitoring -l app=alertmanager

# Check AlertManager logs
kubectl logs -f deployment/alertmanager -n monitoring
```

## Documentation

- **Alerts**: `monitoring/ALERTS.md` - Complete alert documentation
- **Uptime**: `monitoring/UPTIME.md` - Uptime monitoring setup
- **Runbooks**: `runbooks/` - Incident response procedures

## Contacts

- **Monitoring Team**: monitoring@eventticketingplatform.com
- **On-Call Engineer**: Check PagerDuty
- **Ops Team**: ops-team@eventticketingplatform.com


