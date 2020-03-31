using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace LogViewer.Helper
{
    class SeriesTitleToDateStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            var input = (string)value;

            //Title = log.DateTimeCreated.ToString() + " " + featureNameY
            return input.Substring(0,11); 
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Can't convert time into ticks as it has no date
            throw new NotImplementedException();
        }
    }
}
