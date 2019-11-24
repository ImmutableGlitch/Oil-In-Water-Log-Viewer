using System;
using System.Windows.Media;

namespace LogViewer.Models
{
    public class Micro
    {
        #region Properties
        public string FilePath            { get; private set; }
        public DateTime DateTimeCreated   { get; private set; }
        public PointCollection DataPoints { get; private set; }
        #endregion

        public Micro(string filePath)
        {
            FilePath = filePath;
            DataPoints = new PointCollection();
        }

        public void ParseMicroFile()
        {

        }

    }
}
