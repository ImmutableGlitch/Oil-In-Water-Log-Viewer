using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace LogViewer.Helper
{
    class SampleRateConverter : IValueConverter
    {
        /// <summary>
        /// Convert the integer rate to a string
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((int)value)
            {
                case 1:
                    return "Full";
                case 5:
                    return "High";
                case 10:
                    return "Medium";
                case 20:
                    return "Low";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Convert the string rate to an integer
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((string)value)
            {
                case "Full":
                    return 1;
                case "High":
                    return 5;
                case "Medium":
                    return 10;
                case "Low":
                    return 20;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Static method for use in code instead of XAML
        /// </summary>
        /// <param name="value">Integer value</param>
        /// <returns></returns>
        public static object Convert(object value)
        {
            return new SampleRateConverter().Convert(value,null,null,CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Static method for use in code instead of XAML
        /// </summary>
        /// <param name="value">String value</param>
        /// <returns></returns>
        public static object ConvertBack(object value)
        {
            return new SampleRateConverter().ConvertBack(value, null, null, CultureInfo.CurrentCulture);
        }
    }
}
