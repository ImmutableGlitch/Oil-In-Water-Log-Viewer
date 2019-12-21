using LogViewer.Helper;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System;
using LogViewer.Models;

namespace LogViewer.ViewModels
{
    class MainWindowVM : Bindable
    {
        #region Commands
        public RelayCommand LoadSpectraFileCommand { get; private set; }
        public RelayCommand LoadMicroFileCommand { get; private set; }
        public RelayCommand LoadDataFileCommand { get; private set; }
        public RelayCommand LoadUsFileCommand { get; private set; }
        #endregion

        #region Properties
        public SpectraVM SpectraVM
        {
            get { return _spectraVM; }
            private set
            {
                _spectraVM = value;
                RaisePropertyChanged("SpectraVM");
            }
        }
        public MicroVM MicroVM
        {
            get { return _microVM; }
            private set
            {
                _microVM = value;
                RaisePropertyChanged("MicroVM");
            }
        }

        #endregion
        
        private SpectraVM _spectraVM;
        private MicroVM _microVM;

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

            SpectraVM = new SpectraVM();
            MicroVM = new MicroVM();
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
            // TODO: make async task, loading bar with amount of files processed out of total?

            // TODO: Change filter options before showing dialog

            if (fileBrowser.ShowDialog() == true)
            {
                SpectraVM.Spectra.Clear();

                foreach (var file in fileBrowser.FileNames)
                    SpectraVM.Spectra.Add(new Spectra(file));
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
