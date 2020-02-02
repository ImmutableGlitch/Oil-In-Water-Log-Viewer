using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using LogViewer.Models;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using LiveCharts.Defaults;
using System;

namespace LogViewer.ViewModels
{
    class DataVM : BaseChartVM
    {
        #region Public Properties

        public ObservableCollection<DataLog> DataLogs
        {
            get { return _dataLogs; }
            private set
            {
                _dataLogs = value;
                RaisePropertyChanged("DataLogs");
            }
        }

        public string[] SampleRates { get; set; }

        public string SelectedSampleRate
        {
            get { return _selectedSampleRate; }
            set { _selectedSampleRate = value; }
        }

        #endregion

        #region Private Fields

        ObservableCollection<DataLog> _dataLogs;
        string _selectedSampleRate;
        LineSeries _lineSeries;

        #endregion

        public DataVM(MainWindowVM parent)
        {
            _parent = parent; // Provide access to parent ViewModel
            DataLogs = new ObservableCollection<DataLog>();
            SeriesCollection = new SeriesCollection();

            ResetZoom();

            TitleX = "Time";
            TitleY = "PPM";

            Tooltip = new DefaultTooltip();
            LegendLoc = LegendLocation.Top;

            ZoomType = ZoomingOptions.X;
            PanType = PanningOptions.X;

            UsingTimeAxis = true;
            SetDayView();

            SeriesCollection.Configuration = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

            SampleRates = new string[] { "1s", "30s", "60s" };
            _selectedSampleRate = SampleRates[2];
        }

        private void CreateSeriesData(string seriesTitle, List<dynamic> X, List<dynamic> Y)
        {
            PointCollection points = new PointCollection();

            for (int i = 0; i < X.Count; i+=60)
            {
                points.Add(new Point((double)X[i], (double)Y[i]));
            }

            _lineSeries = new LineSeries
            {
                Title = seriesTitle,
                Values = points.AsChartValues(),
                StrokeThickness = 1,
                Fill = Brushes.Transparent,
                PointGeometrySize = 0,
                DataLabels = false
            };

        }

        public override void PlotData()
        {
            SeriesCollection.Clear();

            if (DataLogs.Count > 0) {
                foreach (var item in DataLogs)
                {
                    // TODO: Test calling method with mixed types
                    CreateSeriesData(item.DateTimeCreated.ToString(), item.Time, item.PPM);
                    SeriesCollection.Add(_lineSeries);
                }
            }

            Console.WriteLine("Data Log - Series Plotted!");
            ResetZoom();
        }

        public override void ResetZoom()
        {
            MinX = Auto;
            MaxX = Auto;
            MinY = 0;
            MaxY = Auto;

            MinRangeX = Auto;
            MaxRangeX = TimeSpan.FromDays(7).Ticks;
            MinRangeY = Auto;
            MaxRangeY = Auto;
        }

        public override void ShowFilters()
        {
            _parent.DataFlyoutVisible = !_parent.DataFlyoutVisible;
        }
    }
}