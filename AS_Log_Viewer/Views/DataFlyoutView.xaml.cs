using System;
using System.Collections.Generic;
using System.Linq;
using LiveCharts.Geared;
using System.Windows;
using System.Windows.Controls;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for DataFlyoutView.xaml
    /// </summary>
    public partial class DataFlyoutView : UserControl
    {
        public DataFlyoutView()
        {
            InitializeComponent();
        }

        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            ItemSelection(true);
        }

        private void SelectNone_Click(object sender, RoutedEventArgs e)
        {
            ItemSelection(false);
        }

        private void ItemSelection(bool select)
        {
            if (LogList.Items != null)
            {
                var newValue = select == true ? Visibility.Visible : Visibility.Hidden;

                for (int i = 0; i < LogList.Items.Count; i++)
                {
                    ((GLineSeries)LogList.Items[i]).Visibility = newValue;
                }

                //foreach (var item in (ObservableCollection<SeriesFilter>)LogList.ItemsSource)
                //{
                //    item.ShowSeries = select;
                //}
            }
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Console.WriteLine("\n\tSelection has changed...");

            //var list = (ListBox)sender;

            //if (list.SelectedItems.Count > 0)
            //{
            //    foreach (var item in list.SelectedItems)
            //    {
            //        var series = item as LineSeries;
            //        Console.WriteLine("Selected item is {0}", series.Title);
            //    }
            //}
        }
    }
}
