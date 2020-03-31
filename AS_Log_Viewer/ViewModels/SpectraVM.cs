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
using LogViewer.Views;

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

        public string[] DisplayModes { get { return new string[] { "Over Time", "Stacked" }; } }

        public string SelectedDisplayMode
        {
            get { return _selectedDisplayMode; }
            set
            {
                _selectedDisplayMode = value;
                RefreshChartData();
            }
        }

        #endregion

        #region Private Fields
        
        private List<SpectraLog> PlottableLogs = new List<SpectraLog>();

        private string _selectedDisplayMode;

        private bool _spectraFlyoutVisible = false;

        #endregion

        public SpectraVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();
            SeriesCollection = new SeriesCollection
            {
                Configuration = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y)
            };

            LegendLoc = LegendLocation.None;
            Tooltip = new TooltipOverTime();
            ((TooltipOverTime)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

            TitleX = "Time";
            TitleY = "PPM";

            ZoomingMode = ZoomingOptions.X;
            PanningMode = PanningOptions.X;

            //SelectedDisplayMode = DisplayModes[1]; // Stacked (Shows spectra curve)
            SelectedDisplayMode = DisplayModes[0];
        }
        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            SeriesCollection.Clear();
            DeterminePlottableLogs();

            PlotLogFeature(true);
            ResetZoom();
        }

        private void PlotLogFeature(bool isInitialPlot)
        {
            if (isInitialPlot) ChangeStrokeColour(true); // Change stroke colour

            // Arrays, for loop and AddRange used here for best performance
            int numLogs = PlottableLogs.Count;
            if (numLogs > 0)
            {
                GLineSeries[] lines = new GLineSeries[0];
                //= new GLineSeries[numLogs];
                PointCollection collection = new PointCollection();

                switch (SelectedDisplayMode)
                {
                    case "Over Time":
                        
                        lines = new GLineSeries[1];

                        // For every log
                        for (int i = 0; i < numLogs; i++)
                        {
                            var log = PlottableLogs[i] as SpectraLog;
                            collection.Add(new Point(log.DateTimeCreated.Ticks, log.Concentration));
                        }

                        // Create line using the X,Y collection
                        if (isInitialPlot)
                        {
                            lines[0] = new GLineSeries
                            {
                                Title = "Concentration over Time",
                                Values = collection.AsGearedValues(),
                                StrokeThickness = 1,
                                Stroke = ChangeStrokeColour(false),
                                Fill = Brushes.Transparent,
                                PointGeometry = null,
                                DataLabels = false
                            };
                        }
                        else
                        {
                            // Update existing values
                            SeriesCollection[0].Values = collection.AsGearedValues();
                        }

                        break;

                    case "Stacked":
                        
                        lines = new GLineSeries[numLogs];

                        // For every log
                        for (int i = 0; i < numLogs; i++)
                        {
                            var log = PlottableLogs[i] as SpectraLog;

                            collection = log.Series_Wavelength_Reading;

                            // Create line using the X,Y collection
                            if (isInitialPlot)
                            {
                                lines[i] = new GLineSeries
                                {
                                    Title = log.DateTimeCreated.ToString(),
                                    Values = collection.AsGearedValues(),
                                    StrokeThickness = 1,
                                    Stroke = ChangeStrokeColour(false),
                                    Fill = Brushes.Transparent,
                                    PointGeometry = null,
                                    DataLabels = false
                                };
                            }
                            else
                            {
                                // Update existing values
                                SeriesCollection[i].Values = collection.AsGearedValues();
                            }
                        }

                        break;
                    default:
                        break;
                }

                if (isInitialPlot) SeriesCollection.AddRange(lines); // Add all lines to chart
            }

            App.GlobalConsole.WriteOutput("Spectra Logs Plotted...\n", Colors.Gold);
        }
        
        private void DeterminePlottableLogs()
        {
            // TODO: implement a binary search to find all logs within plottable date range
            PlottableLogs.Clear();
            foreach (SpectraLog log in Logs)
            {
                if (log.DateTimeCreated.Ticks >= _parentVM.MinPlotDate)
                {
                    if (log.DateTimeCreated.Ticks <= _parentVM.MaxPlotDate)
                        PlottableLogs.Add(log);
                    else
                        break; // This List is sorted, so if current log is greater than MaxPlotDate then search is complete
                }
            }
        }

        void RefreshChartData()
        {
            switch (SelectedDisplayMode)
            {
                case "Over Time":

                    UsingTimeAxis = true;

                    TitleX = "Time";
                    TitleY = "PPM";

                    LegendLoc = LegendLocation.None;
                    Tooltip = new TooltipOverTime();
                    ((TooltipOverTime)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

                    ZoomingMode = ZoomingOptions.X;
                    PanningMode = PanningOptions.X;

                    SeriesCollection.Configuration = Mappers.Xy<Point>()
                        .X(value => new DateTime((long)value.X).Ticks)
                        .Y(value => value.Y);

                    PlotLogFeature(false);

                    break;

                case "Stacked":
                    //UsingTimeAxis = false;

                    //TitleX = "Wavelength";
                    //TitleY = "Intensity";

                    //Tooltip = null;

                    //ZoomingMode = ZoomingOptions.Xy;
                    //PanningMode = PanningOptions.Xy;

                    //StepX = Auto;
                    //UnitsX = Auto;
                    //Formatter = null;

                    //SeriesCollection.Configuration = Mappers.Xy<Point>()
                    //    .X(value => value.X)
                    //    .Y(value => value.Y);

                    ////OnPlotRangeChanged();
                    //ResetZoom();
                    break;

                default:
                    break;
            }

            ResetZoom();
        }

        public override void ResetZoom()
        {
            MinX = Auto;
            MaxX = Auto;

            MinY = 0;
            MaxY = Auto;


            //switch (SelectedDisplayMode)
            //{
            //    case "Over Time":
            //        MinX      = Auto;
            //        MaxX      = Auto;
            //        MinRangeX = TimeSpan.FromMinutes(15).Ticks;
            //        MaxRangeX = Auto;
            //        MinY      = 0;
            //        MaxY      = Auto;
            //        break;

            //    case "Stacked":
            //        MinX      = 370;
            //        MaxX      = 1050;
            //        MaxRangeX = Auto;
            //        MinY      = 0;
            //        MaxY      = Auto;
            //        break;
            //}
        }

        public override void ShowFlyout()
        {
            SpectraFlyoutVisible = !SpectraFlyoutVisible;
        }
    }
}
