using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Wpf;
using LogViewer.Helper;
using LogViewer.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LogViewer.ViewModels
{
    abstract class BaseChartVM : Bindable
    {

        #region Commands
        public RelayCommand ZoomResetCommand { get { return new RelayCommand(ResetZoom); } }
        public RelayCommand ShowFlyoutCommand { get { return new RelayCommand(ShowFlyout); } }
        #endregion

        #region Public Properties

        public List<BaseLog> Logs { get; set; }

        internal List<BaseLog> PlottableLogs = new List<BaseLog>();

        public ObservableCollection<LogFeature> LogFeatures { get; set; }

        public string[] SampleRates
        {
            get { return new string[4] { "Full", "High", "Medium", "Low" }; }
        }

        public int SelectedSampleRate
        {
            get { return _selectedSampleRate; }
            set
            {
                _selectedSampleRate = value;
                RaisePropertyChanged("SelectedSampleRate");
                RefreshChartData();
            }
        }

        public List<string> DisplayModes { get { return _displayModes; } }
        public string SelectedDisplayMode
        {
            get { return _selectedDisplayMode; }
            set
            {
                _selectedDisplayMode = value;
                RaisePropertyChanged("SelectedDisplayMode");
                ValidateFeatures();
                RefreshChartData();
            }
        }

        public double LineSmoothnessValue
        {
            get { return _lineSmoothnessValue; }
            set
            {
                _lineSmoothnessValue = value;
                RaisePropertyChanged("LineSmoothnessValue");
            }
        }

        public bool DataLabelsEnabled
        {
            get { return _dataLabelsEnabled; }
            set
            {
                _dataLabelsEnabled = value;
                RaisePropertyChanged("DataLabelsEnabled");
            }
        }

        public CartesianChart ChartReference { get; set; }

        public SeriesCollection SeriesCollection
        {
            get { return _seriesCollection; }
            set { _seriesCollection = value; RaisePropertyChanged("SeriesCollection"); }
        }

        public Func<double, string> Formatter
        {
            get { return _formatter; }
            set { _formatter = value; RaisePropertyChanged("Formatter"); }
        }

        public UserControl Tooltip
        {
            get { return _tooltip; }
            set { _tooltip = value; RaisePropertyChanged("Tooltip"); }
        }

        public ZoomingOptions ZoomingMode
        {
            get { return _zoomingMode; }
            set { _zoomingMode = value; RaisePropertyChanged("ZoomingMode"); }
        }

        public string[] ZoomModes
        {
            get { return new string[4] { "X", "Y", "XY", "None" }; }
        }

        public PanningOptions PanningMode
        {
            get { return _panningMode; }
            set { _panningMode = value; RaisePropertyChanged("PanningMode"); }
        }

        public string[] PanModes
        {
            get { return new string[4] { "X", "Y", "XY", "None" }; }
        }

        public LegendLocation LegendLoc
        {
            get { return _legendLoc; }
            set { _legendLoc = value; RaisePropertyChanged("LegendLoc"); }
        }

        public IList<string> LabelsX
        {
            get { return _labelsX; }
            set { _labelsX = value; RaisePropertyChanged("LabelsX"); }
        }

        public IList<string> LabelsY
        {
            get { return _labelsY; }
            set { _labelsY = value; RaisePropertyChanged("LabelsY"); }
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

        public double MinRangeX
        {
            get { return _minRangeX; }
            set
            {
                _minRangeX = value;
                RaisePropertyChanged("MinRangeX");
            }
        }

        public double MaxRangeX
        {
            get { return _maxRangeX; }
            set
            {
                _maxRangeX = value;
                RaisePropertyChanged("MaxRangeX");
            }
        }

        public double MinRangeY
        {
            get { return _minRangeY; }
            set
            {
                _minRangeY = value;
                RaisePropertyChanged("MinRangeY");
            }
        }

        public double MaxRangeY
        {
            get { return _maxRangeY; }
            set
            {
                _maxRangeY = value;
                RaisePropertyChanged("MaxRangeY");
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

        public bool UsingTimeAxis
        {
            get { return _usingTimeAxis; }
            set { _usingTimeAxis = value; }
        }

        public readonly double Auto = double.NaN;

        #endregion

        #region Private and Internal Fields
        
        private static readonly List<SolidColorBrush> StrokeColours = new List<SolidColorBrush>
        {
            new SolidColorBrush(Color.FromArgb(255,33,149,242)),
            new SolidColorBrush(Color.FromArgb(255,243,67,54)),
            new SolidColorBrush(Color.FromArgb(255,254,192,7)),
            new SolidColorBrush(Color.FromArgb(255,232,30,99)),
            new SolidColorBrush(Color.FromArgb(255,76,174,80)),
            new SolidColorBrush(Color.FromArgb(255,63,81,180)),
            new SolidColorBrush(Color.FromArgb(255,204,219,57))
        };

        private static List<SolidColorBrush>.Enumerator StrokeColourEnumerator = StrokeColours.GetEnumerator();

        protected MainWindowVM _parentVM;
        SeriesCollection _seriesCollection = new SeriesCollection
        {
            Configuration = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y)
        };
        Func<double, string> _formatter;
        UserControl _tooltip;
        ZoomingOptions _zoomingMode = ZoomingOptions.X;
        PanningOptions _panningMode = PanningOptions.X;
        LegendLocation _legendLoc = LegendLocation.None;
        IList<string> _labelsX;
        IList<string> _labelsY;
        string _titleX;
        string _titleY;
        double _minX;
        double _maxX;
        double _minY;
        double _maxY;
        double _minRangeX;
        double _maxRangeX;
        double _minRangeY;
        double _maxRangeY;
        double _unitsX;
        double _stepX;
        bool _usingTimeAxis;
        internal int _selectedSampleRate = 10; // 10 = Medium (See SampleRateConverter.cs)
        internal List<string> _displayModes = new List<string>() { "Over Time", "Stacked" };
        internal string _selectedDisplayMode;
        internal double _lineSmoothnessValue = 0;
        internal bool _dataLabelsEnabled = false;
        #endregion

        #region Abstract Methods

        public abstract void OnPlotRangeChanged(object source, EventArgs e);

        public abstract void RefreshChartData();

        public abstract void ResetZoom();

        public abstract void ShowFlyout();

        public abstract void ValidateFeatures();

        #endregion

        public SolidColorBrush CustomStrokeColour(bool updateColour)
        {
            if (updateColour)
            {
                StrokeColourEnumerator.MoveNext();
            }

            if (StrokeColourEnumerator.Current == null)
            {
                StrokeColourEnumerator = StrokeColours.GetEnumerator(); // Reset position
                StrokeColourEnumerator.MoveNext(); // Select first index
            }

            return StrokeColourEnumerator.Current;
        }

        internal void DeterminePlottableLogs()
        {
            // TODO: implement a binary search to find all logs within plottable date range
            PlottableLogs.Clear();
            foreach (var log in Logs)
            {
                if (log.DateTimeCreated.Ticks >= _parentVM.MinPlotDate)
                {
                    if (log.DateTimeCreated.Ticks <= _parentVM.MaxPlotDate)
                        PlottableLogs.Add(log);
                    else 
                        // This List is sorted, so if current log is greater than MaxPlotDate then search is complete
                        break;
                }
            }
        }

        #region Axis_Separator Methods

        /// <summary>
        /// Adjusts the X axis separators and labels using the time range between each end of the axis.
        /// Called when Chart is Updated. 
        /// </summary>
        public void CalculateSeparatorX()
        {
            if (UsingTimeAxis)
            {
                // determine range of X axis
                var delta = ChartReference.AxisX[0].ActualMaxValue - ChartReference.AxisX[0].ActualMinValue;

                if (delta > 1) // Delta should be positive if data has been plotted
                {
                    //Console.Write("Separator change for chart {0} = ", ChartReference.DataContext);

                    if (delta < TimeSpan.FromHours(3).Ticks) // If X axis range is showing less than 3 hours, draw the separator on each minute
                    {
                        //Console.WriteLine("SetMinuteView()");
                        SetMinuteView();
                    }
                    else if (delta < TimeSpan.FromDays(1).Ticks) // If X axis range is showing between 3-24 hours, draw the separator on each hour
                    {
                        //Console.WriteLine("SetHourView()");
                        SetHourView();
                    }
                    else if (delta < TimeSpan.FromDays(15).Ticks) // If X axis range is showing between 1-15 days, draw the separator on each day
                    {
                        //Console.WriteLine("SetDayView()");
                        SetDayView();
                    }
                    else if (delta < TimeSpan.FromDays(60).Ticks) // If X axis range is showing between 15-60 days, draw the separator on each fortnight
                    {
                        //Console.WriteLine("SetFortnightView()");
                        SetFortnightView();
                    }
                    else if (delta < TimeSpan.FromDays(300).Ticks) // If X axis range is showing more than 60 days, draw the separator on each month
                    {
                        //Console.WriteLine("SetMonthView()");
                        SetMonthView();
                    }
                    else
                    {
                        //Console.WriteLine("SetYearView()");
                        SetYearView();
                    }
                }
            }
        }

        public void SetMinuteView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("HH:mm") : " ";// Show blank label if auto assigned value is negative

            StepX = TimeSpan.FromMinutes(5).Ticks;
            UnitsX = TimeSpan.FromMinutes(5).Ticks;
        }

        public void SetHourView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("HH:mm") : " ";

            StepX = TimeSpan.FromHours(1).Ticks;
            UnitsX = TimeSpan.FromHours(1).Ticks;
        }

        public void SetDayView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("dd MMM") : " ";

            StepX = TimeSpan.FromDays(1).Ticks;
            UnitsX = TimeSpan.FromDays(1).Ticks;
        }

        public void SetFortnightView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("dd MMM") : " ";

            StepX = TimeSpan.FromDays(14).Ticks;
            UnitsX = TimeSpan.FromDays(14).Ticks;
        }

        public void SetMonthView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("MMM yyyy") : " ";

            StepX = TimeSpan.FromDays(30).Ticks;
            UnitsX = TimeSpan.FromDays(30).Ticks;
        }

        public void SetYearView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("MMM yyyy") : " ";

            StepX = TimeSpan.FromDays(365).Ticks;
            UnitsX = TimeSpan.FromDays(365).Ticks;
        }

        #endregion
    }
}
