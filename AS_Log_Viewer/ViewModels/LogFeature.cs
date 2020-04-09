using LogViewer.Helper;

namespace LogViewer.ViewModels
{
    class LogFeature : Bindable
    {
        #region Public Properties

        /// <summary>
        /// The name of the feature
        /// </summary>
        public string FeatureName { get; }
        /// <summary>
        /// Allow plotting of this feature if selected
        /// </summary>
        public bool FeatureSelected
        {
            get { return _selected; }
            set
            {
                _selected = value;
                RaisePropertyChanged("FeatureSelected");
            }
        }
        /// <summary>
        /// Allow selection of this feature if enabled
        /// </summary>
        public bool FeatureEnabled
        {
            get { return _enabled; }
            set
            {
                _enabled = value;
                RaisePropertyChanged("FeatureEnabled");
            }
        }

        #endregion

        #region Private Fields

        private bool _selected;
        private bool _enabled;

        #endregion

        public LogFeature(string featureName, bool featureSelected)
        {
            FeatureName = featureName;
            FeatureSelected = featureSelected;
            FeatureEnabled = false;
        }
    }
}
