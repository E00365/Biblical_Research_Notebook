using Sasd.BiblicalResearchNotebook.Domain.SpiritualDevelopment;

namespace Sasd.BiblicalResearchNotebook.Application.Dashboard;

/// <summary>
/// Read model for dashboard display.
/// </summary>
public sealed record DashboardSnapshot(
    IReadOnlyList<SpiritualGoal> ActiveGoals,
    IReadOnlyList<PersonalApplication> NextApplications,
    IReadOnlyList<ReflectionNote> OpenReflections);
