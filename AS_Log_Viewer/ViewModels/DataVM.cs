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

        public string OptionsButton { get { return "Data Log Options"; } }

        public int SelectedSampleRate
        {
            get { return _selectedSampleRate; }
            set
            {    _selectedSampleRate = value;
                RaisePropertyChanged("SelectedSampleRate");
                RefreshChartData();
            }
        }

        public string[] DisplayModes { get { return new string[] { "Over Time", "Stacked" }; } }

        public string SelectedDisplayMode
        {
            get { return _selectedDisplayMode; }
            set 
            {
                _selectedDisplayMode = value;
                RaisePropertyChanged("SelectedDisplayMode");
                RefreshChartData();
            }
        }

        public ObservableCollection<LogFeature> LogFeatures { get; set; }

        #endregion

        #region Private Fields

        private List<DataLog> PlottableLogs = new List<DataLog>();

        private bool _dataFlyoutVisible = false;

        private int _selectedSampleRate = 10;

        private string _selectedDisplayMode;

        #endregion

        public DataVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();

            LogFeatures = new ObservableCollection<LogFeature>
            {
                new LogFeature("PPM", true),
                new LogFeature("Temperature", true)
            };

            SeriesCollection = new SeriesCollection
            {
                Configuration = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y)
            };

            ZoomingMode = ZoomingOptions.X;
            PanningMode = PanningOptions.X;

            SelectedDisplayMode = DisplayModes[0]; // Over Time
        }

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            DeterminePlottableLogs();
            RefreshChartData();
        }

        /// <summary>
        /// Plot series data obtained from logs on to the chart
        /// </summary>
        /// <param name="featureNameX"></param>
        /// <param name="featureNameY"></param>
        private void PlotLogFeature(string featureNameX, string featureNameY)
        {
            ChangeStrokeColour(true); // Give all lines the same colour

            // Arrays, for loop and AddRange used here for best performance
            int numLogs = PlottableLogs.Count;
            if (numLogs > 0)
            {
                GLineSeries[] lines = new GLineSeries[numLogs];
                PointCollection collection;

                // For every log
                for (int i = 0; i < numLogs; i++)
                {
                    var log = PlottableLogs[i] as DataLog;
                    collection = new PointCollection(log.NumberOfDataPoints);

                    List<dynamic> featureX = new List<dynamic>();
                    List<dynamic> featureY = new List<dynamic>();

                    switch (featureNameX)
                    {
                        case "Time":
                            featureX = log.Time;
                            break;
                        case "Time Stacked":
                            featureX = log.Time;
                            if (i % 2 == 0) ChangeStrokeColour(true); // Change line colour every two Datalogs(24 hours)
                            break;
                        default:
                            break;
                    }

                    switch (featureNameY)
                    {
                        case "PPM":
                            featureY = log.PPM;
                            break;
                        case "Temperature":
                            featureY = log.Temperature;
                            break;
                        default:
                            break;
                    }

                    if (SelectedDisplayMode == DisplayModes[0]) // Over Time
                    {
                        // Create an X,Y collection from data in current log
                        for (int j = 0; j < log.NumberOfDataPoints; j += _selectedSampleRate)
                        {
                            collection.Add(new Point((double)featureX[j], (double)featureY[j]));
                        }
                    }
                    else // Stacked
                    {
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
                        Title = log.DateTimeCreated.ToString() + " " + featureNameY,
                        Values = collection.AsGearedValues(),
                        StrokeThickness = 1,
                        Stroke = ChangeStrokeColour(false),
                        Fill = Brushes.Transparent,
                        PointGeometry = null,
                        DataLabels = false
                    };
                }

                SeriesCollection.AddRange(lines); // Add all lines to chart
            }

            App.GlobalConsole.WriteOutput("Data Logs Plotted...\n", Colors.Gold);
        }

        private void DeterminePlottableLogs()
        {
            // TODO: implement a binary search to find all logs within plottable date range
            PlottableLogs.Clear();
            foreach (DataLog log in Logs)
            {
                if (log.DateTimeCreated.Ticks >= _parentVM.MinPlotDate)
                {
                    if (log.DateTimeCreated.Ticks <= _parentVM.MaxPlotDate)
                        PlottableLogs.Add(log);
                    else // This List is sorted, so if current log is greater than MaxPlotDate then search is complete
                        break; 
                }
            }
        }

        private void RefreshChartData()
        {
            SeriesCollection.Clear();

            switch (SelectedDisplayMode)
            {
                case "Over Time":

                    UsingTimeAxis = true;

                    TitleX = "Time";
                    TitleY = "PPM";

                    LegendLoc = LegendLocation.None;
                    Tooltip = new TooltipOverTime();
                    ((TooltipOverTime)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

                    MinRangeX = TimeSpan.FromHours(1).Ticks; // Max zoom to show 1 hour range
                    MaxRangeX = Auto;
                    MinRangeY = Auto;
                    MaxRangeY = Auto;

                    // Plot each selected feature
                    foreach (var feature in LogFeatures)
                    {
                        if (feature.IsEnabled) PlotLogFeature("Time", feature.FeatureName);
                    }

                    break;

                case "Stacked":

                    UsingTimeAxis = true;

                    TitleX = "Time Stacked";
                    TitleY = "PPM"; // TODO: link this to axis name

                    LegendLoc = LegendLocation.None;
                    Tooltip = new TooltipStacked();
                    ((TooltipStacked)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

                                // TODO: disable pan and zoom for stacked data

                    MinRangeX = TimeSpan.FromHours(1).Ticks; // Max zoom to show 1 hour range
                    MaxRangeX = Auto;
                    MinRangeY = Auto;
                    MaxRangeY = Auto;

                    // Plot each selected feature
                    foreach (var feature in LogFeatures)
                    {
                        if (feature.IsEnabled) PlotLogFeature("Time Stacked", feature.FeatureName);
                    }

                    break;
            }

            ResetZoom();
        }

        public void FeatureSelected()
        {
            RefreshChartData();
        }

        public override void ResetZoom()
        {
            SetMonthView();

            MinX = Auto;
            MaxX = Auto;

            MinY = 0;
            MaxY = Auto;
        }

        public override void ShowFlyout()
        {
            DataFlyoutVisible = !DataFlyoutVisible;
        }
    }
}
