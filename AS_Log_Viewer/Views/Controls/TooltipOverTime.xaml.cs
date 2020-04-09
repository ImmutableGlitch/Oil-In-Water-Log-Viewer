using System.ComponentModel;
using LiveCharts;
using LiveCharts.Wpf;

namespace LogViewer.Views.Controls
{
    /// <summary>
    /// Interaction logic for TooltipOverTime.xaml
    /// </summary>
    public partial class TooltipOverTime : IChartTooltip
    {
        private TooltipData _data;
        public event PropertyChangedEventHandler PropertyChanged;

        public TooltipOverTime()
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
