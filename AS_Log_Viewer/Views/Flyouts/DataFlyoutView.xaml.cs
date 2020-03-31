using LiveCharts.Geared;
using System.Windows;
using System.Windows.Controls;
using LogViewer.ViewModels;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for DataFlyoutView.xaml
    /// </summary>
    public partial class DataFlyoutView : UserControl
    {
        DataVM viewModel;
        public DataFlyoutView()
        {
            InitializeComponent();
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            viewModel = (DataVM)DataContext;
        }

        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            LogList.SelectAll();
            viewModel.ResetZoom();
        }

        private void SelectNone_Click(object sender, RoutedEventArgs e)
        {
            LogList.UnselectAll();
            viewModel.ResetZoom();
        }

        private void SelectPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (LogList.HasItems)
            {
                if(LogList.SelectedIndex > 0) LogList.SelectedIndex--;
                viewModel.ResetZoom();
            }
        }

        private void SelectNext_Click(object sender, RoutedEventArgs e)
        {
            if (LogList.HasItems)
            {
                LogList.SelectedIndex++;
                viewModel.ResetZoom();
            }
        }

        private void FeatureList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LogList.Items != null) viewModel?.FeatureSelected();
        }

    }
}
