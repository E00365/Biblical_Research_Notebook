namespace Sasd.BiblicalResearchNotebook.Application.Abstractions;

/// <summary>
/// Generates new technical identifiers and makes id creation testable.
/// </summary>
public interface IIdGenerator
{
    /// <summary>Creates a new identifier.</summary>
    Guid NewId();
}
