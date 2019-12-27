using System;

namespace LogViewer.ViewModels
{
    class DateModel
    {
        public DateTime DateTime { get; set; }
        public double Value { get; set; }

        public DateModel(DateTime dateTime, double value)
        {
            DateTime = dateTime;
            Value    = value;
        }
    }
}
