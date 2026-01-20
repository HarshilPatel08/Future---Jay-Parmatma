# Performance Tuning Guide

This guide outlines performance optimization strategies and tuning recommendations for the Event Ticketing Platform.

## Performance Targets

### Latency Targets
- **P95 Read Operations**: < 500ms
- **P99 Read Operations**: < 1s
- **P95 Write Operations**: < 2s
- **P99 Write Operations**: < 5s

### Throughput Targets
- **Booking Creation**: > 100 requests/second
- **Event Search**: > 500 requests/second
- **Dashboard Queries**: > 50 requests/second

### Error Rate Targets
- **Target**: < 0.1%
- **Acceptable**: < 1%
- **Critical**: > 5%

---

## Database Optimization

### Connection Pooling

**Current Configuration**: Default EF Core connection pooling

**Recommendations**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres;Pooling=true;MinPoolSize=10;MaxPoolSize=100;Connection Lifetime=0;"
  }
}
```

**Tuning**:
- **MinPoolSize**: 10-20 (maintains warm connections)
- **MaxPoolSize**: 100-200 (based on expected load)
- **Connection Lifetime**: 0 (no forced reconnection)

### Query Optimization

1. **Use Indexes**
   - Event status, organizer ID
   - Booking user ID, event ID, status
   - Payment booking ID, status

2. **Avoid N+1 Queries**
   - Use `.Include()` for related entities
   - Use projection for read-only queries
   - Consider Dapper for complex queries

3. **Pagination**
   - Always use pagination for list endpoints
   - Default page size: 20
   - Max page size: 100

### Example Optimized Query

```csharp
// Before (N+1 problem)
var events = await _eventRepository.GetAllAsync();
foreach (var evt in events)
{
    var bookings = await _bookingRepository.GetByEventIdAsync(evt.Id);
}

// After (single query with join)
var events = await _eventRepository
    .GetAllAsync()
    .Include(e => e.Bookings)
    .ToListAsync();
```

---

## Redis Optimization

### Connection Pooling

**Current**: Single connection multiplexer

**Recommendations**:
- Use connection multiplexer singleton (already implemented)
- Configure connection timeout: 5 seconds
- Configure sync timeout: 5 seconds

### Lock Duration

**Current**: 15 minutes

**Recommendations**:
- **Seat Lock**: 15 minutes (good)
- **Cache TTL**: 
  - Events: 5 minutes
  - User data: 1 minute
  - Dashboard data: 30 seconds

### Lock Contention

**Monitoring**: Use `RedisLockMetrics` to track:
- Average lock wait time
- Lock contention count
- Lock acquisition failures

**Optimization**:
- Reduce lock granularity (lock individual seats, not entire event)
- Implement lock timeout with retry
- Use optimistic locking where possible

---

## Caching Strategy

### Cache Invalidation

**Current**: Manual invalidation on updates

**Recommendations**:
1. **Event Updates**: Invalidate event cache + related caches
2. **Booking Creation**: Invalidate event capacity cache
3. **Payment Confirmation**: Invalidate booking cache

### Cache Stampede Prevention

**Current**: Basic caching

**Recommendations**:
1. **Lock-and-Check Pattern**:
   ```csharp
   // Check cache
   var cached = await _cache.GetAsync(key);
   if (cached != null) return cached;
   
   // Acquire lock
   var lockKey = $"cache:lock:{key}";
   if (await _redis.LockTakeAsync(lockKey, "locked", TimeSpan.FromSeconds(5)))
   {
       try
       {
           // Double-check cache
           cached = await _cache.GetAsync(key);
           if (cached != null) return cached;
           
           // Load from database
           var data = await LoadFromDatabase();
           await _cache.SetAsync(key, data, TimeSpan.FromMinutes(5));
           return data;
       }
       finally
       {
           await _redis.LockReleaseAsync(lockKey, "locked");
       }
   }
   else
   {
       // Wait and retry cache
       await Task.Delay(100);
       return await _cache.GetAsync(key);
   }
   ```

2. **Cache Warming**: Pre-populate cache for popular events

### Cache Metrics

Monitor:
- Cache hit rate (target: > 80%)
- Cache miss rate
- Cache eviction rate

---

## Rate Limiting Tuning

### Current Configuration

```json
{
  "RateLimiting": {
    "LoginEndpoints": {
      "PerIp": { "PermitLimit": 5, "WindowMinutes": 15 },
      "PerUser": { "PermitLimit": 10, "WindowMinutes": 15 }
    },
    "PaymentEndpoints": {
      "PermitLimit": 20,
      "WindowMinutes": 1
    }
  }
}
```

### Recommendations

1. **Login Endpoints**: Current limits are good for brute-force protection
2. **Payment Endpoints**: Consider increasing to 50/minute for legitimate users
3. **Public Endpoints**: Add rate limiting (100/minute per IP)

### Graceful Degradation

- Return 429 with `Retry-After` header
- Log rate limit violations
- Consider sliding window for smoother rate limiting

---

## Concurrency Optimization

### Seat Locking

**Current**: Redis distributed locking

**Optimizations**:
1. **Lock Granularity**: Lock individual seats (already implemented)
2. **Lock Timeout**: 15 minutes (good)
3. **Lock Retry**: Implement exponential backoff

### Booking Creation

**Bottlenecks**:
1. Database writes
2. Redis lock acquisition
3. Event capacity checks

**Optimizations**:
1. **Batch Operations**: Batch seat locks in single transaction
2. **Optimistic Concurrency**: Use row version for conflict detection
3. **Async Processing**: Move non-critical operations to background

---

## Monitoring & Metrics

### Key Metrics to Monitor

1. **Request Latency**
   - P50, P95, P99 percentiles
   - Per endpoint breakdown

2. **Error Rates**
   - 4xx errors (client errors)
   - 5xx errors (server errors)
   - Timeout errors

3. **Redis Metrics**
   - Lock wait time
   - Lock contention
   - Cache hit/miss rates

4. **Database Metrics**
   - Query duration
   - Connection pool usage
   - Slow query count

5. **Throughput**
   - Requests per second
   - Successful operations per second

### Prometheus Queries

```promql
# P95 latency
histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[5m]))

