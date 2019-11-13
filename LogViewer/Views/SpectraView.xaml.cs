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
        SpectraVM _viewModel;

        public SpectraView()
        {
            InitializeComponent();

            _viewModel = (SpectraVM)DataContext;
        }

        private void AddRandom(object sender, RoutedEventArgs e)
        {
            // Call Command
        }


        private void PlotSampleData(object sender, RoutedEventArgs e)
        {
            // Call Command
            _viewModel.PlotSampleData();
        }


        private void ClearAll(object sender, RoutedEventArgs e)
        {
            // Call Command
        }

        private void SliderX_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            //Console.WriteLine("Slider X value: {0} \nActualMin:{1} \nActualMax:{2} \nMin:{3} \nMax:{4}", SliderX.Value, X.ActualMinValue, X.ActualMaxValue, X.MinValue, X.MaxValue);
            //X.MinValue = SliderX.Value;
            //X.MinRange = 50;
            X.MinValue = SliderX.Value;
        }

        private void ResetZoom(object sender, RoutedEventArgs e)
        {
            X.MinValue = double.NaN;
            X.MaxValue = double.NaN;
            Y.MinValue = double.NaN;
            Y.MaxValue = double.NaN;
        }
    }
}
