using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogViewer.Models
{
    public abstract class BaseLog
    {

        public abstract DateTime DateTimeCreated { get; set; }

        public BaseLog()
        {

        }

        abstract public bool ParseFile();
    }
}
