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
using System.Collections.Generic;
using LiveCharts.Geared;

namespace LogViewer.ViewModels
{
    class SpectraVM : BaseChartVM
    {

        #region Public Properties
        public bool SpectraFlyoutVisible
        {
            get { return _spectraFlyoutVisible; }
            set
            {
                _spectraFlyoutVisible = value;
                RaisePropertyChanged("SpectraFlyoutVisible");
            }
        }

        public string OptionsButton { get { return "Spectra Log Options"; } }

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
        string _selectedDisplayMode;
        GLineSeries _lineSeries;
        bool _spectraFlyoutVisible = false;
        #endregion

        public SpectraVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();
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

                    TitleX = "Wavelength";
                    TitleY = "Intensity";

                    Tooltip = null;

                    ZoomingMode = ZoomingOptions.Xy;
                    PanningMode = PanningOptions.Xy;

                    StepX = Auto;
                    UnitsX = Auto;
                    Formatter = null;

                    SeriesCollection.Configuration = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

                    //OnPlotRangeChanged();
                    break;

                case "Concentration":
                    UsingTimeAxis = true;

                    TitleX = "Time";
                    TitleY = "Concentration";

                    Tooltip = new DefaultTooltip();

                    ZoomingMode = ZoomingOptions.X;
                    PanningMode = PanningOptions.X;

                    SetDayView();

                    SeriesCollection.Configuration = Mappers.Xy<DateTimePoint>()
                        .X(val => (double)val.DateTime.Ticks)
                        .Y(val => val.Value);

                    //OnPlotRangeChanged();
                    break;

                default:
                    break;
            }
        }

        void CreateSeriesData(PointCollection data) => _lineSeries = new GLineSeries
        {
            Values = data.AsGearedValues(),
            StrokeThickness = 1,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        void CreateSeriesData(GearedValues<DateTimePoint> data) => _lineSeries = new GLineSeries
        {
            Values = data.AsGearedValues(),
            StrokeThickness = 1,
            Foreground = Brushes.White,
            DataLabels = false
        };

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            if (Logs.Count > 0)
            {
                SeriesCollection.Clear();

                switch (SelectedDisplayMode)
                {
                    case "Wavelength":
                        foreach (SpectraLog item in Logs)
                        {
                            CreateSeriesData(item.Series_Wavelength_Reading);
                            SeriesCollection.Add(_lineSeries);
                        }
                        break;
                    case "Concentration":
                        var points = new GearedValues<DateTimePoint>();
                        foreach (SpectraLog item in Logs)
                        {
                            points.Add(new DateTimePoint(item.DateTimeCreated, item.Concentration));
                        }
                        CreateSeriesData(points);
                        SeriesCollection.Add(_lineSeries);
                        break;
                    default:
                        break;
                }

                Console.WriteLine("Spectra Logs Plotted...");
                ResetZoom();
            }

        }

        public override void ResetZoom()
        {
            switch (SelectedDisplayMode)
            {
                case "Wavelength":
                    MinX = 370;
                    MaxX = 1050;
                    MaxRangeX = MaxX - MinX;
                    MinY = 0;
                    MaxY = Auto;
                    break;

                case "Concentration":
                    MinX = Auto;
                    MaxX = Auto;
                    MaxRangeX = Auto;
                    MinY = 0;
                    MaxY = Auto;
                    break;

                    //default:
                    //    MinX = double.NaN;
                    //    MaxX = double.NaN;
                    //    MinY = double.NaN;
                    //    MaxY = double.NaN;
                    //    break;
            }
        }

        public override void ShowFlyout()
        {
            SpectraFlyoutVisible = !SpectraFlyoutVisible;
        }
    }
}
