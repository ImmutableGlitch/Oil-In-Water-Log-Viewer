using System;
using System.IO;
using System.Windows.Media;
using System.Windows;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Collections.Generic;

namespace LogViewer.Models
{
    /// <summary>
    /// Parses file to expose data
    /// </summary>
    public class SpectraLog : BaseLog
    {
        #region Public Fields

        public string FilePath;
        public override DateTime DateTimeCreated { get; set; }

        public double Concentration = 0;
        public string ConcentrationUnits = "PPM";
        public PointCollection Series_Wavelength_Reading = new PointCollection();

        #endregion

        public SpectraLog(string filePath)
        {
            FilePath = filePath;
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

                // Continue if above parsed without errors
                try
                {
                    var SecondLine = rawDataLines[1].Split(',');
                    Concentration = double.Parse(SecondLine[4].Substring(8)); // Use 5th item, ignore 8 chars
                    ConcentrationUnits = SecondLine[5].Substring(6).ToUpper(); // Use 6th item, ignore 6 chars

                    // Extract wavelength and reading which is line 6 onwards
                    for (int i = 5; i < rawDataLines.Length; i += 30)
                    {
                        Series_Wavelength_Reading.Add(Point.Parse(rawDataLines[i]));
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Unable to parse data points: {0}", FilePath);
                    App.GlobalConsole.WriteOutput("Unable to parse data points: " + FilePath + "\n", Colors.Red);

                    return false;
                }

            }
            catch (IOException)
            {
                Console.WriteLine("Unable to parse file as it appears to be open: {0}", FilePath);
                App.GlobalConsole.WriteOutput("Unable to parse file as it appears to be open: " + FilePath + "\n", Colors.Red);

                return false;
            }

            return true;
        }
    }
}
