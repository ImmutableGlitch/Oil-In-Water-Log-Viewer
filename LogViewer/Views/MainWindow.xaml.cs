using MahApps.Metro.Controls;
using LogViewer.ViewModels;
using System.Windows;

namespace LogViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {

        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainWindowVM();
        }

        private void ToggleFileBrowseView(object sender, RoutedEventArgs e)
        {
            FileBrowseView.Visibility = FileBrowseView.Visibility == Visibility.Visible ?
                                         Visibility.Collapsed : Visibility.Visible;
        }

        private void ToggleTimelineView(object sender, RoutedEventArgs e)
        {
            TimelineView.Visibility = TimelineView.Visibility == Visibility.Visible ?
                                        Visibility.Collapsed : Visibility.Visible;
        }

        private void ToggleSpectraView(object sender, RoutedEventArgs e)
        {
            SpectraView.Visibility = SpectraView.Visibility == Visibility.Visible ?
                                        Visibility.Collapsed : Visibility.Visible;
        }

        private void ToggleMicroView(object sender, RoutedEventArgs e)
        {
            MicroView.Visibility = MicroView.Visibility == Visibility.Visible ?
                                        Visibility.Collapsed : Visibility.Visible;
        }

        private void ToggleDataView(object sender, RoutedEventArgs e)
        {
            DataView.Visibility = DataView.Visibility == Visibility.Visible ?
                                        Visibility.Collapsed : Visibility.Visible;
        }

        private void ToggleUltraView(object sender, RoutedEventArgs e)
        {
            UltraView.Visibility = UltraView.Visibility == Visibility.Visible ?
                                        Visibility.Collapsed : Visibility.Visible;
        }
    }
}
