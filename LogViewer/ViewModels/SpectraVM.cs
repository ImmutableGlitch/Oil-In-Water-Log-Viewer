using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using LogViewer.Models;

namespace LogViewer.ViewModels
{
    class SpectraVM : INotifyPropertyChanged
    {
        Spectra[] spectra;

        bool SampleDataVisible = false;

        public SeriesCollection SeriesCollection { get; set; }
        public LineSeries DataSeries;
        public PointCollection listOfPoints;

        public SpectraVM()
        {
            var mapper = Mappers.Xy<Point>() //in this case value is of type <ObservablePoint>
                        .X(value => value.X) //use the X property as X
                        .Y(value => value.Y); //use the Y property as Y

            SeriesCollection = new SeriesCollection(mapper);
            listOfPoints = new PointCollection();

            spectra = App.spectras;
            //spectra = new Spectra[2];
            //spectra[0] = new Spectra(@"E:\Spec_Logs\SN01019-01_Jul_19-00_25_37_Mon_OIW_Spectra_DATA_42.4ppm.csv");
            //spectra[1] = new Spectra(@"E:\Spec_Logs\SN01019-01_Jul_19-08_30_42_Mon_OIW_Spectra_DATA_6.30ppm.csv");

            //spectra[0].ParseSpectraFile();
            //spectra[1].ParseSpectraFile();
        }

        private void CreateSeriesData() => DataSeries = new LineSeries
        {
            Values = listOfPoints.AsChartValues(),
            StrokeThickness = 1,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        #region Commands
        bool CanExecute()
        {
            return true;
        }

        void AddRandom()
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

        void PlotSample()
        {
            if (!SampleDataVisible) // Plot sample data once only
            {
                listOfPoints = spectra[0].DataPoints;
                CreateSeriesData();
                SeriesCollection.Add(DataSeries);

                listOfPoints = spectra[1].DataPoints;
                CreateSeriesData();
                SeriesCollection.Add(DataSeries);

                SampleDataVisible = true;
            }
        }

        void ClearAll()
        {
            SeriesCollection.Clear();
            SampleDataVisible = false;
        }

        public ICommand AddRandomData
        {
            get { return new RelayCommand(AddRandom, CanExecute); }
        }

        public ICommand ClearAllData
        {
            get { return new RelayCommand(ClearAll, CanExecute); }
        }

        public ICommand PlotSampleData
        {
            get { return new RelayCommand(PlotSample, CanExecute); }
        }

        #endregion

        #region PropertyChanges

        public event PropertyChangedEventHandler PropertyChanged;
        private void RaisePropertyChanged(string PropertyName)
        {
            // Check event is not null then invoke
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
        }

        #endregion
    }
}
