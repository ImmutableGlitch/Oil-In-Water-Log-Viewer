using System;
using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using LogViewer.Models;
using System.Collections.ObjectModel;

namespace LogViewer.ViewModels
{
    class SpectraVM : BaseChartVM
    {

        private ObservableCollection<Spectra> _spectra;
        public ObservableCollection<Spectra> Spectra
        {
            get { return _spectra; }
            private set
            {
                _spectra = value;
                RaisePropertyChanged("Spectra");
            }
        }

        public string MyProperty { get; set; }

        public SeriesCollection SeriesCollection { get; set; }
        public LineSeries DataSeries;

        #region Commands

        public RelayCommand ClearAllDataCommand { get; private set; }

        public RelayCommand PlotSampleDataCommand { get; private set; }

        public RelayCommand AdjustXScaleCommand { get; private set; }

        // Toggle command availability using "command.IsEnabled = false;"

        // TODO create a view on top of MainWindow with scrollbars to adjust previously selected chart.
        // Should adjust zoom, scale and pan of XY

        #endregion

        public SpectraVM()
        {
            Spectra = new ObservableCollection<Spectra>();

            var mapper = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

            SeriesCollection = new SeriesCollection(mapper);

            PlotSampleDataCommand = new RelayCommand(PlotSampleData);
            ClearAllDataCommand   = new RelayCommand(ClearAllData);
        }

        private void CreateSeriesData(PointCollection points) => DataSeries = new LineSeries
        {
            Values = points.AsChartValues(),
            StrokeThickness = 1,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        void PlotSampleData()
        {
            SeriesCollection.Clear();

            foreach (var item in Spectra)
            {
                CreateSeriesData(item.DataPoints);
                SeriesCollection.Add(DataSeries);
            }
        }

        void ClearAllData()
        {
            SeriesCollection.Clear();
        }

    }
}