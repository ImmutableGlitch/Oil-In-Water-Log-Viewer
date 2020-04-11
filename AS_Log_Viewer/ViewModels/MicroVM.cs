using System.Windows;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using LogViewer.Models;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using LiveCharts.Geared;
using System;
using LogViewer.Views.Controls;

namespace LogViewer.ViewModels
{
    class MicroVM : BaseChartVM
    {
        #region Public Properties

        public bool MicroFlyoutVisible
        {
            get { return _microFlyoutVisible; }
            set
            {
                _microFlyoutVisible = value;
                RaisePropertyChanged("MicroFlyoutVisible");
            }
        }

        public string OptionsButton { get { return "Microscopy Log Options"; } }

        #endregion

        #region Private Fields

        bool _microFlyoutVisible = false;

        #endregion

        public MicroVM(MainWindowVM parentVM)
        {
            _parentVM = parentVM;

            Logs = new List<BaseLog>();

            LogFeatures = new ObservableCollection<LogFeature>
            {
                new LogFeature("PPM", true),
                new LogFeature("Flu", false),
                new LogFeature("Temperature ºC", false),
                new LogFeature("Gas", false),
                new LogFeature("Oil", false),
            };

            _displayModes.Add("Pie Chart");
            SelectedDisplayMode = DisplayModes[0]; // Over Time
        }

        public override void OnPlotRangeChanged(object source, EventArgs e)
        {
            DeterminePlottableLogs();
            RefreshChartData();
        }

        private void PlotLogFeature(string featureName)
        {
        }

        public override void RefreshChartData()
        {
            SeriesCollection.Clear();

            switch (SelectedDisplayMode)
            {
                case "Over Time":

                    UsingTimeAxis = true;

                    TitleX = "Time";
                    TitleY = "";

                    Tooltip = new TooltipOverTime();
                    ((TooltipOverTime)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;
                    break;

                case "Stacked":

                    UsingTimeAxis = true;

                    TitleX = "24 hours Stacked";
                    TitleY = "";

                    Tooltip = new TooltipStacked();
                    ((TooltipStacked)Tooltip).SelectionMode = TooltipSelectionMode.OnlySender;
                    break;

                case "Pie Chart":
                    break;
            }

            // Plot each selected feature
            foreach (var feature in LogFeatures)
            {
                if (feature.FeatureEnabled && feature.FeatureSelected) PlotLogFeature(feature.FeatureName);
            }

            ResetZoom();
        }

        public override void ResetZoom()
        {
            MinX = Auto;
            MaxX = Auto;

            if (UsingTimeAxis) MaxRangeX = _parentVM.MaxPlotDate - _parentVM.MinPlotDate;

            MinY = 0;
            MaxY = Auto;
        }

        public override void ShowFlyout()
        {
            MicroFlyoutVisible = !MicroFlyoutVisible;
        }

        public override void ValidateFeatures()
        {
            // TODO: Add full microscopy features

            //LogFeatures = new ObservableCollection<LogFeature>
            //{
            //    new LogFeature("PPM", true),
            //    new LogFeature("Flu", false),
            //    new LogFeature("Temperature ºC", false),
            //    new LogFeature("Gas", false),
            //    new LogFeature("Oil", false),
            //};

            switch (SelectedDisplayMode)
            {
                case "Over Time":
                    LogFeatures[0].FeatureEnabled = false;
                    LogFeatures[1].FeatureEnabled = false;
                    LogFeatures[2].FeatureEnabled = false;
                    LogFeatures[3].FeatureEnabled = false;
                    LogFeatures[4].FeatureEnabled = false;
                    break;

                case "Stacked":
                    break;
                
                case "Pie Chart":
                    break;
            }
        }
    }
}
