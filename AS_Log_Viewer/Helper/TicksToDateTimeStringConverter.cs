using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace LogViewer.Helper
{
    class TicksToDateTimeStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (!double.IsNaN((double)value))
                {
                    long ticks = System.Convert.ToInt64(value);
                    return new DateTime(ticks).ToString();
                }
            }
            catch (Exception)
            {
                Console.WriteLine("TicksToDateTimeStringConverter failure");
                App.GlobalConsole.WriteOutput("TicksToDateTimeStringConverter failure\n", Colors.Gold);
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
