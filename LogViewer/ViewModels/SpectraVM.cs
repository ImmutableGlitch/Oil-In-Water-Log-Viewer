using System.Linq;
using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using LiveCharts.Events;
using LogViewer.Models;
using System.Collections.ObjectModel;
using System;
using LiveCharts.Defaults;
using System.Windows.Controls;

namespace LogViewer.ViewModels
{
    class SpectraVM : BaseChartVM
    {
        #region Commands

        public RelayCommand ClearAllDataCommand { get{ return new RelayCommand(ClearAllData); } }

        public RelayCommand PlotDataCommand { get { return new RelayCommand(PlotData); } }
        
        public RelayCommand ResetZoomCommand { get { return new RelayCommand(ResetZoom); } }

        public RelayCommand ZoomInCommand { get { return new RelayCommand(ZoomIn); } }

        public RelayCommand ZoomOutCommand { get { return new RelayCommand(ZoomOut); } }

        public RelayCommand RangeChangedCommand { get { return new RelayCommand(AxisRangeChanged); } }

        public RelayCommand ByMinute { get { return new RelayCommand(SetMinutesView); } }

        public RelayCommand ByHour { get { return new RelayCommand(SetHourView); } }

        public RelayCommand ByDay { get { return new RelayCommand(SetDayView); } }

        #endregion

        #region Private Fields

        readonly double Auto = double.NaN;
        ObservableCollection<SpectraLog> _spectraLogs;
        string _selectedDisplayMode;
        string _titleX;
        string _titleY;
        double _minX;
        double _maxX;
        double _minY;
        double _maxY;
        double _unitsX;
        double _stepX;
        ZoomingOptions _zoomType;
        PanningOptions _panType;
        LineSeries _lineSeries;
        //ColumnSeries _columnSeries;
        SeriesCollection _seriesCollection;
        Func<double, string> _formatter;
        UserControl _tooltip;

        #endregion

        #region Public Properties

        public ObservableCollection<SpectraLog> SpectraLogs
        {
            get { return _spectraLogs; }
            private set
            {
                _spectraLogs = value;
                RaisePropertyChanged("SpectraLogs");
            }
        }
        public string[] DisplayModes { get; set; }
        public string SelectedDisplayMode
        {
            get { return _selectedDisplayMode; }
            set
            {
                _selectedDisplayMode = value;
                //RaisePropertyChanged("SelectedDisplayMode");
                DisplayModeChanged(value);
            }
        }

        public ZoomingOptions ZoomType
        {
            get { return _zoomType; }
            set { _zoomType = value; RaisePropertyChanged("ZoomType"); }
        }

        public PanningOptions PanType
        {
            get { return _panType; }
            set { _panType = value; RaisePropertyChanged("PanType"); }
        }
        

        public string TitleX { 
            get { return _titleX; } 
            set { _titleX = value; RaisePropertyChanged("TitleX"); } 
        }

