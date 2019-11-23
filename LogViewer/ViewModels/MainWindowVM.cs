using LogViewer.Helper;
using LogViewer.Views;

namespace LogViewer.ViewModels
{
    /// <summary>
    /// Generic ViewModel with property change notifications
    /// </summary>
    /// <typeparam name="T"></typeparam>
    class MainWindowVM<T> : Bindable where T : Bindable
    {
        private T _content;
        // how is content/child used

        // Add and remove Charts/Graphs in the main window
        public RelayCommand AddChartCommand { get; private set; }
        public RelayCommand RemoveChartCommand { get; private set; }

        public MainWindowVM()
        {

        }

        private void AddChart()
        {

        }

        private void RemoveChart()
        {

        }

        public T Content
        {
            get { return _content; }
            set
            {
                _content = value;
                RaisePropertyChanged("Content");
            }
        }
    }
}
