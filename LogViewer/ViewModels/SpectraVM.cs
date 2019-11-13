using System;
using System.ComponentModel;
using System.Windows;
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
        Spectra spectra;


        bool SampleDataVisible = false;

        // (Slider) min ------------------------------random pos ------------ max
        // random pos value will set actual min

        public SeriesCollection SeriesCollection { get; set; }
        public LineSeries Series;
        public PointCollection listOfPoints;


        public event PropertyChangedEventHandler PropertyChanged;

        public SpectraVM()
        {
            var mapper = Mappers.Xy<Point>() //in this case value is of type <ObservablePoint>
                        .X(value => value.X) //use the X property as X
                        .Y(value => value.Y); //use the Y property as Y

            SeriesCollection = new SeriesCollection(mapper);
            listOfPoints = new PointCollection();
        }

        public void AddRandom()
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
            SeriesCollection.Add(Series);
        }

        private void ParseSpectraFile()
        {
            // take spectra data
            // use checks to ensure it is for spectra
            // first line is 100,Spec Info,Version=REL_4_00_00
            // This will read all lines ignoring the last empty line
            string rawData = Properties.Resources.SpectraSampleFull;
            var rawDataLines = rawData.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

            listOfPoints.Clear();

            //DateTime dateTime;
            //string units;

            // Extract wavelength and reading which is line 6 onwards
            for (int i = 5; i < rawDataLines.Length; i++)
            {
                listOfPoints.Add(Point.Parse(rawDataLines[i]));
            }

        }

        public void PlotSampleData()
        {
            if (!SampleDataVisible) // Plot sample data once only
            {
                ParseSpectraFile();
                CreateSeriesData();
                SeriesCollection.Add(Series);
                SampleDataVisible = true;
            }
        }

        private void CreateSeriesData() => Series = new LineSeries
        {
            Values = listOfPoints.AsChartValues(),
            StrokeThickness = 1,
            Fill = Brushes.Transparent,
            PointGeometrySize = 0,
            DataLabels = false
        };

        public void ClearAll()
        {
            SeriesCollection.Clear();
            SampleDataVisible = false;
        }
    }
}
