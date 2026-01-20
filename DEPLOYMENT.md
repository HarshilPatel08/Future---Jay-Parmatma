# Deployment Guide

Quick reference guide for deploying the Event Ticketing Platform.

## Prerequisites

- Docker and Docker Compose (for local development)
- Kubernetes cluster (for production)
- kubectl configured
- GitHub Actions secrets configured
- Docker Hub account (or container registry)

## Local Development

### Using Docker Compose

```bash
# Start all services
docker-compose up -d

# View logs
docker-compose logs -f

# Stop services
docker-compose down

# Rebuild images
docker-compose build --no-cache
```

### Services

- **PostgreSQL**: `localhost:5432`
- **Redis**: `localhost:6379`
- **Auth API**: `localhost:5001`
- **Events API**: `localhost:5002`
- **Bookings API**: `localhost:5003`
- **Payments API**: `localhost:5004`
- **Notifications API**: `localhost:5005`
- **Frontend**: `localhost:3000`

## Staging Deployment

### Automatic (CI/CD)

Push to `main` branch:
```bash
git push origin main
```

### Manual

```bash
# Deploy backend
gh workflow run backend-deploy.yml -f environment=staging

# Deploy frontend
gh workflow run frontend-deploy.yml -f environment=staging
```

## Production Deployment

### Manual Deployment

```bash
# Deploy backend
gh workflow run backend-deploy.yml -f environment=production -f version=latest

# Deploy frontend
gh workflow run frontend-deploy.yml -f environment=production -f version=latest
```

### Manual Kubernetes Deployment

```bash
# Apply base manifests
kubectl apply -k k8s/staging

# Or for production
kubectl apply -k k8s/production

# Watch rollout
kubectl rollout status deployment/auth-api -n event-ticketing-staging
```

## Database Migrations

### Automatic (During Deployment)

Migrations run automatically during deployment via Kubernetes job.

### Manual

```bash
# Run migrations
dotnet ef database update --project src/Modules/Auth/Auth.Infrastructure \
  --connection "Host=postgres;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres"

# Or using migration script
./scripts/migrate-database.sh src/Modules/Auth/Auth.Infrastructure
```

## Health Checks

### API Health

```bash
# Liveness
curl https://api.eventticketingplatform.com/health/live

# Readiness
curl https://api.eventticketingplatform.com/health/ready

# Full health
curl https://api.eventticketingplatform.com/health
```

### Frontend Health

```bash
curl https://eventticketingplatform.com/api/health
```

## Rollback

### Automatic Rollback

If health checks fail after deployment, automatic rollback is triggered.

### Manual Rollback

```bash
# Rollback specific deployment
kubectl rollout undo deployment/auth-api -n event-ticketing-production

# Rollback all deployments
kubectl rollout undo deployment/auth-api -n event-ticketing-production
kubectl rollout undo deployment/events-api -n event-ticketing-production
kubectl rollout undo deployment/bookings-api -n event-ticketing-production
kubectl rollout undo deployment/payments-api -n event-ticketing-production
kubectl rollout undo deployment/notifications-api -n event-ticketing-production
kubectl rollout undo deployment/frontend -n event-ticketing-production
```

## Monitoring

### View Logs

```bash
# Backend logs
kubectl logs -f deployment/auth-api -n event-ticketing-production

# Frontend logs
kubectl logs -f deployment/frontend -n event-ticketing-production

# All logs
kubectl logs -f -l tier=backend -n event-ticketing-production
```

### View Metrics

```bash
# Prometheus metrics
curl https://api.eventticketingplatform.com/metrics
```

## Troubleshooting

### Pod Not Starting

```bash
# Describe pod
kubectl describe pod <pod-name> -n event-ticketing-production

# Check events
kubectl get events -n event-ticketing-production --sort-by='.lastTimestamp'
```

### Database Connection Issues

```bash
# Test connection from pod
kubectl exec -it deployment/auth-api -n event-ticketing-production -- \
  curl http://postgres:5432
```

### High Resource Usage

```bash
# View resource usage
kubectl top pods -n event-ticketing-production

# Scale deployment
kubectl scale deployment/events-api --replicas=5 -n event-ticketing-production
```

## Backup & Restore

### PostgreSQL Backup

```bash
# Manual backup
./scripts/backup-postgres.sh

# Restore
gunzip < backup_YYYYMMDD_HHMMSS.sql.gz | psql $CONNECTION_STRING
```

### Redis Backup

```bash
# Manual backup
./scripts/backup-redis.sh
```

## Secrets Management

### Create Kubernetes Secrets

```bash
# Database secret
kubectl create secret generic database-secrets \
  --from-literal=connection-string="Host=postgres;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=CHANGE_ME" \
  -n event-ticketing-production

# JWT secret
kubectl create secret generic jwt-secrets \
  --from-literal=secret-key="CHANGE_ME_TO_STRONG_SECRET_KEY" \
  -n event-ticketing-production

# Stripe secrets
kubectl create secret generic stripe-secrets \
  --from-literal=secret-key="sk_live_CHANGE_ME" \
  --from-literal=webhook-secret="whsec_CHANGE_ME" \
  -n event-ticketing-production
```

## Environment Variables

### Backend

- `ASPNETCORE_ENVIRONMENT`: Production/Staging/Development
- `ConnectionStrings__DefaultConnection`: PostgreSQL connection string
- `ConnectionStrings__Redis`: Redis connection string
- `JWT__SecretKey`: JWT signing key
- `Stripe__SecretKey`: Stripe API key
- `Stripe__WebhookSecret`: Stripe webhook secret

### Frontend

- `NODE_ENV`: production
- `NEXT_PUBLIC_API_URL`: API base URL

## Scaling

### Horizontal Scaling

```bash
# Scale specific service
kubectl scale deployment/events-api --replicas=5 -n event-ticketing-production

# Scale all backend services
kubectl scale deployment --replicas=5 -l tier=backend -n event-ticketing-production
```

### Vertical Scaling

Edit `k8s/base/deployment.yaml` and update resource limits:

```yaml
resources:
  requests:
    memory: "512Mi"
    cpu: "500m"
  limits:
    memory: "1Gi"
    cpu: "1000m"
```

## Maintenance Windows

### Planned Maintenance

1. Notify users
2. Enable maintenance mode
3. Run migrations
4. Deploy updates
5. Verify health
6. Disable maintenance mode

### Zero-Downtime Deployment

- Rolling updates (default)
- Health checks before traffic routing
- Automatic rollback on failure
- Database migrations run separately

## Support

For issues or questions:
1. Check logs: `kubectl logs`
2. Review metrics: Prometheus dashboard
3. Check health: `/health` endpoints
4. Review documentation: `INFRASTRUCTURE.md`


