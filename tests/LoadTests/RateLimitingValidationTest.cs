using System.Diagnostics;
using System.Net.Http.Json;

namespace LoadTests;

/// <summary>
/// Validates rate limiting thresholds and graceful 429 responses
/// </summary>
public class RateLimitingValidationTest
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _endpoint;
    private readonly int _requestsPerSecond;
    private readonly int _durationSeconds;

    public RateLimitingValidationTest(
        string baseUrl,
        string endpoint,
        int requestsPerSecond,
        int durationSeconds)
    {
        _baseUrl = baseUrl;
        _endpoint = endpoint;
        _requestsPerSecond = requestsPerSecond;
        _durationSeconds = durationSeconds;
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<RateLimitingTestResult> RunAsync(string? accessToken = null)
    {
        if (!string.IsNullOrEmpty(accessToken))
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        }

        var results = new List<RateLimitRequestResult>();
        var stopwatch = Stopwatch.StartNew();
        var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(_durationSeconds));
        
        var totalRequests = 0;
        var rateLimitedRequests = 0;
        var successfulRequests = 0;
        var otherErrors = 0;

        try
        {
            while (!cancellationTokenSource.Token.IsCancellationRequested)
            {
                var batchTasks = new List<Task>();
                
                // Send requests at specified rate
                for (int i = 0; i < _requestsPerSecond; i++)
                {
                    var requestIndex = totalRequests++;
                    batchTasks.Add(Task.Run(async () =>
                    {
                        try
                        {
                            var requestStopwatch = Stopwatch.StartNew();
                            var response = await _httpClient.GetAsync(_endpoint);
                            requestStopwatch.Stop();

                            var content = await response.Content.ReadAsStringAsync();
                            
                            results.Add(new RateLimitRequestResult
                            {
                                RequestIndex = requestIndex,
                                StatusCode = (int)response.StatusCode,
                                IsRateLimited = response.StatusCode == System.Net.HttpStatusCode.TooManyRequests,
                                IsSuccess = response.IsSuccessStatusCode,
                                DurationMs = requestStopwatch.ElapsedMilliseconds,
                                RetryAfter = response.Headers.Contains("Retry-After") 
                                    ? response.Headers.GetValues("Retry-After").FirstOrDefault() 
                                    : null,
                                Timestamp = DateTime.UtcNow
                            });

                            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                            {
                                Interlocked.Increment(ref rateLimitedRequests);
                            }
                            else if (response.IsSuccessStatusCode)
                            {
                                Interlocked.Increment(ref successfulRequests);
                            }
                            else
                            {
                                Interlocked.Increment(ref otherErrors);
                            }
                        }
                        catch (Exception ex)
                        {
                            results.Add(new RateLimitRequestResult
                            {
                                RequestIndex = requestIndex,
                                StatusCode = 0,
                                IsRateLimited = false,
                                IsSuccess = false,
                                Error = ex.Message,
                                Timestamp = DateTime.UtcNow
                            });
                            Interlocked.Increment(ref otherErrors);
                        }
                    }));
                }

                await Task.WhenAll(batchTasks);
                
                // Wait 1 second before next batch
                await Task.Delay(1000, cancellationTokenSource.Token);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when duration expires
        }

        stopwatch.Stop();

        return new RateLimitingTestResult
        {
            TestName = $"Rate Limiting Validation - {_endpoint}",
            TotalRequests = totalRequests,
            SuccessfulRequests = successfulRequests,
            RateLimitedRequests = rateLimitedRequests,
            OtherErrors = otherErrors,
            DurationSeconds = _durationSeconds,
            RequestsPerSecond = _requestsPerSecond,
            AverageLatencyMs = results.Average(r => r.DurationMs),
            P95LatencyMs = CalculatePercentile(results.Select(r => r.DurationMs).ToList(), 95),
            P99LatencyMs = CalculatePercentile(results.Select(r => r.DurationMs).ToList(), 99),
            Results = results,
            Validation = ValidateRateLimiting(rateLimitedRequests, totalRequests, results)
        };
    }

    private string ValidateRateLimiting(
        int rateLimitedRequests, 
        int totalRequests, 
        List<RateLimitRequestResult> results)
    {
        var rateLimitPercentage = (double)rateLimitedRequests / totalRequests * 100;
        
        // Check if 429 responses include Retry-After header
        var rateLimitedResults = results.Where(r => r.IsRateLimited).ToList();
        var hasRetryAfter = rateLimitedResults.Any(r => !string.IsNullOrEmpty(r.RetryAfter));

        var validations = new List<string>();

        if (rateLimitedRequests > 0)
        {
            validations.Add($"✓ Rate limiting triggered: {rateLimitedRequests} requests received 429");
        }
        else
        {
            validations.Add($"⚠ Rate limiting not triggered (may need higher load)");
        }

        if (hasRetryAfter)
        {
            validations.Add($"✓ Retry-After header present in 429 responses");
        }
        else if (rateLimitedRequests > 0)
        {
            validations.Add($"⚠ Retry-After header missing in 429 responses");
        }

        return string.Join(" | ", validations);
    }

    private double CalculatePercentile(List<long> values, double percentile)
    {
        if (values.Count == 0) return 0;
        values.Sort();
        var index = (int)Math.Ceiling(percentile / 100.0 * values.Count) - 1;
        return values[Math.Max(0, Math.Min(index, values.Count - 1))];
    }
}

public class RateLimitRequestResult
{
    public int RequestIndex { get; set; }
    public int StatusCode { get; set; }
    public bool IsRateLimited { get; set; }
    public bool IsSuccess { get; set; }
    public long DurationMs { get; set; }
    public string? RetryAfter { get; set; }
    public string? Error { get; set; }
    public DateTime Timestamp { get; set; }
}

public class RateLimitingTestResult
{
    public string TestName { get; set; } = null!;
    public int TotalRequests { get; set; }
    public int SuccessfulRequests { get; set; }
    public int RateLimitedRequests { get; set; }
    public int OtherErrors { get; set; }
    public int DurationSeconds { get; set; }
    public int RequestsPerSecond { get; set; }
    public double AverageLatencyMs { get; set; }
    public double P95LatencyMs { get; set; }
    public double P99LatencyMs { get; set; }
    public List<RateLimitRequestResult> Results { get; set; } = new();
    public string Validation { get; set; } = null!;
}


