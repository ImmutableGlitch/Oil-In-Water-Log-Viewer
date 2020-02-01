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
    /// Parses file to expose data
    /// </summary>
    public class DataLog
    {
        #region Fields

        public string   FilePath;
        public DateTime DateTimeCreated;

        public List<dynamic> Time               = new List<dynamic>();
        public List<dynamic>   PPM                = new List<dynamic>();
        public List<int>      Flu                = new List<int>();
        public List<double>   Temperature        = new List<double>();
        public List<double>   AverageMeasurement = new List<double>();
        public List<string>   State              = new List<string>();
        public List<string>   Comments           = new List<string>();

        //Time
        //PPM
        //Flu
        //Temperature
        //Average Measurement
        //State
        //Comments

        #endregion

        public DataLog(string filePath)
        {
            FilePath = filePath;

            ParseDataFile();
        }

        /// <summary>
        /// Try to parse the data file
        /// </summary>
        public void ParseDataFile()
        {
            //Time
            //PPM
            //Flu
            //Temperature
            //Average Measurement
            //State
            //Comments

            // Open and read file. Parse date/time, reading, dataPoints
            try
            {
                var rawDataLines = File.ReadAllLines(FilePath); // read all lines ignoring the last empty line
                int count = rawDataLines.Length;

                var dateFound = Regex.Split(FilePath, @"(\d\d_\w\w\w_\d\d)")[1];
                var timeFound = Regex.Split(FilePath, @"(\d\d_\d\d_\d\d)")[1];
                DateTimeCreated = DateTime.ParseExact(dateFound + timeFound, "dd_MMM_yyHH_mm_ss", CultureInfo.InvariantCulture);

                var measurementIndex = Array.IndexOf(rawDataLines, "--,") + 2;
                if (measurementIndex != -1) // If measurements line found
                {
                    try
                    {
                        for (int i = measurementIndex; i < count; i++)
                        {
                            var splitData = rawDataLines[i].Split(',');

                            Time.Add(DateTime.ParseExact(dateFound + splitData[0], "dd_MMM_yyH':'mm':'ss", CultureInfo.InvariantCulture).Ticks);

                            double.TryParse(splitData[1], out double temp);
                            PPM.Add(temp);

                            double.TryParse(splitData[3], out temp);
                            Flu.Add((int)temp);

                            double.TryParse(splitData[4], out temp);
                            Temperature.Add(temp);

                            double.TryParse(splitData[5], out temp);
                            AverageMeasurement.Add(temp);

                            State.Add(splitData[6]);
                            Comments.Add(splitData[7]); // Grabs first comment only
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Unable to parse data points: {0}", FilePath);
                    }
                }
            }
            catch (IOException)
            {
                Console.WriteLine("Unable to parse file or date/time: {0}", FilePath);
            }
        }
    }
}
