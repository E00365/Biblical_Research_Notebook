namespace Sasd.BiblicalResearchNotebook.Domain.Study;

/// <summary>
/// Kinds of relationships between topics.
/// </summary>
public enum TopicRelationType
{
    Related,
    ParentConcept,
    SubConcept,
    Similar,
    Contrast,
    PracticalApplicationOf,
    Supports,
    HistoricalContextFor
}
