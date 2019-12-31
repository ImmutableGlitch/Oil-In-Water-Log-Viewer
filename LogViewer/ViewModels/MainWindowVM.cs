using LogViewer.Helper;
using Microsoft.Win32;
using LogViewer.Models;
using System;
using LiveCharts.Defaults;
using System.Collections.Generic;

namespace LogViewer.ViewModels
{
    class MainWindowVM : Bindable
    {
        /* TODO:
         * 
         * Full Parse and validation of each Log type
         * 
         * Adjustable resolution of data series, plot every 10 points?
         * 
         * Disable mouse input on charts to increase performance?
         * 
         * Change filter options before showing fileBrowser dialog
         * 
         * Validate selected files for correct type
         * 
         * Make use of async tasks, loading bar with amount of files
         * processed out of total?
         * 
         * Make use of slide in metro panels
         * 
         * Toggle command availability during tasks
         * 
         * Create a view on top of MainWindow with scrollbars to
         * adjust zoom, scale and pan of selected chart
         * 
         * Console list box Window
         */

        #region Commands
        public RelayCommand LoadSpectraFileCommand { get; private set; }
        public RelayCommand LoadMicroFileCommand { get; private set; }
        public RelayCommand LoadDataFileCommand { get; private set; }
        public RelayCommand LoadUsFileCommand { get; private set; }
        #endregion

        #region Public Properties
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

        public TimelineVM TimelineVM
        {
            get { return _timelineVM; }
            private set
            {
                _timelineVM = value;
                RaisePropertyChanged("TimelineVM");
            }
        }

        #endregion

        private SpectraVM  _spectraVM;
        private MicroVM    _microVM;
        private TimelineVM _timelineVM;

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

            SpectraVM  = new SpectraVM();
            MicroVM    = new MicroVM();
            TimelineVM = new TimelineVM();
        }

        private void LoadSpectraFile()
        {
            if (fileBrowser.ShowDialog() == true)
            {
                SpectraVM.Spectra.Clear();
                TimelineVM.SpectraTimes.Clear();
                var tempArray = new List<DateTimePoint>();
                Console.WriteLine("Starting to parse {0} files...",fileBrowser.FileNames.Length);

                foreach (var file in fileBrowser.FileNames)
                {
                    var temp = new SpectraLog(file);

                    tempArray.Add(new DateTimePoint(temp.DateTimeCreated, 4));
                    SpectraVM.Spectra.Add(temp);
                }

                // Performance improvement based on https://lvcharts.net/App/examples/v1/wpf/Performance%20Tips
                TimelineVM.SpectraTimes.AddRange(tempArray);

                Console.WriteLine("Parsing complete.");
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
