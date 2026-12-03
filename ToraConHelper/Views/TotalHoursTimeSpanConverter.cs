using Microsoft.UI.Xaml.Data;
using System;

namespace ToraConHelper.Views;

public sealed class TotalHoursTimeSpanConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) => DisplayFormatting.Duration(value as TimeSpan?);
    public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotSupportedException();
}
