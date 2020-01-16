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
    class UltraVM : BaseChartVM
    {
        private ObservableCollection<UltraLog> _ultraLogs;
        public ObservableCollection<UltraLog> UltraLogs
        {
            get { return _ultraLogs; }
            private set
            {
                _ultraLogs = value;
                RaisePropertyChanged("UltraLogs");
            }
        }

        LineSeries DataSeries;

        public UltraVM()
        {
            MinX = 10000;
            MaxX = double.NaN;
            TitleX = "Frequency (Hz)";

            MinY = 0;
            MaxY = double.NaN;
            TitleY = "Power";

            UltraLogs = new ObservableCollection<UltraLog>();

            var mapper = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

            SeriesCollection = new SeriesCollection(mapper);

        }

        private void CreateSeriesData(PointCollection points) => DataSeries = new LineSeries
        {
            Values = points.AsChartValues(),
            StrokeThickness = 1,
            LineSmoothness = 0,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        public override void ResetZoom()
        {
            MinX = 11000;
            MaxX = double.NaN;

            MinY = 0;
            MaxY = double.NaN;
        }

        public override void PlotData()
        {
            SeriesCollection.Clear();

            foreach (var item in UltraLogs)
            {
                CreateSeriesData(item.DataPoints);
                SeriesCollection.Add(DataSeries);
            }
        }
    }
}