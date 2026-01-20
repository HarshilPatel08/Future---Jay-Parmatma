using Prometheus;

namespace Observability.Metrics;

/// <summary>
/// Centralized metrics service for Prometheus
/// </summary>
public static class MetricsService
{
    // Counters
    public static readonly Counter BookingsCreated = Metrics
        .CreateCounter("bookings_created_total", "Total number of bookings created", new[] { "status" });

    public static readonly Counter PaymentsCompleted = Metrics
        .CreateCounter("payments_completed_total", "Total number of payments completed");

    public static readonly Counter PaymentsFailed = Metrics
        .CreateCounter("payments_failed_total", "Total number of payments failed", new[] { "reason" });

    public static readonly Counter NotificationsSent = Metrics
        .CreateCounter("notifications_sent_total", "Total number of notifications sent", new[] { "type", "status" });

    public static readonly Counter EventsCreated = Metrics
        .CreateCounter("events_created_total", "Total number of events created");

    public static readonly Counter EventsPublished = Metrics
        .CreateCounter("events_published_total", "Total number of events published");

    // Gauges
    public static readonly Gauge PendingNotifications = Metrics
        .CreateGauge("pending_notifications", "Number of pending notifications", new[] { "type" });

    public static readonly Gauge ActiveBookings = Metrics
        .CreateGauge("active_bookings", "Number of active bookings");

    // Histograms
    public static readonly Histogram RequestDuration = Metrics
        .CreateHistogram("request_duration_seconds", "Request duration in seconds", new[] { "method", "route", "status_code" });

    public static readonly Histogram DatabaseQueryDuration = Metrics
        .CreateHistogram("database_query_duration_seconds", "Database query duration in seconds", new[] { "operation", "table" });

    public static readonly Histogram EmailSendDuration = Metrics
        .CreateHistogram("email_send_duration_seconds", "Email send duration in seconds", new[] { "status" });

    public static readonly Histogram StripeApiDuration = Metrics
        .CreateHistogram("stripe_api_duration_seconds", "Stripe API call duration in seconds", new[] { "operation", "status" });
}


