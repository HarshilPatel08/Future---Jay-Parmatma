using Events.Domain.DomainEvents;
using Events.Domain.Enums;
using Events.Domain.ValueObjects;
using SharedKernel.Domain;

namespace Events.Domain.Entities;

/// <summary>
/// Event aggregate root
/// </summary>
public class Event : BaseEntity, IAggregateRoot
{
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public EventCategory Category { get; private set; }
    public List<string> Tags { get; private set; } = new();
    
    public Guid OrganizerId { get; private set; }
    
    public Location Location { get; private set; } = null!;
    public EventSchedule Schedule { get; private set; } = null!;
    
    public EventStatus Status { get; private set; }
    
    public int MaximumAttendees { get; private set; }
    public int CurrentBookings { get; private set; }
    
    public decimal Price { get; private set; }
    
    public DateTime? PublishedAt { get; private set; }
    public string? RejectionReason { get; private set; }
    public string? CancellationReason { get; private set; }
    
    // Concurrency token (set by EF Core)
    public byte[] RowVersion { get; set; } = null!;
    
    // Domain events
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    private Event() { } // EF Core
    
    public Event(
        string title,
        string description,
        EventCategory category,
        Guid organizerId,
        Location location,
        EventSchedule schedule,
        int maximumAttendees,
        decimal price,
        List<string>? tags = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be null or empty.", nameof(title));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty.", nameof(description));
        if (maximumAttendees <= 0)
            throw new ArgumentException("Maximum attendees must be greater than 0.", nameof(maximumAttendees));
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(price));
        
        Title = title;
        Description = description;
        Category = category;
        OrganizerId = organizerId;
        Location = location;
        Schedule = schedule;
        MaximumAttendees = maximumAttendees;
        Price = price;
        Tags = tags ?? new List<string>();
        Status = EventStatus.Draft;
        CurrentBookings = 0;
        
        _domainEvents.Add(new EventCreatedEvent(Id, Title, OrganizerId));
    }
    
    public void Update(
        string? title = null,
        string? description = null,
        EventCategory? category = null,
        Location? location = null,
        EventSchedule? schedule = null,
        int? maximumAttendees = null,
        decimal? price = null,
        List<string>? tags = null)
    {
        if (Status != EventStatus.Draft && Status != EventStatus.PendingApproval)
        {
            throw new InvalidOperationException("Event can only be updated when in Draft or PendingApproval status.");
        }
        
        if (!string.IsNullOrWhiteSpace(title))
            Title = title;
        if (!string.IsNullOrWhiteSpace(description))
            Description = description;
        if (category.HasValue)
            Category = category.Value;
        if (location != null)
            Location = location;
        if (schedule != null)
            Schedule = schedule;
        if (maximumAttendees.HasValue && maximumAttendees.Value > 0)
            MaximumAttendees = maximumAttendees.Value;
        if (price.HasValue && price.Value >= 0)
            Price = price.Value;
        if (tags != null)
            Tags = tags;
        
        MarkAsUpdated();
    }
    
    public void SubmitForApproval()
    {
        if (Status != EventStatus.Draft)
        {
            throw new InvalidOperationException("Only events in Draft status can be submitted for approval.");
        }
        
        Status = EventStatus.PendingApproval;
        MarkAsUpdated();
        
        _domainEvents.Add(new EventSubmittedForApprovalEvent(Id, Title, OrganizerId));
    }
    
    public void Approve(string? adminNotes = null)
    {
        if (Status != EventStatus.PendingApproval)
        {
            throw new InvalidOperationException("Only events in PendingApproval status can be approved.");
        }
        
        Status = EventStatus.Approved;
        RejectionReason = null;
        MarkAsUpdated();
        
        _domainEvents.Add(new EventApprovedEvent(Id, Title, OrganizerId, adminNotes));
    }
    
    public void Reject(string reason)
    {
        if (Status != EventStatus.PendingApproval)
        {
            throw new InvalidOperationException("Only events in PendingApproval status can be rejected.");
        }
        
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Rejection reason cannot be null or empty.", nameof(reason));
        }
        
        Status = EventStatus.Draft;
        RejectionReason = reason;
        MarkAsUpdated();
        
        _domainEvents.Add(new EventRejectedEvent(Id, Title, OrganizerId, reason));
    }
    
    public void Publish()
    {
        if (Status != EventStatus.Approved)
        {
            throw new InvalidOperationException("Only events in Approved status can be published.");
        }
        
        Status = EventStatus.Published;
        PublishedAt = DateTime.UtcNow;
        MarkAsUpdated();
        
        _domainEvents.Add(new EventPublishedEvent(Id, Title, OrganizerId));
    }
    
    public void Cancel(string reason)
    {
        if (Status != EventStatus.Approved && Status != EventStatus.Published)
        {
            throw new InvalidOperationException("Only events in Approved or Published status can be cancelled.");
        }
        
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Cancellation reason cannot be null or empty.", nameof(reason));
        }
        
        Status = EventStatus.Cancelled;
        CancellationReason = reason;
        MarkAsUpdated();
        
        _domainEvents.Add(new EventCancelledEvent(Id, Title, OrganizerId, reason));
    }
    
    public void Complete()
    {
        if (Status != EventStatus.Published)
        {
            throw new InvalidOperationException("Only published events can be completed.");
        }
        
        if (!Schedule.IsPast())
        {
            throw new InvalidOperationException("Event cannot be completed before end time.");
        }
        
        Status = EventStatus.Completed;
        MarkAsUpdated();
    }
    
    public void UpdateBookingsCount(int count)
    {
        if (count < 0)
            throw new ArgumentException("Bookings count cannot be negative.", nameof(count));
        if (count > MaximumAttendees)
            throw new ArgumentException("Bookings count cannot exceed maximum attendees.", nameof(count));
        
        CurrentBookings = count;
        MarkAsUpdated();
    }
    
    public int GetAvailableSpots()
    {
        return MaximumAttendees - CurrentBookings;
    }
    
    public bool IsAvailable()
    {
        return Status == EventStatus.Published && 
               GetAvailableSpots() > 0 && 
               Schedule.IsUpcoming();
    }
    
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}

