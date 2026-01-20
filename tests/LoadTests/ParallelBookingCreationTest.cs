using System.Diagnostics;
using System.Net.Http.Json;

namespace LoadTests;

/// <summary>
/// Load test for parallel booking creation by 100+ users
/// Validates system stability under high concurrent load
/// </summary>
public class ParallelBookingCreationTest
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly int _totalUsers;
    private readonly string _eventId;
    private readonly List<string> _accessTokens;

    public ParallelBookingCreationTest(
        string baseUrl, 
        int totalUsers, 
        string eventId, 
        List<string> accessTokens)
    {
        _baseUrl = baseUrl;
        _totalUsers = totalUsers;
        _eventId = eventId;
        _accessTokens = accessTokens;
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<LoadTestResult> RunAsync()
    {
        var results = new List<RequestResult>();
        var stopwatch = Stopwatch.StartNew();
        var tasks = new List<Task>();

        // Create parallel booking attempts from different users
        for (int i = 0; i < _totalUsers; i++)
        {
            var userIndex = i;
            var token = _accessTokens[i % _accessTokens.Count]; // Cycle through tokens
            
            tasks.Add(Task.Run(async () =>
            {
                try
                {
                    var client = new HttpClient { BaseAddress = new Uri(_baseUrl) };
                    client.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                    // Each user tries to book different seats
                    var seats = new List<string> { $"A{userIndex + 1}", $"B{userIndex + 1}" };
                    
                    var request = new
                    {
                        eventId = _eventId,
                        seats = seats
                    };

                    var requestStopwatch = Stopwatch.StartNew();
                    var response = await client.PostAsJsonAsync("/api/bookings", request);
                    requestStopwatch.Stop();

                    var content = await response.Content.ReadAsStringAsync();
                    var isSuccess = response.IsSuccessStatusCode;

                    results.Add(new RequestResult
                    {
                        UserIndex = userIndex,
                        StatusCode = (int)response.StatusCode,
                        IsSuccess = isSuccess,
                        DurationMs = requestStopwatch.ElapsedMilliseconds,
                        Response = content,
                        Timestamp = DateTime.UtcNow
                    });
                }
                catch (Exception ex)
                {
                    results.Add(new RequestResult
                    {
                        UserIndex = userIndex,
                        StatusCode = 0,
                        IsSuccess = false,
                        DurationMs = 0,
                        Error = ex.Message,
                        Timestamp = DateTime.UtcNow
                    });
                }
            }));
        }

        await Task.WhenAll(tasks);
        stopwatch.Stop();

        var successfulBookings = results.Where(r => r.IsSuccess).ToList();
        var failedBookings = results.Where(r => !r.IsSuccess).ToList();
        var errorRate = (double)failedBookings.Count / _totalUsers * 100;

        return new LoadTestResult
        {
            TestName = $"Parallel Booking Creation ({_totalUsers} users)",
            TotalRequests = _totalUsers,
            SuccessfulRequests = successfulBookings.Count,
            FailedRequests = failedBookings.Count,
            TotalDurationMs = stopwatch.ElapsedMilliseconds,
            AverageLatencyMs = results.Average(r => r.DurationMs),
            P95LatencyMs = CalculatePercentile(results.Select(r => r.DurationMs).ToList(), 95),
            P99LatencyMs = CalculatePercentile(results.Select(r => r.DurationMs).ToList(), 99),
            MinLatencyMs = results.Min(r => r.DurationMs),
            MaxLatencyMs = results.Max(r => r.DurationMs),
            RequestsPerSecond = _totalUsers / (stopwatch.ElapsedMilliseconds / 1000.0),
            Results = results,
            Validation = ValidateResults(successfulBookings.Count, errorRate)
        };
    }

    private string ValidateResults(int successfulCount, double errorRate)
    {
        if (errorRate < 1.0)
        {
            return $"✓ PASS: {successfulCount} bookings succeeded, {errorRate:F2}% error rate (excellent)";
        }
        else if (errorRate < 5.0)
        {
            return $"⚠ ACCEPTABLE: {successfulCount} bookings succeeded, {errorRate:F2}% error rate (acceptable)";
        }
        else
        {
            return $"✗ FAIL: {successfulCount} bookings succeeded, {errorRate:F2}% error rate (too high)";
        }
    }

    private double CalculatePercentile(List<long> values, double percentile)
    {
        if (values.Count == 0) return 0;
        values.Sort();
        var index = (int)Math.Ceiling(percentile / 100.0 * values.Count) - 1;
        return values[Math.Max(0, Math.Min(index, values.Count - 1))];
    }
}


