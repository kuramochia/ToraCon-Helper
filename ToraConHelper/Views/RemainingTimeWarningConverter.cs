using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;

namespace ToraConHelper.Views;

public sealed class RemainingTimeWarningConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        DisplayFormatting.Warning(value as TimeSpan?) switch
        {
            RemainingTimeWarning.Red => new SolidColorBrush(Colors.Red),
            RemainingTimeWarning.Yellow => new SolidColorBrush(Colors.Yellow),
            _ => Application.Current.Resources["TextFillColorPrimaryBrush"],
        };
    public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotSupportedException();
}
