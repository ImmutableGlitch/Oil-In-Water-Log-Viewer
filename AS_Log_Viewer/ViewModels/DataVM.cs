using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LogViewer.Models;
using LogViewer.Views;
using System.Collections.Generic;
using System;
using LiveCharts.Geared;
using LogViewer.Helper;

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
                UpdateSeriesData();
            }
        }

        #endregion

        #region Private Fields

        List<DataLog> PlottableLogs = new List<DataLog>();

        private bool _dataFlyoutVisible = false;

        private int _selectedSampleRate;

        //private enum DisplayModeEnum
        //{
        //    PPM,

        //} 

        // Have enum of each combination?

        #endregion

        public DataVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            _selectedSampleRate = 10;
            Logs = new List<BaseLog>();
            SeriesCollection = new SeriesCollection();

            LegendLoc = LegendLocation.None;
            Tooltip = new TimeSeriesTooltip();
            ((TimeSeriesTooltip)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

            TitleX = "Time";
            TitleY = "PPM";
            
            ZoomingMode = ZoomingOptions.X;
            PanningMode = PanningOptions.X;

            SeriesCollection.Configuration = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

            MinRangeX = TimeSpan.FromHours(1).Ticks; // Max zoom to show 1 hour range
            MaxRangeX = Auto;
            MinRangeY = Auto;
            MaxRangeY = Auto;

            UsingTimeAxis = true;
            ResetZoom();
        }

        /// <summary>
        /// Plot series data obtained from logs on to the chart
        /// </summary>
        private void PlotSeriesData()
        {
            // TOD: Need to pass enum to know what data to plot for X and for Y
            int rate = _selectedSampleRate;

            // TODO: implement a binary search to find all logs within plottable date range
            PlottableLogs.Clear();
            foreach (DataLog log in Logs)
            {
                if (log.DateTimeCreated.Ticks >= _parentVM.MinPlotDate)
                {
                    if (log.DateTimeCreated.Ticks <= _parentVM.MaxPlotDate)
                        PlottableLogs.Add(log);
                    else
                        break; // This List is sorted, so if current log is greater than MaxPlotDate then search is complete
                }
            }

            ChangeStrokeColour(true); // Change stroke colour

            // Arrays, for loop and AddRange used here for best performance
            int numLogs = PlottableLogs.Count;
            if(numLogs > 0)
            {
                GLineSeries[] lines = new GLineSeries[numLogs];
                PointCollection collection;

                // For every log
                for (int i = 0; i < numLogs; i++)
                {
                    var log = PlottableLogs[i] as DataLog;

                    int numPoints = log.Time.Count;
                    collection = new PointCollection(numPoints);

                    // Create an X,Y collection from data in current log
                    for (int j = 0; j < numPoints; j += rate)
                    {
                        collection.Add(new Point((double)log.Time[j], (double)log.PPM[j]));
                    }

                    // Create line using the X,Y data collection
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

                SeriesCollection.AddRange(lines); // Add all lines to chart
            }

            App.GlobalConsole.WriteOutput("Data Logs Plotted...\n", Colors.Gold);
        }

        /// <summary>
        /// Update the existing series data within the chart with new values
        /// </summary>
        private void UpdateSeriesData()
        {
            // TOD: Need to pass enum to know what data to plot for X and for Y
            int rate = _selectedSampleRate;

            int numLogs = PlottableLogs.Count;
            if (numLogs > 0)
            {
                PointCollection collection;

                // For every log
                for (int i = 0; i < numLogs; i++)
                {
                    var log = PlottableLogs[i] as DataLog;

                    int numPoints = log.Time.Count;
                    collection = new PointCollection(numPoints);

                    // Create an X,Y collection from data in current log
                    for (int j = 0; j < numPoints; j += rate)
                    {
                        collection.Add(new Point((double)log.Time[j], (double)log.PPM[j]));
                    }

                    // Update existing values
                    SeriesCollection[i].Values = collection.AsGearedValues();
                }
            }

            App.GlobalConsole.WriteOutput("Updated Chart for Data Logs...\n", Colors.Gold);
        }

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            SeriesCollection.Clear();
            PlotSeriesData();
            ResetZoom();
        }

        public override void ResetZoom()
        {
            if (UsingTimeAxis) SetMonthView(); // Setting large range before zoom reset will improve performance

            // Below is used for 24hr stacked view with dates hard coded to 1st Jan 
            //MinX = double.Parse("6.30822816E+17", CultureInfo.InvariantCulture);
            //MaxX = double.Parse("6.3082367431E+17", CultureInfo.InvariantCulture);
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
