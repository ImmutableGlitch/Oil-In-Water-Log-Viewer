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

namespace LogViewer.ViewModels
{
    class UltraVM : BaseChartVM
    {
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

        GLineSeries DataSeries;
        bool _ultraFlyoutVisible = false;

        public UltraVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();

            var mapper = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

            SeriesCollection = new SeriesCollection(mapper);

            TitleX = "Frequency (Hz)";
            TitleY = "Power";

            ResetZoom();
        }

        private void CreateSeriesData(PointCollection points) => DataSeries = new GLineSeries
        {
            Values = points.AsGearedValues(),
            StrokeThickness = 1,
            LineSmoothness = 0,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        public override void ResetZoom()
        {
            if (UsingTimeAxis) SetMonthView(); // Setting large range before zoom reset will improve performance

            MinX = 11000;
            MaxX = Auto;
            MinY = 0;
            MaxY = Auto;
        }

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            SeriesCollection.Clear();

            foreach (UltraLog log in Logs)
            {
                CreateSeriesData(log.DataPoints);
                SeriesCollection.Add(DataSeries);
            }

            ResetZoom();
        }

        public override void ShowFlyout()
        {
            UltraFlyoutVisible = !UltraFlyoutVisible;
        }
    }
}
