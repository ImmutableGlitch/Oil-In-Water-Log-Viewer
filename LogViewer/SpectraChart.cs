using System;
using System.Collections.Generic;
using System.Diagnostics;
using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Wpf;

namespace LogViewer
{
    class SpectraChart
    {
        public SeriesCollection spectra { get; set; }
        public List<ObservablePoint> dataPoints;

        //public string[] Labels { get; set; }
        //public Func<double, string> YFormatter { get; set; }

        Stopwatch stopwatch;

        public SpectraChart()
        {
            // This single chart will need to parse all spectra files selected by user
            // A spectra file represents a single point in time
            // The chart could plot a single file which would show 1 curved line
            // Another approach is to plot multiple files to show a 3D stack in an isometric view?
            dataPoints = new List<ObservablePoint>();
            stopwatch = new Stopwatch();
        }

        public void ReadSpectra() {
            stopwatch.Reset();
            stopwatch.Start();
            if (dataPoints.Count != 0) dataPoints.Clear();
            ParseSpectraFile();
            stopwatch.Stop();
            Console.WriteLine("ParseSpectraFile() took {0} ms",stopwatch.ElapsedMilliseconds);


            //spectraViewer.Width = 480;
            //spectraViewer.Height = spectraViewer.Width / 1.67;

            stopwatch.Reset();
            stopwatch.Start();
            spectra = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Spectra",
                    Values = new ChartValues<ObservablePoint>(dataPoints)
                }
            };
            stopwatch.Stop();
            Console.WriteLine("spectraCollection took {0} ms", stopwatch.ElapsedMilliseconds);
        }

        public void ClearData()
        {
            spectra.Clear();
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
                dataPoints.Add(
                    new ObservablePoint(double.Parse(splitData[0]),
                                        double.Parse(splitData[1]))
                );
            }
        }
    }
}
