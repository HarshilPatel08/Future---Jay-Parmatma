# Notifications Module - Design Document

## Overview

The Notifications module is an event-driven system that reacts to domain events from other modules (Events, Bookings, Payments) and sends notifications via email and in-app messages. It follows Clean Architecture principles and is designed to be decoupled from business modules.

---

## Architecture

### Design Principles

1. **Event-Driven**: Notifications are triggered ONLY by domain events
2. **No Business Logic**: No notification logic inside business modules
3. **Retry-Safe**: Handlers are idempotent and handle failures gracefully
4. **Clean Architecture**: Strict layer separation

---

## Domain Layer

### Notification Aggregate Root

**Properties**:
- `Id` (Guid) - Unique identifier
- `UserId` (Guid) - Target user
- `Type` (NotificationType) - Email or InApp
- `Status` (NotificationStatus) - Pending, Sent, Failed
- `Title` (string) - Notification title
- `Message` (string) - Notification message
- `EmailAddress` (string?) - Email address (for email notifications)
- `RelatedEntityType` (string?) - Related entity type (e.g., "Booking", "Event")
- `RelatedEntityId` (Guid?) - Related entity ID
- `SentAt` (DateTime?) - When notification was sent
- `ReadAt` (DateTime?) - When notification was read (for in-app)
- `IsRead` (bool) - Read status
- `FailureReason` (string?) - Failure reason if failed
- `RetryCount` (int) - Number of retry attempts

**Methods**:
- `MarkAsSent()` - Mark notification as successfully sent
- `MarkAsFailed(string reason)` - Mark notification as failed
- `MarkAsRead()` - Mark in-app notification as read (idempotent)
- `IncrementRetryCount()` - Increment retry count

**Domain Events**:
- `NotificationCreatedEvent` - Raised when notification is created
- `NotificationSentEvent` - Raised when notification is sent
- `NotificationFailedEvent` - Raised when notification fails

---

### Enums

**NotificationStatus**:
- `Pending` - Notification created but not yet sent
- `Sent` - Notification successfully sent
- `Failed` - Notification failed to send

**NotificationType**:
- `Email` - Email notification
- `InApp` - In-app notification

---

## Application Layer

### Event Handlers

