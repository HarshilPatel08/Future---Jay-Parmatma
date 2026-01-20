# Load Test Suite

This directory contains load and performance tests for the Event Ticketing Platform.

## Overview

The load test suite validates:
- **Concurrency**: Simultaneous seat reservations, parallel bookings
- **Performance**: Latency (p95/p99), throughput, error rates
- **Rate Limiting**: Threshold validation, graceful 429 responses
- **Cache Behavior**: Invalidation correctness, stampede prevention
- **Distributed Locking**: Redis lock wait times, contention

## Prerequisites

1. .NET 8 SDK
2. Running API instance
3. Valid JWT access token
4. Test event ID

## Running Tests

### Setup Environment Variables

```bash
export API_BASE_URL=https://localhost:5001
export ACCESS_TOKEN=your_jwt_token_here
export TEST_EVENT_ID=event_uuid_here
```

### Run All Tests

```bash
cd tests/LoadTests
dotnet run
```

### Run Specific Tests

Modify `LoadTestConfig` in `Program.cs` to enable/disable specific tests:

```csharp
var config = new LoadTestConfig
{
    RunConcurrentSeatReservationTest = true,
    RunParallelBookingTest = true,
    RunRateLimitingTest = true,
    RunCacheValidationTest = true,
    // ... other settings
};
```

## Test Scenarios

### 1. Concurrent Seat Reservation Test

**Purpose**: Validates that Redis distributed locking prevents double-booking when multiple users try to reserve the same seats simultaneously.

**Configuration**:
- `ConcurrentSeatReservationUsers`: Number of concurrent users (default: 10)
- `TestSeats`: List of seats to test (e.g., ["A1", "A2", "A3"])

**Expected Result**: Only one booking should succeed; others should receive 409 Conflict.

### 2. Parallel Booking Creation Test

**Purpose**: Validates system stability under high concurrent load (100+ users creating bookings simultaneously).

**Configuration**:
- `ParallelBookingUsers`: Number of parallel users (default: 100)

**Expected Result**: 
- Error rate < 1% (excellent)
- Error rate < 5% (acceptable)
- P95 latency < 2 seconds
- P99 latency < 5 seconds

### 3. Rate Limiting Validation Test

**Purpose**: Validates that rate limiting thresholds trigger correctly and return graceful 429 responses.

**Configuration**:
- `RateLimitRequestsPerSecond`: Request rate (default: 10)
- `RateLimitDurationSeconds`: Test duration (default: 60)

**Expected Result**:
- Rate limiting triggers at configured threshold
- 429 responses include `Retry-After` header
- Graceful degradation (no crashes)

### 4. Cache Validation Test

**Purpose**: Validates cache behavior including invalidation correctness and stampede prevention.

**Tests**:
- Cache invalidation correctness
- Cache stampede prevention
- Public/private visibility timing

**Expected Result**:
- Cache returns consistent data
- No thundering herd effect
- Proper cache invalidation on updates

## Metrics Collected

### Request Metrics
- Total requests
- Successful requests
- Failed requests
- Average latency (ms)
- P95 latency (ms)
- P99 latency (ms)
- Requests per second

### Redis Lock Metrics
- Lock wait time
- Lock acquisition success/failure
- Lock contention count
- Active locks count

### Database Metrics
- Query count by type
- Query duration
- Query error rate

## Report Format

Test results are saved as JSON files with the format:
```
loadtest_report_YYYYMMDD_HHMMSS.json
```

Report includes:
- Test configuration
- Individual test results
- Performance metrics
- Validation status
- Summary statistics

## Performance Targets

### Latency Targets
- **P95**: < 500ms (read operations), < 2s (write operations)
- **P99**: < 1s (read operations), < 5s (write operations)

### Throughput Targets
- **Booking Creation**: > 100 requests/second
- **Event Search**: > 500 requests/second
- **Dashboard Queries**: > 50 requests/second

### Error Rate Targets
- **Target**: < 0.1%
- **Acceptable**: < 1%
- **Critical**: > 5%

## Troubleshooting

### High Error Rates
1. Check database connection pool size
2. Verify Redis connection and performance
3. Review rate limiting thresholds
4. Check application logs for errors

### High Latency
1. Review database query performance
2. Check Redis lock wait times
3. Verify cache hit rates
4. Review network latency

### Rate Limiting Not Triggering
1. Verify rate limiting configuration
2. Check if requests are hitting the correct endpoints
3. Verify rate limiting middleware is registered

## Integration with CI/CD

To integrate load tests into CI/CD pipeline:

```yaml
# Example GitHub Actions
- name: Run Load Tests
  run: |
    cd tests/LoadTests
    dotnet run
  env:
    API_BASE_URL: ${{ secrets.API_BASE_URL }}
    ACCESS_TOKEN: ${{ secrets.ACCESS_TOKEN }}
    TEST_EVENT_ID: ${{ secrets.TEST_EVENT_ID }}
```

## Next Steps

1. Add more test scenarios (webhook replay, booking expiration)
2. Integrate with k6 or NBomber for more advanced load testing
3. Add automated performance regression detection
4. Create Grafana dashboards for real-time monitoring


