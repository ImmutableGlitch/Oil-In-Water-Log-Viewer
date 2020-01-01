using System;
using System.Windows.Media;

namespace LogViewer.Models
{
    public class MicroLog
    {
        #region Properties
        public string FilePath            { get; private set; }
        public DateTime DateTimeCreated   { get; private set; }
        public PointCollection DataPoints { get; private set; }

        // is distribution or trending?
        #endregion

        public MicroLog(string filePath)
        {
            FilePath = filePath;
            DataPoints = new PointCollection();
            ParseMicroFile();
        }

        public void ParseMicroFile()
        {

        }

    }
}
