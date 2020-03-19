using System;
using System.IO;
using System.Windows.Media;
using System.Windows;
using System.Text.RegularExpressions;
using System.Globalization;

namespace LogViewer.Models
{
    /// <summary>
    /// Parses file to expose data
    /// </summary>
    public class SpectraLog : BaseLog
    {
        #region Properties
        public string FilePath { get; private set; }
        public DateTime DateTimeCreated { get; private set; }
        public double Reading { get; private set; }
        public string ReadingUnits { get; private set; }
        public PointCollection Series_Wavelength_Reading { get; private set; }
        #endregion

        public SpectraLog(string filePath)
        {
            FilePath = filePath;
            DateTimeCreated = new DateTime();
            Reading = 0;
            ReadingUnits = "ppm";
            Series_Wavelength_Reading = new PointCollection();
        }

        public override bool ParseFile()
        {
            try
            {
                var rawDataLines = File.ReadAllLines(FilePath); // read all lines ignoring the last empty line

                try
                {
                    var dateFound = Regex.Split(FilePath, @"(\d\d_\w\w\w_\d\d)")[1];
                    var timeFound = Regex.Split(FilePath, @"(\d\d_\d\d_\d\d)")[1];
                    DateTimeCreated = DateTime.ParseExact(dateFound + timeFound, "dd_MMM_yyHH_mm_ss", CultureInfo.InvariantCulture);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid Date/Time for file: {0}", FilePath);
                    App.GlobalConsole.WriteOutput("Invalid Date/Time for file: " + FilePath + "\n", Colors.Red);
                    return false;
                }
                finally
                {
                    var SecondLine = rawDataLines[1].Split(',');
                    Reading = double.Parse(SecondLine[4].Substring(8)); // Use 5th item, ignore 8 chars
                    ReadingUnits = SecondLine[5].Substring(6); // Use 6th item, ignore 6 chars

                    // Extract wavelength and reading which is line 6 onwards
                    for (int i = 5; i < rawDataLines.Length; i += 30)
                    {
                        Series_Wavelength_Reading.Add(Point.Parse(rawDataLines[i]));
                    }
                }

            }
            catch (IOException)
            {
                Console.WriteLine("Unable to parse open file: {0}", FilePath);
                App.GlobalConsole.WriteOutput("Unable to parse open file: " + FilePath + "\n", Colors.Red);
                return false;
            }

            return true;
        }
    }
}
