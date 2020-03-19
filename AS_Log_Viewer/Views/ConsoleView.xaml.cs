using LogViewer.Helper;
using LogViewer.ViewModels;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for ConsoleView.xaml
    /// </summary>
    public partial class ConsoleView : UserControl
    {
        public ConsoleView()
        {
            InitializeComponent();
        }

        public void WriteToConsole(string message, bool isError)
        {
            //ConsoleOutput.WriteOutput(message + Environment.NewLine, isError ? Colors.Crimson : Colors.Gold);
        }
    }
}
