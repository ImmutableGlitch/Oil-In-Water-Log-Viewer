using System;
using System.Globalization;
using System.Windows.Data;
using LiveCharts;

namespace LogViewer.Helper
{
    class ZoomModeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((ZoomingOptions)value)
            {
                case ZoomingOptions.None:
                    return "None";
                case ZoomingOptions.X:
                    return "X";
                case ZoomingOptions.Y:
                    return "Y";
                case ZoomingOptions.Xy:
                    return "XY";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((string)value)
            {
                case "None":
                    return ZoomingOptions.None;
                case "X":
                    return ZoomingOptions.X;
                case "Y":
                    return ZoomingOptions.Y;
                case "XY":
                    return ZoomingOptions.Xy;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
