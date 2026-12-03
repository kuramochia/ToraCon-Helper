using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.ComponentModel;
using System.Linq;
using ToraConHelper.ViewModels;
using ToraConHelper.Views;

namespace ToraConHelper;

public partial class MainWindow : Window
{
    private readonly ViewModel viewModel;
    private readonly MainWindowViewModel shellViewModel;
    private readonly WindowPositionSettings position;
    private readonly DispatcherTimer saveTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private bool exitRequested;
    private bool initialized;

    public MainWindow(ViewModel viewModel, MainWindowViewModel mainWindowViewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        shellViewModel = mainWindowViewModel;
        root.DataContext = mainWindowViewModel;
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(titleBar);
        SystemBackdrop = new MicaBackdrop();
        AppWindow.SetIcon(System.IO.Path.Combine(AppContext.BaseDirectory, "icon.ico"));
        UpdateMinimumSize();
        position = new WindowPositionSettings(this);
        position.LoadWindowState();
        AppWindow.Changed += (_, e) =>
        {
            if (initialized && (e.DidPositionChange || e.DidSizeChange)) saveTimer.Start();
        };
        saveTimer.Tick += (_, _) => { saveTimer.Stop(); position.SaveWindowState(); };
        AppWindow.Closing += (_, e) =>
        {
            if (exitRequested) return;
            e.Cancel = true;
            if (viewModel.GoToTasktrayOnAppClose) AppWindow.Hide();
            else App.Current.Shutdown();
        };
        root.Loaded += async (_, _) =>
        {
            if (initialized) return;
            initialized = true;
            root.XamlRoot.Changed += OnXamlRootChanged;
            UpdateMinimumSize();
            Navigate(viewModel.LastShownPage ?? nameof(HomePage));
            UpdateRunningState();
            await App.Current.CheckTelemetryDllAsync(root);
        };
        shellViewModel.PropertyChanged += OnShellPropertyChanged;
    }

    public void Start()
    {
        // Showing AppWindow initializes XamlRoot even when startup should remain hidden.
        AppWindow.Show(false);
        if (viewModel.TaskTrayOnStart) AppWindow.Hide();
        else if (viewModel.MinimizeOnStart && AppWindow.Presenter is OverlappedPresenter presenter) presenter.Minimize();
        else Activate();
    }

    public void ShowWindow()
    {
        if (AppWindow.Presenter is OverlappedPresenter presenter && presenter.State == OverlappedPresenterState.Minimized)
            presenter.Restore();
        AppWindow.Show();
        Activate();
    }

    public void ShowPowerToysPage() => Navigate(nameof(PowerToysPage));

    private void Navigate(string page)
    {
        var items = navigationView.MenuItems.Concat(navigationView.FooterMenuItems).OfType<NavigationViewItem>();
        navigationView.SelectedItem = items.FirstOrDefault(item => Equals(item.Tag, page)) ?? items.First();
    }

    private void NavigationView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItemContainer?.Tag is not string page) return;
        var services = App.Current.Services;
        pageContent.Content = page switch
        {
            nameof(PowerToysPage) => services.GetRequiredService<PowerToysPage>(),
            nameof(AboutPage) => services.GetRequiredService<AboutPage>(),
            _ => services.GetRequiredService<HomePage>(),
        };
        viewModel.LastShownPage = page;
    }

    private void OnShellPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(MainWindowViewModel.IsRunning)) UpdateRunningState();
    }

    private void OnXamlRootChanged(XamlRoot sender, XamlRootChangedEventArgs args) => UpdateMinimumSize();

    private void UpdateMinimumSize()
    {
        if (AppWindow.Presenter is not OverlappedPresenter presenter) return;
        var scale = root.XamlRoot?.RasterizationScale ??
            NativeWindow.GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(this)) / 96d;
        var width = (int)Math.Ceiling(480 * scale);
        var height = (int)Math.Ceiling(320 * scale);
        if (presenter.PreferredMinimumWidth != width) presenter.PreferredMinimumWidth = width;
        if (presenter.PreferredMinimumHeight != height) presenter.PreferredMinimumHeight = height;
    }

    private void UpdateRunningState()
    {
        var running = shellViewModel.IsRunning;
        runningIcon.Visibility = running ? Visibility.Visible : Visibility.Collapsed;
        titleIcon.Visibility = running ? Visibility.Collapsed : Visibility.Visible;
        if (running) titleText.Foreground = (Brush)Application.Current.Resources["AccentTextFillColorPrimaryBrush"];
        else titleText.ClearValue(TextBlock.ForegroundProperty);
        NativeWindow.SetRunningOverlay(WinRT.Interop.WindowNative.GetWindowHandle(this), running);
    }

    internal void CloseForExit()
    {
        exitRequested = true;
        saveTimer.Stop();
        if (root.XamlRoot != null) root.XamlRoot.Changed -= OnXamlRootChanged;
        shellViewModel.PropertyChanged -= OnShellPropertyChanged;
        try { position.SaveWindowState(); }
        finally { Close(); }
    }
}
