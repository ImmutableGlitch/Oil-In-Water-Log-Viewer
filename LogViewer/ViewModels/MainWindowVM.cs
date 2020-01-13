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
         * Could parse most important data with bool to track if data group has been parsed yet
         * if data group to be plotted, only then parse it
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
        public RelayCommand LoadUltraFileCommand { get; private set; }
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

        public DataVM DataVM
        {
            get { return _dataVM; }
            private set
            {
                _dataVM = value;
                RaisePropertyChanged("DataVM");
            }
        }

        public UltraVM UltraVM
        {
            get { return _ultraVM; }
            private set
            {
                _ultraVM = value;
                RaisePropertyChanged("UltraVM");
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

        SpectraVM  _spectraVM;
        MicroVM    _microVM;
        DataVM     _dataVM;
        UltraVM    _ultraVM;
        TimelineVM _timelineVM;

        OpenFileDialog fileBrowser = new OpenFileDialog
        {
            Multiselect = true
        };

        public MainWindowVM()
        {
            LoadSpectraFileCommand = new RelayCommand(LoadSpectraFile);
            LoadMicroFileCommand   = new RelayCommand(LoadMicroFile);
            LoadDataFileCommand    = new RelayCommand(LoadDataFile);
            LoadUltraFileCommand   = new RelayCommand(LoadUltraFile);

            SpectraVM  = new SpectraVM();
            MicroVM    = new MicroVM();
            DataVM     = new DataVM();
            UltraVM    = new UltraVM();
            TimelineVM = new TimelineVM();
        }

        private void LoadSpectraFile()
        {
            if (fileBrowser.ShowDialog() == true)
            {
                SpectraVM.SpectraLogs.Clear();

                TimelineVM.SpectraTimes.Clear();
                var timeArray = new List<DateTimePoint>();

                Console.WriteLine("Starting to parse {0} files...",fileBrowser.FileNames.Length);

                foreach (var file in fileBrowser.FileNames)
                {
                    var temp = new SpectraLog(file);

                    timeArray.Add(new DateTimePoint(temp.DateTimeCreated, 3));
                    SpectraVM.SpectraLogs.Add(temp);
                }

                // Performance improvement based on https://lvcharts.net/App/examples/v1/wpf/Performance%20Tips
                TimelineVM.SpectraTimes.AddRange(timeArray);
                //TimelineVM.ResetZoomCommand.Action.Invoke();

                Console.WriteLine("Parsing complete.");
            }
        }

        private void LoadMicroFile()
        {

        }

        private void LoadDataFile()
        {

        }

        private void LoadUltraFile()
        {
            if (fileBrowser.ShowDialog() == true)
            {
                UltraVM.UltraLogs.Clear();
                TimelineVM.UltraTimes.Clear();

                var timeArray = new List<DateTimePoint>();
                Console.WriteLine("Starting to parse {0} files...", fileBrowser.FileNames.Length);

                foreach (var file in fileBrowser.FileNames)
                {
                    var temp = new UltraLog(file);

                    timeArray.Add(new DateTimePoint(temp.DateTimeCreated, 0));
                    UltraVM.UltraLogs.Add(temp);
                }

                TimelineVM.UltraTimes.AddRange(timeArray);

                Console.WriteLine("Parsing complete.");
            }
        }
    }
}
