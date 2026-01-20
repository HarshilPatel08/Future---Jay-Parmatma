namespace Bookings.Domain.ValueObjects;

/// <summary>
/// Seat value object representing a seat location
/// </summary>
public class Seat : IEquatable<Seat>
{
    public string Row { get; }
    public string Number { get; }
    public string? Section { get; }

    private Seat(string row, string number, string? section = null)
    {
        if (string.IsNullOrWhiteSpace(row))
            throw new ArgumentException("Row cannot be null or empty.", nameof(row));
        
        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Number cannot be null or empty.", nameof(number));

        Row = row.Trim();
        Number = number.Trim();
        Section = section?.Trim();
    }

    public static Seat Create(string row, string number, string? section = null)
    {
        return new Seat(row, number, section);
    }

    public string GetSeatIdentifier()
    {
        return Section != null ? $"{Section}-{Row}{Number}" : $"{Row}{Number}";
    }

    public bool Equals(Seat? other)
    {
        if (other is null) return false;
        return Row == other.Row && Number == other.Number && Section == other.Section;
    }

    public override bool Equals(object? obj)
    {
        return obj is Seat seat && Equals(seat);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Row, Number, Section);
    }

    public override string ToString()
    {
        return GetSeatIdentifier();
    }
}


