using System;
using System.Globalization;
using System.Windows.Data;

namespace LogViewer.Helper
{
    class TicksConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!Double.IsNaN((double)value))
            {
                long ticks = System.Convert.ToInt64(value);
                var date = new DateTime(ticks);
                //string dateString = ticksAsDate.ToString("dd MMM HH':'mm");
                return date.ToString();
            }

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            DateTime date = (DateTime)value;
            return date.Ticks;
        }
    }
}
