using System;
using System.Windows;
using System.Windows.Controls;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for TimelineView.xaml
    /// </summary>
    public partial class TimelineView : UserControl
    {
        public TimelineView()
        {
            InitializeComponent();

            //Chart.MouseLeftButtonUp += Chart_MouseLeftButtonUp;
        }

        //private void Chart_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        //{
        //    Console.WriteLine("\nX min:   {0}, actual: {1}", X.MinValue, X.ActualMinValue);
        //    Console.WriteLine("X max:   {0}, actual: {1}", X.MaxValue, X.ActualMaxValue);
        //    Console.WriteLine("X step:  {0}, actual: {1}", X.Separator.Step, X.Separator.ActualStep);
        //    Console.WriteLine("Max-Min: {0}, actual: {1}", X.MaxValue - X.MinValue, X.ActualMaxValue - X.ActualMinValue);
        //}

        private void ResetZoom(object sender, RoutedEventArgs e)
        {
            X.MinValue = double.NaN;
            X.MaxValue = double.NaN;
        }
    }
}
