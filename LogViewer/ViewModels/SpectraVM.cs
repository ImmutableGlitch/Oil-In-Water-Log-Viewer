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
        private PointCollection listOfPoints;

        #region Commands

        public RelayCommand AddRandomDataCommand { get; private set; }

        public RelayCommand ClearAllDataCommand { get; private set; }

        public RelayCommand PlotSampleDataCommand { get; private set; }

        public RelayCommand AdjustXScaleCommand { get; private set; }

        // Toggle command availability using "command.IsEnabled = false;"

        // TODO create a view on top of MainWindow with scrollbars to adjust previously selected chart.
        // Should adjust zoom, scale and pan of XY

        #endregion

        public SpectraVM()
        {
            var mapper = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y);

            SeriesCollection = new SeriesCollection(mapper);
            listOfPoints     = new PointCollection();

            AddRandomDataCommand  = new RelayCommand(AddRandomData);
            PlotSampleDataCommand = new RelayCommand(PlotSampleData);
            ClearAllDataCommand   = new RelayCommand(ClearAllData);
        }

        private void CreateSeriesData() => DataSeries = new LineSeries
        {
            Values = listOfPoints.AsChartValues(),
            StrokeThickness = 1,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        void AddRandomData()
        {
            listOfPoints.Clear();
            Random r = new Random(DateTime.Now.Millisecond);

            int previousY = r.Next(0, 2500);

            for (int i = 0; i < 680; i++)
            {
                previousY = r.Next(previousY - 50, previousY + 50);

                if (previousY < 0)
                {
                    previousY = 0;
                }
                else if (previousY > 2500)
                {
                    previousY = 2500;
                }

                listOfPoints.Add(new Point(i + 370, previousY));
            }

            CreateSeriesData();
            SeriesCollection.Add(DataSeries);
        }

        void PlotSampleData()
        {
            //listOfPoints = spectra[0].DataPoints;
            //CreateSeriesData();
            //SeriesCollection.Add(DataSeries);
        }

        void ClearAllData()
        {
            SeriesCollection.Clear();
        }

    }
}