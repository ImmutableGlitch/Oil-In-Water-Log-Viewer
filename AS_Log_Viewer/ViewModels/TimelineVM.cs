using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Defaults;
using LiveCharts.Geared;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using LogViewer.Helper;
using LogViewer.Views;
using System;
using System.Collections.Generic;
using System.Windows;

namespace LogViewer.ViewModels
{
    class TimelineVM : BaseChartVM
    {
        #region Commands

        public RelayCommand UpdatePlotRangeCommand { get { return new RelayCommand(UpdatePlotRange); } }
        
        #endregion

        #region Public Properties

        public CartesianMapper<DateTimePoint> MapperConfig
        {
            get
            {
                return Mappers.Xy<DateTimePoint>()
              .X(val => val.DateTime.Ticks)
              .Y(val => val.Value);
            }
        }
        public double SectionMin
        {
            get { return _sectionMin; }
            set
            {
                // if range is more than 30 minutes using latest value
                if (_sectionMax - value > _minRange)
                {
                    // Called only when section for min range is dragged
                    _sectionMin = value;
                    RaisePropertyChanged("SectionMin");

                    // Update SectionMiddle directly without using setter methods
                    _sectionMiddle = value;
                    RaisePropertyChanged("SectionMiddle");

                    SectionMiddleWidth = _sectionMax - _sectionMin;
                }
            }
        }

        public double SectionMax
        {
            get { return _sectionMax; }
            set
            {
                // if range is more than 30 minutes using latest value
                if (value - _sectionMin > _minRange)
                {
                    // Called only when section for max range is dragged
                    _sectionMax = value;
                    RaisePropertyChanged("SectionMax");

                    SectionMiddleWidth = _sectionMax - _sectionMin;
                }
            }
        }

        public double SectionMiddle
        {
            get { return _sectionMiddle; }
            set
            {
                // Called only when section for pan range is dragged
                _sectionMiddle = value;
                RaisePropertyChanged("SectionMiddle");

                // Update SectionMin and SectionMax directly without using setter methods
                _sectionMin = value;
                _sectionMax = value + _sectionMiddleWidth;
                RaisePropertyChanged("SectionMin");
                RaisePropertyChanged("SectionMax");
            }
        }

        public double SectionMiddleWidth
        {
            get { return _sectionMiddleWidth; }
            set
            {
                _sectionMiddleWidth = value;
                RaisePropertyChanged("SectionMiddleWidth");
            }
        }

        public GScatterSeries SpectraSeries
        {
            get { return _spectraSeries; }
            private set
            {
                _spectraSeries = value;
                RaisePropertyChanged("SpectraSeries");
            }
        }

        public GScatterSeries MicroSeries
        {
            get { return _microSeries; }
            private set
            {
                _microSeries = value;
                RaisePropertyChanged("MicroSeries");
            }
        }

        public GScatterSeries DataSeries
        {
            get { return _dataSeries; }
            private set
            {
                _dataSeries = value;
                RaisePropertyChanged("DataSeries");
            }
        }

        public GScatterSeries UltraSeries
        {
            get { return _ultraSeries; }
            private set
            {
                _ultraSeries = value;
                RaisePropertyChanged("UltraSeries");
            }
        }

        public List<Point> SpectraTimes
        {
            get { return _spectraTimes; }
            set
            {
                _spectraTimes = value;

                if (SpectraSeries == null)
                {
                    SpectraSeries = CreateSeriesData("SpectraTimes", SpectraTimes);
                    SeriesCollection.Add(SpectraSeries);
                }
                else
                {
                    SpectraSeries.Values = _spectraTimes.AsGearedValues();
                }

                ResetZoom();
            }
        }

        public List<Point> MicroTimes
        {
            get { return _microTimes; }
            set
            {
                _microTimes = value;

                if (MicroSeries == null)
                {
                    MicroSeries = CreateSeriesData("MicroscopyTimes", MicroTimes);
                    SeriesCollection.Add(MicroSeries);
                }
                else
                {
                    MicroSeries.Values = _microTimes.AsGearedValues();
                }

                ResetZoom();
            }
        }

