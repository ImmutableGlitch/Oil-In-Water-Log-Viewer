using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Wpf;

namespace LogViewer
{
    /// <summary>
    /// Interaction logic for ChartSpectra.xaml
    /// </summary>
    public partial class ChartSpectra : UserControl
    {

        public ChartValues<ObservablePoint> DataPoints { get; set; }
        public SeriesCollection SeriesCollection { get; set; }

        // TODO: Make use of Series.Visibility property to hide a series of data based on check box

        // This single chart will need to parse all spectra files selected by user
        // A spectra file represents a single point in time
        // The chart could plot a single file which would show 1 curved line
        // Another approach is to plot multiple files to show a 3D stack in an isometric view?

        public ChartSpectra()
        {
            InitializeComponent();

            DataPoints = new ChartValues<ObservablePoint>();

            var lineSeries = new LineSeries
            {
                Values = DataPoints,
                StrokeThickness = 1,
                Fill = Brushes.Transparent,
                PointGeometrySize = 0,
                DataLabels = false
            };

            SeriesCollection = new SeriesCollection { lineSeries };

            DataContext = this;
        }

        private void AddPoint(object sender, RoutedEventArgs e)
        {
            var r = new Random();
            DataPoints.Add(new ObservablePoint(DataPoints.Count, r.Next(0, 100)));
        }

        private void RemovePoint(object sender, RoutedEventArgs e)
        {
            DataPoints.RemoveAt(0);
        }

        private void RandomisePoints(object sender, RoutedEventArgs e)
        {
            var r = new Random();

            foreach (var observable in DataPoints)
            {
                observable.Y = r.Next(0, 100);
            }
        }

        private void ParseSpectraFile()
        {
            // take spectra data
            // use checks to ensure it is for spectra
            // first line is 100,Spec Info,Version=REL_4_00_00
            // This will read all lines ignoring the last empty line
            string rawData = Properties.Resources.SpectraSampleFull;
            var rawDataLines = rawData.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

            //DateTime dateTime;
            //string units;

            // Extract wavelength and reading which is line 6 onwards
            for (int i = 5; i < rawDataLines.Length; i++)
            {
                //Console.WriteLine(rawData[i]);
                var splitData = rawDataLines[i].Split(',');
                DataPoints.Add(
                    new ObservablePoint(double.Parse(splitData[0]),
                                        double.Parse(splitData[1]))
                );
            }
        }

        private void PlotSampleData(object sender, RoutedEventArgs e)
        {
            DataPoints.Clear();
            ParseSpectraFile();
        }

        private void ClearAll(object sender, RoutedEventArgs e)
        {
            DataPoints.Clear();
        }
    }
}
