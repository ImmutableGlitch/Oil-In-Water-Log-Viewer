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
    class DataVM : BaseChartVM
    {

        private ObservableCollection<DataLog> _dataLogs;
        public ObservableCollection<DataLog> DataLogs
        {
            get { return _dataLogs; }
            private set
            {
                _dataLogs = value;
                RaisePropertyChanged("DataLogs");
            }
        }

        private LineSeries DataSeries;

        public DataVM()
        {
            DataLogs = new ObservableCollection<DataLog>();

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

            foreach (var item in DataLogs)
            {
                CreateSeriesData(item.DataPoints);
                SeriesCollection.Add(DataSeries);
            }
        }

        public override void ResetZoom()
        {
        }
    }
}