using System.Collections.ObjectModel;
using Sasd.BiblicalResearchNotebook.Application.Models;
using Sasd.BiblicalResearchNotebook.Application.Services;
using Sasd.BiblicalResearchNotebook.Domain.Entities;
using Sasd.BiblicalResearchNotebook.Domain.Enums;

namespace Sasd.BiblicalResearchNotebook.App.ViewModels;

/// <summary>
/// View model for the main application window.
/// </summary>
public sealed class MainWindowViewModel : ObservableObject
{
    private readonly WorkspaceService workspaceService;
    private readonly DashboardService dashboardService;
    private BiblicalResearchNotebookState state = new();
    private BiblicalPrinciple selectedPrinciple = new();
    private string statusMessage = "Bereit";
    private string searchText = string.Empty;
    private string dashboardText = string.Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
    /// </summary>
    /// <param name="workspaceService">Workspace service.</param>
    /// <param name="dashboardService">Dashboard service.</param>
    public MainWindowViewModel(WorkspaceService workspaceService, DashboardService dashboardService)
    {
        this.workspaceService = workspaceService;
        this.dashboardService = dashboardService;

        AddGoalCommand = new RelayCommand(AddGoalAsync);
        SaveCommand = new RelayCommand(SaveAsync);
        ReloadCommand = new RelayCommand(LoadAsync);
    }

    /// <summary>
    /// Gets the spiritual goals shown on the dashboard.
    /// </summary>
    public ObservableCollection<SpiritualGoal> Goals { get; } = new();

    /// <summary>
    /// Gets the biblical principles in the first workspace.
    /// </summary>
    public ObservableCollection<BiblicalPrinciple> Principles { get; } = new();

    /// <summary>
    /// Gets the source references.
    /// </summary>
    public ObservableCollection<SourceReference> Sources { get; } = new();

    /// <summary>
    /// Gets the study notes.
    /// </summary>
    public ObservableCollection<StudyNote> Notes { get; } = new();

    /// <summary>
    /// Gets or sets the selected principle shown in the detail panel.
    /// </summary>
    public BiblicalPrinciple SelectedPrinciple
    {
        get => selectedPrinciple;
        set => SetProperty(ref selectedPrinciple, value);
    }

    /// <summary>
    /// Gets or sets the search text. Filtering will be implemented in a later commit.
    /// </summary>
    public string SearchText
    {
        get => searchText;
        set => SetProperty(ref searchText, value);
    }

    /// <summary>
    /// Gets or sets a short status message.
    /// </summary>
    public string StatusMessage
    {
        get => statusMessage;
        set => SetProperty(ref statusMessage, value);
    }

    /// <summary>
    /// Gets or sets compact dashboard metrics.
    /// </summary>
    public string DashboardText
    {
        get => dashboardText;
        set => SetProperty(ref dashboardText, value);
    }

    /// <summary>
    /// Gets the command that adds a new example goal.
    /// </summary>
    public RelayCommand AddGoalCommand { get; }

    /// <summary>
    /// Gets the save command.
    /// </summary>
    public RelayCommand SaveCommand { get; }

    /// <summary>
    /// Gets the reload command.
    /// </summary>
    public RelayCommand ReloadCommand { get; }

    /// <summary>
    /// Loads the local workspace into the view model.
    /// </summary>
    public async Task LoadAsync()
    {
        state = await workspaceService.LoadOrCreateInitialAsync().ConfigureAwait(true);
        RefreshCollections();
        StatusMessage = "Arbeitsbereich geladen";
    }

    private async Task AddGoalAsync()
    {
        var newGoal = SpiritualGoal.Create(
            "Neues geistiges Ziel",
            "Bitte beschreibe hier, welchen biblischen Grundsatz du besser erkennen und beherzigen möchtest.");
        newGoal.Priority = PriorityLevel.Medium;
        newGoal.SetNextStep("Nächsten kleinen Schritt formulieren.");

        state.SpiritualGoals.Add(newGoal);
        RefreshCollections();
        await SaveAsync().ConfigureAwait(true);
    }

    private async Task SaveAsync()
    {
        await workspaceService.SaveAsync(state).ConfigureAwait(true);
        StatusMessage = $"Gespeichert: {DateTime.Now:HH:mm:ss}";
    }

    private void RefreshCollections()
    {
        Goals.Clear();
        foreach (var goal in state.SpiritualGoals)
        {
            Goals.Add(goal);
        }

        Principles.Clear();
        foreach (var principle in state.BiblicalPrinciples)
        {
            Principles.Add(principle);
        }

        Sources.Clear();
        foreach (var source in state.Sources)
        {
            Sources.Add(source);
        }

        Notes.Clear();
        foreach (var note in state.Notes)
        {
            Notes.Add(note);
        }

        SelectedPrinciple = Principles.FirstOrDefault() ?? new BiblicalPrinciple();
        var dashboard = dashboardService.CreateSnapshot(state);
        DashboardText = $"Aktive Ziele: {dashboard.ActiveGoalCount}\nGrundsätze: {dashboard.PrincipleCount}\nQuellen: {dashboard.SourceCount}\nNotizen: {dashboard.NoteCount}";
    }
}
