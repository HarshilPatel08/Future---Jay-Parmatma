using Events.Application.DTOs;
using Events.Application.Interfaces;
using Events.Application.Mappings;
using Events.Domain.Entities;
using MediatR;
using SharedKernel.Common;
using SharedKernel.Interfaces;

namespace Events.Application.Commands.SubmitEventForApproval;

public class SubmitEventForApprovalCommandHandler : IRequestHandler<SubmitEventForApprovalCommand, Result<EventDto>>
{
    private readonly IRepository<Event> _eventRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthorizationService _authorizationService;

    public SubmitEventForApprovalCommandHandler(
        IRepository<Event> eventRepository,
        IUnitOfWork unitOfWork,
        IAuthorizationService authorizationService)
    {
        _eventRepository = eventRepository;
        _unitOfWork = unitOfWork;
        _authorizationService = authorizationService;
    }

    public async Task<Result<EventDto>> Handle(SubmitEventForApprovalCommand request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.OrganizerId, "events.update", cancellationToken))
        {
            return Result.Failure<EventDto>("Insufficient permissions.");
        }

        // Get event
        var eventEntity = await _eventRepository.GetByIdAsync(request.EventId, cancellationToken);
        if (eventEntity == null)
        {
            return Result.Failure<EventDto>("Event not found.");
        }

        // Check ownership
        if (!await _authorizationService.IsEventOwnerAsync(request.OrganizerId, request.EventId, cancellationToken))
        {
            return Result.Failure<EventDto>("You can only submit your own events.");
        }

        // Submit for approval
        eventEntity.SubmitForApproval();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = EventMapper.ToDto(eventEntity);
        return Result.Success(dto);
    }
}


