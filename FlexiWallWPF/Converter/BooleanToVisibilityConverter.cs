using System;
using System.Windows;
using System.Windows.Data;

namespace FlexiWallWPF.Converter
{
    [ValueConversion(typeof(bool), typeof(Visibility), ParameterType = typeof(string))]
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (!(value is bool))
                return Visibility.Visible;
            
            var param = parameter as string;

            var val = (bool) value;

            if (!string.IsNullOrWhiteSpace(param) && param.Equals("invert"))
            {
                val = ! val;
            }

            return val ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (!(value is Visibility))
                return true;

            var param = parameter as string;

            var val = (Visibility)value;

            var result = val == Visibility.Visible;

            if (!string.IsNullOrWhiteSpace(param) && param.Equals("invert"))
            {
                result = !result;
            }

            return result;
        }
    }
}
