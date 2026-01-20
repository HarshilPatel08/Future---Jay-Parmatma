using Serilog.Core;
using Serilog.Events;
using System.Text.RegularExpressions;

namespace Observability.Logging;

/// <summary>
/// Enricher to redact sensitive data from logs
/// </summary>
public class LogRedactionEnricher : ILogEventEnricher
{
    private static readonly string[] SensitiveKeys = new[]
    {
        "password",
        "token",
        "secret",
        "apikey",
        "api_key",
        "authorization",
        "creditcard",
        "credit_card",
        "cardnumber",
        "card_number",
        "cvv",
        "ssn",
        "social_security",
        "email",
        "phone",
        "address",
    };

    private static readonly Regex EmailPattern = new Regex(@"\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b");
    private static readonly Regex CreditCardPattern = new Regex(@"\b\d{4}[\s-]?\d{4}[\s-]?\d{4}[\s-]?\d{4}\b");
    private static readonly Regex SsnPattern = new Regex(@"\b\d{3}-\d{2}-\d{4}\b");

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        // Redact sensitive properties
        var propertiesToRemove = new List<LogEventProperty>();

        foreach (var property in logEvent.Properties)
        {
            var key = property.Key.ToLowerInvariant();
            
            // Check if property key contains sensitive keywords
            if (SensitiveKeys.Any(sk => key.Contains(sk)))
            {
                propertiesToRemove.Add(property);
                logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(property.Key, "[REDACTED]"));
            }
            else if (property.Value is ScalarValue scalarValue)
            {
                var value = scalarValue.Value?.ToString() ?? string.Empty;
                
                // Redact email addresses
                if (EmailPattern.IsMatch(value))
                {
                    var redacted = EmailPattern.Replace(value, "[EMAIL_REDACTED]");
                    propertiesToRemove.Add(property);
                    logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(property.Key, redacted));
                }
                // Redact credit card numbers
                else if (CreditCardPattern.IsMatch(value))
                {
                    var redacted = CreditCardPattern.Replace(value, "[CARD_REDACTED]");
                    propertiesToRemove.Add(property);
                    logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(property.Key, redacted));
                }
                // Redact SSN
                else if (SsnPattern.IsMatch(value))
                {
                    var redacted = SsnPattern.Replace(value, "[SSN_REDACTED]");
                    propertiesToRemove.Add(property);
                    logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(property.Key, redacted));
                }
            }
        }

        // Remove original properties
        foreach (var property in propertiesToRemove)
        {
            logEvent.RemovePropertyIfPresent(property);
        }
    }
}


