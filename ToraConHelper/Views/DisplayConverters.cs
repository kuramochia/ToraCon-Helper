using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using System.ComponentModel;
using System.Reflection;

namespace ToraConHelper.Views;

public abstract class DisplayConverter : IValueConverter
{
    public abstract object Convert(object value, Type targetType, object parameter, string language);
    public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotSupportedException();
}

public sealed class BooleanVisibilityConverter : DisplayConverter
{
    public override object Convert(object value, Type targetType, object parameter, string language) =>
        value is true ? Visibility.Visible : Visibility.Collapsed;
}

public sealed class InverseBooleanVisibilityConverter : DisplayConverter
{
    public override object Convert(object value, Type targetType, object parameter, string language) =>
        value is true ? Visibility.Collapsed : Visibility.Visible;
}

public sealed class CountVisibilityConverter : DisplayConverter
{
    public override object Convert(object value, Type targetType, object parameter, string language) =>
        value is int count && count > 0 ? Visibility.Visible : Visibility.Collapsed;
}

public sealed class DepartureOpacityConverter : DisplayConverter
{
    public override object Convert(object value, Type targetType, object parameter, string language) => value == null ? 0d : 1d;
}

public sealed class LateArrivalBrushConverter : DisplayConverter
{
    public override object Convert(object value, Type targetType, object parameter, string language) =>
        value is true ? new SolidColorBrush(Colors.Red) : Application.Current.Resources["AccentTextFillColorPrimaryBrush"];
}

public sealed class DateTimeDisplayConverter : DisplayConverter
{
    public override object Convert(object value, Type targetType, object parameter, string language) =>
        value is DateTime time ? time.ToString(parameter as string ?? "HH:mm") : "";
}

public sealed class PercentageConverter : DisplayConverter
{
    public override object Convert(object value, Type targetType, object parameter, string language) =>
        value is float percentage ? percentage.ToString("P0") : "";
}

public sealed class EnumTextConverter : DisplayConverter
{
    public override object Convert(object value, Type targetType, object parameter, string language) =>
        value.GetType().GetField(value.ToString()!)?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? value.ToString()!;
}
