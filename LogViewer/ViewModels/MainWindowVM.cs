using LogViewer.Helper;
using Microsoft.Win32;
using LogViewer.Models;
using System;
using LiveCharts.Defaults;
using System.Collections.Generic;
using System.Windows;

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
         * Console list box Window
         */

        #region Commands
        public RelayCommand LoadSpectraFileCommand { get { return new RelayCommand(LoadSpectraFile); } }
        public RelayCommand LoadMicroFileCommand { get { return new RelayCommand(LoadMicroFile); } }
        public RelayCommand LoadDataFileCommand { get { return new RelayCommand(LoadDataFile); } }
        public RelayCommand LoadUltraFileCommand { get { return new RelayCommand(LoadUltraFile); } }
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

        public Visibility SpectraVisible
        {
            get { return _spectraVisible; }
            set
            {
                _spectraVisible = value;
                RaisePropertyChanged("SpectraVisible");
            }
        }

        public Visibility MicroVisible
        {
            get { return _microVisible; }
            set
            {
                _microVisible = value;
                RaisePropertyChanged("MicroVisible");
            }
        }

        public Visibility DataVisible
        {
            get { return _dataVisible; }
            set
            {
                _dataVisible = value;
                RaisePropertyChanged("DataVisible");
            }
        }

        public Visibility UltraVisible
        {
            get { return _ultraVisible; }
            set
            {
                _ultraVisible = value;
                RaisePropertyChanged("UltraVisible");
            }
        }

        public Visibility TimeVisible
        {
            get { return _timeVisible; }
            set
            {
                _timeVisible = value;
                RaisePropertyChanged("TimeVisible");
            }
        }

        #endregion

        #region Private Fields

        SpectraVM _spectraVM;
        MicroVM _microVM;
        DataVM _dataVM;
        UltraVM _ultraVM;
        TimelineVM _timelineVM;

        Visibility _spectraVisible = Visibility.Collapsed;
        Visibility _microVisible = Visibility.Collapsed;
        Visibility _dataVisible = Visibility.Collapsed;
        Visibility _ultraVisible = Visibility.Collapsed;
        Visibility _timeVisible = Visibility.Visible;

        readonly OpenFileDialog fileBrowser = new OpenFileDialog
        {
            Multiselect = true
        };

        #endregion

        public MainWindowVM()
        {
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
                //TimelineVM.ZoomResetCommand.Action.Invoke();

                Console.WriteLine("Parsing complete.");

                SpectraVisible = Visibility.Visible;
            }
        }

        private void LoadMicroFile()
        {
            if (fileBrowser.ShowDialog() == true)
            {
                MicroVM.MicroLogs.Clear();
                TimelineVM.UltraTimes.Clear();

                var timeArray = new List<DateTimePoint>();
                Console.WriteLine("Starting to parse {0} files...", fileBrowser.FileNames.Length);

                foreach (var file in fileBrowser.FileNames)
                {
                    var temp = new MicroLog(file);

                    timeArray.Add(new DateTimePoint(temp.DateTimeCreated, 0));
                    MicroVM.MicroLogs.Add(temp);
                }

                TimelineVM.MicroTimes.AddRange(timeArray);

                Console.WriteLine("Parsing complete.");

                MicroVisible = Visibility.Visible;
            }
        }

        private void LoadDataFile()
        {
            if (fileBrowser.ShowDialog() == true)
            {
                DataVM.DataLogs.Clear();
                TimelineVM.DataTimes.Clear();

                var timeArray = new List<DateTimePoint>();
                Console.WriteLine("Starting to parse {0} files...", fileBrowser.FileNames.Length);

                foreach (var file in fileBrowser.FileNames)
                {
                    var temp = new DataLog(file);

                    timeArray.Add(new DateTimePoint(temp.DateTimeCreated, 0));
                    DataVM.DataLogs.Add(temp);
                }

                TimelineVM.DataTimes.AddRange(timeArray);

                Console.WriteLine("Parsing complete.");

                DataVisible = Visibility.Visible;
            }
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

                UltraVisible = Visibility.Visible;
            }
        }
    }
}
