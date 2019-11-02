using System;
using System.Diagnostics;
using System.Windows;

namespace LogViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SpectraChart spectraChart;
        Stopwatch stopwatch;

        public MainWindow()
        {
            InitializeComponent();
            
            spectraChart = new SpectraChart();
            stopwatch = new Stopwatch();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void drawSpectra_Click(object sender, RoutedEventArgs e)
        {
            // Call async tasks to prevent GUI lockup

            stopwatch.Reset();
            stopwatch.Start();
            spectraChart.ReadSpectra();
            stopwatch.Stop();
            Console.WriteLine("spectraChart.ReadSpectra() took {0} ms", stopwatch.ElapsedMilliseconds);

            stopwatch.Reset();
            stopwatch.Start();
            DataContext = spectraChart;
            stopwatch.Stop();
            Console.WriteLine("DataContext took {0} ms", stopwatch.ElapsedMilliseconds);
        }

        private void drawMicro_Click(object sender, RoutedEventArgs e)
        {
        }

        private void drawData_Click(object sender, RoutedEventArgs e)
        {
        }

        private void drawUS_Click(object sender, RoutedEventArgs e)
        {
        }

        private void clearData_Click(object sender, RoutedEventArgs e)
        {
            spectraChart.ClearData();
        }
    }
}
