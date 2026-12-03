using H.NotifyIcon;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using ToraConHelper.Installer;
using ToraConHelper.Services;
using ToraConHelper.Services.TelemetryActions;
using ToraConHelper.ViewModels;
using ToraConHelper.Views;

namespace ToraConHelper;

public partial class App : Application
{
    private readonly EventWaitHandle singleInstanceEvent;
    private readonly bool installMode;
    private RegisteredWaitHandle? registeredWait;
    private TaskbarIcon? tray;
    private MessageOnlyWindow? messageWindow;
    private Window? window;
    private bool exiting;

    public App(EventWaitHandle singleInstanceEvent, bool installMode)
    {
        this.singleInstanceEvent = singleInstanceEvent;
        this.installMode = installMode;
        InitializeComponent();
        UnhandledException += (_, e) =>
        {
            e.Handled = true;
            Debug.WriteLine(e.Exception);
            NativeWindow.ShowError(e.Exception.ToString());
            Shutdown();
        };
        Services = ConfigureServices();
    }

    public new static App Current => (App)Application.Current;
    public ServiceProvider Services { get; }
    public MainWindow? MainWindow => window as MainWindow;

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        if (installMode)
        {
            window = new InstallerWindow();
            window.Closed += (_, _) => { window = null; Shutdown(); };
            window.Activate();
            return;
        }

        var main = Services.GetRequiredService<MainWindow>();
        window = main;
        var dispatcher = Services.GetRequiredService<UiDispatcher>();
        var menu = new MenuFlyout();
        AddMenu("表示", main.ShowWindow);
        AddMenu("PowerToys を表示", () => { main.ShowWindow(); main.ShowPowerToysPage(); });
        AddMenu("終了", Shutdown);
        tray = new TaskbarIcon
        {
            ToolTipText = "ToraCon Helper",
            IconSource = new BitmapImage(new Uri("ms-appx:///icon.ico")),
            ContextFlyout = menu,
            DoubleClickCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(main.ShowWindow),
        };
        tray.ForceCreate(false);
        registeredWait = ThreadPool.RegisterWaitForSingleObject(singleInstanceEvent,
            (_, timedOut) => { if (!timedOut && !exiting) dispatcher.Enqueue(main.ShowWindow); },
            null, Timeout.Infinite, false);
        messageWindow = new MessageOnlyWindow(WinRT.Interop.WindowNative.GetWindowHandle(main), Shutdown);
        main.Start();

        void AddMenu(string text, Action action)
        {
            var item = new MenuFlyoutItem
            {
                Text = text,
                Command = new CommunityToolkit.Mvvm.Input.RelayCommand(action),
            };
            menu.Items.Add(item);
        }
    }

    internal async System.Threading.Tasks.Task CheckTelemetryDllAsync(FrameworkElement root)
    {
        if (!new PluginInstaller().NeedInstall()) return;
        var dialog = new ContentDialog
        {
            XamlRoot = root.XamlRoot,
            Title = window!.Title,
            Content = $"Telemetry DLL が更新されています。インストールを行いますか？{Environment.NewLine}管理者権限が必要です。",
            PrimaryButtonText = "はい",
            CloseButtonText = "いいえ",
            DefaultButton = ContentDialogButton.Primary,
        };
        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
        try
        {
            Process.Start(new ProcessStartInfo("ToraConHelper_installer.exe", "-install")
            {
                UseShellExecute = true,
                Verb = "runas",
            });
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            Debug.WriteLine($"Telemetry DLL installation was cancelled: {ex.Message}");
        }
    }

    public void Shutdown()
    {
        if (exiting) return;
        exiting = true;
        try
        {
            registeredWait?.Unregister(null);
            tray?.Dispose();
            messageWindow?.Dispose();
            if (window is MainWindow main) main.CloseForExit();
            else window?.Close();
        }
        finally
        {
            Services.GetRequiredService<UiDispatcher>().Dispose();
            try { Services.Dispose(); }
            finally { Exit(); }
        }
    }

    private static ServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();
        services.AddSingleton<UiDispatcher>();
        services.AddSingleton<MainWindow>();
        services.AddSingleton<HomePage>();
        services.AddSingleton<PowerToysPage>();
        services.AddSingleton<AboutPage>();
        services.AddSingleton<ViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<ISettingFileManager, SettingFileManager>();
        services.AddSingleton<TelemetryActionsManager>();
        services.AddSingleton<GameProcessDetector>();
        services.AddSingleton<BlinkerLikeRealCarAction>();
        services.AddSingleton<RetarderAllReduceAction>();
        services.AddSingleton<BlinkerHideOnSteeringAction>();
        services.AddSingleton<RetarderFullOnAction>();
        services.AddSingleton<RetarderFullOffAction>();
        services.AddSingleton<EngineBrakeAutoOffAction>();
        services.AddSingleton<RetarderAutoOffAction>();
        services.AddSingleton<AutoFullFuelAction>();
        services.AddSingleton<BlinkerForLaneChangeAction>();
        services.AddSingleton<BlinkerLikeRealCarDInputAction>();
        services.AddSingleton<RetarderSkipInputAction>();
        services.AddSingleton<RetarderAllReduceOnThrottleAction>();
        services.AddSingleton<GameInfoAction>();
        services.AddSingleton<FollowSpeedLimitCruiseControlAction>();
        services.AddSingleton<AutoFlasherAtReverseAction>();
        return services.BuildServiceProvider();
    }
}
