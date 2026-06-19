using System.Windows;
using Sasd.BiblicalResearchNotebook.App.Composition;
using Sasd.BiblicalResearchNotebook.App.ViewModels;

namespace Sasd.BiblicalResearchNotebook.App.Views;

/// <summary>
/// Main application window. Code-behind is limited to UI composition and startup loading.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>Creates the main window.</summary>
    public MainWindow()
    {
        InitializeComponent();
        DataContext = ApplicationBootstrapper.CreateMainWindowViewModel();
    }

    private void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel && viewModel.LoadCommand.CanExecute(null))
        {
            viewModel.LoadCommand.Execute(null);
        }
    }
}
