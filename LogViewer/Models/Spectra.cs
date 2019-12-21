using System;
using System.IO;
using System.Windows.Media;
using System.Windows;

namespace LogViewer.Models
{
    /// <summary>
    /// Parses file to expose data
    /// </summary>
    public class Spectra
    {
        #region Properties
        public string FilePath            { get; private set; }
        public DateTime DateTimeCreated   { get; private set; }
        public double Reading             { get; private set; }
        public string ReadingUnits        { get; private set; }
        public PointCollection DataPoints { get; private set; }
        #endregion

        public Spectra(string filePath)
        {
            FilePath = filePath;
            DataPoints = new PointCollection();

            ParseSpectraFile();
        }

        public void ParseSpectraFile()
        {
            // TODO: Validate the file

            // This will read all lines ignoring the last empty line
            var rawDataLines = File.ReadAllLines(FilePath);
            var SecondLine = rawDataLines[1].Split(',');

            //_DateTimeCreated = DateTime.Parse();
            Reading = double.Parse(SecondLine[4].Substring(8));
            ReadingUnits = SecondLine[5].Substring(6);

            // Extract wavelength and reading which is line 6 onwards
            for (int i = 5; i < rawDataLines.Length; i++)
            {
                DataPoints.Add(Point.Parse(rawDataLines[i]));
            }

        }

    }
}
