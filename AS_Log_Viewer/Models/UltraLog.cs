using System;
using System.IO;
using System.Windows.Media;
using System.Windows;
using System.Text.RegularExpressions;
using System.Globalization;

namespace LogViewer.Models
{
    /// <summary>
    /// Parses ultrasonic log files into memory
    /// </summary>
    public class UltraLog : BaseLog
    {
        #region Properties
        public string FilePath { get; private set; }
        public override DateTime DateTimeCreated { get; set; }
        public int Temperature { get; private set; }
        public int Frequency { get; private set; }
        public int Sensitivity { get; private set; }
        public int Offset { get; private set; }
        public PointCollection Series_Frequency_Power { get; private set; }
        #endregion

        private int numLinesAfterDataSection = 2;

        public UltraLog(string filePath)
        {
            FilePath = filePath;
            DateTimeCreated = new DateTime();
            Temperature = 0;
            Frequency = 0;
            Sensitivity = 0;
            Offset = 0;
            Series_Frequency_Power = new PointCollection();
        }

        public override bool ParseFile()
        {
            try
            {
                if (CheckFileName()) // Verify if ultrasonic log type
                {
                    var rawDataLines = File.ReadAllLines(FilePath); // read all lines ignoring the last empty line
                    int numOfLines = rawDataLines.Length;
                    if (numOfLines > 3) // Aborted files will contain only 3 lines
                    {
                        if (ParseDateTimeCreated())
                        {
                            if (rawDataLines[0] == "F,Pwr,C,V,P") // First line should contain valid header
                            {
                                if (ParseSettingsSection(rawDataLines))
                                {
                                    if (ParseDataSection(rawDataLines))
                                    {
                                        return true; // Parsing was successful
                                    }
                                }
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

            // Check file name contains expected text for an ultrasonic log
            if (FilePath.Substring(index).Contains("FOR_HOMOGENISATION") || FilePath.Substring(index).Contains("FOR_CLEANING"))
                return true;
            else
            {
                try
                {
                    Console.WriteLine("This file does not appear to be an Ultrasonic Log: {0}", FilePath);
                    App.GlobalConsole.WriteOutput("This file does not appear to be an Ultrasonic Log: " + FilePath + "\n", Colors.Red);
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

        /// <summary>
        /// Parse the last few lines depending on the ultrasonic power supply hardware used
        /// </summary>
        /// <returns>True/False to show if parsing was successful</returns>
        private bool ParseSettingsSection(string[] lines)
        {
            try
            {
                // final line should contain Sensitivity setting
                if (lines[lines.Length - 1].Contains("sensitivity"))
                {
                    var splitLine = Regex.Split(lines[lines.Length - 1], @"(\d+)");

                    Sensitivity = int.Parse(splitLine[1]);
                    Offset = int.Parse(splitLine[3]);

                    // There are either 2 or 3 lines after the data section, depending on power supply hardware used
                    if (lines[lines.Length - 2].Contains("Triggered"))
                    {
                        /*  Example of expected data:
                         ,,,,,New Setting: For Temp 35 Freq now 11600
                         ,,,,,Triggered on a Temp of 38.10
                         ,,,,,With sensitivity set to: 85,and offset of: 0
                        */

                        numLinesAfterDataSection = 3;
                    }

                    splitLine = Regex.Split(lines[lines.Length - numLinesAfterDataSection], @"(\d+)");
                    Temperature = int.Parse(splitLine[1]);
                    Frequency = int.Parse(splitLine[3]);

                    return true;
                }
            }
            catch (Exception)
            {
                try
                {
                    Console.WriteLine("Unable to parse settings: {0}", FilePath);
                    App.GlobalConsole.WriteOutput("Unable to parse settings: " + FilePath + "\n", Colors.Red);
                }
                catch (NullReferenceException)
                {
                    Console.WriteLine("Unit test probably running...");
                }
            }

            return false;
        }

        private bool ParseDataSection(string[] lines)
        {
            try
            {
                if (lines.Length > 3)
                {
                    // Data section begins on second line and finishes before Settings section
                    for (int i = 1; i < lines.Length - numLinesAfterDataSection; i++)
                    {
                        var splitData = lines[i].Split(',');
                        Series_Frequency_Power.Add(Point.Parse(splitData[0] + "," + splitData[1])); // parse frequency and power

                        // TODO: Parse Current(double), Voltage(double), Phase(double), Errors(int)
                    }
                    return true;
                }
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
