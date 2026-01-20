using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace LoadTests;

/// <summary>
/// Tests Stripe webhook replay protection and duplication handling
/// </summary>
public class WebhookReplayTest
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _webhookSecret;

    public WebhookReplayTest(string baseUrl, string webhookSecret)
    {
        _baseUrl = baseUrl;
        _webhookSecret = webhookSecret;
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<WebhookReplayTestResult> RunAsync(string eventId, string paymentIntentId)
    {
        var results = new List<WebhookRequestResult>();
        
        // Create a valid Stripe webhook payload (simplified - in real scenario, use Stripe SDK)
        var webhookPayload = CreateWebhookPayload(eventId, paymentIntentId);
        var signature = GenerateWebhookSignature(webhookPayload); // Simplified

        // Send the same webhook multiple times (simulating replay)
        var replayCount = 10;
        var successfulProcesses = 0;
        var duplicateRejections = 0;

        for (int i = 0; i < replayCount; i++)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "/api/webhooks/stripe")
                {
                    Content = new StringContent(webhookPayload, Encoding.UTF8, "application/json")
                };
                request.Headers.Add("Stripe-Signature", signature);

                var response = await _httpClient.SendAsync(request);
                stopwatch.Stop();

                var content = await response.Content.ReadAsStringAsync();
                var isSuccess = response.IsSuccessStatusCode;

                results.Add(new WebhookRequestResult
                {
                    AttemptNumber = i + 1,
                    StatusCode = (int)response.StatusCode,
                    IsSuccess = isSuccess,
                    DurationMs = stopwatch.ElapsedMilliseconds,
                    Response = content,
                    Timestamp = DateTime.UtcNow
                });

                if (isSuccess)
                {
                    successfulProcesses++;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    duplicateRejections++;
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                results.Add(new WebhookRequestResult
                {
                    AttemptNumber = i + 1,
                    StatusCode = 0,
                    IsSuccess = false,
                    DurationMs = stopwatch.ElapsedMilliseconds,
                    Error = ex.Message,
                    Timestamp = DateTime.UtcNow
                });
            }
        }

        return new WebhookReplayTestResult
        {
            TestName = "Webhook Replay Protection",
            TotalAttempts = replayCount,
            SuccessfulProcesses = successfulProcesses,
            DuplicateRejections = duplicateRejections,
            Results = results,
            Validation = ValidateReplayProtection(successfulProcesses, duplicateRejections, replayCount)
        };
    }

    private string CreateWebhookPayload(string eventId, string paymentIntentId)
    {
        // Simplified payload - in real scenario, use Stripe SDK to create proper event
        return JsonSerializer.Serialize(new
        {
            id = $"evt_test_{Guid.NewGuid()}",
            type = "payment_intent.succeeded",
            data = new
            {
                object = new
                {
                    id = paymentIntentId,
                    metadata = new
                    {
                        bookingId = eventId,
                        userId = Guid.NewGuid().ToString()
                    }
                }
            }
        });
    }

    private string GenerateWebhookSignature(string payload)
    {
        // Simplified - in real scenario, use Stripe SDK to generate proper signature
        return $"t={DateTimeOffset.UtcNow.ToUnixTimeSeconds()},v1=test_signature";
    }

    private string ValidateReplayProtection(int successfulProcesses, int duplicateRejections, int totalAttempts)
    {
        // Only first webhook should succeed, rest should be rejected as duplicates
        if (successfulProcesses == 1 && duplicateRejections == totalAttempts - 1)
        {
            return "✓ PASS: Replay protection working correctly (1 processed, rest rejected)";
        }
        else if (successfulProcesses == 1)
        {
            return $"⚠ PARTIAL: First webhook processed, but {totalAttempts - successfulProcesses - duplicateRejections} attempts had other errors";
        }
        else if (successfulProcesses > 1)
        {
            return $"✗ FAIL: {successfulProcesses} webhooks processed (potential duplicate processing)";
        }
        else
        {
            return $"✗ FAIL: No webhooks processed successfully";
        }
    }
}

public class WebhookRequestResult
{
    public int AttemptNumber { get; set; }
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public long DurationMs { get; set; }
    public string? Response { get; set; }
    public string? Error { get; set; }
    public DateTime Timestamp { get; set; }
}

public class WebhookReplayTestResult
{
    public string TestName { get; set; } = null!;
    public int TotalAttempts { get; set; }
    public int SuccessfulProcesses { get; set; }
    public int DuplicateRejections { get; set; }
    public List<WebhookRequestResult> Results { get; set; } = new();
    public string Validation { get; set; } = null!;
}


