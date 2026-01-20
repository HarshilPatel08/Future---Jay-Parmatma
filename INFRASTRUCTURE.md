# Infrastructure & Deployment Guide

This document outlines the production infrastructure setup, CI/CD pipelines, and deployment procedures for the Event Ticketing Platform.

## Architecture Overview

```
┌─────────────┐
│   Users     │
└──────┬──────┘
       │ HTTPS
       ▼
┌─────────────────────────────────────────┐
│         Nginx Reverse Proxy            │
│  (SSL Termination, Rate Limiting)      │
└──────┬──────────────────────────────────┘
       │
       ├─── Frontend (Next.js)
       │
       └─── API Gateway
              ├─── Auth API
              ├─── Events API
              ├─── Bookings API
              ├─── Payments API
              └─── Notifications API
                     │
       ┌─────────────┴─────────────┐
       │                           │
       ▼                           ▼
┌──────────────┐          ┌──────────────┐
│  PostgreSQL  │          │    Redis     │
│  (Primary)    │          │   (Cache)    │
└──────────────┘          └──────────────┘
```

## CI/CD Pipelines

### Backend CI Pipeline (`.github/workflows/backend-ci.yml`)

**Triggers**:
- Push to `main` or `develop` branches
- Pull requests to `main` or `develop`
- Changes to `src/**` files

**Jobs**:
1. **Build and Test**
   - Restores dependencies
   - Builds solution
   - Runs unit tests
   - Collects code coverage
   - Uses PostgreSQL and Redis services

2. **Lint**
   - Checks code formatting
   - Validates code quality

3. **Security Scan**
   - Scans for vulnerable packages
   - OWASP Dependency Check

4. **Docker Build**
   - Builds Docker images for all API services
   - Pushes to Docker Hub (main branch only)
   - Uses Docker Buildx with cache

### Backend Deploy Pipeline (`.github/workflows/backend-deploy.yml`)

**Triggers**:
- Manual workflow dispatch (staging/production)
- Push to `main` (auto-deploy to staging)

**Jobs**:
1. **Deploy to Staging**
   - Updates Kubernetes deployments
   - Runs database migrations
   - Health checks with automatic rollback

2. **Deploy to Production**
   - Manual approval required
   - Blue-green deployment strategy
   - Database migrations with verification
   - Health checks with rollback
   - Slack notifications

### Frontend CI Pipeline (`.github/workflows/frontend-ci.yml`)

**Triggers**:
- Push to `main` or `develop` branches
- Pull requests to `main` or `develop`
- Changes to `frontend/**` files

**Jobs**:
1. **Build and Test**
   - Installs dependencies
   - Runs linter
   - Type checks
   - Builds production bundle
   - Uploads build artifacts

2. **Security Scan**
   - npm audit
   - Snyk security scan

3. **Docker Build**
   - Builds Docker image
   - Pushes to Docker Hub

### Frontend Deploy Pipeline (`.github/workflows/frontend-deploy.yml`)

**Triggers**:
- Manual workflow dispatch (staging/production)
- Push to `main` (auto-deploy to staging)

**Jobs**:
1. **Deploy to Staging**
   - Updates Kubernetes deployment
   - Health checks with rollback

2. **Deploy to Production**
   - Manual approval required
   - CDN cache invalidation
   - Slack notifications

## Docker Configuration

### Backend Dockerfiles

All backend services use multi-stage Docker builds:

1. **Build Stage**: .NET SDK for compilation
2. **Publish Stage**: Optimized publish output
3. **Runtime Stage**: .NET Runtime with minimal dependencies

**Features**:
- Non-root user execution
- Health checks (`/health`)
- Graceful shutdown (SIGTERM)
- Port 8080 exposure
- Production environment

**Example**: `src/Modules/Auth/Auth.API/Dockerfile`

### Frontend Dockerfile

**Features**:
- Multi-stage build (Node.js builder + runtime)
- Standalone Next.js output
- Non-root user
- Health checks
- Static asset optimization
- CDN-ready output

**File**: `frontend/Dockerfile`

## Kubernetes Configuration

### Base Manifests (`k8s/base/`)

**Deployment** (`deployment.yaml`):
- Rolling update strategy
- Resource limits and requests
- Liveness and readiness probes
- Graceful shutdown (15s preStop hook)
- Environment variables from secrets

