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
using LogViewer.Views;
using LogViewer.Views.Controls;

namespace LogViewer.ViewModels
{
    class UltraVM : BaseChartVM
    {
        #region Public Properties
        public bool UltraFlyoutVisible
        {
            get { return _ultraFlyoutVisible; }
            set
            {
                _ultraFlyoutVisible = value;
                RaisePropertyChanged("UltraFlyoutVisible");
            }
        }

        public string OptionsButton { get { return "Ultrasonic Log Options"; } }

        #endregion

        #region Private Fields
        
        private bool _ultraFlyoutVisible = false;

        private LiveCharts.Wpf.Axis additionalAxis;

        private bool AxisAdded = false;

        #endregion

        public UltraVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();

            LogFeatures = new ObservableCollection<LogFeature>
            {
                new LogFeature("Power", true),
                new LogFeature("Temperature ºC", false),
                new LogFeature("Frequency Setting", true)
            };

            CreateAdditionalAxis();

            SelectedDisplayMode = DisplayModes[0]; // Over Time
        }

        /// <summary>
        /// Additional Y Axis used to plot and scale Frequency Setting values
        /// </summary>
        private void CreateAdditionalAxis()
        {
            additionalAxis = new LiveCharts.Wpf.Axis
            {
                Title = "Frequency Setting",
                Foreground = new SolidColorBrush(Color.FromRgb(86, 91, 114)),
                IsMerged = true,
                MinValue = 0
            };

            additionalAxis.Separator.Stroke = new SolidColorBrush(Color.FromRgb(86, 91, 114));
            additionalAxis.Separator.StrokeThickness = 1;
            additionalAxis.Separator.StrokeDashArray = new DoubleCollection { 2 };
            additionalAxis.Separator.IsEnabled = false;
        }

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            if (!AxisAdded)
            {
                ChartReference.AxisY.Add(additionalAxis);
                AxisAdded = true;
            }

            DeterminePlottableLogs();
            RefreshChartData();
        }

        private void PlotLogFeature(string featureName)
        {
            CustomStrokeColour(true); // Give all lines the same colour

            // Arrays, for loop and AddRange used here for best performance
            int numLogs = PlottableLogs.Count;
            if (numLogs > 0)
            {
                PointCollection collection = new PointCollection();

                if (SelectedDisplayMode == DisplayModes[0]) // Over Time
                {
                    int featureY = 0;
                    string title = "";
                    int axisToUse = 0;

                    var fillColour = CustomStrokeColour(false).CloneCurrentValue();
                    fillColour.Opacity = 0.1;

                    // For every log
                    for (int i = 0; i < numLogs; i++)
                    {
                        var log = PlottableLogs[i] as UltraLog;

                        switch (featureName)
                        {
                            case "Temperature ºC":
                                featureY = log.Temperature;
                                title = "Temperature Over Time";
                                break;
                            case "Frequency Setting":
                                featureY = log.Frequency;
                                title = "Frequency Setting Over Time";
                                axisToUse = 1;
                                break;
                        }

                        collection.Add(new Point(log.DateTimeCreated.Ticks, featureY));
                    }

                    GLineSeries line = new GLineSeries
                    {
                        Title = title,
                        Values = collection.AsGearedValues(),
                        StrokeThickness = 1,
                        LineSmoothness = 0,
                        Stroke = CustomStrokeColour(false),
                        Fill = fillColour,
                        PointGeometry = null,
                        DataLabels = false,
                        ScalesYAt = axisToUse
                    };

                    SeriesCollection.Add(line);
                }
                else // Stacked
                {
                    GLineSeries[] lines = new GLineSeries[numLogs];

                    // For every log
                    for (int i = 0; i < numLogs; i++)
                    {
                        var log = PlottableLogs[i] as UltraLog;
                        collection = log.Series_Frequency_Power;

                        // Create line series using the X,Y collection
                        lines[i] = new GLineSeries
                        {
                            Title = log.DateTimeCreated.ToString() + " Power",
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

                App.GlobalConsole.WriteOutput(numLogs + " Ultrasonic Logs Plotted...\n", Colors.Gold);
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
                    break;

                case "Stacked":

                    UsingTimeAxis = false;

                    TitleX = "Frequency (Hz)";
                    TitleY = "Power";

                    Tooltip = new TooltipStacked();
                    ((TooltipStacked)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

                    StepX     = Auto;
                    UnitsX    = Auto;
                    Formatter = null;
                    break;
            }

            // Plot each selected feature
            foreach (var feature in LogFeatures)
            {
                if (feature.FeatureEnabled && feature.FeatureSelected) PlotLogFeature(feature.FeatureName);
            }

            ResetZoom();
        }

        public override void ResetZoom()
        {
            MinX = Auto;
            MaxX = Auto;

            if (UsingTimeAxis) MaxRangeX = _parentVM.MaxPlotDate - _parentVM.MinPlotDate;

            MinY = 0;
            MaxY = Auto;
        }

        public override void ShowFlyout()
        {
            UltraFlyoutVisible = !UltraFlyoutVisible;
        }

        /// <summary>
        /// This will enable/disable certain features after changing Display Mode.
        /// </summary>
        public override void ValidateFeatures()
        {
            //    new LogFeature("Power"
            //    new LogFeature("Temperature ºC"
            //    new LogFeature("Frequency Setting"

            switch (SelectedDisplayMode)
            {
                case "Over Time":
                    LogFeatures[0].FeatureEnabled = false;
                    LogFeatures[1].FeatureEnabled = true;
                    LogFeatures[2].FeatureEnabled = true;
                    break;

                case "Stacked":
                    LogFeatures[0].FeatureEnabled = true;
                    LogFeatures[1].FeatureEnabled = false;
                    LogFeatures[2].FeatureEnabled = false;
                    break;
            }
        }
    }
}
