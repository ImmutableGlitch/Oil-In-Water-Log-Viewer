using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogViewer.Models
{
    /// <summary>
    /// Abstract Class used to parse analyser log files into memory
    /// </summary>
    public abstract class BaseLog
    {

        public abstract DateTime DateTimeCreated { get; set; }

        public BaseLog()
        {

        }

        /// <summary>
        /// Attempts to parse a log file.
        /// </summary>
        /// <returns>Returns true if parsing was successful</returns>
        abstract public bool ParseFile();
    }
}
