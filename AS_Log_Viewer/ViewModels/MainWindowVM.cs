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
            if (fileBrowser.ShowDialog() == true)
            {
                if (fileBrowser.FileNames.Length > 1)
                {
                    SpectraVM.Logs.Clear();
                    var timeArray = new List<Point>();

                    App.GlobalConsole.WriteOutput("Starting to parse " + fileBrowser.FileNames.Length + " files...\n", Colors.Gold);

                    foreach (var file in fileBrowser.FileNames)
                    {
                        var temp = new SpectraLog(file);

                        if (temp.ParseFile()) // if log was parsed without errors
                        {
                            timeArray.Add(new Point(temp.DateTimeCreated.Ticks, 3));
                            SpectraVM.Logs.Add(temp);
                        }
                    }

                    SpectraVM.Logs.Sort((x, y) => ((SpectraLog)x).DateTimeCreated.CompareTo(((SpectraLog)y).DateTimeCreated));
                    App.GlobalConsole.WriteOutput("Parsing completed.\n", Colors.Gold);

                    TimelineVM.SpectraTimes = timeArray;

                    WindowCmdTimelineEnabled = true;
                    WindowCmdSpectraEnabled  = true;

                    TimeChartVisible    = Visibility.Visible;
                    SpectraChartVisible = Visibility.Visible;
                }
                else
                {
                    MessageBox.Show("Please import more than one file");
                }
            }
        }

        private void LoadMicroFile()
        {
            if (fileBrowser.ShowDialog() == true)
            {
                if (fileBrowser.FileNames.Length > 1)
                {
                    MicroVM.Logs.Clear();
                    var timeArray = new List<Point>();

                    App.GlobalConsole.WriteOutput("Starting to parse " + fileBrowser.FileNames.Length + " files...\n", Colors.Gold);

                    foreach (var file in fileBrowser.FileNames)
                    {
                        var temp = new MicroLog(file);

                        if (temp.ParseFile()) // if log was parsed without errors
                        {
                            timeArray.Add(new Point(temp.DateTimeCreated.Ticks, 2));
                            MicroVM.Logs.Add(temp);
                        }
                    }

                    MicroVM.Logs.Sort((x, y) => ((MicroLog)x).DateTimeCreated.CompareTo(((MicroLog)y).DateTimeCreated));
                    App.GlobalConsole.WriteOutput("Parsing completed.\n", Colors.Gold);

                    TimelineVM.MicroTimes = timeArray;

                    WindowCmdTimelineEnabled = true;
                    WindowCmdMicroEnabled    = true;

                    TimeChartVisible  = Visibility.Visible;
                    MicroChartVisible = Visibility.Visible;
                }
                else
                {
                    MessageBox.Show("Please import more than one file");
                }
            }
        }

        private void LoadDataFile()
        {
            if (fileBrowser.ShowDialog() == true)
            {
                if (fileBrowser.FileNames.Length > 1)
                {
                    DataVM.Logs.Clear();
                    var timeArray = new List<Point>();
                    DataLog temp;

                    App.GlobalConsole.WriteOutput("Starting to parse " + fileBrowser.FileNames.Length + " files...\n", Colors.Gold);

                    foreach (var file in fileBrowser.FileNames)
                    {
                        temp = new DataLog(file);

                        if (temp.ParseFile()) // if log was parsed without errors
                        {
                            timeArray.Add(new Point(temp.DateTimeCreated.Ticks, 1));
                            DataVM.Logs.Add(temp);
                        }
                    }

                    DataVM.Logs.Sort((x, y) => ((DataLog)x).DateTimeCreated.CompareTo(((DataLog)y).DateTimeCreated));
                    App.GlobalConsole.WriteOutput("Parsing completed.\n", Colors.Gold);

                    TimelineVM.DataTimes = timeArray;

                    WindowCmdTimelineEnabled = true;
                    WindowCmdDataEnabled     = true;

                    TimeChartVisible = Visibility.Visible;
                    DataChartVisible = Visibility.Visible;
                }
                else
                {
                    MessageBox.Show("Please import more than one file");
                }
            }
        }

        private void LoadUltraFile()
        {
            if (fileBrowser.ShowDialog() == true)
            {
                if (fileBrowser.FileNames.Length > 1)
                {
                    UltraVM.Logs.Clear();
                    var timeArray = new List<Point>();

                    App.GlobalConsole.WriteOutput("Starting to parse " + fileBrowser.FileNames.Length + " files...\n", Colors.Gold);

                    foreach (var file in fileBrowser.FileNames)
                    {
                        var temp = new UltraLog(file);

                        if (temp.ParseFile()) // if log was parsed without errors
                        {
                            timeArray.Add(new Point(temp.DateTimeCreated.Ticks, 0));
                            UltraVM.Logs.Add(temp);
                        }
                    }

                    UltraVM.Logs.Sort((x, y) => ((UltraLog)x).DateTimeCreated.CompareTo(((UltraLog)y).DateTimeCreated));
                    App.GlobalConsole.WriteOutput("Parsing completed.\n", Colors.Gold);

                    TimelineVM.UltraTimes = timeArray;

                    WindowCmdTimelineEnabled = true;
                    WindowCmdUltraEnabled    = true;

                    TimeChartVisible  = Visibility.Visible;
                    UltraChartVisible = Visibility.Visible;
                }
                else
                {
                    MessageBox.Show("Please import more than one file");
                }
            }
        }
    }
}
