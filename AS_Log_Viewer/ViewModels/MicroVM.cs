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
    class MicroVM : BaseChartVM
    {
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

        private GLineSeries DataSeries;
        bool _microFlyoutVisible = false;

        public MicroVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();

            var mapper = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

            SeriesCollection = new SeriesCollection(mapper);
        }

        private void CreateSeriesData(PointCollection points) => DataSeries = new GLineSeries
        {
            Values = points.AsGearedValues(),
            StrokeThickness = 1,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            SeriesCollection.Clear();

            foreach (var item in Logs)
            {
                //CreateSeriesData(item.DataPoints);
                //SeriesCollection.Add(DataSeries);
            }
            ResetZoom();
        }

        public override void ResetZoom()
        {
            if (UsingTimeAxis) SetMonthView(); // Setting large range before zoom reset will improve performance

            MinX = Auto;
            MaxX = Auto;

            MinY = 0;
            MaxY = Auto;
        }

        public override void ShowFlyout()
        {
            MicroFlyoutVisible = !MicroFlyoutVisible;
        }
    }
}
