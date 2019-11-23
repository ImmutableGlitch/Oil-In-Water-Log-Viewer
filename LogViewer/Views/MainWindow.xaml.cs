using System.Windows;
using LogViewer.ViewModels;

namespace LogViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MainWindowVM<FileBrowseVM> backend;
        FileBrowseVM rubber;
        FileBrowseVM duck;

        public MainWindow()
        {
            InitializeComponent();
            
            backend = new MainWindowVM<FileBrowseVM>();

            rubber = new FileBrowseVM();
            rubber.Testing = "rubber";
            duck = new FileBrowseVM();
            duck.Testing = "duck";


            backend.Content.Add(rubber);
            backend.Content.Add(duck);

            DataContext = backend;
        }

    }
}
