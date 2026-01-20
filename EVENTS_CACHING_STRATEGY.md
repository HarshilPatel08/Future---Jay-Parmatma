# Events Module - Caching Strategy

## Overview

This document explains the caching strategy for optimizing read-heavy public event browsing endpoints.

---

## Caching Goals

1. **Performance**: Reduce database load for frequently accessed public events
2. **Scalability**: Handle high traffic on public browsing endpoints
3. **Consistency**: Balance cache freshness with performance
4. **Maintainability**: Clear cache invalidation strategy

---

## Cache Strategy: Read-Through Pattern

### Pattern Overview

```
Request → Check Cache → Cache Hit? → Return Cached Data
                    ↓ Cache Miss
                    Query Database → Store in Cache → Return Data
```

### Benefits

- **Transparent**: Application layer doesn't need to know about cache
- **Automatic**: Cache population happens on cache miss
- **Simple**: Easy to understand and maintain

---

## Cache Key Design

### Key Structure

**Format**: `events:{operation}:{parameters}`

### Cache Keys

#### 1. Public Events List

**Key Pattern**: `events:public:list:{filters}`

**Parameters Included**:
- `startDate` (if provided)
- `endDate` (if provided)
- `city` (if provided)
- `category` (if provided)
- `searchTerm` (if provided)
- `page`
- `pageSize`

**Example Keys**:
- `events:public:list:page:1:pageSize:20`
- `events:public:list:city:NewYork:category:Music:page:1:pageSize:20`
- `events:public:list:startDate:2024-01-01:endDate:2024-12-31:page:1:pageSize:20`

**Key Generation**:
- Sort parameters alphabetically
- Hash or encode parameters to keep keys manageable
- Include pagination in key (different pages = different cache entries)

#### 2. Single Event

**Key Pattern**: `events:public:{eventId}`

**Example**: `events:public:123e4567-e89b-12d3-a456-426614174000`

**Note**: Only cache published events (public access)

---

## Cache Invalidation Strategy

### Invalidation Triggers

#### 1. Event Created
- **Action**: Invalidate all public list caches
- **Reason**: New event might appear in public lists
- **Pattern**: `events:public:list:*`

#### 2. Event Updated
- **Action**: 
  - Invalidate specific event cache: `events:public:{eventId}`
  - Invalidate all public list caches: `events:public:list:*`
- **Reason**: Event details changed, might affect list queries

#### 3. Event Published
- **Action**:
  - Invalidate all public list caches: `events:public:list:*`
  - Cache the newly published event: `events:public:{eventId}`
- **Reason**: Event becomes visible to public

#### 4. Event Cancelled
- **Action**:
  - Remove from cache: `events:public:{eventId}`
  - Invalidate all public list caches: `events:public:list:*`
- **Reason**: Event no longer available

#### 5. Event Approved/Rejected
- **Action**: No cache invalidation (not public yet)
- **Reason**: Event not visible to public

### Invalidation Implementation

**Pattern-Based Invalidation**:
- Use Redis `KEYS` or `SCAN` with pattern matching
- For production: Use Redis Streams or pub/sub for distributed invalidation

**Key Removal**:
- `DEL events:public:{eventId}` - Remove specific event
- `KEYS events:public:list:*` + `DEL` - Remove all list caches

---

## Cache Expiration

### TTL Strategy

**Default TTL**: 60 seconds (configurable)

**Rationale**:
- Public events don't change frequently
- 60 seconds balances freshness vs performance
- Short enough to catch updates quickly
- Long enough to reduce database load significantly

### Sliding vs Absolute Expiration

**Choice**: Absolute expiration (fixed TTL)

**Reason**:
- Simpler to reason about
- Consistent cache refresh
- Predictable memory usage

---

## Implementation Layers

### Infrastructure Layer

**Cache Service Interface**:
- Extend `ICacheService` from Shared/Infrastructure
- Add pattern-based invalidation methods

**Cache Key Generator**:
- Utility class for consistent key generation
- Handles parameter serialization

### Application Layer

**Query Handlers**:
- Check cache before database query
- Store results in cache on cache miss
- Return cached or fresh data

**Command Handlers**:
- Invalidate relevant cache keys
- After successful command execution

---

## Cache Data Structure

### Public Events List

**Cached Data**:
```json
{
  "data": [...EventListItemDto...],
  "totalCount": 100,
  "page": 1,
  "pageSize": 20
}
```

**Storage**: JSON serialized `PagedResultDto<EventListItemDto>`

### Single Event

**Cached Data**: `EventDto` (JSON serialized)

---

## Performance Considerations

### Cache Hit Rate

**Expected**: 80-90% for public events list
**Reason**: Public browsing is read-heavy, same queries repeated

### Cache Size

**Estimation**:
- Single event: ~2-5 KB
- Event list (20 items): ~10-20 KB
- Total cache: ~100-500 MB for 10,000 events

### Database Load Reduction

**Expected**: 80-90% reduction in database queries
**Benefit**: Better scalability, lower database costs

---

## Error Handling

### Cache Failures

**Strategy**: Fail gracefully, fallback to database

**Implementation**:
- Try-catch around cache operations
- Log cache errors
- Continue with database query
- Don't fail the request

### Cache Unavailable

**Behavior**: Application continues normally
**Impact**: Slightly slower responses (database only)

---

## Monitoring & Observability

### Metrics to Track

1. **Cache Hit Rate**: `cache_hits / (cache_hits + cache_misses)`
2. **Cache Miss Rate**: Inverse of hit rate
3. **Average Response Time**: With vs without cache
4. **Cache Size**: Memory usage
5. **Invalidation Frequency**: How often cache is cleared

### Logging

- Cache hits/misses
- Cache invalidation events
- Cache errors
- Cache key patterns

---

## Future Enhancements

1. **Cache Warming**: Pre-populate cache for popular queries
2. **Distributed Caching**: Redis Cluster for high availability
3. **Cache Compression**: Reduce memory usage
4. **Smart Invalidation**: Only invalidate affected cache entries
5. **Cache Versioning**: Handle schema changes gracefully

---

## Summary

### Key Decisions:

1. ✅ **Read-Through Pattern**: Simple, transparent caching
2. ✅ **Pattern-Based Keys**: Include all filter parameters
3. ✅ **Aggressive Invalidation**: Clear all list caches on changes
4. ✅ **60-Second TTL**: Balance freshness and performance
5. ✅ **Fail-Safe**: Fallback to database on cache errors

### Benefits:

- **Performance**: 80-90% cache hit rate expected
- **Scalability**: Reduced database load
- **Maintainability**: Clear invalidation strategy
- **Reliability**: Graceful degradation on cache failures

---

**Ready to implement?** This strategy ensures:
- ✅ Optimal performance for read-heavy endpoints
- ✅ Consistent cache invalidation
- ✅ Production-ready caching solution
- ✅ Clean Architecture compliance


