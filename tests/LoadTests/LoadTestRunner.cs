using System.Text.Json;

namespace LoadTests;

/// <summary>
/// Main runner for all load tests
/// Orchestrates test execution and generates reports
/// </summary>
public class LoadTestRunner
{
    private readonly string _baseUrl;
    private readonly LoadTestConfig _config;

    public LoadTestRunner(string baseUrl, LoadTestConfig config)
    {
        _baseUrl = baseUrl;
        _config = config;
    }

    public async Task<LoadTestReport> RunAllTestsAsync()
    {
        var report = new LoadTestReport
        {
            StartTime = DateTime.UtcNow,
            Config = _config
        };

        var results = new List<TestResult>();

        // 1. Concurrent Seat Reservation Test
        if (_config.RunConcurrentSeatReservationTest)
        {
            Console.WriteLine("Running Concurrent Seat Reservation Test...");
            var seatTest = new ConcurrentSeatReservationTest(
                _baseUrl,
                _config.ConcurrentSeatReservationUsers,
                _config.TestEventId,
                _config.TestSeats);
            
            var seatResult = await seatTest.RunAsync(_config.AccessToken);
            results.Add(new TestResult
            {
                TestName = seatResult.TestName,
                Status = seatResult.Validation.StartsWith("✓") ? "PASS" : "FAIL",
                Details = seatResult
            });
        }

        // 2. Parallel Booking Creation Test
        if (_config.RunParallelBookingTest)
        {
            Console.WriteLine("Running Parallel Booking Creation Test...");
            var bookingTest = new ParallelBookingCreationTest(
                _baseUrl,
                _config.ParallelBookingUsers,
                _config.TestEventId,
                _config.AccessTokens);
            
            var bookingResult = await bookingTest.RunAsync();
            results.Add(new TestResult
            {
                TestName = bookingResult.TestName,
                Status = bookingResult.Validation.Contains("PASS") ? "PASS" : "FAIL",
                Details = bookingResult
            });
        }

        // 3. Rate Limiting Validation Test
        if (_config.RunRateLimitingTest)
        {
            Console.WriteLine("Running Rate Limiting Validation Test...");
            var rateLimitTest = new RateLimitingValidationTest(
                _baseUrl,
                "/api/auth/login",
                _config.RateLimitRequestsPerSecond,
                _config.RateLimitDurationSeconds);
            
            var rateLimitResult = await rateLimitTest.RunAsync();
            results.Add(new TestResult
            {
                TestName = rateLimitResult.TestName,
                Status = rateLimitResult.Validation.Contains("✓") ? "PASS" : "FAIL",
                Details = rateLimitResult
            });
        }

        // 4. Cache Validation Test
        if (_config.RunCacheValidationTest)
        {
            Console.WriteLine("Running Cache Validation Test...");
            var cacheTest = new CacheValidationTest(_baseUrl);
            var cacheResult = await cacheTest.RunAsync(_config.TestEventId);
            results.Add(new TestResult
            {
                TestName = "Cache Validation",
                Status = cacheResult.OverallValidation.Contains("passed") ? "PASS" : "FAIL",
                Details = cacheResult
            });
        }

        report.EndTime = DateTime.UtcNow;
        report.Duration = report.EndTime - report.StartTime;
        report.Results = results;
        report.Summary = GenerateSummary(results);

        return report;
    }

    private string GenerateSummary(List<TestResult> results)
    {
        var passed = results.Count(r => r.Status == "PASS");
        var failed = results.Count(r => r.Status == "FAIL");
        var total = results.Count;

        return $"Total Tests: {total} | Passed: {passed} | Failed: {failed}";
    }

    public async Task SaveReportAsync(LoadTestReport report, string filePath)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        var json = JsonSerializer.Serialize(report, options);
        await File.WriteAllTextAsync(filePath, json);
    }
}

public class LoadTestConfig
{
    public bool RunConcurrentSeatReservationTest { get; set; } = true;
    public bool RunParallelBookingTest { get; set; } = true;
    public bool RunRateLimitingTest { get; set; } = true;
    public bool RunCacheValidationTest { get; set; } = true;
    public bool RunWebhookReplayTest { get; set; } = false;
    public bool RunIdempotencyTest { get; set; } = false;
    public bool RunAdminApprovalTest { get; set; } = false;

    public int ConcurrentSeatReservationUsers { get; set; } = 10;
    public int ParallelBookingUsers { get; set; } = 100;
    public int RateLimitRequestsPerSecond { get; set; } = 10;
    public int RateLimitDurationSeconds { get; set; } = 60;
    public int AdminApprovalConcurrency { get; set; } = 10;

    public string TestEventId { get; set; } = null!;
    public List<string> TestEventIds { get; set; } = new();
    public List<string> TestSeats { get; set; } = new();
    public string AccessToken { get; set; } = null!;
    public List<string> AccessTokens { get; set; } = new();
    public List<string> AdminTokens { get; set; } = new();
    public string? TestBookingId { get; set; }
    public string? TestPaymentIntentId { get; set; }
    public string? WebhookSecret { get; set; }
}

public class TestResult
{
    public string TestName { get; set; } = null!;
    public string Status { get; set; } = null!;
    public object Details { get; set; } = null!;
}

public class LoadTestReport
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public TimeSpan Duration { get; set; }
    public LoadTestConfig Config { get; set; } = null!;
    public List<TestResult> Results { get; set; } = new();
    public string Summary { get; set; } = null!;
}