**BookingConfirmedEventHandler**:
- Listens to `BookingConfirmedEvent`
- Creates in-app and email notifications for user
- Handles errors gracefully (doesn't throw)

**PaymentFailedEventHandler**:
- Listens to `PaymentFailedEvent`
- Creates in-app and email notifications for user
- Includes failure reason in message

**EventApprovedEventHandler**:
- Listens to `EventApprovedEvent`
- Creates in-app and email notifications for organizer
- Notifies organizer that event is ready to publish

**EventRejectedEventHandler**:
- Listens to `EventRejectedEvent`
- Creates in-app and email notifications for organizer
- Includes rejection reason in message

**Key Design**:
- All handlers are `INotificationHandler<T>` (MediatR)
- Handlers catch exceptions and log errors
- Never throw exceptions (notification failures shouldn't break business flows)

---

### Commands

**CreateNotificationCommand**:
- Creates a new notification
- Validates input (FluentValidation)
- Returns `NotificationDto`

**MarkNotificationSentCommand**:
- Marks notification as sent
- Updates status and `SentAt` timestamp
- Raises `NotificationSentEvent`

**MarkNotificationReadCommand**:
- Marks in-app notification as read
- Updates `IsRead` and `ReadAt` timestamp
- Idempotent operation

---

### Queries

**GetUserNotificationsQuery**:
- Gets paginated notifications for a user
- Supports filtering by type and read status
- Returns `PagedResultDto<NotificationDto>`

---

## Infrastructure Layer

### NotificationsDbContext

**Schema**: `notifications`

**Tables**:
- `Notifications` - Stores all notifications

**Indexes**:
- `IX_Notifications_UserId` - User ID lookup
- `IX_Notifications_UserId_IsRead` - User notifications by read status
- `IX_Notifications_UserId_Type` - User notifications by type
- `IX_Notifications_Status` - Status filtering
- `IX_Notifications_Status_Type` - Status and type filtering
- `IX_Notifications_CreatedAt` - Time-based queries

**Mappings**:
- Enums stored as strings
- Audit fields (CreatedAt, UpdatedAt)
- Default values for `RetryCount` and `IsRead`

---

### Email Sender Abstraction

**IEmailSender Interface**:
- `SendEmailAsync(string to, string subject, string body, bool isHtml, CancellationToken)`
- Returns `bool` (success/failure)

**SmtpEmailSender Implementation**:
- Uses MailKit for SMTP
- Configurable via appsettings.json or environment variables
- Supports TLS/SSL
- Comprehensive error logging

**Configuration**:
```json
{
  "Email": {
    "Provider": "SMTP",
    "Smtp": {
      "Host": "smtp.gmail.com",
      "Port": "587",
      "Username": "your-email@gmail.com",
      "Password": "your-app-password"
    },
    "From": {
      "Address": "noreply@eventticketingplatform.com",
      "Name": "Event Ticketing Platform"
    }
  }
}
```

**Future**: SendGrid implementation can be added easily by implementing `IEmailSender`

---

### Notification Sender Service

**NotificationSenderService**:
- Orchestrates notification sending
- Handles email and in-app notifications
- Marks notifications as sent/failed
- Uses MediatR to update notification status

**Process**:
1. Check notification type
2. For Email: Call `IEmailSender.SendEmailAsync()`
3. For InApp: Mark as sent immediately
4. Update notification status via `MarkNotificationSentCommand`
5. Handle errors and mark as failed if needed

---

### Background Processing Service

**NotificationProcessingService**:
- Background service (IHostedService)
- Processes pending notifications every 30 seconds
- Retrieves pending notifications (max 3 retries)
- Calls `NotificationSenderService` to send
- Handles errors gracefully

**Features**:
- Automatic retry for failed notifications
- Configurable processing interval
- Comprehensive logging
- Graceful shutdown

---

## API Layer

### Endpoints

**GET /api/notifications/my**:
- Get current user's notifications (paginated)
- Query parameters: `type`, `isRead`, `page`, `pageSize`
- Authorization: `[Authorize]` (requires authentication)
- Returns: `PagedResultDto<NotificationDto>`

**POST /api/notifications/{id}/read**:
- Mark notification as read
- Authorization: `[Authorize]` (requires authentication)
- Returns: `NotificationDto`

---

## Event Flow

### Booking Confirmed Flow

1. **Booking Module**: Raises `BookingConfirmedEvent`
2. **Notification Handler**: `BookingConfirmedEventHandler` receives event
3. **Create Notifications**: Creates Email and InApp notifications
4. **Background Service**: Processes pending notifications
5. **Send Email**: `SmtpEmailSender` sends email
6. **Mark Sent**: Notification marked as sent
7. **User Views**: User views in-app notification via API

---

### Payment Failed Flow

1. **Payment Module**: Raises `PaymentFailedEvent`
2. **Notification Handler**: `PaymentFailedEventHandler` receives event
3. **Create Notifications**: Creates Email and InApp notifications with failure reason
4. **Background Service**: Processes pending notifications
5. **Send Email**: `SmtpEmailSender` sends email
6. **Mark Sent**: Notification marked as sent
7. **User Views**: User views notification via API

---

### Event Approved/Rejected Flow

1. **Events Module**: Raises `EventApprovedEvent` or `EventRejectedEvent`
2. **Notification Handler**: `EventApprovedEventHandler` or `EventRejectedEventHandler` receives event
3. **Create Notifications**: Creates Email and InApp notifications for organizer
4. **Background Service**: Processes pending notifications
5. **Send Email**: `SmtpEmailSender` sends email
6. **Mark Sent**: Notification marked as sent
7. **Organizer Views**: Organizer views notification via API

---

## Design Decisions

### 1. Event-Driven Architecture
**Decision**: Notifications triggered ONLY by domain events
**Reason**: Decouples notification logic from business modules
**Benefit**: Business modules don't need to know about notifications

### 2. Background Processing
**Decision**: Background service processes pending notifications
**Reason**: Asynchronous processing, doesn't block business flows
**Benefit**: Better performance, retry capability

### 3. Idempotent Handlers
**Decision**: All handlers are idempotent
**Reason**: Domain events may be replayed
**Benefit**: Safe retries, no duplicate notifications

### 4. Graceful Error Handling
**Decision**: Handlers catch exceptions and log errors
**Reason**: Notification failures shouldn't break business flows
**Benefit**: Resilient system

### 5. Email Abstraction
**Decision**: `IEmailSender` interface for email providers
**Reason**: Easy to swap providers (SMTP, SendGrid, etc.)
**Benefit**: Flexibility, testability

### 6. Retry Mechanism
**Decision**: Max 3 retries for failed notifications
**Reason**: Prevents infinite retries
**Benefit**: Balanced retry strategy

---

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EventTicketingPlatform;Username=postgres;Password=postgres"
  },
  "Email": {
    "Provider": "SMTP",
    "Smtp": {
      "Host": "smtp.gmail.com",
      "Port": "587",
      "Username": "your-email@gmail.com",
      "Password": "your-app-password"
    },
    "From": {
      "Address": "noreply@eventticketingplatform.com",
      "Name": "Event Ticketing Platform"
    }
  }
}
```

### Environment Variables

- `SMTP_HOST` - SMTP server host
- `SMTP_PORT` - SMTP server port
- `SMTP_USERNAME` - SMTP username
- `SMTP_PASSWORD` - SMTP password
- `EMAIL_FROM_ADDRESS` - From email address
- `EMAIL_FROM_NAME` - From name

---

## Database Migration

### Create Migration

```bash
cd src/Modules/Notifications/Notifications.Infrastructure
dotnet ef migrations add InitialNotificationsSchema --context NotificationsDbContext --startup-project ../Notifications.API
```

### Apply Migration

```bash
dotnet ef database update --context NotificationsDbContext --startup-project ../Notifications.API
```

---

## Summary

### Key Features:
- ✅ **Event-Driven**: Notifications triggered by domain events
- ✅ **Email & In-App**: Supports both notification types
- ✅ **Background Processing**: Asynchronous notification sending
- ✅ **Retry Mechanism**: Automatic retry for failed notifications
- ✅ **Clean Architecture**: Strict layer separation
- ✅ **Idempotent**: Safe retries and event replay
- ✅ **Graceful Error Handling**: Notification failures don't break business flows

### Benefits:
- **Decoupled**: Business modules don't know about notifications
- **Resilient**: Handles failures gracefully
- **Scalable**: Background processing for high volume
- **Flexible**: Easy to add new notification types or providers
- **Maintainable**: Clear separation of concerns

---

**Ready for Production**: Notifications module is complete and ready for production deployment.


