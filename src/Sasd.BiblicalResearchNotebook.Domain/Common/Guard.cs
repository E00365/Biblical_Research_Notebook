namespace Sasd.BiblicalResearchNotebook.Domain.Common;

/// <summary>
/// Small validation helper for domain factory and update methods.
/// </summary>
public static class Guard
{
    /// <summary>
    /// Ensures that a required text value is neither null nor whitespace.
    /// </summary>
    public static string AgainstNullOrWhiteSpace(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"'{parameterName}' must not be empty.");
        }

        return value.Trim();
    }

    /// <summary>
    /// Ensures that an object reference is not null.
    /// </summary>
    public static T AgainstNull<T>(T? value, string parameterName) where T : class
    {
        return value ?? throw new DomainException($"'{parameterName}' must not be null.");
    }

    /// <summary>
    /// Normalizes optional text. Null becomes an empty string.
    /// </summary>
    public static string OptionalText(string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Ensures that a number is greater than zero.
    /// </summary>
    public static int Positive(int value, string parameterName)
    {
        if (value <= 0)
        {
            throw new DomainException($"'{parameterName}' must be greater than zero.");
        }

        return value;
    }

    /// <summary>
    /// Ensures that an owner identifier is not empty.
    /// </summary>
    public static Guid NonEmptyGuid(Guid value, string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new DomainException($"'{parameterName}' must not be empty.");
        }

        return value;
    }
}
