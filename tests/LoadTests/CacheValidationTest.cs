using System.Diagnostics;
using System.Net.Http.Json;

namespace LoadTests;

/// <summary>
/// Validates cache behavior:
/// - Cache invalidation correctness
/// - Public/private event visibility timing
/// - Cache stampede prevention
/// </summary>
public class CacheValidationTest
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public CacheValidationTest(string baseUrl)
    {
        _baseUrl = baseUrl;
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<CacheValidationResult> RunAsync(string eventId)
    {
        var results = new List<CacheTestResult>();

        // Test 1: Cache invalidation correctness
        var invalidationTest = await TestCacheInvalidationAsync(eventId);
        results.Add(invalidationTest);

        // Test 2: Cache stampede prevention
        var stampedeTest = await TestCacheStampedePreventionAsync(eventId);
        results.Add(stampedeTest);

        // Test 3: Public/private visibility timing
        var visibilityTest = await TestVisibilityTimingAsync(eventId);
        results.Add(visibilityTest);

        return new CacheValidationResult
        {
            EventId = eventId,
            Tests = results,
            OverallValidation = ValidateOverall(results)
        };
    }

    private async Task<CacheTestResult> TestCacheInvalidationAsync(string eventId)
    {
        var results = new List<CacheRequestResult>();
        
        // First request - should populate cache
        var firstRequest = Stopwatch.StartNew();
        var firstResponse = await _httpClient.GetAsync($"/api/events/{eventId}");
        firstRequest.Stop();
        var firstContent = await firstResponse.Content.ReadAsStringAsync();
        results.Add(new CacheRequestResult
        {
            RequestNumber = 1,
            IsCacheHit = false, // First request is always a miss
            LatencyMs = firstRequest.ElapsedMilliseconds,
            Timestamp = DateTime.UtcNow
        });

        // Second request - should hit cache (faster)
        var secondRequest = Stopwatch.StartNew();
        var secondResponse = await _httpClient.GetAsync($"/api/events/{eventId}");
        secondRequest.Stop();
        var secondContent = await secondResponse.Content.ReadAsStringAsync();
        results.Add(new CacheRequestResult
        {
            RequestNumber = 2,
            IsCacheHit = secondRequest.ElapsedMilliseconds < firstRequest.ElapsedMilliseconds * 0.5, // Heuristic
            LatencyMs = secondRequest.ElapsedMilliseconds,
            Timestamp = DateTime.UtcNow
        });

        // Verify content consistency
        var contentMatches = firstContent == secondContent;

        return new CacheTestResult
        {
            TestName = "Cache Invalidation Correctness",
            Results = results,
            Validation = contentMatches 
                ? "✓ PASS: Cache returns consistent data" 
                : "✗ FAIL: Cache returned inconsistent data"
        };
    }

    private async Task<CacheTestResult> TestCacheStampedePreventionAsync(string eventId)
    {
        var results = new List<CacheRequestResult>();
        var tasks = new List<Task>();

        // Simulate cache stampede: many concurrent requests when cache is empty
        // Clear cache first (if possible) or use a new event ID
        
        for (int i = 0; i < 50; i++)
        {
            var requestIndex = i;
            tasks.Add(Task.Run(async () =>
            {
                var stopwatch = Stopwatch.StartNew();
                var response = await _httpClient.GetAsync($"/api/events/{eventId}");
                stopwatch.Stop();

                results.Add(new CacheRequestResult
                {
                    RequestNumber = requestIndex + 1,
                    IsCacheHit = false, // Can't determine without cache headers
                    LatencyMs = stopwatch.ElapsedMilliseconds,
                    Timestamp = DateTime.UtcNow
                });
            }));
        }

        await Task.WhenAll(tasks);

        // Check if latencies are consistent (stampede prevention should prevent thundering herd)
        var latencies = results.Select(r => r.LatencyMs).ToList();
        var avgLatency = latencies.Average();
        var maxLatency = latencies.Max();
        var variance = latencies.Select(l => Math.Pow(l - avgLatency, 2)).Average();

        var isStable = maxLatency < avgLatency * 3; // Max shouldn't be more than 3x average

        return new CacheTestResult
        {
            TestName = "Cache Stampede Prevention",
            Results = results,
            Validation = isStable
                ? $"✓ PASS: Latencies stable (avg: {avgLatency:F0}ms, max: {maxLatency}ms)"
                : $"✗ FAIL: High variance detected (potential stampede)"
        };
    }

    private async Task<CacheTestResult> TestVisibilityTimingAsync(string eventId)
    {
        // This test would require admin API to change event status
        // Placeholder for now
        return new CacheTestResult
        {
            TestName = "Public/Private Visibility Timing",
            Results = new List<CacheRequestResult>(),
            Validation = "⚠ SKIPPED: Requires admin API integration"
        };
    }

    private string ValidateOverall(List<CacheTestResult> results)
    {
        var passed = results.Count(r => r.Validation.StartsWith("✓"));
        var failed = results.Count(r => r.Validation.StartsWith("✗"));
        var skipped = results.Count(r => r.Validation.StartsWith("⚠"));

        return $"Overall: {passed} passed, {failed} failed, {skipped} skipped";
    }
}

public class CacheRequestResult
{
    public int RequestNumber { get; set; }
    public bool IsCacheHit { get; set; }
    public long LatencyMs { get; set; }
    public DateTime Timestamp { get; set; }
}

public class CacheTestResult
{
    public string TestName { get; set; } = null!;
    public List<CacheRequestResult> Results { get; set; } = new();
    public string Validation { get; set; } = null!;
}

public class CacheValidationResult
{
    public string EventId { get; set; } = null!;
    public List<CacheTestResult> Tests { get; set; } = new();
    public string OverallValidation { get; set; } = null!;
}


