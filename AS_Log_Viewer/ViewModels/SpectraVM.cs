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
using LogViewer.Views.Controls;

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

        #endregion

        #region Private Fields

        private bool _spectraFlyoutVisible = false;

        #endregion

        public SpectraVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();

            LogFeatures = new ObservableCollection<LogFeature>
            {
                new LogFeature("PPM", true),
                new LogFeature("Flu", true)
            };

            SelectedDisplayMode = DisplayModes[0]; // Over Time
        }

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            DeterminePlottableLogs();
            RefreshChartData();
        }

        private void PlotLogFeature()
        {
            CustomStrokeColour(true);

            // Arrays, for loop and AddRange used here for best performance
            int numLogs = PlottableLogs.Count;
            if (numLogs > 0)
            {
                
                PointCollection collection = new PointCollection();

                if (SelectedDisplayMode == DisplayModes[0]) // Over Time
                {
                    // For every log
                    for (int i = 0; i < numLogs; i++)
                    {
                        var log = PlottableLogs[i] as SpectraLog;
                        collection.Add(new Point(log.DateTimeCreated.Ticks, log.Concentration));
                    }

                    var fillColour = CustomStrokeColour(false).CloneCurrentValue();
                    fillColour.Opacity = 0.1;

                    GLineSeries line = new GLineSeries
                    {
                        Title = "PPM Over Time",
                        Values = collection.AsGearedValues(),
                        StrokeThickness = 1,
                        Stroke = CustomStrokeColour(false),
                        Fill = fillColour,
                        PointGeometry = null,
                        DataLabels = false
                    };


                    SeriesCollection.Add(line);
                }
                else // Stacked
                {
                    GLineSeries[] lines = new GLineSeries[numLogs];

                    // For every log
                    for (int i = 0; i < numLogs; i++)
                    {
                        var log = PlottableLogs[i] as SpectraLog;
                        collection = log.Series_Wavelength_Reading;

                        // Create line series using the X,Y collection
                        lines[i] = new GLineSeries
                        {
                            Title = log.DateTimeCreated.ToString() + " Flu",
                            Values = collection.AsGearedValues(),
                            StrokeThickness = 1,
                            Stroke = CustomStrokeColour(true),
                            Fill = Brushes.Transparent,
                            PointGeometry = null,
                            DataLabels = false
                        };
                    }

                    SeriesCollection.AddRange(lines);
                }

                App.GlobalConsole.WriteOutput(numLogs + " Spectra Logs Plotted...\n", Colors.Gold);
            }
        }

        public override void RefreshChartData()
        {
            SeriesCollection.Clear();

            switch (SelectedDisplayMode)
            {
                case "Over Time":

                    UsingTimeAxis = true;

                    TitleX = "Time";
                    TitleY = "";

                    Tooltip = new TooltipOverTime();
                    ((TooltipOverTime)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

                    //    case "Over Time":
                    //        MinX      = Auto;
                    //        MaxX      = Auto;
                    //        MinRangeX = TimeSpan.FromMinutes(15).Ticks;
                    //        MaxRangeX = Auto;
                    //        MinY      = 0;
                    //        MaxY      = Auto;
                    MinRangeX = TimeSpan.FromMinutes(1).Ticks; // Max zoom to show 1 minute range
                    MaxRangeX = Auto;
                    MinRangeY = Auto;
                    MaxRangeY = Auto;


                    // Plot each selected feature
                    foreach (var feature in LogFeatures)
                    {
                        if (feature.FeatureEnabled && feature.FeatureSelected) PlotLogFeature();
                    }

                    break;

                case "Stacked":
                    
                    UsingTimeAxis = false;

                    TitleX = "Wavelength";
                    TitleY = "Flu";

                    Tooltip = new TooltipStacked();
                    ((TooltipStacked)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

                    StepX     = Auto;
                    UnitsX    = Auto;
                    Formatter = null;

                    //    case "Stacked":
                    //        MinX      = 370;
                    //        MaxX      = 1050;
                    //        MaxRangeX = Auto;
                    //        MinY      = 0;
                    //        MaxY      = Auto;
                    MinRangeX = Auto;
                    MaxRangeX = Auto;
                    MinRangeY = Auto;
                    MaxRangeY = Auto;

                    // Plot each selected feature
                    foreach (var feature in LogFeatures)
                    {
                        if (feature.FeatureEnabled && feature.FeatureSelected) PlotLogFeature();
                    }

                    break;
            }

            ResetZoom();
        }

        public override void ResetZoom()
        {
            //if (UsingTimeAxis) SetMonthView();

            MinX = Auto;
            MaxX = Auto;

            MinY = 0;
            MaxY = Auto;
        }

        public override void ShowFlyout()
        {
            SpectraFlyoutVisible = !SpectraFlyoutVisible;
        }

        public override void ValidateFeatures()
        {
            //LogFeatures = new ObservableCollection<LogFeature>
            //{
            //    new LogFeature("PPM", true),
            //    new LogFeature("Flu", false)
            //};

            switch (SelectedDisplayMode)
            {
                case "Over Time":
                    // Enable only PPM for this mode.
                    LogFeatures[0].FeatureEnabled = true;
                    LogFeatures[1].FeatureEnabled = false;
                    break;

                case "Stacked":
                    // Enable only Flu for this mode.
                    LogFeatures[0].FeatureEnabled = false;
                    LogFeatures[1].FeatureEnabled = true;
                    break;
            }
        }
    }
}
