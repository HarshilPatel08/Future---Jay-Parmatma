using Payments.Domain.Entities;
using SharedKernel.Interfaces;

namespace Payments.Domain.Interfaces;

/// <summary>
/// Repository interface for Payment aggregate
/// </summary>
public interface IPaymentRepository : IRepository<Payment>
{
    Task<Payment?> GetByBookingIdAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<List<Payment>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<Payment>> GetByStatusAsync(Payments.Domain.Enums.PaymentStatus status, CancellationToken cancellationToken = default);
}


