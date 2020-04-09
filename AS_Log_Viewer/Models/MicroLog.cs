using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;

namespace LogViewer.Models
{
    public class MicroLog : BaseLog
    {
        #region Fields
        #region Single Values

        public string FilePath;
        public override DateTime DateTimeCreated { get; set; }
        public int NumImages;
        public int UserLevel;
        public int NumberOfDaysForImagesToBeKept;
        public int NumberOfImagesToProcess;
        public double TimeIntervalBetweenImages;
        public double PixelCalibration;
        public double ShapeFactor;
        public double SharpnessFactor;
        public int Stream;
        public int ImagePhase;

        public int OilMaxDiameter;
        public int OilMinDiameter;
        public int OilPPMfactor;
        public int OilDensity;
        public double RawImageOilValue;
        public double OilCirclePercent;

        public int SolidMaxDiameter;
        public int SolidMinDiameter;
        public int SolidsPPMfactor;
        public int SolidDensity;
        public double RawImageSolidValue;
        public double SolidsCirclePercent;

        public int GasMaxDiameter;
        public int GasMinDiameter;
        public int GasPPMfactor;
        public double GasDensity;
        public int GasRatio;
        public double RawImageGasValue;
        public double GasCirclePercent;

        #endregion

        public List<int> CycleNumber;
        public List<DateTime> Time;
        public List<string> Turbidity;
        public List<double> TurbidityValue;
        public List<double> Temperature;

        public List<double> OilPPM;
        public List<double> OilMg;
        public List<double> OilArea;
        public List<double> OilShape;
        public List<double> OilConcentration;
        public List<double> OilNumParticles;
        public List<double> OilVolume;
        public List<double> OilDv10;
        public List<double> OilDv50;
        public List<double> OilDv90;
        public List<double> OilDn10;
        public List<double> OilDn50;
        public List<double> OilDn90;
        public List<double> OilCircularity;
        public List<double> OilHSCircularity;
        public List<double> OilAspectRatio;
        public List<double> OilConvexity;
        public List<double> OilElongation;
        public List<double> OilSharpness;
        public List<double> OilPerimeter;
        public List<double> OilDiameterEQPC;
        public List<double> OilDiameterPED;
        public List<double> OilFeretDiameter;
        public List<double> OilLength;
        public List<double> OilWidth;
        public List<double> OilVolumeEQPC;
        public List<double> OilVolumePED;

        public List<double> SolidPPM;
        public List<double> SolidMg;
        public List<double> SolidArea;
        public List<double> SolidShape;
        public List<double> SolidConcentration;
        public List<double> SolidNumParticles;
        public List<double> SolidVolume;
        public List<double> SolidDv10;
        public List<double> SolidDv50;
        public List<double> SolidDv90;
        public List<double> SolidDn10;
        public List<double> SolidDn50;
        public List<double> SolidDn90;
        public List<double> SolidCircularity;
        public List<double> SolidHSCircularity;
        public List<double> SolidAspectRatio;
        public List<double> SolidConvexity;
        public List<double> SolidElongation;
        public List<double> SolidSharpness;
        public List<double> SolidPerimeter;
        public List<double> SolidDiameterEQPC;
        public List<double> SolidDiameterPED;
        public List<double> SolidFeretDiameter;
        public List<double> SolidLength;
        public List<double> SolidWidth;
        public List<double> SolidVolumeEQPC;
        public List<double> SolidVolumePED;

        public List<double> GasPPM;
        public List<double> GasMg;
        public List<double> GasArea;
        public List<double> GasShape;
        public List<double> GasConcentration;
        public List<double> GasNumParticles;
        public List<double> GasVolume;
        public List<double> GasDv10;
        public List<double> GasDv50;
        public List<double> GasDv90;
        public List<double> GasDn10;
        public List<double> GasDn50;
        public List<double> GasDn90;
        public List<double> GasCircularity;
        public List<double> GasHSCircularity;
        public List<double> GasAspectRatio;
        public List<double> GasConvexity;
        public List<double> GasElongation;
        public List<double> GasSharpness;
        public List<double> GasPerimeter;
        public List<double> GasDiameterEQPC;
        public List<double> GasDiameterPED;
        public List<double> GasFeretDiameter;
        public List<double> GasLength;
        public List<double> GasWidth;
        public List<double> GasVolumeEQPC;
        public List<double> GasVolumePED;

        #endregion

        public MicroLog(string filePath)
        {
            // is distribution or trending?

            FilePath = filePath;
        }

        public override bool ParseFile()
        {
            try
            {
                //var rawDataLines = File.ReadAllLines(FilePath); // read all lines ignoring the last empty line
                //int count = rawDataLines.Length;

                //var dateFound = Regex.Split(FilePath, @"(\d\d_\w\w\w_\d\d)")[1];
                //var timeFound = Regex.Split(FilePath, @"(\d\d_\d\d_\d\d)")[1];
                //DateTimeCreated = DateTime.ParseExact(dateFound + timeFound, "dd_MMM_yyHH_mm_ss", CultureInfo.InvariantCulture);

                //if (count < 3) return; // AutoTune aborted produces a file with only 2 lines
                //try
                //{
                //    for (int i = 1; i < count - 3; i++)
                //    {
                //        var splitData = rawDataLines[i].Split(',');
                //        DataPoints.Add(Point.Parse(splitData[0] + "," + splitData[1])); // frequency,power
                //    }

                //}
                //catch (FormatException)
                //{
                //    Console.WriteLine("Unable to parse data points: {0}", FilePath);
                //}
                //finally
                //{
                //    var numbersFound = Regex.Split(rawDataLines[count - 3], @"(\d+)");

                //    Temperature = int.Parse(numbersFound[1]);
                //    Frequency = int.Parse(numbersFound[3]);

                //    numbersFound = Regex.Split(rawDataLines[count - 1], @"(\d+)");

                //    Sensitivity = int.Parse(numbersFound[1]);
                //    Offset = int.Parse(numbersFound[3]);
                //}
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
