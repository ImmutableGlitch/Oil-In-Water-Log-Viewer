using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LogViewer.Models;
using LogViewer.Views;
using System.Collections.Generic;
using System;
using LiveCharts.Geared;
using System.Collections.ObjectModel;
using LogViewer.Views.Controls;

namespace LogViewer.ViewModels
{
    class DataVM : BaseChartVM
    {
        #region Public Properties

        public bool DataFlyoutVisible
        {
            get { return _dataFlyoutVisible; }
            set
            {
                _dataFlyoutVisible = value;
                RaisePropertyChanged("DataFlyoutVisible");
            }
        }

        public string OptionsButton { get { return "Data Log Options"; } } // TODO: have this as flyout datatrigger instead

        #endregion

        #region Private Fields

        private bool _dataFlyoutVisible = false;

        private LiveCharts.Wpf.Axis additionalAxis;

        private bool AxisAdded = false;

        #endregion

        public DataVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();

            LogFeatures = new ObservableCollection<LogFeature>
            {
                new LogFeature("PPM", true),
                new LogFeature("Flu", false),
                new LogFeature("Temperature ºC", false),
                new LogFeature("State", false),
                new LogFeature("Comment", false)
            };

            CreateAdditionalAxis();

            _displayModes.Add("Config");
            SelectedDisplayMode = DisplayModes[0]; // Over Time
        }

        /// <summary>
        /// Additional Y Axis used to plot and scale flu values as they are very large compared to other features
        /// </summary>
        private void CreateAdditionalAxis()
        {
            additionalAxis = new LiveCharts.Wpf.Axis
            {
                Title = "Flu",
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

        /// <summary>
        /// Plot series data obtained from logs on to the chart
        /// </summary>
        /// <param name="featureName"></param>
        private void PlotLogFeature(string featureName)
        {
            CustomStrokeColour(true); // Give all lines the same colour

            // Arrays, for loop and AddRange used here for best performance
            int numLogs = PlottableLogs.Count;
            if (numLogs > 0)
            {
                GLineSeries[] lines = new GLineSeries[numLogs];
                PointCollection collection;
                int axisToUse = 0;

                // For every log
                for (int i = 0; i < numLogs; i++)
                {
                    var log = PlottableLogs[i] as DataLog;
                    collection = new PointCollection(log.NumberOfDataPoints);

                    List<dynamic> featureX = log.Time;
                    List<dynamic> featureY = new List<dynamic>();

                    switch (featureName)
                    {
                        case "PPM":
                            featureY = log.PPM;
                            axisToUse = 0;
                            break;
                        case "Flu":
                            featureY = log.Flu;
                            axisToUse = 1;
                            break;
                        case "Temperature ºC":
                            featureY = log.Temperature;
                            axisToUse = 0;
                            break;
                        case "State":
                            featureY = log.State;
                            axisToUse = 0;
                            break;
                        case "Comment":
                            featureY = log.Comment;
                            axisToUse = 0; 
                            break;
                        default:
                            break;
                    }

                    SolidColorBrush fillColour;

                    if (SelectedDisplayMode == DisplayModes[0]) // Over Time
                    {
                        fillColour = CustomStrokeColour(false).CloneCurrentValue();
                        fillColour.Opacity = 0.1;

                        // Create an X,Y collection from data in current log
                        for (int j = 0; j < log.NumberOfDataPoints; j += _selectedSampleRate)
                        {
                            collection.Add(new Point((double)featureX[j], (double)featureY[j]));
                        }
                    }
                    else // Stacked
                    {
                        fillColour = Brushes.Transparent;

                        // Change line colour every two Datalogs(24 hours)
                        if (i % 2 == 0) CustomStrokeColour(true);

                        // Create an X,Y collection from data in current log
                        for (int j = 0; j < log.NumberOfDataPoints; j += _selectedSampleRate)
                        {
                            var originalTime = new TimeSpan(featureX[j]);

                            var stackedTime = new DateTime(2020, 1, 1,
                                originalTime.Hours, originalTime.Minutes, originalTime.Seconds);

                            collection.Add(new Point(stackedTime.Ticks, (double)featureY[j]));
                        }
                    }

                    // Create line series using the X,Y collection
                    lines[i] = new GLineSeries
                    {
                        Title = log.DateTimeCreated.ToString() + " " + featureName,
                        Values = collection.AsGearedValues(),
                        StrokeThickness = 1,
                        Stroke = CustomStrokeColour(false),
                        Fill = fillColour,
                        PointGeometry = null,
                        DataLabels = false,
                        ScalesYAt = axisToUse
                    };
                }

                SeriesCollection.AddRange(lines); // Add all lines to chart
                App.GlobalConsole.WriteOutput(numLogs + " Data Logs Plotted...\n", Colors.Gold);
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
            }

            ResetZoom(); // TODO: is this resetZoom needed?
        }

        public override void ResetZoom()
        {
            // Always using Time axis
            SetMonthView(); // TODO: Check if this is needed

            MinX = Auto;
            MaxX = Auto;

            MinY = 0;
            MaxY = Auto;

            if (AxisAdded)
            {
                ChartReference.AxisY[1].MinValue = 0;
                ChartReference.AxisY[1].MaxValue = Auto;
            }

        }

        public override void ShowFlyout()
        {
            DataFlyoutVisible = !DataFlyoutVisible;
        }

        /// <summary>
        /// This will enable/disable certain features after changing Display Mode.
        /// </summary>
        public override void ValidateFeatures()
        {
            //LogFeatures = new ObservableCollection<LogFeature>
            //{
            //    new LogFeature("PPM", true),
            //    new LogFeature("Flu", false),
            //    new LogFeature("Temperature ºC", false),
            //    new LogFeature("State", false),
            //    new LogFeature("Comment", false)
            //};

            switch (SelectedDisplayMode)
            {
                case "Over Time":
                    // Enable only first 3 features for this mode.
                    LogFeatures[0].FeatureEnabled = true;
                    LogFeatures[1].FeatureEnabled = true;
                    LogFeatures[2].FeatureEnabled = true;
                    LogFeatures[3].FeatureEnabled = false;
                    LogFeatures[4].FeatureEnabled = false;
                    break;

                case "Stacked":
                    // Enable only first 3 features for this mode.
                    LogFeatures[0].FeatureEnabled = true;
                    LogFeatures[1].FeatureEnabled = true;
                    LogFeatures[2].FeatureEnabled = true;
                    LogFeatures[3].FeatureEnabled = false;
                    LogFeatures[4].FeatureEnabled = false;
                    break;

                case "Config":
                    // Disable all features for this mode.
                    LogFeatures[0].FeatureEnabled = false;
                    LogFeatures[1].FeatureEnabled = false;
                    LogFeatures[2].FeatureEnabled = false;
                    LogFeatures[3].FeatureEnabled = false;
                    LogFeatures[4].FeatureEnabled = false;
                    break;
            }
        }
    }
}
