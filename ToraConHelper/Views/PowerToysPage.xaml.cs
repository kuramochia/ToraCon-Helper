using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using ToraConHelper.ViewModels;

namespace ToraConHelper.Views;

public partial class PowerToysPage : Page, IDisposable
{
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(1) };

    public PowerToysPage(ViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        timer.Tick += (_, _) => realTimeTitleText.Text = DateTime.Now.ToString("HH:mm:ss");
        Loaded += (_, _) => { realTimeTitleText.Text = DateTime.Now.ToString("HH:mm:ss"); timer.Start(); };
        Unloaded += (_, _) => timer.Stop();
    }

    private void ProfileCard_Click(object sender, RoutedEventArgs args)
    {
        if (sender is FrameworkElement { DataContext: ProfileFolderData profile })
            profile.OpenFolderCommand.Execute(null);
    }

    public void Dispose() => timer.Stop();
}
