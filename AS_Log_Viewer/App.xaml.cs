using System.Windows;
using LogViewer.Views;

namespace LogViewer
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ConsoleControl.WPF.ConsoleControl GlobalConsole;

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            GlobalConsole = (ConsoleControl.WPF.ConsoleControl)Current.Resources["GlobalConsoleControl"];

            MainWindowView window = new MainWindowView();
            window.Show();
        }
    }
}
