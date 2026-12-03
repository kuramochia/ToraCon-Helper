using CommunityToolkit.Mvvm.ComponentModel;
using System;
using ToraConHelper.Services.TelemetryActions;

namespace ToraConHelper.ViewModels;

public partial class MainWindowViewModel : ObservableObject, IDisposable
{
    private readonly ViewModel viewModel;

    public MainWindowViewModel(ViewModel viewModel)
    {
        this.viewModel = viewModel;
        viewModel.GameInfoAction.GameInfoUpdated += OnGameInfoUpdated;
        viewModel.GameProcessDetector.GameProcessEnded += OnGameProcessEnded;
    }

    [ObservableProperty]
    private bool isRunning;

    private void OnGameInfoUpdated(object? sender, GameInfoUpdatedEventArgs e)
    {
        if (!IsRunning) viewModel.Dispatch(() => IsRunning = true);
    }
    private void OnGameProcessEnded(object? sender, EventArgs e) => viewModel.Dispatch(() => IsRunning = false);

    public void Dispose()
    {
        viewModel.GameInfoAction.GameInfoUpdated -= OnGameInfoUpdated;
        viewModel.GameProcessDetector.GameProcessEnded -= OnGameProcessEnded;
    }
}
