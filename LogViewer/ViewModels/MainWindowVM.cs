using LogViewer.Helper;
using Microsoft.Win32;
using LogViewer.Models;
using System;
using LiveCharts.Defaults;
using System.Collections.Generic;
using System.Windows;
using System.Diagnostics;
using System.Threading.Tasks;

namespace LogViewer.ViewModels
{
    class MainWindowVM : Bindable
    {
        /* TODO:
         * 
         * Create Default Chart in xaml!
         * 
         * Full Parse and validation of each Log type!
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

        public Visibility SpectraChartVisible
        {
            get { return _spectraChartVisible; }
            set
            {
                _spectraChartVisible = value;
                RaisePropertyChanged("SpectraChartVisible");
            }
        }

        public Visibility MicroChartVisible
        {
            get { return _microChartVisible; }
            set
            {
                _microChartVisible = value;
                RaisePropertyChanged("MicroChartVisible");
            }
        }

        public Visibility DataChartVisible
        {
            get { return _dataChartVisible; }
            set
            {
                _dataChartVisible = value;
                RaisePropertyChanged("DataChartVisible");
            }
        }

        public Visibility UltraChartVisible
        {
            get { return _ultraChartVisible; }
            set
            {
                _ultraChartVisible = value;
                RaisePropertyChanged("UltraChartVisible");
            }
        }

        public Visibility TimeChartVisible
        {
            get { return _timeChartVisible; }
            set
            {
                _timeChartVisible = value;
                RaisePropertyChanged("TimeChartVisible");
            }
        }

        public bool SpectraFlyoutVisible
        {
            get { return _spectraFlyoutVisible; }
            set
            {
                _spectraFlyoutVisible = value;
                RaisePropertyChanged("SpectraFlyoutVisible");
            }
        }

        public bool MicroFlyoutVisible
        {
            get { return _microFlyoutVisible; }
            set
            {
                _microFlyoutVisible = value;
                RaisePropertyChanged("MicroFlyoutVisible");
            }
        }

        public bool DataFlyoutVisible
        {
            get { return _dataFlyoutVisible; }
            set
            {
                _dataFlyoutVisible = value;
                RaisePropertyChanged("DataFlyoutVisible");
            }
        }

        public bool UltraFlyoutVisible
        {
            get { return _ultraFlyoutVisible; }
            set
            {
                _ultraFlyoutVisible = value;
                RaisePropertyChanged("UltraFlyoutVisible");
            }
        }

        #endregion

        #region Private Fields

        SpectraVM _spectraVM;
        MicroVM _microVM;
        DataVM _dataVM;
        UltraVM _ultraVM;
        TimelineVM _timelineVM;

        Visibility _spectraChartVisible = Visibility.Collapsed;
        Visibility _microChartVisible   = Visibility.Collapsed;
        Visibility _dataChartVisible    = Visibility.Collapsed;
        Visibility _ultraChartVisible   = Visibility.Collapsed;
        Visibility _timeChartVisible    = Visibility.Visible;

        bool _spectraFlyoutVisible = false;
        bool _microFlyoutVisible   = false;
        bool _dataFlyoutVisible    = false;
        bool _ultraFlyoutVisible   = false;

        readonly OpenFileDialog fileBrowser = new OpenFileDialog
        {
            Multiselect = true
        };

        #endregion

        public MainWindowVM()
        {
            SpectraVM  = new SpectraVM(this);
            MicroVM    = new MicroVM(this);
            DataVM     = new DataVM(this);
            UltraVM    = new UltraVM(this);
            TimelineVM = new TimelineVM(this);
        }

        private void LoadSpectraFile()
        {
            if (fileBrowser.ShowDialog() == true)
            {
                SpectraVM.SpectraLogs.Clear();

                TimelineVM.SpectraTimes.Clear();
                var timeArray = new List<DateTimePoint>();

                Console.WriteLine("Starting to parse {0} files...", fileBrowser.FileNames.Length);
                var timer = Stopwatch.StartNew();

                    foreach (var file in fileBrowser.FileNames)
                    {
                        var temp = new SpectraLog(file);

                        timeArray.Add(new DateTimePoint(temp.DateTimeCreated, 3));
                        SpectraVM.SpectraLogs.Add(temp);
                    }

                timer.Stop();
                Console.WriteLine("Parsing complete. {0}ms", timer.ElapsedMilliseconds);

                // Performance improvement based on https://lvcharts.net/App/examples/v1/wpf/Performance%20Tips
                TimelineVM.SpectraTimes.AddRange(timeArray);
                //TimelineVM.ZoomResetCommand.Action.Invoke();

                SpectraChartVisible = Visibility.Visible;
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
                var timer = Stopwatch.StartNew();

                foreach (var file in fileBrowser.FileNames)
                {
                    var temp = new MicroLog(file);

                    timeArray.Add(new DateTimePoint(temp.DateTimeCreated, 2));
                    MicroVM.MicroLogs.Add(temp);
                }

                timer.Stop();
                Console.WriteLine("Parsing complete. {0}ms", timer.ElapsedMilliseconds);

                TimelineVM.MicroTimes.AddRange(timeArray);

                MicroChartVisible = Visibility.Visible;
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
                var timer = Stopwatch.StartNew();

                foreach (var file in fileBrowser.FileNames)
                {
                    var temp = new DataLog(file);

                    timeArray.Add(new DateTimePoint(temp.DateTimeCreated, 1));
                    DataVM.DataLogs.Add(temp);
                }

                timer.Stop();
                Console.WriteLine("Parsing complete. {0}ms", timer.ElapsedMilliseconds);

                TimelineVM.DataTimes.AddRange(timeArray);

                DataChartVisible = Visibility.Visible;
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
                var timer = Stopwatch.StartNew();

                foreach (var file in fileBrowser.FileNames)
                {
                    var temp = new UltraLog(file);

                    timeArray.Add(new DateTimePoint(temp.DateTimeCreated, 0));
                    UltraVM.UltraLogs.Add(temp);
                }

                timer.Stop();
                Console.WriteLine("Parsing complete. {0}ms", timer.ElapsedMilliseconds);

                TimelineVM.UltraTimes.AddRange(timeArray);

                UltraChartVisible = Visibility.Visible;
            }
        }

    }
}
