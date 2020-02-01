using LiveCharts;
using LogViewer.Helper;
using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace LogViewer.ViewModels
{
    abstract class BaseChartVM : Bindable
    {

        #region Commands
        public RelayCommand PlotDataCommand { get { return new RelayCommand(PlotData); } }
        public RelayCommand ClearAllDataCommand { get { return new RelayCommand(ClearAllData); } }
        public RelayCommand ZoomResetCommand { get { return new RelayCommand(ResetZoom); } }
        public RelayCommand ZoomInCommand { get { return new RelayCommand(ZoomIn); } }
        public RelayCommand ZoomOutCommand { get { return new RelayCommand(ZoomOut); } }
        public RelayCommand RangeChangedCommand { get { return new RelayCommand(AxisRangeChanged); } }
        public RelayCommand ShowFiltersCommand { get { return new RelayCommand(ShowFilters); } }
        #endregion

        #region Public Properties

        public SeriesCollection SeriesCollection
        {
            get { return _seriesCollection; }
            set { _seriesCollection = value; RaisePropertyChanged("SeriesCollection"); }
        }

        public Func<double, string> Formatter { 
            get { return _formatter; }
            set { _formatter = value; RaisePropertyChanged("Formatter"); }
        }

        public UserControl Tooltip { 
            get { return _tooltip; } 
            set { _tooltip = value; RaisePropertyChanged("Tooltip"); } 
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

        public bool UsingTimeAxis { 
            get { return _usingTimeAxis; }
            set { _usingTimeAxis = value; } 
        }

        public readonly double Auto = double.NaN;
        public MainWindowVM _parent;

        #endregion

        #region Private Fields

        SeriesCollection _seriesCollection;
        Func<double, string> _formatter;
        UserControl _tooltip;
        ZoomingOptions _zoomType;
        PanningOptions _panType;
        LegendLocation _legendLoc;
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

        #endregion


        public abstract void PlotData();

        public void ClearAllData()
        {
            SeriesCollection.Clear();
        }

        public abstract void ResetZoom();
        public abstract void ShowFilters();

        public void ZoomIn() {}

        public void ZoomOut() {}

        public void AxisRangeChanged()
        {
            if (UsingTimeAxis)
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

        public void SetMinutesView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("HH:mm:ss") : " ";// Show blank label if auto assigned value is negative

            StepX = TimeSpan.FromMinutes(5).Ticks;
            UnitsX = TimeSpan.TicksPerMinute;
        }

        public void SetHourView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("HH:mm") : " ";

            StepX = TimeSpan.FromHours(1).Ticks;
            UnitsX = TimeSpan.TicksPerHour;
        }

        public void SetDayView()
        {
            Formatter = (val) =>
                val > 0 ?
                new DateTime((long)val).ToString("dd MMM") : " ";

            StepX = TimeSpan.FromDays(1).Ticks;
            UnitsX = TimeSpan.TicksPerDay;

            MaxRangeX = TimeSpan.FromDays(7).Ticks; // zoom out to show up to 7 days on chart
        }
    }
}
