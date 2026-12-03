using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using System.IO;
using System.Threading.Tasks;
using ToraConHelper.Helpers;
using ToraConHelper.Services;
using Windows.Graphics;

namespace ToraConHelper.Installer;

public partial class InstallerWindow : Window
{
    private readonly InstallerWindowViewModel viewModel = new();
    private bool started;
    private bool installing = true;

    public InstallerWindow()
    {
        InitializeComponent();
        root.DataContext = viewModel;
        SystemBackdrop = new MicaBackdrop();
        AppWindow.Resize(new SizeInt32(800, 600));
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "icon.ico"));
        AppWindow.Closing += (_, e) => e.Cancel = installing;
        root.Loaded += async (_, _) =>
        {
            if (started) return;
            started = true;
            var dispatcher = App.Current.Services.GetRequiredService<UiDispatcher>();
            var installer = new PluginInstaller();
            installer.AddMessageFromInstaller += (_, e) => dispatcher.Enqueue(() => viewModel.Message += e.Message + Environment.NewLine);
            try { await Task.Run(() => installer.InstallProcess()); }
            finally
            {
                installing = false;
                closeButton.IsEnabled = true;
            }
        };
    }

    private void CloseButton_Click(object sender, RoutedEventArgs args) => Close();
    private void PluginFolderButton_Click(object sender, RoutedEventArgs args) =>
        ShellHelper.Open(Path.Combine(AppContext.BaseDirectory, Path.GetDirectoryName(PluginInstaller.SourcePath)!));
}

public partial class InstallerWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string message = "";
}
