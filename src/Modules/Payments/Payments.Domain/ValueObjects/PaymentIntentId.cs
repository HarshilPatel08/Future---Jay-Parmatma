namespace Payments.Domain.ValueObjects;

/// <summary>
/// Payment intent ID value object from payment gateway
/// </summary>
public class PaymentIntentId : IEquatable<PaymentIntentId>
{
    public string Value { get; }

    private PaymentIntentId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Payment intent ID cannot be null or empty.", nameof(value));

        if (value.Length > 500)
            throw new ArgumentException("Payment intent ID cannot exceed 500 characters.", nameof(value));

        Value = value.Trim();
    }

    public static PaymentIntentId Create(string value)
    {
        return new PaymentIntentId(value);
    }

    public bool Equals(PaymentIntentId? other)
    {
        if (other is null) return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        return obj is PaymentIntentId id && Equals(id);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public override string ToString()
    {
        return Value;
    }
}