        public List<Point> DataTimes
        {
            get { return _dataTimes; }
            set
            {
                _dataTimes = value;

                if (DataSeries == null)
                {
                    DataSeries = CreateSeriesData("DataTimes", DataTimes);
                    SeriesCollection.Add(DataSeries);
                }
                else
                {
                    DataSeries.Values = _dataTimes.AsGearedValues();
                }

                CalculateSectionPositions(_dataTimes);
                UpdatePlotRange(); // Use default position of section as the plot range
                ResetZoom();
            }
        }

        public List<Point> UltraTimes
        {
            get { return _ultraTimes; }
            set
            {
                _ultraTimes = value;

                if (UltraSeries == null)
                {
                    UltraSeries = CreateSeriesData("UltrasonicTimes", UltraTimes);
                    SeriesCollection.Add(UltraSeries);
                }
                else
                {
                    UltraSeries.Values = _ultraTimes.AsGearedValues();
                }

                ResetZoom();
            }
        }

        #endregion

        #region Private Fields

        double _sectionMin;
        double _sectionMax;
        double _sectionMiddle;
        double _sectionMiddleWidth;

        double _minRange = TimeSpan.FromMinutes(30).Ticks;

        GScatterSeries _spectraSeries;
        GScatterSeries _microSeries;
        GScatterSeries _dataSeries;
        GScatterSeries _ultraSeries;

        List<Point> _spectraTimes;
        List<Point> _microTimes;
        List<Point> _dataTimes;
        List<Point> _ultraTimes;

        #endregion

        public TimelineVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;
            SeriesCollection = new SeriesCollection
            {
                Configuration = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y)
            };

            Tooltip = new TimeSeriesTooltip();
            ((TimeSeriesTooltip)(Tooltip)).SelectionMode = TooltipSelectionMode.OnlySender;

            TitleX = "Time";
            TitleY = "";

            LabelsY = new List<string> { "Ultrasonic", "Data", "Microscopy", "Spectra" };

            LegendLoc = LegendLocation.None;
            ZoomingMode = ZoomingOptions.X;
            PanningMode = PanningOptions.X;

            UsingTimeAxis = true;

            MinRangeX = TimeSpan.FromMinutes(5).Ticks; // Max zoom to show 5 minute range
            MaxRangeX = Auto;
            MinRangeY = Auto;
            MaxRangeY = Auto;

            ResetZoom();
        }

        private GScatterSeries CreateSeriesData(string seriesTitle, List<Point> points)
        {
            var newSeries = new GScatterSeries
            {
                Title = seriesTitle,
                Values = points.AsGearedValues(),
                MinPointShapeDiameter = 2,
                MaxPointShapeDiameter = 10,
                DataLabels = false
            };

            return newSeries;
        }

        private void CalculateSectionPositions(List<Point> points)
        {
            double minPoint = double.MaxValue;
            double maxPoint = double.MinValue;

            // Determine the min and max point
            for (int i = 0; i < points.Count; i++)
            {
                minPoint = points[i].X < minPoint ? points[i].X : minPoint;
                maxPoint = points[i].X > maxPoint ? points[i].X : maxPoint;
            }

            double delta = maxPoint - minPoint;

            // Update the section properties directly without using setter methods
            _sectionMin = minPoint + (delta * 0.4);
            _sectionMax = minPoint + (delta * 0.6);
            _sectionMiddle = SectionMin;
            _sectionMiddleWidth = SectionMax - SectionMin;

            RaisePropertyChanged("SectionMin");
            RaisePropertyChanged("SectionMax");
            RaisePropertyChanged("SectionMiddle");
            RaisePropertyChanged("SectionMiddleWidth");
        }

        public override void ResetZoom()
        {
            if (UsingTimeAxis) SetMonthView(); // Setting large range before zoom reset will improve performance

            MinX = Auto;
            MaxX = Auto;
            MinY = 0;
            MaxY = 3;
        }

        private void UpdatePlotRange()
        {
            _parentVM.MinPlotDate = SectionMin;
            _parentVM.MaxPlotDate = SectionMax;

            _parentVM.OnPlotRangeChanged();
        }

        public override void ShowFlyout()
        {
            throw new NotImplementedException();
        }

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
