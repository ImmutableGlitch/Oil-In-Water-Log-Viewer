using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Wpf;
using System;
using System.Windows.Controls;
using System.Windows.Media;
using LogViewer.ViewModels;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for DateTime.xaml
    /// </summary>
    public partial class DateTime : UserControl
    {
        public DateTime()
        {
            InitializeComponent();

            var dayConfig = Mappers.Xy<DateModel>()
                .X(dayModel => (double)dayModel.DateTime.Ticks / TimeSpan.FromMinutes(15).Ticks)
                .Y(dayModel => dayModel.Value);

            Series = new SeriesCollection(dayConfig)
            {
                new LineSeries
                {
                    Values = new ChartValues<DateModel>
                    {
                        new DateModel(System.DateTime.Now,5),
                        new DateModel(System.DateTime.Now.AddHours(2),9),
                        new DateModel(System.DateTime.Now.AddHours(3),15)
                    },
                    Fill = Brushes.Transparent
                }
            };

            Formatter = value => new System.DateTime((long)(value * TimeSpan.FromMinutes(15).Ticks)).ToString("t");

            DataContext = this;
        }


        public Func<double, string> Formatter { get; set; }
        public SeriesCollection Series { get; set; }
    }
}
