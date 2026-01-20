using System.Diagnostics;
using System.Net.Http.Json;

namespace LoadTests;

/// <summary>
/// Tests parallel admin event approvals
/// Validates that concurrent approvals don't cause race conditions
/// </summary>
public class AdminParallelApprovalTest
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly int _concurrentAdmins;
    private readonly List<string> _adminTokens;
    private readonly List<string> _eventIds;

    public AdminParallelApprovalTest(
        string baseUrl,
        int concurrentAdmins,
        List<string> adminTokens,
        List<string> eventIds)
    {
        _baseUrl = baseUrl;
        _concurrentAdmins = concurrentAdmins;
        _adminTokens = adminTokens;
        _eventIds = eventIds;
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<AdminApprovalTestResult> RunAsync()
    {
        var results = new List<AdminApprovalRequestResult>();
        var stopwatch = Stopwatch.StartNew();
        var tasks = new List<Task>();

        // Each admin approves a different event in parallel
        for (int i = 0; i < _concurrentAdmins; i++)
        {
            var adminIndex = i;
            var adminToken = _adminTokens[i % _adminTokens.Count];
            var eventId = _eventIds[i % _eventIds.Count];

            tasks.Add(Task.Run(async () =>
            {
                try
                {
                    var client = new HttpClient { BaseAddress = new Uri(_baseUrl) };
                    client.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

                    var request = new
                    {
                        adminNotes = $"Approved by admin {adminIndex + 1}"
                    };

                    var requestStopwatch = Stopwatch.StartNew();
                    var response = await client.PostAsJsonAsync($"/api/admin/events/{eventId}/approve", request);
                    requestStopwatch.Stop();

                    var content = await response.Content.ReadAsStringAsync();
                    var isSuccess = response.IsSuccessStatusCode;

                    results.Add(new AdminApprovalRequestResult
                    {
                        AdminIndex = adminIndex,
                        EventId = eventId,
                        StatusCode = (int)response.StatusCode,
                        IsSuccess = isSuccess,
                        DurationMs = requestStopwatch.ElapsedMilliseconds,
                        Response = content,
                        Timestamp = DateTime.UtcNow
                    });
                }
                catch (Exception ex)
                {
                    results.Add(new AdminApprovalRequestResult
                    {
                        AdminIndex = adminIndex,
                        EventId = eventId,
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

        var successfulApprovals = results.Where(r => r.IsSuccess).ToList();
        var failedApprovals = results.Where(r => !r.IsSuccess).ToList();
        var errorRate = (double)failedApprovals.Count / _concurrentAdmins * 100;

        return new AdminApprovalTestResult
        {
            TestName = $"Parallel Admin Approvals ({_concurrentAdmins} admins)",
            TotalRequests = _concurrentAdmins,
            SuccessfulRequests = successfulApprovals.Count,
            FailedRequests = failedApprovals.Count,
            ErrorRate = errorRate,
            TotalDurationMs = stopwatch.ElapsedMilliseconds,
            AverageLatencyMs = results.Average(r => r.DurationMs),
            P95LatencyMs = CalculatePercentile(results.Select(r => r.DurationMs).ToList(), 95),
            P99LatencyMs = CalculatePercentile(results.Select(r => r.DurationMs).ToList(), 99),
            Results = results,
            Validation = ValidateParallelApprovals(successfulApprovals.Count, errorRate)
        };
    }

    private string ValidateParallelApprovals(int successfulCount, double errorRate)
    {
        if (errorRate < 1.0)
        {
            return $"✓ PASS: {successfulCount} approvals succeeded, {errorRate:F2}% error rate (excellent)";
        }
        else if (errorRate < 5.0)
        {
            return $"⚠ ACCEPTABLE: {successfulCount} approvals succeeded, {errorRate:F2}% error rate";
        }
        else
        {
            return $"✗ FAIL: {successfulCount} approvals succeeded, {errorRate:F2}% error rate (too high)";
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

public class AdminApprovalRequestResult
{
    public int AdminIndex { get; set; }
    public string EventId { get; set; } = null!;
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public long DurationMs { get; set; }
    public string? Response { get; set; }
    public string? Error { get; set; }
    public DateTime Timestamp { get; set; }
}

public class AdminApprovalTestResult
{
    public string TestName { get; set; } = null!;
    public int TotalRequests { get; set; }
    public int SuccessfulRequests { get; set; }
    public int FailedRequests { get; set; }
    public double ErrorRate { get; set; }
    public long TotalDurationMs { get; set; }
    public double AverageLatencyMs { get; set; }
    public double P95LatencyMs { get; set; }
    public double P99LatencyMs { get; set; }
    public List<AdminApprovalRequestResult> Results { get; set; } = new();
    public string Validation { get; set; } = null!;
}


