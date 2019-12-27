using LiveCharts.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using LogViewer.ViewModels;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for TimelineView.xaml
    /// </summary>
    public partial class TimelineView : UserControl
    {
        public TimelineView()
        {
            InitializeComponent();

            var mapperConfig = Mappers.Xy<DateModel>()
                .X(model => (double)model.DateTime.Ticks / TimeSpan.FromMinutes(15).Ticks)
                .Y(model => model.Value);

            SpectraSeries.Configuration = mapperConfig;
        }

        private void ResetZoom(object sender, RoutedEventArgs e)
        {
            //X.MinValue = double.NaN;
            //X.MaxValue = double.NaN;
            //Y.MinValue = double.NaN;
            //Y.MaxValue = double.NaN;
        }

        private void UpdateAll(object sender, RoutedEventArgs e)
        {
            //Chart.Update();
        }

        private void UpdateChild(object sender, RoutedEventArgs e)
        {
            //Chart.UpdateLayout();
        }

        
        
    }
}
