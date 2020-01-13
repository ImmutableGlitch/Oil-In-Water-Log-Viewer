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
        #region Commands

        public RelayCommand ClearAllDataCommand { get; private set; }

        public RelayCommand PlotDataCommand { get; private set; }

        public RelayCommand ResetZoomCommand { get; private set; }

        #endregion

        public double MinX
        {
            get { return _minX; }
            set
            {
                _minX = value;
                RaisePropertyChanged("MinX");
            }
        }

        public double MaxX
        {
            get { return _maxX; }
            set
            {
                _maxX = value;
                RaisePropertyChanged("MaxX");
            }
        }

        public double MinY
        {
            get { return _minY; }
            set
            {
                _minY = value;
                RaisePropertyChanged("MinY");
            }
        }

        public double MaxY
        {
            get { return _maxY; }
            set
            {
                _maxY = value;
                RaisePropertyChanged("MaxY");
            }
        }

        public string TitleX
        {
            get { return _titleX; }
            set { _titleX = value; RaisePropertyChanged("TitleX"); }
        }

        public string TitleY
        {
            get { return _titleY; }
            set { _titleY = value; RaisePropertyChanged("TitleY"); }
        }

        string _titleX;
        string _titleY;
        double _minX;
        double _maxX;
        double _minY;
        double _maxY;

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

        private LineSeries DataSeries;
        public SeriesCollection SeriesCollection { get; set; }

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

            PlotDataCommand = new RelayCommand(PlotData);
            ClearAllDataCommand = new RelayCommand(ClearAllData);
            ResetZoomCommand = new RelayCommand(ResetZoom);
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

        void PlotData()
        {
            SeriesCollection.Clear();

            foreach (var item in UltraLogs)
            {
                CreateSeriesData(item.DataPoints);
                SeriesCollection.Add(DataSeries);
            }
        }

        void ClearAllData()
        {
            SeriesCollection.Clear();
        }

        void ResetZoom()
        {
            MinX = 11000;
            MaxX = double.NaN;

            MinY = 0;
            MaxY = double.NaN;
        }

    }
}