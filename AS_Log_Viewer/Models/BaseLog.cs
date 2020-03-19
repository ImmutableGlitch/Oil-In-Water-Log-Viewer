using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogViewer.Models
{
    public abstract class BaseLog
    {
        public BaseLog()
        {

        }

        abstract public bool ParseFile();
    }
}
