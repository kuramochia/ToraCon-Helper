using Microsoft.UI.Xaml.Data;
using System;
using System.Globalization;

namespace ToraConHelper.Views;

public sealed class MphConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        DisplayFormatting.Miles(System.Convert.ToDouble(value, CultureInfo.InvariantCulture));
    public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotSupportedException();
}
