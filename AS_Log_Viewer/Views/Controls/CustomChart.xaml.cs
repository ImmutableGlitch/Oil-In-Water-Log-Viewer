using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LiveCharts.Dtos;
using LogViewer.ViewModels;

namespace LogViewer.Views.Controls
{
    /// <summary>
    /// Interaction logic for CustomChart.xaml
    /// </summary>
    public partial class CustomChart : UserControl
    {
        BaseChartVM viewModel;
        public CustomChart()
        {
            InitializeComponent();
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            // Give the view model a reference to the Chart
            viewModel = (BaseChartVM)DataContext;
            viewModel.ChartReference = Chart;
        }

        private void Chart_UpdaterTick(object sender)
        {
            viewModel.CalculateSeparatorX();
        }

        private void Chart_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var p = e.GetPosition(this);
            var corePoint = new CorePoint(p.X, p.Y);
            e.Handled = true;

            // left mouse click to zoom in
            if (e.ChangedButton == System.Windows.Input.MouseButton.Left)
            {
                // Double clicking is annoying on laptop so the zoom should be applied multiple times
                for (int i = 0; i < 10; i++)
                {
                    Chart.Model.ZoomIn(corePoint);
                }
            }
            // right mouse click to zoom out
            else if (e.ChangedButton == System.Windows.Input.MouseButton.Right)
            {
                for (int i = 0; i < 10; i++)
                {
                    Chart.Model.ZoomOut(corePoint);
                }
            }
        }
    }
}
