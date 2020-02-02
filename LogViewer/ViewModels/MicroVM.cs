using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using LogViewer.Models;
using System.Collections.ObjectModel;

namespace LogViewer.ViewModels
{
    class MicroVM : BaseChartVM
    {
        private ObservableCollection<MicroLog> _microLogs;
        public ObservableCollection<MicroLog> MicroLogs
        {
            get { return _microLogs; }
            private set
            {
                _microLogs = value;
                RaisePropertyChanged("MicroLogs");
            }
        }

        private LineSeries DataSeries;

        public MicroVM(MainWindowVM parent)
        {
            _parent = parent; // Provide access to parent ViewModel
            MicroLogs = new ObservableCollection<MicroLog>();

            var mapper = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

            SeriesCollection = new SeriesCollection(mapper);

        }

        private void CreateSeriesData(PointCollection points) => DataSeries = new LineSeries
        {
            Values = points.AsChartValues(),
            StrokeThickness = 1,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        public override void PlotData()
        {
            SeriesCollection.Clear();

            foreach (var item in MicroLogs)
            {
                //CreateSeriesData(item.DataPoints);
                //SeriesCollection.Add(DataSeries);
            }
            ResetZoom();
        }

        public override void ResetZoom()
        {
        }

        public override void ShowFilters()
        {
            _parent.MicroFlyoutVisible = !_parent.MicroFlyoutVisible;
        }
    }
}