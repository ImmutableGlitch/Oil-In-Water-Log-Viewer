using System.ComponentModel;
using LiveCharts;
using LiveCharts.Wpf;

namespace LogViewer.Views
{
    /// <summary>
    /// Interaction logic for TimeSeriesTooltip.xaml
    /// </summary>
    public partial class TimeSeriesTooltip : IChartTooltip
    {
        private TooltipData _data;
        public event PropertyChangedEventHandler PropertyChanged;

        public TimeSeriesTooltip()
        {
            InitializeComponent();
            DataContext = this;
        }

        public TooltipData Data
        {
            get { return _data; }
            set
            {
                _data = value;
                OnPropertyChanged("Data");
            }
        }

        public TooltipSelectionMode? SelectionMode { get; set; }

        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
