using System;
using System.Windows;
using System.Windows.Controls;
using LogViewer.ViewModels;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for SpectraView.xaml
    /// </summary>
    public partial class SpectraView : UserControl
    {
        public SpectraView()
        {
            InitializeComponent();
            Chart.MouseLeftButtonUp += Chart_MouseLeftButtonUp;
        }

        private void Chart_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Console.WriteLine("Actual Step is {0}", Sep.ActualStep);
        }
    }
}
