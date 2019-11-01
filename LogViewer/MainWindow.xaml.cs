using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Wpf;

namespace LogViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public SeriesCollection spectra { get; set; }
        public string[] Labels { get; set; }
        public Func<double, string> YFormatter { get; set; }
        public List<ObservablePoint> dataPoints;

        CustomGraph graph;

        public MainWindow()
        {
            InitializeComponent();
            ReadSpectra();
            //spectraViewer.Width = 480;
            //spectraViewer.Height = spectraViewer.Width / 1.67;

            spectra = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Spectra",
                    Values = new ChartValues<ObservablePoint>(dataPoints)
                }
            };

            Labels = new[] { "Jan", "Feb", "Mar", "Apr", "May" };
            YFormatter = value => value.ToString("C");

            DataContext = this;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //graph = new CustomGraph(spectraViewer);
        }

        private void drawX_Click(object sender, RoutedEventArgs e)
        {
            //graph.DrawAxisX();
        }

        private void drawY_Click(object sender, RoutedEventArgs e)
        {
            //graph.DrawAxisY();
        }

        private void drawData_Click(object sender, RoutedEventArgs e)
        {
            //graph.RedrawData();
        }

        private void clearData_Click(object sender, RoutedEventArgs e)
        {
            //graph.RedrawEmpty();
        }

        private void drawSpectra_Click(object sender, RoutedEventArgs e)
        {
            //graph.DrawSpectra();
        }

        public void ReadSpectra()
        {
            // take spectra data
            // use checks to ensure it is for spectra
            // first line is 100,Spec Info,Version=REL_4_00_00
            // This will read all lines ignoring the last empty line
            string rawData = Properties.Resources.SpectraSampleFull;
            var rawDataLines = rawData.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

            //DateTime dateTime;
            //string units;

            // logs are taken in as string, need to take values and convert to float with 2DP?

            dataPoints = new List<ObservablePoint>();

            // Print wavelength and reading which is line 6 onwards
            for (int i = 5; i < rawDataLines.Length; i++)
            {
                //Console.WriteLine(rawData[i]);
                var splitData = rawDataLines[i].Split(',');
                dataPoints.Add(
                    new ObservablePoint(double.Parse(splitData[0]),
                              double.Parse(splitData[1]))
                );
            }

            // match amount of X axis ticks to amount of data points
            //graph.xStep = (graph.xMax - graph.xMin) / dataPoints.Count;

            // Grab size range for Y values
            //double smallest = 0, largest = 0;
            //foreach (var point in dataPoints)
            //{
            //    if (point.Y < smallest) smallest = point.Y;
            //    else if (point.Y > largest) largest = point.Y;
            //}

            // scale the available pixels to match range of Y data values
            //graph.yStep = (graph.yMax - graph.yMin) / (largest - smallest);
        }
    }
}
