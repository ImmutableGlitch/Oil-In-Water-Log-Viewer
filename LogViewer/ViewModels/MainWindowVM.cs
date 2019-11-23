using LogViewer.Helper;
using LogViewer.Views;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LogViewer.ViewModels
{
    /// <summary>
    /// Generic ViewModel with property change notifications
    /// </summary>
    /// <typeparam name="T"></typeparam>
    class MainWindowVM<TItems> : Bindable where TItems : class
    {
        private ObservableCollection<TItems> _content;
        // how is content/child used

        // Add and remove Charts/Graphs in the main window
        public RelayCommand AddChartCommand { get; private set; }
        public RelayCommand RemoveChartCommand { get; private set; }

        public string _testing;
        public string Testing { get { return _testing; } }

        public MainWindowVM()
        {
            Content = new ObservableCollection<TItems>();
        }

        private void AddChart()
        {

        }

        private void RemoveChart()
        {

        }

        public ObservableCollection<TItems> Content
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
