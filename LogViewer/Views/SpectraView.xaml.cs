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
