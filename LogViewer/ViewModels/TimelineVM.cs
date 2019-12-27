using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace LogViewer.ViewModels
{
    class TimelineVM : BaseChartVM
    {

        public RelayCommand ClearAllDataCommand { get; private set; }
        public RelayCommand PlotSampleDataCommand { get; private set; }


        ChartValues<DateModel> _spectraTimes;
        ChartValues<DateTimePoint> _microTimes;
        ChartValues<DateTimePoint> _dataTimes;
        ChartValues<DateTimePoint> _ultrasonicTimes;

        private DateTime _initialDateTime;
        private IAxisWindow _selectedWindow;
        public Func<double, string> Formatter { get; set; }

        public TimelineVM()
        {
            InitialDateTime = new DateTime(2019, 7, 1);

            PlotSampleDataCommand = new RelayCommand(PlotSampleData);
            ClearAllDataCommand = new RelayCommand(ClearAllData);


            Formatter = value => new System.DateTime((long)(value * TimeSpan.FromMinutes(15).Ticks)).ToString("t");

            SpectraTimes = new ChartValues<DateModel>
            {
                new DateModel(DateTime.Parse("01/07/2019 00:08:39"), 4),
                new DateModel(DateTime.Parse("01/07/2019 00:17:08"), 4),
                new DateModel(DateTime.Parse("01/07/2019 00:25:37"), 4)
            };
        }

        void PlotSampleData()
        {

        }

        void ClearAllData()
        {
        }

        public ChartValues<DateModel> SpectraTimes
        {
            get { return _spectraTimes; }
            private set
            {
                _spectraTimes = value;
                RaisePropertyChanged("SpectraTimes");
            }
        }

        public ChartValues<DateTimePoint> MicroTimes
        {
            get { return _microTimes; }
            private set
            {
                _microTimes = value;
                RaisePropertyChanged("MicroTimes");
            }
        }

        public IAxisWindow SelectedWindow
        {
            get { return _selectedWindow; }
            set
            {
                _selectedWindow = value;
                RaisePropertyChanged("SelectedWindow");
            }
        }

        public DateTime InitialDateTime
        {
            get { return _initialDateTime; }
            set
            {
                _initialDateTime = value;
                RaisePropertyChanged("InitialDateTime");
            }
        }

    }
}
