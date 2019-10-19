using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LogViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        CustomGraph graph;

        public MainWindow()
        {
            InitializeComponent();
            spectraViewer.Width = 480;
            spectraViewer.Height = spectraViewer.Width / 1.67;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            graph = new CustomGraph(spectraViewer);
        }

        private void drawX_Click(object sender, RoutedEventArgs e)
        {
            graph.DrawAxisX();
        }

        private void drawY_Click(object sender, RoutedEventArgs e)
        {
            graph.DrawAxisY();
        }

        private void drawData_Click(object sender, RoutedEventArgs e)
        {
            graph.RedrawData();
        }

        private void clearData_Click(object sender, RoutedEventArgs e)
        {
            graph.RedrawEmpty();
        }

        private void drawSpectra_Click(object sender, RoutedEventArgs e)
        {
            graph.DrawSpectra();
        }
    }
}
