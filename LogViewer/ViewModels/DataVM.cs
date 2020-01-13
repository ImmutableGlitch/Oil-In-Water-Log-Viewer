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
        #region Commands

        public RelayCommand ClearAllDataCommand { get; private set; }

        public RelayCommand PlotSampleDataCommand { get; private set; }

        #endregion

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
        public SeriesCollection SeriesCollection { get; set; }

        public DataVM()
        {
            DataLogs = new ObservableCollection<DataLog>();

            var mapper = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

            SeriesCollection = new SeriesCollection(mapper);

            PlotSampleDataCommand = new RelayCommand(PlotSampleData);
            ClearAllDataCommand = new RelayCommand(ClearAllData);
        }

        private void CreateSeriesData(PointCollection points) => DataSeries = new LineSeries
        {
            Values = points.AsChartValues(),
            StrokeThickness = 1,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        void PlotSampleData()
        {
            SeriesCollection.Clear();

            foreach (var item in DataLogs)
            {
                CreateSeriesData(item.DataPoints);
                SeriesCollection.Add(DataSeries);
            }
        }

        void ClearAllData()
        {
            SeriesCollection.Clear();
        }

    }
}