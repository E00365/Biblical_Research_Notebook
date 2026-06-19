using Sasd.BiblicalResearchNotebook.Domain.Common;

namespace Sasd.BiblicalResearchNotebook.Domain.Chronology;

/// <summary>
/// Represents a biblical, historical or cultural chronology event.
/// </summary>
public sealed class ChronologyEvent : EntityBase
{
    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the event type.</summary>
    public ChronologyEventType Type { get; set; } = ChronologyEventType.HistoricalEvent;

    /// <summary>Gets or sets a human-readable date label.</summary>
    public string DateLabel { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional start year for sorting.</summary>
    public int? StartYearSort { get; set; }

    /// <summary>Gets or sets the optional end year for sorting.</summary>
    public int? EndYearSort { get; set; }

    /// <summary>Gets or sets the dating precision.</summary>
    public DatingPrecision DatingPrecision { get; set; } = DatingPrecision.Unknown;

    /// <summary>Gets or sets the location name.</summary>
    public string LocationName { get; set; } = string.Empty;

    /// <summary>Gets or sets the summary.</summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>Gets or sets notes about dating.</summary>
    public string DatingNote { get; set; } = string.Empty;

    /// <summary>Gets or sets interpretation notes.</summary>
    public string InterpretationNote { get; set; } = string.Empty;

    /// <summary>Creates a chronology event.</summary>
    public static ChronologyEvent Create(Guid id, string title, ChronologyEventType type, string? dateLabel, string? summary, DateTime createdAtUtc)
    {
        var item = new ChronologyEvent
        {
            Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)),
            Type = type,
            DateLabel = Guard.OptionalText(dateLabel),
            Summary = Guard.OptionalText(summary)
        };

        item.Initialize(id, createdAtUtc);
        return item;
    }

    /// <summary>Updates the summary.</summary>
    public void UpdateSummary(string? summary, DateTime changedAtUtc)
    {
        Summary = Guard.OptionalText(summary);
        Touch(changedAtUtc);
    }

    /// <summary>Updates dating metadata.</summary>
    public void UpdateDating(string? dateLabel, int? startYearSort, int? endYearSort, DatingPrecision precision, string? datingNote, DateTime changedAtUtc)
    {
        DateLabel = Guard.OptionalText(dateLabel);
        StartYearSort = startYearSort;
        EndYearSort = endYearSort;
        DatingPrecision = precision;
        DatingNote = Guard.OptionalText(datingNote);
        Touch(changedAtUtc);
    }

    /// <summary>Updates interpretation notes.</summary>
    public void UpdateInterpretationNote(string? interpretationNote, DateTime changedAtUtc)
    {
        InterpretationNote = Guard.OptionalText(interpretationNote);
        Touch(changedAtUtc);
    }
}
