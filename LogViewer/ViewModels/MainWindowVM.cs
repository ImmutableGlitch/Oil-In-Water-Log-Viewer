using LogViewer.Helper;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System;

namespace LogViewer.ViewModels
{
    class MainWindowVM : Bindable
    {
        #region Commands
        public RelayCommand LoadSpectraFileCommand { get; private set; }
        public RelayCommand LoadMicroFileCommand { get; private set; }
        public RelayCommand LoadDataFileCommand { get; private set; }
        public RelayCommand LoadUsFileCommand { get; private set; }
        //public RelayCommand AddChartCommand { get; private set; }
        //public RelayCommand RemoveChartCommand { get; private set; }

        #endregion

        private ObservableCollection<BaseChartVM> _content;
        public ObservableCollection<BaseChartVM> Content
        {
            get { return _content; }
            set
            {
                _content = value;
                RaisePropertyChanged("Content");
            }
        }

        private SpectraVM SpectraVM;

        OpenFileDialog fileBrowser = new OpenFileDialog
        {
            Multiselect = true
        };

        public MainWindowVM()
        {
            LoadSpectraFileCommand = new RelayCommand(LoadSpectraFile);
            LoadMicroFileCommand   = new RelayCommand(LoadMicroFile);
            LoadDataFileCommand    = new RelayCommand(LoadDataFile);
            LoadUsFileCommand      = new RelayCommand(LoadUsFile);

            //AddChartCommand        = new RelayCommand(AddChart);
            Content = new ObservableCollection<BaseChartVM>();
            SpectraVM = new SpectraVM();
            Content.Add(SpectraVM);
        }


        //private void AddChart()
        //{
        //    Console.WriteLine("Adding chart...");
        //}

        //private void RemoveChart()
        //{

        //}


        private void LoadSpectraFile()
        {
            //  Change filter options before showing dialog

            if (fileBrowser.ShowDialog() == true)
            {
                Console.WriteLine("\t\tSpectra files selected:");
                foreach (var name in fileBrowser.FileNames)
                {
                    Console.WriteLine(name);
                }
            }

        }

        private void LoadMicroFile()
        {
        }

        private void LoadDataFile()
        {

        }
        private void LoadUsFile()
        {

        }
    }
}
