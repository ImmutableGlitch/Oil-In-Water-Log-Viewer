using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using LogViewer.Models;
using System.Threading;
using LogViewer;
using System.Windows;
using System.Threading.Tasks;

namespace AS_Log_Viewer_Tests
{

    [TestClass]
    public class SpectraLog_UnitTests
    {

        #region CheckFileName

        [TestMethod]
        public void CheckFileName_ValidName_ReturnsTrue()
        {
            //Arrange
            SpectraLog testObj = new SpectraLog(@"\SN01019-10_Jul_19-20_22_30_Wed_OIW_Spectra_DATA_4.82ppm.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("CheckFileName", null));

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CheckFileName_InvalidName_ReturnsFalse()
        {
            //Arrange
            SpectraLog testObj = new SpectraLog(@"\SN01019-08_Jul_19-09_02_02_Mon_LINE_1_FOR_CLEANING.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("CheckFileName", null));

            //Assert
            Assert.IsFalse(result);
        }

        #endregion

        #region ParseDateTimeCreated

        [TestMethod]
        public void ParseDateTimeCreated_ValidDate_ReturnsTrue()
        {
            //Arrange
            SpectraLog testObj = new SpectraLog(@"\SN01019-10_Jul_19-20_22_30_Wed_OIW_Spectra_DATA_4.82ppm.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("ParseDateTimeCreated", null));

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ParseDateTimeCreated_InvalidDate_ReturnsFalse()
        {
            //Arrange
            SpectraLog testObj = new SpectraLog(@"\SN01019-10_July_19-20_22_30_Wed_OIW_Spectra_DATA_4.82ppm.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("ParseDateTimeCreated", null));

            //Assert
            Assert.IsFalse(result);
        }

        #endregion

        #region ParseReadingAndUnits

        [TestMethod]
        public void ParseReadingAndUnits_ValidReading_ReturnsTrue()
        {
            //Arrange
            SpectraLog testObj = new SpectraLog(@"\SN01019-10_Jul_19-20_22_30_Wed_OIW_Spectra_DATA_4.82ppm.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            string[] validReading = { "130", "Spec Creation Data", "Date=07 Jul 19", "Time=12:18:35", "Reading=492", "Units=ppm" };
            object[] args = { validReading };

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("ParseReadingAndUnits", args));

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ParseReadingAndUnits_InvalidReading_ReturnsFalse()
        {
            //Arrange
            SpectraLog testObj = new SpectraLog(@"\SN01019-10_Jul_19-20_22_30_Wed_OIW_Spectra_DATA_4.82ppm.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            string[] validReading = { "130", "Spec Creation Data", "Date=07 Jul 19", "Time=12:18:35", "Reading=ppm", "Units=999" };
            object[] args = { validReading };

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("ParseReadingAndUnits", args));

            //Assert
            Assert.IsFalse(result);
        }

        #endregion

        #region ParseFile

        [TestMethod]
        public void ParseFile_ValidFile_ReturnsTrue()
        {
            //Arrange
            SpectraLog testObj = new SpectraLog(@"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\2019-07-(Jul)\"+
                                                @"Spec_Logs\SN01019-07_Jul_19-12_18_35_Sun_OIW_Spectra_DATA_492ppm.csv");

            //Act
            bool result = Convert.ToBoolean(testObj.ParseFile());

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ParseFile_InvalidFile_ReturnsFalse()
        {
            //Arrange
            SpectraLog testObj = new SpectraLog(@"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\2019-07-(Jul)\"+
                                                @"Spec_Logs\SN01019-07_July_19-12_18_35_Sun_OIW_Spectra_DATA_492ppm.csv");

            //Act
            bool result = Convert.ToBoolean(testObj.ParseFile());

            //Assert
            Assert.IsFalse(result);
        }

        #endregion
    }
}
