using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Defaults;
using LiveCharts.Wpf;
using System;
using System.Windows.Media;

namespace LogViewer.ViewModels
{
    class TimelineVM : BaseChartVM
    {

        public RelayCommand ClearAllDataCommand { get; private set; }
        public RelayCommand PlotSampleDataCommand { get; private set; }
        public RelayCommand ZoomInCommand { get; private set; }
        public RelayCommand ZoomOutCommand { get; private set; }
        public RelayCommand ResetZoomCommand { get; private set; }

        ChartValues<DateTimePoint> _spectraTimes;
        ChartValues<DateTimePoint> _microTimes;
        ChartValues<DateTimePoint> _dataTimes;
        ChartValues<DateTimePoint> _ultrasonicTimes;

        LineSeries DataSeries;
        public SeriesCollection SeriesCollection { get; set; }
        public Func<double, string> Formatter { get; set; }

        private double _minX;
        private double _maxX;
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

        public TimelineVM()
        {
            MinX = double.NaN;
            MaxX = double.NaN;

            SpectraTimes = new ChartValues<DateTimePoint>
            {
                new DateTimePoint(DateTime.Parse("01/07/2019 00:08:39"), 4),
                new DateTimePoint(DateTime.Parse("01/07/2019 01:17:08"), 4),
                new DateTimePoint(DateTime.Parse("01/07/2019 02:25:37"), 4)
            };

            DataSeries = new LineSeries
            {
                Title = "Spectra",
                Values = SpectraTimes,
                StrokeThickness = 0,
                Stroke = Brushes.Transparent,
                Fill = Brushes.Transparent,
                PointGeometrySize = 5,
                PointForeground = Brushes.CornflowerBlue,
                PointGeometry = DefaultGeometries.Square
            };

            var mapperConfig = Mappers.Xy<DateTimePoint>()
                .X(val => val.DateTime.Ticks)
                .Y(val => val.Value);

            SeriesCollection = new SeriesCollection(mapperConfig)
            {
                DataSeries
            };

            //Formatter = val => new DateTime((long)val).ToString("dd MMM HH':'mm");
            Formatter = val => new DateTime((long)val).ToString("HH:mm");

            PlotSampleDataCommand = new RelayCommand(PlotSampleData);
            ClearAllDataCommand   = new RelayCommand(ClearAllData);
            ZoomInCommand         = new RelayCommand(ZoomIn);
            ZoomOutCommand        = new RelayCommand(ZoomOut);
            ResetZoomCommand      = new RelayCommand(ResetZoom);
        }

        void PlotSampleData()
        {

        }

        void ClearAllData()
        {

        }

        void ResetZoom()
        {
            //earliestTime should be a datapoint.DateTime.Ticks

            //MinX = earliestTime;
            //MaxX = latestTime;
        }

        void ZoomIn()
        {
            MinX *= 1.00 + 0.00000008552;
            MaxX *= 1.00 - 0.00000008552;
        }
        void ZoomOut()
        {
            MinX *= 1.00 - 0.00000008552;
            MaxX *= 1.00 + 0.00000008552;
        }

        public ChartValues<DateTimePoint> SpectraTimes
        {
            get { return _spectraTimes; }
            private set
            {
                _spectraTimes = value;
                RaisePropertyChanged("SpectraTimes");
            }
        }

        public ChartValues<DateTimePoint> MicroTimes
        {
            get { return _microTimes; }
            private set
            {
                _microTimes = value;
                RaisePropertyChanged("MicroTimes");
            }
        }

    }
}
