using Bookings.Domain.ValueObjects;
using SharedKernel.Domain;

namespace Bookings.Domain.Entities;

/// <summary>
/// Booking item representing a single seat in a booking
/// </summary>
public class BookingItem : BaseEntity
{
    public string SeatNumber { get; private set; } = null!;
    public string Row { get; private set; } = null!;
    public string? Section { get; private set; }
    public Money Price { get; private set; } = null!;

    private BookingItem() { } // EF Core

    public BookingItem(Seat seat, Money price)
    {
        if (seat == null)
            throw new ArgumentNullException(nameof(seat));
        
        if (price == null)
            throw new ArgumentNullException(nameof(price));

        SeatNumber = seat.Number;
        Row = seat.Row;
        Section = seat.Section;
        Price = price;
    }

    public Seat GetSeat()
    {
        return Seat.Create(Row, SeatNumber, Section);
    }

    public void UpdatePrice(Money newPrice)
    {
        if (newPrice == null)
            throw new ArgumentNullException(nameof(newPrice));

        Price = newPrice;
        MarkAsUpdated();
    }
}


