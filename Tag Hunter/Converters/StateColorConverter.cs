using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace Tag_Hunter.Converters
{
    public class StateColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int timesSeen = (int)value;
            return timesSeen > 0 ? Colors.LightGreen : Colors.LightGray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
