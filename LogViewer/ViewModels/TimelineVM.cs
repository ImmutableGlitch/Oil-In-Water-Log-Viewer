using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Defaults;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.Windows;

namespace LogViewer.ViewModels
{
    class TimelineVM : BaseChartVM
    {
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

        public ScatterSeries SpectraSeries
        {
            get { return _spectraSeries; }
            private set
            {
                _spectraSeries = value;
                RaisePropertyChanged("SpectraSeries");
            }
        }

        public ScatterSeries MicroSeries
        {
            get { return _microSeries; }
            private set
            {
                _microSeries = value;
                RaisePropertyChanged("MicroSeries");
            }
        }

        public ScatterSeries DataSeries
        {
            get { return _dataSeries; }
            private set
            {
                _dataSeries = value;
                RaisePropertyChanged("DataSeries");
            }
        }

        public ScatterSeries UltraSeries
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

                if(SpectraSeries == null)
                {
                    SpectraSeries = CreateSeriesData("Spectra", SpectraTimes);
                    SeriesCollection.Add(SpectraSeries);
                }
                else
                {
                    SpectraSeries.Values = _spectraTimes.AsChartValues();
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
                    MicroSeries = CreateSeriesData("Microscopy", MicroTimes);
                    SeriesCollection.Add(MicroSeries);
                }
                else
                {
                    MicroSeries.Values = _microTimes.AsChartValues();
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
                    DataSeries = CreateSeriesData("Data", DataTimes);
                    SeriesCollection.Add(DataSeries);
                }
                else
                {
                    DataSeries.Values = _dataTimes.AsChartValues();
                }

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
                    UltraSeries = CreateSeriesData("Ultrasonic", UltraTimes);
                    SeriesCollection.Add(UltraSeries);
                }
                else
                {
                    UltraSeries.Values = _ultraTimes.AsChartValues();
                }

                ResetZoom();
            }
        }

        #endregion

        #region Private Fields

        ScatterSeries _spectraSeries;
        ScatterSeries _microSeries;
        ScatterSeries _dataSeries;
        ScatterSeries _ultraSeries;

        List<Point> _spectraTimes;
        List<Point> _microTimes;
        List<Point> _dataTimes;
        List<Point> _ultraTimes;

        #endregion

        public TimelineVM(MainWindowVM parent)
        {
            _parent = parent; // Provide access to parent ViewModel

            ResetZoom();

            TitleX = "Date / Time";
            TitleY = "";

            LabelsY = new List<string> { "Ultrasonic", "Data", "Microscopy", "Spectra" };

            Tooltip = new DefaultTooltip();
            LegendLoc = LegendLocation.None;

            ZoomType = ZoomingOptions.None;
            PanType  = PanningOptions.X;

            UsingTimeAxis = true;
            SetDayView();

            SeriesCollection = new SeriesCollection
            {
                Configuration = Mappers.Xy<Point>()
                        .X(value => value.X)
                        .Y(value => value.Y)
            };
        }

        private ScatterSeries CreateSeriesData(string seriesTitle, List<Point> points)
        {
            var newSeries = new ScatterSeries
            {
                Title = seriesTitle,
                Values = points.AsChartValues(),
                MinPointShapeDiameter = 2,
                MaxPointShapeDiameter = 10,
                DataLabels = false
            };

            return newSeries;
        }

        public override void ResetZoom()
        {
            MinX = Auto;
            MaxX = Auto;
            MinY = 0;
            MaxY = 3;

            // Allow view to range from 5 min to 12 hours
            MinRangeX = TimeSpan.FromMinutes(5).Ticks;
            MaxRangeX = TimeSpan.FromDays(0.5).Ticks;
            MinRangeY = Auto;
            MaxRangeY = Auto;
        }

        public override void ShowFilters()
        {
            throw new NotImplementedException();
        }

        public override void PlotData()
        {
            throw new NotImplementedException();
        }
    }
}
