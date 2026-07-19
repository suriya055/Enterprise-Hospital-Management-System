namespace Hospital.Domain.Authorization;

/// <summary>
/// Value object representing an immutable, upper SNAKE_CASE permission code.
/// </summary>
public sealed record PermissionCode
{
    public PermissionCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Permission code cannot be null or empty.", nameof(value));
        }

        string formatted = value.Trim().ToUpperInvariant();
        if (!System.Text.RegularExpressions.Regex.IsMatch(formatted, "^[A-Z0-9_]+$"))
        {
            throw new ArgumentException($"Permission code '{value}' must contain only uppercase letters, digits, and underscores.", nameof(value));
        }

        Value = formatted;
    }

    public string Value { get; }

    public static implicit operator string(PermissionCode code) => code.Value;

    public static explicit operator PermissionCode(string code) => new(code);

    public override string ToString() => Value;
}
