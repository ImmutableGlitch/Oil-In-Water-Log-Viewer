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

        #region Commands

        public RelayCommand ClearAllDataCommand { get; private set; }
        public RelayCommand PlotDataCommand { get; private set; }
        public RelayCommand ZoomInCommand { get; private set; }
        public RelayCommand ZoomOutCommand { get; private set; }
        public RelayCommand ResetZoomCommand { get; private set; }

        #endregion

        #region Public Properties

        public SeriesCollection SeriesCollection { get; set; }
        public Func<double, string> Formatter { get; set; }

        public CartesianMapper<DateTimePoint> MapperConfig
        {
            get { return Mappers.Xy<DateTimePoint>()
                .X(val => val.DateTime.Ticks)
                .Y(val => val.Value); }
        }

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

        public double MinRange
        {
            get { return _minRange; }
            set
            {
                _minRange = value;
                RaisePropertyChanged("MinRange");
            }
        }
        public double MaxRange
        {
            get { return _maxRange; }
            set
            {
                _maxRange = value;
                RaisePropertyChanged("MaxRange");
            }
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

        public ChartValues<DateTimePoint> DataTimes
        {
            get { return _dataTimes; }
            private set
            {
                _dataTimes = value;
                RaisePropertyChanged("DataTimes");
            }
        }

        public ChartValues<DateTimePoint> UltraTimes
        {
            get { return _ultraTimes; }
            private set
            {
                _ultraTimes = value;
                RaisePropertyChanged("UltraTimes");
            }
        }

        #endregion

        ChartValues<DateTimePoint> _spectraTimes;
        ChartValues<DateTimePoint> _microTimes;
        ChartValues<DateTimePoint> _dataTimes;
        ChartValues<DateTimePoint> _ultraTimes;

        LineSeries[] lineSeries;

        double _minX;
        double _maxX;
        double _maxRange;
        double _minRange;

        public TimelineVM()
        {
            // Allow view to range from 5 min to 12 hours
            MinRange = TimeSpan.FromMinutes(5).Ticks;
            MaxRange = TimeSpan.FromDays(0.5).Ticks;

            MinX = double.NaN;
            MaxX = double.NaN;

            lineSeries = new LineSeries[4];

            SpectraTimes = new ChartValues<DateTimePoint>
            {
                new DateTimePoint(DateTime.Parse("01/07/2019 00:08:39"), 3),
                new DateTimePoint(DateTime.Parse("01/07/2019 01:17:08"), 3),
                new DateTimePoint(DateTime.Parse("01/07/2019 02:25:37"), 3)
            };

            //MicroTimes = new ChartValues<DateTimePoint> 
            //{
            //    new DateTimePoint(DateTime.Parse("01/07/2019 00:08:39"), 2),
            //    new DateTimePoint(DateTime.Parse("01/07/2019 01:17:08"), 2),
            //    new DateTimePoint(DateTime.Parse("01/07/2019 02:25:37"), 2)
            //};

            //DataTimes  = new ChartValues<DateTimePoint> 
            //{
            //    new DateTimePoint(DateTime.Parse("01/07/2019 00:08:39"), 1),
            //    new DateTimePoint(DateTime.Parse("01/07/2019 01:17:08"), 1),
            //    new DateTimePoint(DateTime.Parse("01/07/2019 02:25:37"), 1)
            //};

            //UltraTimes = new ChartValues<DateTimePoint> 
            //{
            //    new DateTimePoint(DateTime.Parse("01/07/2019 00:08:39"), 0),
            //    new DateTimePoint(DateTime.Parse("01/07/2019 01:17:08"), 0),
            //    new DateTimePoint(DateTime.Parse("01/07/2019 02:25:37"), 0)
            //};

            //SpectraTimes = new ChartValues<DateTimePoint>
            //{
            //};

            MicroTimes = new ChartValues<DateTimePoint>
            {
            };

            DataTimes = new ChartValues<DateTimePoint>
            {
            };

            UltraTimes = new ChartValues<DateTimePoint>
            {
            };

            //CreateSeries("Spectra", SpectraTimes, 3);
            //CreateSeries("Microscopy", MicroTimes, 2);
            //CreateSeries("Data", DataTimes, 1);
            //CreateSeries("Ultrasonic", UltraTimes, 0);

            //Formatter = val => new DateTime((long)val).ToString("dd MMM HH:mm:ss");
            Formatter = val => new DateTime((long)val).ToString("HH:mm");

            //var mapperConfig = Mappers.Xy<DateTimePoint>()
            //    .X(val => val.DateTime.Ticks)
            //    .Y(val => val.Value);

            //SeriesCollection = new SeriesCollection(mapperConfig) { lineSeries[0], lineSeries[1], lineSeries[2], lineSeries[3] };
            //SeriesCollection = new SeriesCollection(mapperConfig) { lineSeries[3] };

            PlotDataCommand = new RelayCommand(PlotData);
            ClearAllDataCommand   = new RelayCommand(ClearAllData);
            ZoomInCommand         = new RelayCommand(ZoomIn);
            ZoomOutCommand        = new RelayCommand(ZoomOut);
            ResetZoomCommand      = new RelayCommand(ResetZoom);
        }

        //void CreateSeries(string title, ChartValues<DateTimePoint> points, int index)
        //{
        //    lineSeries[index] = new LineSeries
        //    {
        //        Title = title,
        //        Values = points,
        //        StrokeThickness = 0,
        //        Stroke = Brushes.Transparent,
        //        Fill = Brushes.Transparent,
        //        PointGeometrySize = 5,
        //        //PointForeground = Brushes.CornflowerBlue
        //    };
        //}

        void PlotData()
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
            MinX = double.NaN;
            MaxX = double.NaN;
        }

        void ZoomIn()
        {
        }
        void ZoomOut()
        {
        }

    }
}