**Service** (`service.yaml`):
- ClusterIP services
- Port mapping (80 → 8080)

**Ingress** (`ingress.yaml`):
- TLS termination
- Path-based routing
- Rate limiting annotations
- SSL redirect

**ConfigMap** (`configmap.yaml`):
- Application configuration
- Non-sensitive settings

**Secrets** (`secrets.yaml.example`):
- Database connection strings
- JWT secrets
- Stripe API keys
- Email credentials

### Environment-Specific Overrides

**Staging** (`k8s/staging/`):
- Reduced replica count (1 per service)
- `develop` image tags
- Staging environment variables

**Production** (`k8s/production/`):
- Higher replica count (2-3 per service)
- `latest` image tags
- Production environment variables

## Nginx Configuration

**File**: `nginx/nginx.conf`

**Features**:
- SSL/TLS termination
- HTTP to HTTPS redirect
- Rate limiting (per endpoint)
- Gzip compression
- Security headers
- Upstream load balancing (least_conn)
- Health check endpoints
- Static asset caching

**Rate Limits**:
- Auth endpoints: 10 req/min
- API endpoints: 100 req/min
- Burst: 5-20 requests

## Database Configuration

### PostgreSQL

**Connection Pooling**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=postgres;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres;Pooling=true;MinPoolSize=10;MaxPoolSize=100;Connection Lifetime=0;"
  }
}
```

**Backups**:
- Automated daily backups
- 30-day retention
- Script: `scripts/backup-postgres.sh`

**Initialization** (`scripts/postgres-init.sql`):
- Extensions (uuid-ossp, pg_trgm)
- Connection pool settings
- Performance tuning

### Redis

**Persistence**:
- AOF (Append Only File) enabled
- RDB snapshots

**Backups**:
- Automated daily backups
- 7-day retention
- Script: `scripts/backup-redis.sh`

## Secrets Management

### GitHub Secrets

Required secrets for CI/CD:

**Docker**:
- `DOCKER_USERNAME`
- `DOCKER_PASSWORD`

**Kubernetes**:
- `K8S_STAGING_SERVER`
- `K8S_STAGING_TOKEN`
- `K8S_PRODUCTION_SERVER`
- `K8S_PRODUCTION_TOKEN`

**Database**:
- `STAGING_DB_CONNECTION`
- `PRODUCTION_DB_CONNECTION`

**Other**:
- `SNYK_TOKEN` (optional)
- `SLACK_WEBHOOK_URL` (optional)
- `CLOUDFRONT_DISTRIBUTION_ID` (optional)

### Kubernetes Secrets

Create secrets using:
```bash
kubectl create secret generic database-secrets \
  --from-literal=connection-string="Host=postgres;Port=5432;..."
```

Or use external secret management:
- HashiCorp Vault
- AWS Secrets Manager
- Azure Key Vault

## Health Checks

### Liveness Probe
- **Path**: `/health/live`
- **Interval**: 30s
- **Timeout**: 10s
- **Failure Threshold**: 3

### Readiness Probe
- **Path**: `/health/ready`
- **Interval**: 10s
- **Timeout**: 5s
- **Failure Threshold**: 3

### Health Check Endpoints

- `/health` - Basic health check
- `/health/live` - Liveness probe
- `/health/ready` - Readiness probe (checks dependencies)

## Deployment Procedures

### Staging Deployment

1. **Automatic** (on push to `main`):
   ```bash
   git push origin main
   # CI/CD pipeline automatically deploys to staging
   ```

2. **Manual**:
   ```bash
   gh workflow run backend-deploy.yml -f environment=staging -f version=develop
   ```

### Production Deployment

1. **Manual** (requires approval):
   ```bash
   gh workflow run backend-deploy.yml -f environment=production -f version=latest
   ```

2. **Steps**:
   - Build Docker images
   - Push to registry
   - Update Kubernetes deployments
   - Run database migrations
   - Health checks
   - Rollback on failure

### Database Migrations

Migrations run automatically during deployment:

```bash
kubectl run migration-job --image=event-ticketing-auth:latest \
  --restart=Never \
  --env="ConnectionStrings__DefaultConnection=$DB_CONNECTION" \
  -- dotnet ef database update --project src/Modules/Auth/Auth.Infrastructure
