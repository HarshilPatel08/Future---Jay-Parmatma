using System.Diagnostics;
using System.Net.Http.Json;

namespace LoadTests;

/// <summary>
/// Tests payment confirmation idempotency
/// Ensures that duplicate payment confirmations don't create duplicate records
/// </summary>
public class IdempotencyTest
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public IdempotencyTest(string baseUrl)
    {
        _baseUrl = baseUrl;
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<IdempotencyTestResult> RunAsync(string accessToken, string bookingId, string paymentIntentId)
    {
        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var results = new List<IdempotencyRequestResult>();
        var paymentIds = new HashSet<string>();

        // Send the same payment confirmation multiple times
        var duplicateCount = 5;

        for (int i = 0; i < duplicateCount; i++)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                var request = new
                {
                    bookingId = bookingId,
                    paymentIntentId = paymentIntentId
                };

                var response = await _httpClient.PostAsJsonAsync("/api/payments/confirm", request);
                stopwatch.Stop();

                var content = await response.Content.ReadAsStringAsync();
                var isSuccess = response.IsSuccessStatusCode;

                // Extract payment ID from response (if successful)
                string? paymentId = null;
                if (isSuccess)
                {
                    try
                    {
                        var jsonDoc = System.Text.Json.JsonDocument.Parse(content);
                        if (jsonDoc.RootElement.TryGetProperty("id", out var idElement))
                        {
                            paymentId = idElement.GetString();
                            paymentIds.Add(paymentId);
                        }
                    }
                    catch
                    {
                        // Ignore parsing errors
                    }
                }

                results.Add(new IdempotencyRequestResult
                {
                    AttemptNumber = i + 1,
                    StatusCode = (int)response.StatusCode,
                    IsSuccess = isSuccess,
                    DurationMs = stopwatch.ElapsedMilliseconds,
                    PaymentId = paymentId,
                    Response = content,
                    Timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                results.Add(new IdempotencyRequestResult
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

        // Check if all successful requests returned the same payment ID (idempotency)
        var uniquePaymentIds = paymentIds.Count;
        var successfulRequests = results.Where(r => r.IsSuccess).ToList();

        return new IdempotencyTestResult
        {
            TestName = "Payment Confirmation Idempotency",
            TotalAttempts = duplicateCount,
            SuccessfulRequests = successfulRequests.Count,
            UniquePaymentIds = uniquePaymentIds,
            Results = results,
            Validation = ValidateIdempotency(uniquePaymentIds, successfulRequests.Count)
        };
    }

    private string ValidateIdempotency(int uniquePaymentIds, int successfulRequests)
    {
        if (successfulRequests == 0)
        {
            return "⚠ SKIPPED: No successful requests (may need valid booking/payment intent)";
        }
        else if (uniquePaymentIds == 1)
        {
            return $"✓ PASS: Idempotency working correctly ({successfulRequests} requests returned same payment ID)";
        }
        else
        {
            return $"✗ FAIL: {uniquePaymentIds} unique payment IDs returned (potential duplicate records)";
        }
    }
}

public class IdempotencyRequestResult
{
    public int AttemptNumber { get; set; }
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public long DurationMs { get; set; }
    public string? PaymentId { get; set; }
    public string? Response { get; set; }
    public string? Error { get; set; }
    public DateTime Timestamp { get; set; }
}

public class IdempotencyTestResult
{
    public string TestName { get; set; } = null!;
    public int TotalAttempts { get; set; }
    public int SuccessfulRequests { get; set; }
    public int UniquePaymentIds { get; set; }
    public List<IdempotencyRequestResult> Results { get; set; } = new();
    public string Validation { get; set; } = null!;
}


