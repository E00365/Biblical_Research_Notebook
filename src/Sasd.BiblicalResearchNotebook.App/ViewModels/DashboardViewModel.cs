using System.Collections.ObjectModel;
using Sasd.BiblicalResearchNotebook.Application.Dashboard;

namespace Sasd.BiblicalResearchNotebook.App.ViewModels;

/// <summary>
/// Dashboard view model showing goals, next applications and reflections.
/// </summary>
public sealed class DashboardViewModel : ViewModelBase
{
    /// <summary>Gets active spiritual goals.</summary>
    public ObservableCollection<DashboardListItemViewModel> ActiveGoals { get; } = new();

    /// <summary>Gets next personal applications.</summary>
    public ObservableCollection<DashboardListItemViewModel> NextApplications { get; } = new();

    /// <summary>Gets open reflections.</summary>
    public ObservableCollection<DashboardListItemViewModel> OpenReflections { get; } = new();

    /// <summary>Creates an empty dashboard.</summary>
    public static DashboardViewModel Empty()
    {
        return new DashboardViewModel();
    }

    /// <summary>Creates a dashboard view model from an application snapshot.</summary>
    public static DashboardViewModel FromSnapshot(DashboardSnapshot snapshot)
    {
        var model = new DashboardViewModel();

        foreach (var goal in snapshot.ActiveGoals)
        {
            model.ActiveGoals.Add(new DashboardListItemViewModel(goal.Title, string.IsNullOrWhiteSpace(goal.NextStep) ? "Noch keinen nächsten Schritt erfasst." : goal.NextStep));
        }

        foreach (var application in snapshot.NextApplications)
        {
            var subtitle = application.PlannedForUtc.HasValue
                ? $"Geplant: {application.PlannedForUtc.Value:yyyy-MM-dd}"
                : "Welcher kleine nächste Schritt wäre realistisch?";
            model.NextApplications.Add(new DashboardListItemViewModel(application.ActionText, subtitle));
        }

        foreach (var reflection in snapshot.OpenReflections)
        {
            model.OpenReflections.Add(new DashboardListItemViewModel(reflection.Title, reflection.Kind.ToString()));
        }

        return model;
    }
}
