using System;
using System.IO;
using System.Windows.Media;
using System.Windows;

namespace LogViewer.Models
{
    public class Spectra
    {
        #region Members
        string _FilePath;
        DateTime _DateTimeCreated;
        double _Reading;
        string _ReadingUnits;
        PointCollection _DataPoints;
        #endregion

        public Spectra(string filePath)
        {
            _FilePath = filePath;
            _DataPoints = new PointCollection();
        }

        public void ParseSpectraFile()
        {
            // TODO: Validate the file

            // This will read all lines ignoring the last empty line
            var rawDataLines = File.ReadAllLines(FilePath);
            var SecondLine = rawDataLines[1].Split(',');

            //_DateTimeCreated = DateTime.Parse();
            _Reading = double.Parse(SecondLine[4].Substring(8));
            _ReadingUnits = SecondLine[5].Substring(6);

            // Extract wavelength and reading which is line 6 onwards
            for (int i = 5; i < rawDataLines.Length; i++)
            {
                _DataPoints.Add(Point.Parse(rawDataLines[i]));
            }

        }

        #region Properties
        public string FilePath
        {
            get { return _FilePath; }
        }

        public DateTime DateTimeCreated
        {
            get { return _DateTimeCreated; }
        }

        public double Reading
        {
            get { return _Reading; }
        }

        public string ReadingUnits
        {
            get { return _ReadingUnits; }
        }

        public PointCollection DataPoints
        {
            get { return _DataPoints; }
        }
        #endregion

    }
}
