using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using LogViewer.Models;
using System.IO;

namespace AS_Log_Viewer_Tests
{
    [TestClass]
    public class UltraLog_UnitTests
    {

        #region CheckFileName

        [TestMethod]
        public void CheckFileName_ValidName_ReturnsTrue()
        {
            //Arrange
            UltraLog testObj = new UltraLog(@"\SN01019-04_Jul_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv");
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
            UltraLog testObj = new UltraLog(@"\SN01019-10_Jul_19-20_22_30_Wed_OIW_Spectra_DATA_4.82ppm.csv");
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
            UltraLog testObj = new UltraLog(@"\SN01019-04_Jul_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv");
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
            UltraLog testObj = new UltraLog(@"\SN01019-04_July_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("ParseDateTimeCreated", null));

            //Assert
            Assert.IsFalse(result);
        }

        #endregion

        #region ParseSettingsSection

        [TestMethod]
        public void ParseSettingsSection_ValidSettings_ReturnsTrue()
        {
            //Arrange
            UltraLog testObj = new UltraLog(@"\SN01019-04_Jul_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            string filename = @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\2019-07-(Jul)\"+
                              @"US_Logs\SN01019-04_Jul_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv";
            string[] lines = File.ReadAllLines(filename);
            object[] args = { lines };

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("ParseSettingsSection", args));

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ParseSettingsSection_InvalidSettings_ReturnsFalse()
        {
            //Arrange
            UltraLog testObj = new UltraLog(@"\SN01019-04_Jul_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            string[] lines = { "invalid", "settings" };
            object[] args = { lines };

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("ParseSettingsSection", args));

            //Assert
            Assert.IsFalse(result);
        }

        #endregion

        #region ParseDataSection

        [TestMethod]
        public void ParseDataSection_ValidData_ReturnsTrue()
        {
            //Arrange
            UltraLog testObj = new UltraLog(@"\SN01019-04_Jul_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            string filename = @"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\2019-07-(Jul)\"
                             +@"US_Logs\SN01019-04_Jul_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv";
            string[] lines = File.ReadAllLines(filename);
            object[] args = { lines };

            //Act
            Convert.ToBoolean(privateObj.Invoke("ParseSettingsSection", args)); // This method will determine where Data section ends
            bool result = Convert.ToBoolean(privateObj.Invoke("ParseDataSection", args));

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ParseDataSection_InvalidData_ReturnsFalse()
        {
            //Arrange
            UltraLog testObj = new UltraLog(@"\SN01019-04_Jul_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv");
            PrivateObject privateObj = new PrivateObject(testObj);

            string[] lines = { "invalid" };
            object[] args = { lines };

            //Act
            bool result = Convert.ToBoolean(privateObj.Invoke("ParseDataSection", args));

            //Assert
            Assert.IsFalse(result);
        }

        #endregion

        #region ParseFile

        [TestMethod]
        public void ParseFile_ValidFile_ReturnsTrue()
        {
            //Arrange
            UltraLog testObj = new UltraLog(@"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\"
                                           +@"2019-07-(Jul)\US_Logs\SN01019-04_Jul_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv");

            //Act
            bool result = Convert.ToBoolean(testObj.ParseFile());

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ParseFile_AbortedFile_ReturnsFalse()
        {
            //Arrange
            UltraLog testObj = new UltraLog(@"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\"
                                           +@"2019-07-(Jul)\US_Logs\SN01019-08_Jul_19-08_55_47_Mon_LINE_1_FOR_HOMOGENISATION.csv");

            //Act
            bool result = Convert.ToBoolean(testObj.ParseFile());

            //Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ParseFile_InvalidFile_ReturnsFalse()
        {
            //Arrange
            UltraLog testObj = new UltraLog(@"E:\Hobbies\Uni\Year Four\CSC3032_Project\Other files\LOG_FILES\"
                                           +@"2019-07-(Jul)\US_Logs\SN01019-04_July_19-23_00_43_Thu_LINE_1_FOR_HOMOGENISATION.csv");

            //Act
            bool result = Convert.ToBoolean(testObj.ParseFile());

            //Assert
            Assert.IsFalse(result);
        }

        #endregion

    }
}
