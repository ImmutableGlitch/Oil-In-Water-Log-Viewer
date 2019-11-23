using System.Windows.Controls;
using LogViewer.ViewModels;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for FileBrowseView.xaml
    /// </summary>
    public partial class FileBrowseView : UserControl
    {
        public FileBrowseView()
        {
            InitializeComponent();
            DataContext = new FileBrowseVM();
        }
    }
}
