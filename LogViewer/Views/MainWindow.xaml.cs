using System.Windows;
using MahApps.Metro.Controls;
using LogViewer.Models;
using LogViewer.ViewModels;

namespace LogViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        MainWindowVM<BaseChartVM> backend;

        public MainWindow()
        {
            InitializeComponent();

            backend = new MainWindowVM<BaseChartVM>();

            backend.Content.Add(new SpectraVM());
            backend.Content.Add(new MicroVM());

            DataContext = backend;
        }

    }
}
