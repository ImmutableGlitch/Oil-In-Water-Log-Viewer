using LogViewer.Helper;
using System;

namespace LogViewer.ViewModels
{
    class FileBrowseVM : Bindable
    {
        #region Commands
        public RelayCommand LoadSpectraFileCommand { get; private set; }
        public RelayCommand LoadMicroFileCommand { get; private set; }
        public RelayCommand LoadDataFileCommand { get; private set; }
        public RelayCommand LoadUsFileCommand { get; private set; }

        #endregion

        public string _testing;
        public string Testing { get { return _testing; } set { _testing = value; } }

        public FileBrowseVM()
        {
            LoadSpectraFileCommand = new RelayCommand(LoadSpectraFile);
            LoadMicroFileCommand   = new RelayCommand(LoadMicroFile);
            LoadDataFileCommand    = new RelayCommand(LoadDataFile);
            LoadUsFileCommand      = new RelayCommand(LoadUsFile);
        }

        private void LoadSpectraFile()
        {
            // TODO: use async tasks for file parsing
            Console.WriteLine("foo");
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
