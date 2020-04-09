using LiveCharts.Geared;
using System.Windows;
using System.Windows.Controls;
using LogViewer.ViewModels;

namespace LogViewer.Views.Controls
{
    public partial class CustomFlyoutView : UserControl
    {
        BaseChartVM viewModel;
        public CustomFlyoutView()
        {
            InitializeComponent();
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            viewModel = (BaseChartVM)DataContext;
        }

        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            LogList.SelectAll();
        }

        private void SelectNone_Click(object sender, RoutedEventArgs e)
        {
            LogList.UnselectAll();
        }

        private void SelectPrevious_Click(object sender, RoutedEventArgs e)
        {
            if (LogList.HasItems)
            {
                if(LogList.SelectedIndex > 0) LogList.SelectedIndex--;
            }
        }

        private void SelectNext_Click(object sender, RoutedEventArgs e)
        {
            if (LogList.HasItems) LogList.SelectedIndex++;
        }

        private void FeatureList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            viewModel?.RefreshChartData();
        }
    }
}
