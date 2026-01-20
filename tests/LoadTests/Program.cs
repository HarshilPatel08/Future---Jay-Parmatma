using LoadTests;
using System.Text.Json;

namespace LoadTests;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Event Ticketing Platform - Load Test Suite ===\n");

        // Configuration
        var baseUrl = Environment.GetEnvironmentVariable("API_BASE_URL") ?? "https://localhost:5001";
        var accessToken = Environment.GetEnvironmentVariable("ACCESS_TOKEN") ?? "";
        var testEventId = Environment.GetEnvironmentVariable("TEST_EVENT_ID") ?? "";

        if (string.IsNullOrEmpty(accessToken) || string.IsNullOrEmpty(testEventId))
        {
            Console.WriteLine("ERROR: ACCESS_TOKEN and TEST_EVENT_ID environment variables are required");
            Console.WriteLine("Usage:");
            Console.WriteLine("  export API_BASE_URL=https://localhost:5001");
            Console.WriteLine("  export ACCESS_TOKEN=your_jwt_token");
            Console.WriteLine("  export TEST_EVENT_ID=event_uuid");
            Console.WriteLine("  dotnet run");
            return;
        }

        // Generate multiple access tokens for parallel tests
        var accessTokens = new List<string> { accessToken };
        // In real scenario, you'd generate tokens for multiple test users

        var config = new LoadTestConfig
        {
            RunConcurrentSeatReservationTest = true,
            RunParallelBookingTest = true,
            RunRateLimitingTest = true,
            RunCacheValidationTest = true,
            RunWebhookReplayTest = false, // Requires webhook secret
            RunIdempotencyTest = false, // Requires booking ID
            RunAdminApprovalTest = false, // Requires admin tokens
            ConcurrentSeatReservationUsers = 10,
            ParallelBookingUsers = 100,
            RateLimitRequestsPerSecond = 10,
            RateLimitDurationSeconds = 60,
            AdminApprovalConcurrency = 10,
            TestEventId = testEventId,
            TestEventIds = new List<string> { testEventId }, // For admin approval test
            TestSeats = new List<string> { "A1", "A2", "A3" },
            AccessToken = accessToken,
            AccessTokens = accessTokens,
            AdminTokens = new List<string>(), // Add admin tokens if testing admin approvals
            WebhookSecret = Environment.GetEnvironmentVariable("WEBHOOK_SECRET")
        };

        var runner = new LoadTestRunner(baseUrl, config);
        
        Console.WriteLine("Starting load tests...\n");
        var report = await runner.RunAllTestsAsync();

        // Print summary
        Console.WriteLine("\n=== Test Summary ===");
        Console.WriteLine(report.Summary);
        Console.WriteLine($"\nTotal Duration: {report.Duration.TotalSeconds:F2} seconds");

        // Print detailed results
        Console.WriteLine("\n=== Detailed Results ===");
        foreach (var result in report.Results)
        {
            Console.WriteLine($"\n{result.TestName}: {result.Status}");
            
            if (result.Details is LoadTestResult loadResult)
            {
                Console.WriteLine($"  Total Requests: {loadResult.TotalRequests}");
                Console.WriteLine($"  Successful: {loadResult.SuccessfulRequests}");
                Console.WriteLine($"  Failed: {loadResult.FailedRequests}");
                Console.WriteLine($"  Average Latency: {loadResult.AverageLatencyMs:F2}ms");
                Console.WriteLine($"  P95 Latency: {loadResult.P95LatencyMs:F2}ms");
                Console.WriteLine($"  P99 Latency: {loadResult.P99LatencyMs:F2}ms");
                Console.WriteLine($"  Requests/Second: {loadResult.RequestsPerSecond:F2}");
                Console.WriteLine($"  Validation: {loadResult.Validation}");
            }
            else if (result.Details is RateLimitingTestResult rateLimitResult)
            {
                Console.WriteLine($"  Total Requests: {rateLimitResult.TotalRequests}");
                Console.WriteLine($"  Rate Limited: {rateLimitResult.RateLimitedRequests}");
                Console.WriteLine($"  Successful: {rateLimitResult.SuccessfulRequests}");
                Console.WriteLine($"  Average Latency: {rateLimitResult.AverageLatencyMs:F2}ms");
                Console.WriteLine($"  Validation: {rateLimitResult.Validation}");
            }
            else if (result.Details is CacheValidationResult cacheResult)
            {
                Console.WriteLine($"  Overall: {cacheResult.OverallValidation}");
                foreach (var test in cacheResult.Tests)
                {
                    Console.WriteLine($"    {test.TestName}: {test.Validation}");
                }
            }
            else if (result.Details is WebhookReplayTestResult webhookResult)
            {
                Console.WriteLine($"  Total Attempts: {webhookResult.TotalAttempts}");
                Console.WriteLine($"  Successful Processes: {webhookResult.SuccessfulProcesses}");
                Console.WriteLine($"  Duplicate Rejections: {webhookResult.DuplicateRejections}");
                Console.WriteLine($"  Validation: {webhookResult.Validation}");
            }
            else if (result.Details is IdempotencyTestResult idempotencyResult)
            {
                Console.WriteLine($"  Total Attempts: {idempotencyResult.TotalAttempts}");
                Console.WriteLine($"  Successful Requests: {idempotencyResult.SuccessfulRequests}");
                Console.WriteLine($"  Unique Payment IDs: {idempotencyResult.UniquePaymentIds}");
                Console.WriteLine($"  Validation: {idempotencyResult.Validation}");
            }
            else if (result.Details is AdminApprovalTestResult adminResult)
            {
                Console.WriteLine($"  Total Requests: {adminResult.TotalRequests}");
                Console.WriteLine($"  Successful: {adminResult.SuccessfulRequests}");
                Console.WriteLine($"  Failed: {adminResult.FailedRequests}");
                Console.WriteLine($"  Error Rate: {adminResult.ErrorRate:F2}%");
                Console.WriteLine($"  Average Latency: {adminResult.AverageLatencyMs:F2}ms");
                Console.WriteLine($"  P95 Latency: {adminResult.P95LatencyMs:F2}ms");
                Console.WriteLine($"  Validation: {adminResult.Validation}");
            }
        }

        // Save report to file
        var reportPath = $"loadtest_report_{DateTime.UtcNow:yyyyMMdd_HHmmss}.json";
        await runner.SaveReportAsync(report, reportPath);
        Console.WriteLine($"\nReport saved to: {reportPath}");
    }
}

