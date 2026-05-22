using DepthSensorModule.Interface.Models;
using System;
using System.Globalization;
using System.Windows.Data;

namespace DepthSensorModule.Interface.Converters
{
    [ValueConversion(typeof(SensorState), typeof(bool), ParameterType = typeof(string))]
    public class SensorStateToIsRunningConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is SensorState))
                return false;

            var param = parameter as String;

            var state = (SensorState)value;

            var result = false;
            if (state == SensorState.Running)
                result = true;

            if (!String.IsNullOrWhiteSpace(param) && param.Equals("invert"))
                result = !result;

            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is bool))
                return SensorState.Uninitialized;

            var param = parameter as String;

            var isRunning = (bool)value;

            if (!String.IsNullOrWhiteSpace(param) && param.Equals("invert"))
                isRunning = !isRunning;

            if (isRunning)
                return SensorState.Running;
            else
                return SensorState.Uninitialized;
        }
    }
}