        public string TitleY { 
            get { return _titleY; } 
            set { _titleY = value; RaisePropertyChanged("TitleY"); } 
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

        public double UnitsX
        {
            get { return _unitsX; }
            set
            {
                _unitsX = value;
                RaisePropertyChanged("UnitsX");
            }
        }

        public double StepX
        {
            get { return _stepX; }
            set
            {
                _stepX = value;
                RaisePropertyChanged("StepX");
            }
        }

        public SeriesCollection SeriesCollection { 
            get { return _seriesCollection; } 
            set { _seriesCollection = value; RaisePropertyChanged("SeriesCollection"); } 
        }

        public Func<double, string> Formatter { get { return _formatter; } set { _formatter = value; RaisePropertyChanged("Formatter"); } }

        public UserControl Tooltip { get { return _tooltip; } set { _tooltip = value; RaisePropertyChanged("Tooltip"); } }

        #endregion

        public SpectraVM()
        {
            SpectraLogs      = new ObservableCollection<SpectraLog>();
            SeriesCollection = new SeriesCollection();

            DisplayModes = new string[] { "Wavelength", "Concentration" };
            SelectedDisplayMode = DisplayModes[1];
        }

        void DisplayModeChanged(string mode)
        {
            SeriesCollection.Clear();
            ResetZoom();

            switch (mode)
            {
                case "Wavelength":
                    TitleX    = "Wavelength";
                    TitleY    = "Intensity";

                    Tooltip = null;

                    ZoomType  = ZoomingOptions.Xy;
                    PanType   = PanningOptions.Xy;

                    StepX     = Auto;
                    UnitsX    = Auto;
                    Formatter = null;

                    SeriesCollection.Configuration = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

                    PlotData();
                    break;

                case "Concentration":
                    TitleX    = "Time";
                    TitleY    = "Concentration";

                    Tooltip = new DefaultTooltip();

                    ZoomType  = ZoomingOptions.X;
                    PanType   = PanningOptions.X;

                    SetDayView();

                    SeriesCollection.Configuration = Mappers.Xy<DateTimePoint>()
                        .X(val => (double)val.DateTime.Ticks)
                        .Y(val => val.Value);

                    PlotData();
                    break;

                default:
                    break;
            }
        }

        void CreateSeriesData(PointCollection data) => _lineSeries = new LineSeries
        {
            Values            = data.AsChartValues(),
            StrokeThickness   = 1,
            Fill              = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels        = false
        };

        //void CreateSeriesData(ChartValues<DateTimePoint> data) => _columnSeries = new ColumnSeries
        //{
        //    Values          = data.AsChartValues(),
        //    StrokeThickness = 1,
        //    Foreground      = Brushes.White,
        //    DataLabels      = true
        //};

        void CreateSeriesData(ChartValues<DateTimePoint> data) => _lineSeries = new LineSeries
        {
            Values = data.AsChartValues(),
            StrokeThickness = 1,
            Foreground = Brushes.White,
            DataLabels = false
        };

        void PlotData()
        {
            if (SpectraLogs.Count > 0)
            {
                switch (SelectedDisplayMode)
                {
                    case "Wavelength":
                        foreach (var item in SpectraLogs)
                        {
                            CreateSeriesData(item.DataPoints);
                            SeriesCollection.Add(_lineSeries);
                        }
                        break;
                    case "Concentration":
                        var points = new ChartValues<DateTimePoint>();
                        foreach (var item in SpectraLogs)
                        {
                            points.Add(new DateTimePoint(item.DateTimeCreated, item.Reading));
                        }
                        CreateSeriesData(points);
                        SeriesCollection.Add(_lineSeries);
                        break;
                    default:
                        break;
                }
            }

        }

        void ClearAllData()
        {
            SeriesCollection.Clear();
        }

        void ZoomIn()
        {
            //_lineSeries.Values _lineSeries.ActualValues _lineSeries.ChartPoints
        }

        void ZoomOut()
        {
            
        }

        void ResetZoom()
        {
            switch (SelectedDisplayMode)
            {
                case "Wavelength":
                    MinX = 370;
                    MaxX = 1050;
                    MinY = 0;
                    MaxY = Auto;
                    break;

                case "Concentration":
                    MinX = Auto;
                    MaxX = Auto;
                    MinY = 0;
                    MaxY = Auto;
                    break;

                default:
                    MinX = double.NaN;
                    MaxX = double.NaN;

                    MinY = double.NaN;
                    MaxY = double.NaN;
                    break;
            }
        }

        void AxisRangeChanged()
        {
            if(SelectedDisplayMode == DisplayModes[1]) // If in Concentration view
            {
                var delta = MaxX - MinX; // determine scale of the view

                if (delta > TimeSpan.FromDays(1).Ticks)
                {
                    SetDayView();
                }
                else if (delta > TimeSpan.FromHours(1).Ticks)
                {
                    SetHourView();
                }
                else
                {
                    SetMinutesView();
                }
            }
        }

        private void SetMinutesView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("HH:mm:ss") : " ";// Show blank label is auto assigned value is negative

            StepX  = TimeSpan.FromMinutes(5).Ticks;
            UnitsX = TimeSpan.TicksPerMinute;
        }

        private void SetHourView()
        {
            Formatter = (val) => 
                val > 0 ? 
                new DateTime((long)val).ToString("HH:mm") : " ";
            
            StepX  = TimeSpan.FromHours(1).Ticks;
            UnitsX = TimeSpan.TicksPerHour;
        }

        private void SetDayView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("dd MMM") : " ";

            StepX  = TimeSpan.FromDays(1).Ticks;
            UnitsX = TimeSpan.TicksPerDay;
        }

    }
}