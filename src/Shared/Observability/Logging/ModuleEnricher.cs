using Serilog.Core;
using Serilog.Events;

namespace Observability.Logging;

/// <summary>
/// Serilog enricher that adds module name to log events based on namespace
/// </summary>
public class ModuleEnricher : ILogEventEnricher
{
    private const string ModulePropertyName = "Module";

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var module = ExtractModule(logEvent.SourceContext);
        if (!string.IsNullOrEmpty(module))
        {
            var property = propertyFactory.CreateProperty(ModulePropertyName, module);
            logEvent.AddPropertyIfAbsent(property);
        }
    }

    private string? ExtractModule(string? sourceContext)
    {
        if (string.IsNullOrEmpty(sourceContext))
            return null;

        // Extract module from namespace
        // e.g., "Events.Application.Commands.CreateEvent" -> "Events"
        var parts = sourceContext.Split('.');
        if (parts.Length > 0 && parts[0] != "Microsoft" && parts[0] != "System")
        {
            return parts[0];
        }

        return null;
    }
}


