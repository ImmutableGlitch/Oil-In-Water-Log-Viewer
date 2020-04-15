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

        // TODO: Create unit tests for log parsing
        // AT Aborted example = E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\2019-07-(Jul)\US_Logs\SN01019-08_Jul_19-08_55_47_Mon_LINE_1_FOR_HOMOGENISATION.csv

        public override bool ParseFile()
        {
            try
            {
                var rawDataLines = File.ReadAllLines(FilePath); // read all lines ignoring the last empty line
                int count = rawDataLines.Length;

                var dateFound = Regex.Split(FilePath, @"(\d\d_\w\w\w_\d\d)")[1];
                var timeFound = Regex.Split(FilePath, @"(\d\d_\d\d_\d\d)")[1];
                DateTimeCreated = DateTime.ParseExact(dateFound + timeFound, "dd_MMM_yyHH_mm_ss", CultureInfo.InvariantCulture);

                if (count < 3) return false; // AutoTune aborted produces a file with only 2 lines
                try
                {
                    for (int i = 1; i < count - 3; i++)
                    {
                        var splitData = rawDataLines[i].Split(',');
                        Series_Frequency_Power.Add(Point.Parse(splitData[0] + "," + splitData[1])); // frequency,power
                    }

                }
                catch (FormatException)
                {
                    Console.WriteLine("Unable to parse data points: {0}", FilePath);
                    App.GlobalConsole.WriteOutput("Unable to parse data points: " + FilePath + "\n", Colors.Red);
                }
                finally
                {
                    var numbersFound = Regex.Split(rawDataLines[count - 3], @"(\d+)");

                    Temperature = int.Parse(numbersFound[1]);
                    Frequency = int.Parse(numbersFound[3]);

                    numbersFound = Regex.Split(rawDataLines[count - 1], @"(\d+)");

                    Sensitivity = int.Parse(numbersFound[1]);
                    Offset = int.Parse(numbersFound[3]);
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
