using System;
using System.Windows;
using System.Globalization;
using System.Windows.Data;

namespace LogViewer.Helper
{
    class SeriesVisibilityToBoolConverter : IValueConverter
    {
        // Convert Visibility to Boolean
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var input = (Visibility)value;

            // return true if input is Visible, otherwise return false
            return input == Visibility.Visible;
        }

        // Convert Boolean to Visibility
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var input = (Boolean)value;

            // return Visible if input is true, otherwise return Hidden
            return input == true ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
