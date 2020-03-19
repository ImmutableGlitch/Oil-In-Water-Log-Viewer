using System.Windows;
using MahApps.Metro.Controls;
using LogViewer.ViewModels;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for MainWindowView.xaml
    /// </summary>
    public partial class MainWindowView
    {
        MainWindowVM mainVM;

        public MainWindowView()
        {
            InitializeComponent();

            DataContext = new MainWindowVM();
            mainVM = (MainWindowVM)DataContext;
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

        private void ToggleConsoleView(object sender, RoutedEventArgs e)
        {
            mainVM.ConsoleFlyoutVisible = !mainVM.ConsoleFlyoutVisible;
        }
    }
}
