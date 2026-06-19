namespace Sasd.BiblicalResearchNotebook.Domain.Common;

/// <summary>
/// Represents a business rule violation inside the Biblical Research Notebook domain.
/// </summary>
public sealed class DomainException : Exception
{
    /// <summary>
    /// Creates a new domain exception with a user-readable technical message.
    /// </summary>
    public DomainException(string message) : base(message)
    {
    }
}
