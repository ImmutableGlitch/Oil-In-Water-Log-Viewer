using LogViewer.Helper;
using LogViewer.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace LogViewer.ViewModels
{
    class MainWindowVM : Bindable
    {
        #region Events
        
        public delegate void PlotRangeChangedEventHandler(object source, EventArgs args);
        public event PlotRangeChangedEventHandler PlotRangeChanged;

        public virtual void OnPlotRangeChanged()
        {
            // TODO: use BackgroundWorker
            PlotRangeChanged?.Invoke(this, EventArgs.Empty);
        }

        #endregion

        #region Commands

        public RelayCommand LoadSpectraFileCommand { get { return new RelayCommand(LoadSpectraFile); } }
        public RelayCommand LoadMicroFileCommand { get { return new RelayCommand(LoadMicroFile); } }
        public RelayCommand LoadDataFileCommand { get { return new RelayCommand(LoadDataFile); } }
        public RelayCommand LoadUltraFileCommand { get { return new RelayCommand(LoadUltraFile); } }

        #endregion

        #region Public Properties

        #region View Models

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

        #region Console and Chart visibility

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

        public bool WindowCmdSpectraEnabled
        {
            get { return _windowCmdSpectraEnabled; }
            set
            {
                _windowCmdSpectraEnabled = value;
                RaisePropertyChanged("WindowCmdSpectraEnabled");
            }
        }

        public bool WindowCmdMicroEnabled
        {
            get { return _windowCmdMicroEnabled; }
            set
            {
                _windowCmdMicroEnabled = value;
                RaisePropertyChanged("WindowCmdMicroEnabled");
            }
        }

        public bool WindowCmdDataEnabled
        {
            get { return _windowCmdDataEnabled; }
            set
            {
                _windowCmdDataEnabled = value;
                RaisePropertyChanged("WindowCmdDataEnabled");
            }
        }

        public bool WindowCmdUltraEnabled
        {
            get { return _windowCmdUltraEnabled; }
            set
            {
                _windowCmdUltraEnabled = value;
                RaisePropertyChanged("WindowCmdUltraEnabled");
            }
        }

        public bool WindowCmdTimelineEnabled
        {
            get { return _windowCmdTimelineEnabled; }
            set
            {
                _windowCmdTimelineEnabled = value;
                RaisePropertyChanged("WindowCmdTimelineEnabled");
            }
        }

        public bool ConsoleFlyoutVisible
        {
            get { return _consoleFlyoutVisible; }
            set
            {
                _consoleFlyoutVisible = value;
                RaisePropertyChanged("ConsoleFlyoutVisible");
            }
        }

        #endregion

        public double MinPlotDate
        {
            get { return _minPlotDate; }
            set
            {
                _minPlotDate = value;
                RaisePropertyChanged("MinPlotDate");
            }
        }

        public double MaxPlotDate
        {
            get { return _maxPlotDate; }
            set
            {
                _maxPlotDate = value;
                RaisePropertyChanged("MaxPlotDate");
            }
        }

        #endregion

        #region Private Fields

        SpectraVM  _spectraVM;
        MicroVM    _microVM;
        DataVM     _dataVM;
        UltraVM    _ultraVM;
        TimelineVM _timelineVM;

        enum LogType
        {
            Spectra,
            Micro,
            Data,
            Ultra
        }

        Visibility _spectraChartVisible = Visibility.Collapsed;
        Visibility _microChartVisible   = Visibility.Collapsed;
        Visibility _dataChartVisible    = Visibility.Collapsed;
        Visibility _ultraChartVisible   = Visibility.Collapsed;
        Visibility _timeChartVisible    = Visibility.Collapsed;

        bool _windowCmdSpectraEnabled  = false;
        bool _windowCmdMicroEnabled    = false;
        bool _windowCmdDataEnabled     = false;
        bool _windowCmdUltraEnabled    = false;
        bool _windowCmdTimelineEnabled = false;

        bool _consoleFlyoutVisible = false;

        double _minPlotDate;
        double _maxPlotDate;

        readonly OpenFileDialog fileBrowser = new OpenFileDialog
        {
            Multiselect = true,
            Filter = "CSV files (*.csv)|*.csv"
        };

        #endregion

        public MainWindowVM()
        {
            TimelineVM = new TimelineVM(this);
            SpectraVM  = new SpectraVM(this);  PlotRangeChanged += SpectraVM.OnPlotRangeChanged;
            MicroVM    = new MicroVM(this);    PlotRangeChanged += MicroVM.OnPlotRangeChanged;
            DataVM     = new DataVM(this);     PlotRangeChanged += DataVM.OnPlotRangeChanged;
            UltraVM    = new UltraVM(this);    PlotRangeChanged += UltraVM.OnPlotRangeChanged;
        }

        #region BackgroundWorker methods

        private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
        }

        private void Worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
        }

        private void Worker_DoWork(object sender, DoWorkEventArgs e)
        {
        }

        //private void LoadSpectraFile()
        //{
        //    if (fileBrowser.ShowDialog() == true)
        //    {

        //        BackgroundWorker worker = new BackgroundWorker
        //        {
        //            WorkerReportsProgress = true
        //        };

        //        worker.DoWork += Worker_DoWork; ;
        //        worker.ProgressChanged += Worker_ProgressChanged;
        //        worker.RunWorkerCompleted += Worker_RunWorkerCompleted;
        //        worker.RunWorkerAsync();

        //        SpectraVM.Logs.Clear();
        //        App.GlobalConsole.WriteOutput("Starting to parse " + fileBrowser.FileNames.Length + " files...\n", Colors.Gold);

        //        var timeArray = new List<Point>();

        //        foreach (var file in fileBrowser.FileNames)
        //        {
        //            var temp = new SpectraLog(file);

        //            if (temp.ParseFile()) // if log was parsed without errors
        //            {
        //                timeArray.Add(new Point(temp.DateTimeCreated.Ticks, 3));
        //                SpectraVM.Logs.Add(temp);
        //            }
        //        }

        //        SpectraVM.Logs.Sort((x, y) => ((SpectraLog)x).DateTimeCreated.CompareTo(((SpectraLog)y).DateTimeCreated));
        //        TimelineVM.SpectraTimes = timeArray; // might need passed out

        //        App.GlobalConsole.WriteOutput("Parsing completed.\n", Colors.Gold);

        //        TimeChartVisible = Visibility.Visible;
        //        SpectraChartVisible = Visibility.Visible;
        //    }
        //}

        #endregion

        private void LoadSpectraFile()
        {
            if (FileImport(SpectraVM, LogType.Spectra))
            {
                WindowCmdSpectraEnabled = true;
                SpectraChartVisible = Visibility.Visible;
            }
        }

        private void LoadMicroFile()
        {
            if (FileImport(MicroVM, LogType.Micro))
            {
                WindowCmdMicroEnabled = true;
                MicroChartVisible = Visibility.Visible;
            }
        }

        private void LoadDataFile()
        {
            if (FileImport(DataVM, LogType.Data))
            {
                WindowCmdDataEnabled = true;
                DataChartVisible = Visibility.Visible;
            }
        }

        private void LoadUltraFile()
        {
            if (FileImport(UltraVM, LogType.Ultra))
            {
                WindowCmdUltraEnabled = true;
                UltraChartVisible = Visibility.Visible;
            }
        }

        private bool FileImport(BaseChartVM viewModel, LogType logType)
        {
            if (fileBrowser.ShowDialog() == true)
            {
                if (fileBrowser.FileNames.Length > 1)
                {
                    viewModel.Logs.Clear();
                    var timeArray = new List<Point>();
                    BaseLog tempLog;
                    byte yPos;

                    App.GlobalConsole.WriteOutput("Starting to parse " + fileBrowser.FileNames.Length + " files...\n", Colors.Gold);

                    foreach (var file in fileBrowser.FileNames)
                    {
                        switch (logType)
                        {
                            case LogType.Spectra:
                                tempLog = new SpectraLog(file);
                                yPos = 3;
                                break;
                            case LogType.Micro:
                                tempLog = new MicroLog(file);
                                yPos = 2;
                                break;
                            case LogType.Data:
                                tempLog = new DataLog(file);
                                yPos = 1;
                                break;
                            case LogType.Ultra:
                                tempLog = new UltraLog(file);
                                yPos = 0;
                                break;
                            default:
                                tempLog = new SpectraLog(file);
                                yPos = 3;
                                break;
                        }

                        if (tempLog.ParseFile()) // if log was parsed without errors
                        {
                            timeArray.Add(new Point(tempLog.DateTimeCreated.Ticks, yPos)); // Add data point to the timeline
                            viewModel.Logs.Add(tempLog); // Add the log to its matching view model
                        }
                    }

                    viewModel.Logs.Sort((x, y) => x.DateTimeCreated.CompareTo(y.DateTimeCreated)); // sort logs by time
                    App.GlobalConsole.WriteOutput("Parsing completed.\n", Colors.Gold);

                    if (timeArray.Count > 0) // if any logs were successfully parsed
                    {
                        switch (logType) // overwrite the timeline data points
                        {
                            case LogType.Spectra:
                                TimelineVM.SpectraTimes = timeArray;
                                break;
                            case LogType.Micro:
                                TimelineVM.MicroTimes = timeArray;
                                break;
                            case LogType.Data:
                                TimelineVM.DataTimes = timeArray;
                                break;
                            case LogType.Ultra:
                                TimelineVM.UltraTimes = timeArray;
                                break;
                        }

                        WindowCmdTimelineEnabled = true; // enable the right window command to toggle timeline visibility
                        TimeChartVisible = Visibility.Visible; // show the timeline chart
                        return true;
                    }
                    else
                        MessageBox.Show("No logs were parsed");
                }
                else
                    MessageBox.Show("Please import more than one file");
            }

            return false;
        }

    }
}
