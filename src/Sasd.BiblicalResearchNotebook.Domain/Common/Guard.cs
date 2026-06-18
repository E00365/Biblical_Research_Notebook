namespace Sasd.BiblicalResearchNotebook.Domain.Common;

/// <summary>
/// Small guard helper for domain validation.
/// </summary>
public static class Guard
{
    /// <summary>
    /// Ensures that a required text value is not empty.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <param name="parameterName">The parameter name used for the exception.</param>
    /// <returns>The trimmed value.</returns>
    /// <exception cref="ArgumentException">Thrown when the value is empty.</exception>
    public static string NotWhiteSpace(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Der Wert darf nicht leer sein.", parameterName);
        }

        return value.Trim();
    }
}
