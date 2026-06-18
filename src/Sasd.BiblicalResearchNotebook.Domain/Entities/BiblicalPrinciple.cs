using Sasd.BiblicalResearchNotebook.Domain.Common;
using Sasd.BiblicalResearchNotebook.Domain.Enums;
using Sasd.BiblicalResearchNotebook.Domain.ValueObjects;

namespace Sasd.BiblicalResearchNotebook.Domain.Entities;

/// <summary>
/// A biblical principle that the user wants to understand and apply.
/// </summary>
public sealed class BiblicalPrinciple : Entity
{
    /// <summary>
    /// Gets or sets the title of the principle.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the principle text in the user's own words.
    /// </summary>
    public string PrincipleText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets what this principle teaches about Jehovah.
    /// </summary>
    public string WhatDoILearnAboutJehovah { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's personal application idea.
    /// </summary>
    public string PersonalApplication { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the next concrete step for applying the principle.
    /// </summary>
    public string NextStep { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the workflow status.
    /// </summary>
    public PrincipleStatus Status { get; set; } = PrincipleStatus.InProgress;

    /// <summary>
    /// Gets or sets the current priority.
    /// </summary>
    public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;

    /// <summary>
    /// Gets or sets simple topic tags. A later version can replace this with full topic entities.
    /// </summary>
    public List<string> TopicTags { get; set; } = new();

    /// <summary>
    /// Gets or sets scripture links that support or explain this principle.
    /// </summary>
    public List<PrincipleScriptureLink> ScriptureLinks { get; set; } = new();

    /// <summary>
    /// Creates a new biblical principle.
    /// </summary>
    /// <param name="title">The short title.</param>
    /// <param name="principleText">The principle in the user's own words.</param>
    /// <returns>A new biblical principle.</returns>
    public static BiblicalPrinciple Create(string title, string principleText)
    {
        return new BiblicalPrinciple
        {
            Title = Guard.NotWhiteSpace(title, nameof(title)),
            PrincipleText = Guard.NotWhiteSpace(principleText, nameof(principleText)),
            Status = PrincipleStatus.InProgress,
        };
    }

    /// <summary>
    /// Adds a topic tag if it is not already present.
    /// </summary>
    /// <param name="tag">The topic tag.</param>
    public void AddTopicTag(string tag)
    {
        var normalized = Guard.NotWhiteSpace(tag, nameof(tag));
        if (!TopicTags.Contains(normalized, StringComparer.OrdinalIgnoreCase))
        {
            TopicTags.Add(normalized);
            Touch();
        }
    }

    /// <summary>
    /// Adds a scripture reference with a role and comment.
    /// </summary>
    /// <param name="scripture">The scripture reference.</param>
    /// <param name="role">The role of the scripture.</param>
    /// <param name="comment">A short explanatory comment.</param>
    public void AddScripture(ScriptureReference scripture, ScriptureReferenceRole role, string comment)
    {
        ArgumentNullException.ThrowIfNull(scripture);

        ScriptureLinks.Add(new PrincipleScriptureLink
        {
            Scripture = scripture,
            Role = role,
            Comment = comment?.Trim() ?? string.Empty,
        });

        Touch();
    }
}
