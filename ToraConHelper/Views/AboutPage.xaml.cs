using Microsoft.UI.Xaml.Controls;
using System.Diagnostics;

namespace ToraConHelper.Views;

public partial class AboutPage : Page
{
    public AboutPage() => InitializeComponent();
    public string FileVersion { get; } = "Version: " + FileVersionInfo.GetVersionInfo(typeof(AboutPage).Assembly.Location).FileVersion;
}
