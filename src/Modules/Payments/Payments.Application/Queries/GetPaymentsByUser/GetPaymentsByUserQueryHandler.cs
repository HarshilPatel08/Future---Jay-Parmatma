using System.Linq;
using Payments.Application.DTOs;
using Payments.Application.Interfaces;
using Payments.Application.Mappings;
using Payments.Domain.Interfaces;
using MediatR;
using SharedKernel.Common;

namespace Payments.Application.Queries.GetPaymentsByUser;

public class GetPaymentsByUserQueryHandler : IRequestHandler<GetPaymentsByUserQuery, Result<PagedResultDto<PaymentDto>>>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IAuthorizationService _authorizationService;

    public GetPaymentsByUserQueryHandler(
        IPaymentRepository paymentRepository,
        IAuthorizationService authorizationService)
    {
        _paymentRepository = paymentRepository;
        _authorizationService = authorizationService;
    }

    public async Task<Result<PagedResultDto<PaymentDto>>> Handle(GetPaymentsByUserQuery request, CancellationToken cancellationToken)
    {
        // Check permission
        if (!await _authorizationService.HasPermissionAsync(request.UserId, "payments.read.own", cancellationToken))
        {
            return Result.Failure<PagedResultDto<PaymentDto>>("Insufficient permissions.");
        }

        // Validate pagination
        if (request.Page < 1) request.Page = 1;
        if (request.PageSize < 1) request.PageSize = 20;
        if (request.PageSize > 100) request.PageSize = 100;

        // Get user's payments
        var allPayments = await _paymentRepository.GetByUserIdAsync(request.UserId, cancellationToken);

        // Apply status filter
        var filteredPayments = allPayments.AsQueryable();
        if (request.StatusFilter.HasValue)
        {
            filteredPayments = filteredPayments.Where(p => p.Status == request.StatusFilter.Value);
        }

        var paymentsList = filteredPayments.OrderByDescending(p => p.CreatedAt).ToList();
        var totalCount = paymentsList.Count;

        // Apply pagination
        var pagedPayments = paymentsList
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var dtos = pagedPayments.Select(PaymentMapper.ToDto).ToList();

        var result = new PagedResultDto<PaymentDto>
        {
            Data = dtos,
            Pagination = new PaginationMetadata
            {
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            }
        };

        return Result.Success(result);
    }
}