# Error rate
rate(http_requests_total{status=~"5.."}[5m]) / rate(http_requests_total[5m])

# Redis lock wait time
histogram_quantile(0.95, rate(redis_lock_wait_seconds_bucket[5m]))

# Cache hit rate
rate(cache_hits_total[5m]) / (rate(cache_hits_total[5m]) + rate(cache_misses_total[5m]))
```

---

## Load Testing Results

### Baseline Performance

Run load tests before and after optimizations:

```bash
cd tests/LoadTests
export API_BASE_URL=https://localhost:5001
export ACCESS_TOKEN=your_token
export TEST_EVENT_ID=event_uuid
dotnet run
```

### Expected Improvements

After optimization:
- **P95 Latency**: 30-50% reduction
- **Throughput**: 2-3x increase
- **Error Rate**: < 0.1%

---

## Common Bottlenecks & Solutions

### 1. Database Connection Pool Exhaustion

**Symptoms**: High latency, connection timeout errors

**Solution**:
- Increase connection pool size
- Use read replicas for read-heavy operations
- Implement connection retry with backoff

### 2. Redis Lock Contention

**Symptoms**: High lock wait times, failed lock acquisitions

**Solution**:
- Reduce lock duration
- Increase lock timeout
- Implement lock queuing

### 3. Cache Stampede

**Symptoms**: Sudden spike in database queries

**Solution**:
- Implement lock-and-check pattern
- Use cache warming
- Increase cache TTL for stable data

### 4. N+1 Query Problem

**Symptoms**: High database query count, slow list endpoints

**Solution**:
- Use `.Include()` for related entities
- Use projection queries
- Consider Dapper for complex queries

---

## Performance Checklist

- [ ] Database indexes created for frequently queried fields
- [ ] Connection pooling configured appropriately
- [ ] Redis connection pool optimized
- [ ] Cache invalidation strategy implemented
- [ ] Cache stampede prevention in place
- [ ] Rate limiting thresholds tuned
- [ ] Redis lock metrics monitored
- [ ] Database query metrics collected
- [ ] Load tests run regularly
- [ ] Performance regression tests in CI/CD

---

## Next Steps

1. **Run Baseline Load Tests**: Establish current performance metrics
2. **Identify Bottlenecks**: Use APM tools and metrics
3. **Apply Optimizations**: Implement recommended changes
4. **Re-test**: Validate improvements
5. **Monitor**: Set up alerts for performance degradation


