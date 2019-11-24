using System.Windows;
using LogViewer.Models;
using LogViewer.ViewModels;

namespace LogViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // MainWindowVM makes use of SpectraVM which then makes use of Spectra class
        //MainWindowVM<SpectraVM<Spectra>> backend;
        MainWindowVM<BaseChartVM> backend;

        public MainWindow()
        {
            InitializeComponent();

            //backend = new MainWindowVM<SpectraVM<Spectra>>();
            backend = new MainWindowVM<BaseChartVM>();

            //backend.Content.Add(new SpectraVM<Spectra>());
            backend.Content.Add(new SpectraVM());
            backend.Content.Add(new MicroVM());

            DataContext = backend;
        }

    }
}
