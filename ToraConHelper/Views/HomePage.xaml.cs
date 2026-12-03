using System.Collections.ObjectModel;
using Microsoft.UI.Xaml.Controls;
using System;
using ToraConHelper.ViewModels;

namespace ToraConHelper.Views;

/// <summary>
/// HomePage.xaml の相互作用ロジック
/// </summary>
public partial class HomePage : Page
{
    public BlinkerJoyStickType[] BlinkerJoyStickTypes { get; } = Enum.GetValues<BlinkerJoyStickType>();
    public HomePage(ViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    public ObservableCollection<int> SteeringRotationAngles { get; private set; } =
        [
            360,
            540,
            720,
            900,
            1080,
            1260,
            1440,
            1620,
            1800,
        ];

    public ObservableCollection<int> CruiseControlSteps { get; private set; } = [1, 3, 5];
}
