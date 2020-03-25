using LogViewer.Helper;
using LogViewer.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace LogViewer.ViewModels
{
    class MainWindowVM : Bindable
    {
        /* TODO:
         * 
         * Full Parse and validation of each Log type!
         * Validate imported logs as correct type
         * Toggle command availability during tasks
         */

        #region Events
        
        public delegate void PlotRangeChangedEventHandler(object source, EventArgs args);
        public event PlotRangeChangedEventHandler PlotRangeChanged;

        public virtual void OnPlotRangeChanged()
        {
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

        public bool ConsoleFlyoutVisible
        {
            get { return _consoleFlyoutVisible; }
            set
            {
                _consoleFlyoutVisible = value;
                RaisePropertyChanged("ConsoleFlyoutVisible");
            }
        }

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

        SpectraVM _spectraVM;
        MicroVM _microVM;
        DataVM _dataVM;
        UltraVM _ultraVM;
        TimelineVM _timelineVM;

        Visibility _spectraChartVisible = Visibility.Collapsed;
        Visibility _microChartVisible = Visibility.Collapsed;
        Visibility _dataChartVisible = Visibility.Collapsed;
        Visibility _ultraChartVisible = Visibility.Collapsed;
        Visibility _timeChartVisible = Visibility.Collapsed;

        bool _consoleFlyoutVisible = false;

        double _minPlotDate;
        double _maxPlotDate;

        readonly OpenFileDialog fileBrowser = new OpenFileDialog
        {
            Multiselect = true
        };

        #endregion

        public MainWindowVM()
        {
            TimelineVM = new TimelineVM(this);
            SpectraVM  = new SpectraVM(this);  PlotRangeChanged += SpectraVM.OnPlotRangeChanged;
            MicroVM    = new MicroVM(this);    PlotRangeChanged += MicroVM.OnPlotRangeChanged;
            DataVM     = new DataVM(this);     PlotRangeChanged += DataVM.OnPlotRangeChanged;
            UltraVM    = new UltraVM(this);    PlotRangeChanged += UltraVM.OnPlotRangeChanged;

            AutoLoadDataFiles();
        }

        private void AutoLoadDataFiles()
        {
            DataVM.Logs.Clear();
            var timeArray = new List<Point>();
            DataLog temp;

            var FileNames = new List<string>()
            {
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\28_Feb_19-12_00_00_Thu_OIW_Data.csv",
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\01_Feb_19-00_00_00_Fri_OIW_Data.csv",
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\01_Feb_19-12_00_00_Fri_OIW_Data.csv",
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\10_Feb_19-00_00_00_Sun_OIW_Data.csv",
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\10_Feb_19-12_00_00_Sun_OIW_Data.csv",
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\10_Mar_19-00_00_00_Sun_OIW_Data.csv",
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\10_Mar_19-12_00_00_Sun_OIW_Data.csv",
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\21_Feb_19-00_00_00_Thu_OIW_Data.csv",
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\21_Feb_19-12_00_00_Thu_OIW_Data.csv",
                @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\huskey data logs\Small selection\28_Feb_19-00_00_00_Thu_OIW_Data.csv"
            };

            foreach (var file in FileNames)
            {
                temp = new DataLog(file);

                if (temp.ParseFile()) // if log was parsed without errors
                {
                    timeArray.Add(new Point(temp.DateTimeCreated.Ticks, 1));
                    DataVM.Logs.Add(temp);
                }
            }

            DataVM.Logs.Sort((x, y) => ((DataLog)x).DateTimeCreated.CompareTo(((DataLog)y).DateTimeCreated));

            TimelineVM.DataTimes = timeArray;
            TimeChartVisible = Visibility.Visible;
            DataChartVisible = Visibility.Visible;
        }

        private void LoadSpectraFile()
        {
            if (fileBrowser.ShowDialog() == true)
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
                TimeChartVisible = Visibility.Visible;
                SpectraChartVisible = Visibility.Visible;
            }
        }

        private void LoadMicroFile()
        {
            if (fileBrowser.ShowDialog() == true)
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
                TimeChartVisible = Visibility.Visible;
                MicroChartVisible = Visibility.Visible;
            }
        }

        private void LoadDataFile()
        {
            if (fileBrowser.ShowDialog() == true)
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
                TimeChartVisible = Visibility.Visible;
                DataChartVisible = Visibility.Visible;
            }
        }

        private void LoadUltraFile()
        {
            if (fileBrowser.ShowDialog() == true)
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
                TimeChartVisible = Visibility.Visible;
                UltraChartVisible = Visibility.Visible;
            }
        }
    }
}
