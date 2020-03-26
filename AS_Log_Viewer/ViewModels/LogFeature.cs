using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogViewer.ViewModels
{
    class LogFeature
    {
        public string FeatureName { get; }
        public bool IsEnabled { get; set; }

        public LogFeature(string featureName, bool isEnabled)
        {
            FeatureName = featureName;
            IsEnabled = isEnabled;
        }
    }
}
