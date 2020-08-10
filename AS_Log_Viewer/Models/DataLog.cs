using System;
using System.IO;
using System.Windows.Media;
using System.Windows;
using System.Globalization;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace LogViewer.Models
{
    /// <summary>
    /// Parses data log files into memory
    /// </summary>
    public class DataLog : BaseLog
    {
        #region Public Fields

        public string   FilePath;
        public override DateTime DateTimeCreated { get; set; }
        public int      NumberOfDataPoints;

        public List<dynamic> Time               = new List<dynamic>();
        public List<dynamic> PPM                = new List<dynamic>();
        public List<dynamic> Flu                = new List<dynamic>();
        public List<dynamic> Temperature        = new List<dynamic>();
        public List<dynamic> AverageMeasurement = new List<dynamic>();
        public List<dynamic> State              = new List<dynamic>();
        public List<dynamic> Comment            = new List<dynamic>();

        #endregion

        public DataLog(string filePath)
        {
            FilePath = filePath;
        }

        public override bool ParseFile()
        {
            // Open and read file. Parse date/time, reading, dataPoints
            try
            {
                var rawDataLines = File.ReadAllLines(FilePath); // read all lines ignoring the last empty line
                int count = rawDataLines.Length;
                if (count < 44) // File didn't actually log anything if there are only 43 lines
                {
                    App.GlobalConsole.WriteOutput("Empty log file: " + FilePath + "\n", Colors.Red);
                    return false;
                }

                var dateFound = Regex.Split(FilePath, @"(\d\d_\w\w\w_\d\d)")[1];
                var timeFound = Regex.Split(FilePath, @"(\d\d_\d\d_\d\d)")[1];
                DateTimeCreated = DateTime.ParseExact(dateFound + timeFound, "dd_MMM_yyHH_mm_ss", CultureInfo.InvariantCulture);

                var measurementIndex = Array.IndexOf(rawDataLines, "--,") + 2;
                if (measurementIndex != -1) // If measurements line found
                {
                    try
                    {
                        // TODO: Provide sample rate option before loading data logs
                        // A measurement is saved each second. Sampling each minute instead would minimise processing 
                        // and memory resources while retaining enough data to detect trend deviations.
                        
                        // Sample the the log every 10 seconds
                        for (int i = measurementIndex; i < count; i+=10)
                        {
                            NumberOfDataPoints++;
                            var splitData = rawDataLines[i].Split(',');

                            Time.Add(DateTime.ParseExact(dateFound + splitData[0], "dd_MMM_yyHH':'mm':'ss", CultureInfo.InvariantCulture).Ticks);

                            double.TryParse(splitData[1], out double data);
                            PPM.Add(data);

                            double.TryParse(splitData[3], out data);
                            Flu.Add((int)data);

                            double.TryParse(splitData[4], out data);
                            //double.TryParse(splitData[9], out data); // Huskey logs use a different format!
                            Temperature.Add(data);

                            double.TryParse(splitData[5], out data);
                            AverageMeasurement.Add(data);

                            State.Add(splitData[6]);
                            Comment.Add(splitData[7]); // Grabs first comment only
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Unable to parse data points: {0}", FilePath);
                        App.GlobalConsole.WriteOutput("Unable to parse data points: " + FilePath + "\n", Colors.Red);

                        return false;
                    }
                }
            }
            catch (IOException)
            {
                Console.WriteLine("Unable to parse file or date/time: {0}", FilePath);
                App.GlobalConsole.WriteOutput("Unable to parse file or date/time: " + FilePath + "\n", Colors.Red);

                return false;
            }

            return true;
        }
    }
}
