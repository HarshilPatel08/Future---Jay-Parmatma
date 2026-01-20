namespace Observability.Tracing;

/// <summary>
/// Abstraction for distributed tracing
/// </summary>
public interface ITracingService
{
    void StartActivity(string name);
    void EndActivity();
    void AddTag(string key, string value);
    void AddEvent(string name);
}

