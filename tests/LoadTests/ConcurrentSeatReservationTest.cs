using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;

namespace LoadTests;

/// <summary>
/// Load test for concurrent seat reservation attempts on the same seats
/// Validates that Redis distributed locking prevents double-booking
/// </summary>
public class ConcurrentSeatReservationTest
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly int _concurrentUsers;
    private readonly string _eventId;
    private readonly List<string> _targetSeats;

    public ConcurrentSeatReservationTest(string baseUrl, int concurrentUsers, string eventId, List<string> targetSeats)
    {
        _baseUrl = baseUrl;
        _concurrentUsers = concurrentUsers;
        _eventId = eventId;
        _targetSeats = targetSeats;
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<LoadTestResult> RunAsync(string accessToken)
    {
        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var results = new List<RequestResult>();
        var stopwatch = Stopwatch.StartNew();
        var tasks = new List<Task>();

        // Create concurrent booking attempts for the same seats
        for (int i = 0; i < _concurrentUsers; i++)
        {
            var userIndex = i;
            tasks.Add(Task.Run(async () =>
            {
                try
                {
                    var request = new
                    {
                        eventId = _eventId,
                        seats = _targetSeats
                    };

                    var requestStopwatch = Stopwatch.StartNew();
                    var response = await _httpClient.PostAsJsonAsync("/api/bookings", request);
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
        var conflictErrors = results.Where(r => r.StatusCode == 409).ToList();

        return new LoadTestResult
        {
            TestName = "Concurrent Seat Reservation",
            TotalRequests = _concurrentUsers,
            SuccessfulRequests = successfulBookings.Count,
            FailedRequests = failedBookings.Count,
            ConflictErrors = conflictErrors.Count,
            TotalDurationMs = stopwatch.ElapsedMilliseconds,
            AverageLatencyMs = results.Average(r => r.DurationMs),
            P95LatencyMs = CalculatePercentile(results.Select(r => r.DurationMs).ToList(), 95),
            P99LatencyMs = CalculatePercentile(results.Select(r => r.DurationMs).ToList(), 99),
            MinLatencyMs = results.Min(r => r.DurationMs),
            MaxLatencyMs = results.Max(r => r.DurationMs),
            RequestsPerSecond = _concurrentUsers / (stopwatch.ElapsedMilliseconds / 1000.0),
            Results = results,
            Validation = ValidateResults(successfulBookings, conflictErrors)
        };
    }

    private string ValidateResults(List<RequestResult> successfulBookings, List<RequestResult> conflictErrors)
    {
        // Only one booking should succeed when multiple users try to book the same seats
        if (successfulBookings.Count == 1)
        {
            return "✓ PASS: Exactly one booking succeeded (correct concurrency handling)";
        }
        else if (successfulBookings.Count == 0)
        {
            return "⚠ WARNING: No bookings succeeded (all seats may have been already booked)";
        }
        else
        {
            return $"✗ FAIL: {successfulBookings.Count} bookings succeeded (potential double-booking issue)";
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

public class RequestResult
{
    public int UserIndex { get; set; }
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public long DurationMs { get; set; }
    public string? Response { get; set; }
    public string? Error { get; set; }
    public DateTime Timestamp { get; set; }
}

public class LoadTestResult
{
    public string TestName { get; set; } = null!;
    public int TotalRequests { get; set; }
    public int SuccessfulRequests { get; set; }
    public int FailedRequests { get; set; }
    public int ConflictErrors { get; set; }
    public long TotalDurationMs { get; set; }
    public double AverageLatencyMs { get; set; }
    public double P95LatencyMs { get; set; }
    public double P99LatencyMs { get; set; }
    public long MinLatencyMs { get; set; }
    public long MaxLatencyMs { get; set; }
    public double RequestsPerSecond { get; set; }
    public List<RequestResult> Results { get; set; } = new();
    public string Validation { get; set; } = null!;
}


