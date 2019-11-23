using System;
using System.Windows.Input;

namespace LogViewer.ViewModels
{
    class RelayCommand : ICommand
    {
        /// <summary>
        /// Action to be performed
        /// </summary>
        public Action Action { get; set; }
        private bool _isEnabled = true;
        public event EventHandler CanExecuteChanged;

        /// <summary>
        /// Toggle the command's ability to be executed
        /// </summary>
        public bool IsEnabled
        {
            get { return _isEnabled; }
            set { _isEnabled = value; CanExecuteChanged?.Invoke(this, EventArgs.Empty); }
        }

        /// <summary>
        /// Create a new Command
        /// </summary>
        /// <param name="action"></param>
        public RelayCommand(Action action)
        {
            Action = action;
        }

        /// <summary>
        /// Execute the command
        /// </summary>
        /// <param name="parameter"></param>
        public void Execute(object parameter)
        {
            Action?.Invoke();
        }

        /// <summary>
        /// Check if command can be executed
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool CanExecute(object parameter)
        {
            return IsEnabled;
        }
    }
}