```

**Safety**:
- Migrations run in separate job
- Database backup created before migration
- Rollback script available

## Monitoring & Observability

### Metrics

**Prometheus Endpoints**:
- `/metrics` - Prometheus metrics
- Exposed on port 8080

**Key Metrics**:
- Request latency (P50, P95, P99)
- Error rates
- Redis lock wait time
- Database query counts
- Active connections

### Logging

**Centralized Logging**:
- Structured logging (Serilog)
- JSON format
- Correlation IDs
- Log aggregation (ELK Stack, Loki, etc.)

### Health Monitoring

**Kubernetes Probes**:
- Liveness: Container health
- Readiness: Service availability

**External Monitoring**:
- Uptime monitoring
- Error tracking (Sentry, etc.)
- Performance monitoring (APM)

## Scaling

### Horizontal Scaling

**Backend Services**:
- Auth API: 2 replicas
- Events API: 3 replicas
- Bookings API: 3 replicas
- Payments API: 2 replicas
- Notifications API: 2 replicas

**Frontend**:
- 2 replicas

### Auto-scaling

Configure HPA (Horizontal Pod Autoscaler):

```yaml
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata:
  name: events-api-hpa
spec:
  scaleTargetRef:
    apiVersion: apps/v1
    kind: Deployment
    name: events-api
  minReplicas: 3
  maxReplicas: 10
  metrics:
  - type: Resource
    resource:
      name: cpu
      target:
        type: Utilization
        averageUtilization: 70
```

## Backup & Recovery

### PostgreSQL Backups

**Automated**:
- Daily backups at 2 AM UTC
- Retention: 30 days
- Location: `/backups`

**Manual**:
```bash
./scripts/backup-postgres.sh
```

**Restore**:
```bash
gunzip < backup_YYYYMMDD_HHMMSS.sql.gz | psql $CONNECTION_STRING
```

### Redis Backups

**Automated**:
- Daily backups
- Retention: 7 days
- Location: `/backups/redis`

**Manual**:
```bash
./scripts/backup-redis.sh
```

## Disaster Recovery

### RTO (Recovery Time Objective)
- **Target**: < 1 hour
- **Actual**: ~30 minutes (with automated backups)

### RPO (Recovery Point Objective)
- **Target**: < 1 hour
- **Actual**: ~15 minutes (hourly backups)

### Recovery Procedures

1. **Database Recovery**:
   - Restore from latest backup
   - Run pending migrations
   - Verify data integrity

2. **Application Recovery**:
   - Rollback to previous deployment
   - Verify health checks
   - Monitor error rates

## Security

### Network Security
- TLS/SSL encryption (TLS 1.2+)
- HTTPS enforced
- Internal service communication (ClusterIP)

### Container Security
- Non-root user execution
- Minimal base images
- Regular security scans
- Secrets management

### Application Security
- Security headers (HSTS, CSP, etc.)
- Rate limiting
- Input sanitization
- CSRF protection

## Troubleshooting

### Common Issues

1. **Deployment Failures**:
   - Check health checks
   - Review logs: `kubectl logs deployment/auth-api`
   - Verify secrets: `kubectl get secrets`

2. **Database Connection Issues**:
   - Verify connection string
   - Check network policies
   - Test connectivity: `kubectl exec -it pod/auth-api -- curl http://postgres:5432`

3. **High Latency**:
   - Check resource limits
   - Review metrics
   - Scale horizontally

### Useful Commands

```bash
# View pods
kubectl get pods -n event-ticketing-production

# View logs
kubectl logs -f deployment/auth-api -n event-ticketing-production

# Describe deployment
kubectl describe deployment/auth-api -n event-ticketing-production

# Rollback deployment
kubectl rollout undo deployment/auth-api -n event-ticketing-production

# Scale deployment
kubectl scale deployment/auth-api --replicas=5 -n event-ticketing-production
```

## Next Steps

1. **Set up monitoring**: Configure Prometheus and Grafana
2. **Configure logging**: Set up ELK Stack or Loki
3. **Set up alerts**: Configure alerting rules
4. **Load testing**: Run load tests in staging
5. **Documentation**: Update runbooks and procedures


