using System;
using System.IO;
using System.Windows.Media;
using System.Windows;
using System.Globalization;

namespace LogViewer.Models
{
    /// <summary>
    /// Parses file to expose data
    /// </summary>
    public class UltraLog
    {
        #region Properties
        public string FilePath { get; private set; }
        public DateTime DateTimeCreated { get; private set; }
        public int Frequency { get; private set; }
        public int Sensitivity { get; private set; }
        public int Offset { get; private set; }
        public double Temperature { get; private set; }
        public PointCollection DataPoints { get; private set; }
        #endregion

        public UltraLog(string filePath)
        {
            FilePath        = filePath;
            DateTimeCreated = new DateTime();
            Frequency       = 0;
            Sensitivity     = 0;
            Offset          = 0;
            Temperature     = 0;
            DataPoints      = new PointCollection();

            ParseUltraFile();
        }

        /// <summary>
        /// Try to parse the ultra file
        /// </summary>
        public void ParseUltraFile()
        {
            // Open and read file. Parse date/ time, reading, dataPoints
            try
            {
                var rawDataLines = File.ReadAllLines(FilePath); // read all lines ignoring the last empty line
                //var SecondLine = rawDataLines[1].Split(',');

                try
                {
                    //    string parsedDatetime = SecondLine[2].Substring(5) + " " + SecondLine[3].Substring(5);
                    //    DateTimeCreated = DateTime.ParseExact(parsedDatetime, "dd MMM yy HH':'mm':'ss", CultureInfo.InvariantCulture);
                    for (int i = 1; i < rawDataLines.Length - 3; i++)
                    {
                        var splitData = rawDataLines[i].Split(',');
                        DataPoints.Add(Point.Parse(splitData[0] + "," + splitData[1])); // frequency,power
                    }

                }
                catch (FormatException)
                {
                //    Console.WriteLine("Invalid Date/Time for file: {0}", FilePath);
                }
                //finally
                //{
                //    Reading = double.Parse(SecondLine[4].Substring(8)); // Use 5th item, ignore 8 chars
                //    ReadingUnits = SecondLine[5].Substring(6); // Use 6th item, ignore 6 chars

                //    // Extract wavelength and reading which is line 6 onwards
                //    for (int i = 5; i < rawDataLines.Length; i += 30)
                //    {
                //        DataPoints.Add(Point.Parse(rawDataLines[i]));
                //    }
                //}

            }
            catch (IOException)
            {
                Console.WriteLine("Unable to parse open file: {0}", FilePath);
            }

        }

    }
}
