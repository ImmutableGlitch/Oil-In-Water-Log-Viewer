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
        #region Commands

        public RelayCommand ClearAllDataCommand { get; private set; }

        public RelayCommand PlotSampleDataCommand { get; private set; }

        #endregion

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
        public SeriesCollection SeriesCollection { get; set; }

        public MicroVM()
        {
            MicroLogs = new ObservableCollection<MicroLog>();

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

            foreach (var item in MicroLogs)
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