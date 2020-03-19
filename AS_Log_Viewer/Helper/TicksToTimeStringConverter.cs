using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace LogViewer.Helper
{
    class TicksToTimeStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (!double.IsNaN((double)value))
                {
                    long ticks = System.Convert.ToInt64(value);
                    return new DateTime(ticks).ToString("HH:mm");
                }
            }
            catch (Exception)
            {
                Console.WriteLine("TicksToTimeStringConverter failure");
                App.GlobalConsole.WriteOutput("TicksToTimeStringConverter failure\n", Colors.Red);
            }

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Can't convert time into ticks as it has no date
            throw new NotImplementedException();
        }
    }
}
