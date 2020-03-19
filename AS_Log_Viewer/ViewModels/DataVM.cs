using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LogViewer.Models;
using LogViewer.Views;
using System.Collections.Generic;
using System;
using LiveCharts.Geared;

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

        public string[] SampleRateStrings { get => Enum.GetNames(typeof(SampleRateEnum)); }
        public string SelectedSampleRate { get; set; }

        #endregion

        #region Private Fields

        bool _dataFlyoutVisible = false;

        private enum SampleRateEnum
        {
            Full = 1,
            High = 5,
            Medium = 10,
            Low = 20
        }

        #endregion

        public DataVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();
            SeriesCollection = new SeriesCollection();

            SelectedSampleRate = Enum.GetName(typeof(SampleRateEnum), SampleRateEnum.Medium);

            Tooltip = new TimeSeriesTooltip();
            ((TimeSeriesTooltip)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;

            TitleX = "Time";
            TitleY = "PPM";

            LegendLoc = LegendLocation.None;
            ZoomType = ZoomingOptions.X;
            PanType = PanningOptions.X;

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

        private void CreateSeriesData()
        {
            // TOD: Need to pass enum to know what data to plot for X and for Y
            int rate = (int)Enum.Parse(typeof(SampleRateEnum), SelectedSampleRate);

            // TODO: implement a binary search to find all logs within plottable date range
            var plottableLogs = new List<BaseLog>();
            
            foreach (DataLog log in Logs)
            {
                if (log.DateTimeCreated.Ticks >= _parentVM.MinPlotDate)
                {
                    if (log.DateTimeCreated.Ticks <= _parentVM.MaxPlotDate) 
                        plottableLogs.Add(log);
                    else
                        break; // This List is sorted, so if current log is greater than MaxPlotDate then search is complete
                }
            }

            // Arrays, for loop and AddRange used here for best performance
            int numLogs = plottableLogs.Count;
            if(numLogs > 0)
            {
                GLineSeries[] lines = new GLineSeries[numLogs];
                PointCollection collection;

                // For every log
                for (int i = 0; i < numLogs; i++)
                {
                    var log = plottableLogs[i] as DataLog;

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
                        Fill = Brushes.Transparent,
                        PointGeometry = null,
                        DataLabels = false
                    };
                }

                SeriesCollection.AddRange(lines); // Add all lines to chart
            }

        }

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            SeriesCollection.Clear();

            CreateSeriesData();

            App.GlobalConsole.WriteOutput("Data Logs Plotted...\n", Colors.Gold);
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
