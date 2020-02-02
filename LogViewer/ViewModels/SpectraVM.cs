using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using LogViewer.Models;
using System.Collections.ObjectModel;
using LiveCharts.Defaults;
using System;

namespace LogViewer.ViewModels
{
    class SpectraVM : BaseChartVM
    {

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
                DisplayModeChanged(value);
            }
        }

        #endregion

        #region Private Fields
        
        ObservableCollection<SpectraLog> _spectraLogs;
        string _selectedDisplayMode;
        LineSeries _lineSeries;

        #endregion

        public SpectraVM(MainWindowVM parent)
        {
            _parent = parent; // Provide access to parent ViewModel
            SpectraLogs      = new ObservableCollection<SpectraLog>();
            SeriesCollection = new SeriesCollection();

            DisplayModes = new string[] { "Wavelength", "Concentration" };
            SelectedDisplayMode = DisplayModes[1]; // TODO: use enum instead?
        }

        void DisplayModeChanged(string mode)
        {
            SeriesCollection.Clear();
            ResetZoom();

            switch (mode)
            {
                case "Wavelength":
                    UsingTimeAxis = false;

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
                    UsingTimeAxis = true;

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

        void CreateSeriesData(ChartValues<DateTimePoint> data) => _lineSeries = new LineSeries
        {
            Values = data.AsChartValues(),
            StrokeThickness = 1,
            Foreground = Brushes.White,
            DataLabels = false
        };

        public override void PlotData()
        {
            if (SpectraLogs.Count > 0)
            {
                SeriesCollection.Clear();

                switch (SelectedDisplayMode)
                {
                    case "Wavelength":
                        foreach (var item in SpectraLogs)
                        {
                            CreateSeriesData(item.Series_Wavelength_Reading);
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

                Console.WriteLine("Spectra Log - Series Plotted!");
                ResetZoom();
            }

        }

        public override void ResetZoom()
        {
            switch (SelectedDisplayMode)
            {
                case "Wavelength":
                    MinX     = 370;
                    MaxX     = 1050;
                    MaxRangeX = MaxX - MinX;
                    MinY     = 0;
                    MaxY     = Auto;
                    break;

                case "Concentration":
                    MinX     = Auto;
                    MaxX     = Auto;
                    MaxRangeX = Auto;
                    MinY     = 0;
                    MaxY     = Auto;
                    break;

                //default:
                //    MinX = double.NaN;
                //    MaxX = double.NaN;
                //    MinY = double.NaN;
                //    MaxY = double.NaN;
                //    break;
            }
        }

        public override void ShowFilters()
        {
            _parent.SpectraFlyoutVisible = !_parent.SpectraFlyoutVisible;
        }
    }
}