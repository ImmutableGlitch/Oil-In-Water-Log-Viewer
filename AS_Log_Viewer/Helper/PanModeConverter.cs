using System;
using System.Globalization;
using System.Windows.Data;
using LiveCharts;

namespace LogViewer.Helper
{
    class PanModeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((PanningOptions)value)
            {
                case PanningOptions.None:
                    return "None";
                case PanningOptions.X:
                    return "X";
                case PanningOptions.Y:
                    return "Y";
                case PanningOptions.Xy:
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
                    return PanningOptions.None;
                case "X":
                    return PanningOptions.X;
                case "Y":
                    return PanningOptions.Y;
                case "XY":
                    return PanningOptions.Xy;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
