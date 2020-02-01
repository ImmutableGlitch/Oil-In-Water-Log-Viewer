using MahApps.Metro.Controls;
using LogViewer.ViewModels;
using System;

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

    }
}
