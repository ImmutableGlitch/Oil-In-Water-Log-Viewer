using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using LogViewer.Models;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using LiveCharts.Geared;
using System;
using LogViewer.Views.Controls;

namespace LogViewer.ViewModels
{
    class MicroVM : BaseChartVM
    {
        #region Public Properties

        public bool MicroFlyoutVisible
        {
            get { return _microFlyoutVisible; }
            set
            {
                _microFlyoutVisible = value;
                RaisePropertyChanged("MicroFlyoutVisible");
            }
        }

        public string OptionsButton { get { return "Microscopy Log Options"; } }

        #endregion

        #region Private Fields

        bool _microFlyoutVisible = false;

        #endregion

        public MicroVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();

            LogFeatures = new ObservableCollection<LogFeature>
            {
                new LogFeature("PPM", true),
                new LogFeature("Flu", false),
                new LogFeature("Temperature ºC", false),
                new LogFeature("Gas", false),
                new LogFeature("Oil", false),
            };

            _displayModes.Add("Pie Chart");
            SelectedDisplayMode = DisplayModes[0]; // Over Time
        }

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            DeterminePlottableLogs();
            RefreshChartData();
        }

        private void PlotLogFeature(string featureName)
        {
            CustomStrokeColour(true); // Give all lines the same colour

            // Arrays, for loop and AddRange used here for best performance
            int numLogs = PlottableLogs.Count;
            //if (numLogs > 0)
            //{
            //    GLineSeries[] lines = new GLineSeries[numLogs];
            //    PointCollection collection;
            //    int axisToUse = 0;

            //    // For every log
            //    for (int i = 0; i < numLogs; i++)
            //    {
            //        var log = PlottableLogs[i] as DataLog;
            //        collection = new PointCollection(log.NumberOfDataPoints);

            //        List<dynamic> featureX = log.Time;
            //        List<dynamic> featureY = new List<dynamic>();

            //        switch (featureName)
            //        {
            //            case "PPM":
            //                featureY = log.PPM;
            //                axisToUse = 0;
            //                break;
            //            case "Flu":
            //                featureY = log.Flu;
            //                axisToUse = 1;
            //                break;
            //            case "Temperature ºC":
            //                featureY = log.Temperature;
            //                axisToUse = 0;
            //                break;
            //            case "State":
            //                featureY = log.State;
            //                axisToUse = 0;
            //                break;
            //            case "Comment":
            //                featureY = log.Comment;
            //                axisToUse = 0;
            //                break;
            //            default:
            //                break;
            //        }

            //        SolidColorBrush fillColour;

            //        if (SelectedDisplayMode == DisplayModes[0]) // Over Time
            //        {
            //            fillColour = CustomStrokeColour(false).CloneCurrentValue();
            //            fillColour.Opacity = 0.1;

            //            // Create an X,Y collection from data in current log
            //            for (int j = 0; j < log.NumberOfDataPoints; j += _selectedSampleRate)
            //            {
            //                collection.Add(new Point((double)featureX[j], (double)featureY[j]));
            //            }
            //        }
            //        else // Stacked
            //        {
            //            fillColour = Brushes.Transparent;

            //            // Change line colour every two Datalogs(24 hours)
            //            if (i % 2 == 0) CustomStrokeColour(true);

            //            // Create an X,Y collection from data in current log
            //            for (int j = 0; j < log.NumberOfDataPoints; j += _selectedSampleRate)
            //            {
            //                var originalTime = new TimeSpan(featureX[j]);

            //                var stackedTime = new DateTime(2020, 1, 1,
            //                    originalTime.Hours, originalTime.Minutes, originalTime.Seconds);

            //                collection.Add(new Point(stackedTime.Ticks, (double)featureY[j]));
            //            }
            //        }

            //        // Create line series using the X,Y collection
            //        lines[i] = new GLineSeries
            //        {
            //            Title = log.DateTimeCreated.ToString() + " " + featureName,
            //            Values = collection.AsGearedValues(),
            //            StrokeThickness = 1,
            //            Stroke = CustomStrokeColour(false),
            //            Fill = fillColour,
            //            PointGeometry = null,
            //            DataLabels = false,
            //            ScalesYAt = axisToUse
            //        };
            //    }

            //    SeriesCollection.AddRange(lines); // Add all lines to chart
                //App.GlobalConsole.WriteOutput(numLogs + " Microscopy Logs Plotted...\n", Colors.Gold);
            //}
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

                    MinRangeX = TimeSpan.FromMinutes(5).Ticks; // Max zoom to show 5 minute range
                    MaxRangeX = Auto;
                    MinRangeY = Auto;
                    MaxRangeY = Auto;

                    // Plot each selected feature
                    foreach (var feature in LogFeatures)
                    {
                        if (feature.FeatureEnabled && feature.FeatureSelected) PlotLogFeature(feature.FeatureName);
                    }

                    break;

                case "Stacked":

                    UsingTimeAxis = true;

                    TitleX = "24 hours Stacked";
                    TitleY = "";

                    Tooltip = new TooltipStacked();
                    ((TooltipStacked)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

                    MinRangeX = TimeSpan.FromHours(1).Ticks; // Max zoom to show 1 hour range
                    MaxRangeX = Auto;
                    MinRangeY = Auto;
                    MaxRangeY = Auto;

                    // Plot each selected feature
                    foreach (var feature in LogFeatures)
                    {
                        if (feature.FeatureEnabled && feature.FeatureSelected) PlotLogFeature(feature.FeatureName);
                    }

                    break;

                case "Pie Chart":
                    break;
            }

            ResetZoom();
        }

        public override void ResetZoom()
        {
            //if (UsingTimeAxis) SetMonthView(); // Setting large range before zoom reset will improve performance

            MinX = Auto;
            MaxX = Auto;

            MinY = 0;
            MaxY = Auto;
        }

        public override void ShowFlyout()
        {
            MicroFlyoutVisible = !MicroFlyoutVisible;
        }

        public override void ValidateFeatures()
        {
            // TODO: Add full microscopy features

            //LogFeatures = new ObservableCollection<LogFeature>
            //{
            //    new LogFeature("PPM", true),
            //    new LogFeature("Flu", false),
            //    new LogFeature("Temperature ºC", false),
            //    new LogFeature("Gas", false),
            //    new LogFeature("Oil", false),
            //};

            switch (SelectedDisplayMode)
            {
                case "Over Time":
                    LogFeatures[0].FeatureEnabled = false;
                    LogFeatures[1].FeatureEnabled = false;
                    LogFeatures[2].FeatureEnabled = false;
                    LogFeatures[3].FeatureEnabled = false;
                    LogFeatures[4].FeatureEnabled = false;
                    break;

                case "Stacked":
                    break;
                
                case "Pie Chart":
                    break;
            }
        }
    }
}
