using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using ToraConHelper.Services;
using ToraConHelper.Services.TelemetryActions;

namespace ToraConHelper.ViewModels;

public partial class ViewModel : ObservableObject, IDisposable
{
    private const string SettingAppStartupUrl = "ms-settings:startupapps";
    private readonly bool isInitialization;
    private readonly ISettingFileManager settingFile;
    private readonly UiDispatcher dispatcher;

    internal GameInfoAction GameInfoAction { get; private set; }

    internal GameProcessDetector GameProcessDetector { get; private set; }

    internal TelemetryActionsManager TelemetryActionsManager { get; private set; }

    public ViewModel(ISettingFileManager settingFile, TelemetryActionsManager telemetryActionsManager, GameProcessDetector gameProcessDetector, GameInfoAction gameInfoAction, UiDispatcher dispatcher) : base()
    {
        this.dispatcher = dispatcher;
        this.settingFile = settingFile;
        TelemetryActionsManager = telemetryActionsManager;
        GameProcessDetector = gameProcessDetector;

        gameProcessDetector.GameProcessEnded += GameProcessDetector_GameProcessEnded;
        if (!gameProcessDetector.IsStarted) gameProcessDetector.StartWatchers();

        isInitialization = true;
        LoadFromSettings(this.settingFile);
        isInitialization = false;

        GameInfoAction = gameInfoAction;
        gameInfoAction.GameInfoUpdated += GameInfoAction_GameInfoUpdated;
        TelemetryActionsManager.AddAction(gameInfoAction);
    }

    internal void Dispatch(Action action) => dispatcher.Enqueue(action);

    #region General Settings
    [ObservableProperty]
    private bool isActive;

    partial void OnIsActiveChanged(bool oldValue, bool newValue)
    {
        if (oldValue)
        {
            TelemetryActionsManager?.Stop();
        }
        if (newValue)
        {
            TelemetryActionsManager?.Start();
        }
        Save();
    }

    [ObservableProperty]
    private bool goToTasktrayOnAppClose;

    partial void OnGoToTasktrayOnAppCloseChanged(bool value) => Save();

    [ObservableProperty]
    private bool taskTrayOnStart;

    partial void OnTaskTrayOnStartChanged(bool value) => Save();

    [ObservableProperty]
    private bool minimizeOnStart;

    partial void OnMinimizeOnStartChanged(bool value) => Save();

    [RelayCommand]
    private void RegisterStartup() => Helpers.ShellHelper.Open(SettingAppStartupUrl);

    [ObservableProperty]
    private string? lastShownPage;

    partial void OnLastShownPageChanged(string? value) => Save();

    #endregion

    #region Private methods
    private void OnActionEnabledChanged<T>(bool oldValue, bool newValue) where T : ITelemetryAction
    {
        var action = App.Current.Services.GetService<T>();
        if (oldValue)
        {
            TelemetryActionsManager?.RemoveAction(action!);
        }
        if (newValue)
        {
            TelemetryActionsManager?.AddAction(action!);
        }
    }
    #endregion
    public void Dispose()
    {
        Ets2?.Dispose();
        Ats?.Dispose();
        GameProcessDetector.GameProcessEnded -= GameProcessDetector_GameProcessEnded;
        GameInfoAction.GameInfoUpdated -= GameInfoAction_GameInfoUpdated;

    }
}
