namespace Auth.Domain.ValueObjects;

/// <summary>
/// Password hash value object wrapper
/// </summary>
public class PasswordHash
{
    public string Value { get; private set; }

    private PasswordHash() { } // EF Core

    public PasswordHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("Password hash cannot be null or empty.", nameof(hash));

        Value = hash;
    }

    public static implicit operator string(PasswordHash passwordHash) => passwordHash.Value;
    public static implicit operator PasswordHash(string hash) => new(hash);

    public override bool Equals(object? obj)
    {
        if (obj is PasswordHash other)
            return Value == other.Value;
        if (obj is string str)
            return Value == str;
        return false;
    }

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => "[REDACTED]";
}


