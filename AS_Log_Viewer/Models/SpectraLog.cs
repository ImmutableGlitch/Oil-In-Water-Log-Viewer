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
    /// Parses spectra log files into memory
    /// </summary>
    public class SpectraLog : BaseLog
    {
        #region Public Fields

        public string FilePath;
        public override DateTime DateTimeCreated { get; set; }
        public double Reading = 0;
        public string Units = "PPM";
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
                if (CheckFileName()) // Verify if spectra log type
                {
                    var AllLines = File.ReadAllLines(FilePath); // read all lines ignoring the last empty line
                    if (AllLines.Length == 2053) // Log file should contain exactly 2053 lines
                    {
                        if (ParseDateTimeCreated())
                        {
                            var SecondLine = AllLines[1].Split(',');
                            if (ParseReadingAndUnits(SecondLine))
                            {
                                // Extract wavelength and reading which is line 6 onwards
                                for (int i = 5; i < AllLines.Length; i++)
                                {
                                    Series_Wavelength_Reading.Add(Point.Parse(AllLines[i]));
                                }

                                return true; // Parsing was successful
                            }
                        }
                    }
                }
            }
            catch (IOException)
            {
                try
                {
                    Console.WriteLine("Unable to parse file as it is missing or in use: {0}", FilePath);
                    App.GlobalConsole.WriteOutput("Unable to parse file as it is missing or in use: " + FilePath + "\n", Colors.Red);
                }
                catch (NullReferenceException)
                {
                    Console.WriteLine("Unit test probably running...");
                }
            }

            return false;
        }

        private bool CheckFileName()
        {
            int index = FilePath.LastIndexOf(@"\");

            // Check file name contains expected text for a spectra log
            if (FilePath.Substring(index).Contains("_OIW_Spectra_DATA_"))
                return true;
            else
            {
                try
                {
                    Console.WriteLine("This file does not appear to be a Spectra Log: {0}", FilePath);
                    App.GlobalConsole.WriteOutput("This file does not appear to be a Spectra Log: " + FilePath + "\n", Colors.Red);
                }
                catch (NullReferenceException)
                {
                    Console.WriteLine("Unit test probably running...");
                }
            }

            return false;
        }

        private bool ParseDateTimeCreated()
        {
            try
            {
                var dateFound = Regex.Split(FilePath, @"(\d\d_\w\w\w_\d\d)")[1];
                var timeFound = Regex.Split(FilePath, @"(\d\d_\d\d_\d\d)")[1];
                DateTimeCreated = DateTime.ParseExact(dateFound + timeFound, "dd_MMM_yyHH_mm_ss", CultureInfo.InvariantCulture);
                return true;
            }
            catch (Exception ex)
            {
                if (ex is IndexOutOfRangeException || ex is FormatException)
                {
                    try
                    {
                        Console.WriteLine("Invalid Date/Time for file: {0}", FilePath);
                        App.GlobalConsole.WriteOutput("Invalid Date/Time for file: " + FilePath + "\n", Colors.Red);
                    }
                    catch (NullReferenceException)
                    {
                        Console.WriteLine("Unit test probably running...");
                    }
                }
            }

            return false;
        }

        private bool ParseReadingAndUnits(string[] line)
        {
            try
            {
                Reading = double.Parse(line[4].Substring(8)); // Use 5th item, ignore 8 chars
                Units = line[5].Substring(6).ToUpper(); // Use 6th item, ignore 6 chars
                return true;
            }
            catch (Exception)
            {
                try
                {
                    Console.WriteLine("Unable to parse data points: {0}", FilePath);
                    App.GlobalConsole.WriteOutput("Unable to parse data points: " + FilePath + "\n", Colors.Red);
                }
                catch (NullReferenceException)
                {
                    Console.WriteLine("Unit test probably running...");
                }
            }

            return false;
        }
    }
}
