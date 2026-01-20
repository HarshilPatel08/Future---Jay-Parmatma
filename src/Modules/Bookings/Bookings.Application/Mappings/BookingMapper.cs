using Bookings.Application.DTOs;
using Bookings.Domain.Entities;

namespace Bookings.Application.Mappings;

/// <summary>
/// Static mapper for Booking entities to DTOs
/// </summary>
public static class BookingMapper
{
    public static BookingDto ToDto(Booking booking)
    {
        return new BookingDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            EventId = booking.EventId,
            Status = booking.Status,
            TotalAmount = new MoneyDto
            {
                Amount = booking.TotalAmount.Amount,
                Currency = booking.TotalAmount.Currency
            },
            Items = booking.Items.Select(item => new BookingItemDto
            {
                SeatNumber = item.SeatNumber,
                Row = item.Row,
                Section = item.Section,
                Price = new MoneyDto
                {
                    Amount = item.Price.Amount,
                    Currency = item.Price.Currency
                }
            }).ToList(),
            CreatedAt = booking.CreatedAt,
            ReservedUntil = booking.ReservedUntil,
            ConfirmedAt = booking.ConfirmedAt,
            CancelledAt = booking.CancelledAt,
            CancellationReason = booking.CancellationReason
        };
    }
}


