using Events.Application.DTOs;
using Events.Application.Interfaces;
using Events.Application.Mappings;
using Events.Domain.Entities;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;
using Infrastructure.Audit;
using System.Security.Claims;

namespace Events.Application.Commands.RejectEvent;

public class RejectEventCommandHandler : IRequestHandler<RejectEventCommand, Result<EventDto>>
{
    private readonly IRepository<Event> _eventRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;
    private readonly IAdminAuditService _auditService;
    private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;

    public RejectEventCommandHandler(
        IRepository<Event> eventRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService,
        IAdminAuditService auditService,
        Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
    {
        _eventRepository = eventRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
        _auditService = auditService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Result<EventDto>> Handle(RejectEventCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.AdminId, "events.approve", cancellationToken))
        {
            return Result.Failure<EventDto>("Insufficient permissions to reject events.");
        }

        // Get event
        var eventEntity = await _eventRepository.GetByIdAsync(request.EventId, cancellationToken);
        if (eventEntity == null)
        {
            return Result.Failure<EventDto>("Event not found.");
        }

        try
        {
            // Reject event (validates status and reason in domain method)
            eventEntity.Reject(request.Reason);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Get admin email from claims
            var adminEmail = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value ?? "unknown";

            // Log audit event
            await _auditService.LogActionAsync(
                request.AdminId,
                adminEmail,
                "reject",
                "Event",
                request.EventId,
                reason: request.Reason,
                additionalData: new { EventTitle = eventEntity.Title },
                cancellationToken);

            var dto = EventMapper.ToDto(eventEntity);
            return Result.Success(dto);
        }
        catch (InvalidOperationException ex)
        {
            // Domain validation failed (invalid status)
            return Result.Failure<EventDto>(ex.Message);
        }
        catch (ArgumentException ex)
        {
            // Domain validation failed (missing reason)
            return Result.Failure<EventDto>(ex.Message);
        }
    }
}

