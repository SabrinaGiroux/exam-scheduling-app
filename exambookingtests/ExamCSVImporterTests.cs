using ExamBooking.Data;
using ExamBooking.BusinessLogic;
namespace ExamBooking.Tests{
    [TestClass]
    public class ExamCSVIImporterTests{
        private string testFilePath = "../exambooking/BusinessLogic/Data/exams.csv";
         [TestMethod]
        public void Test_ReadFromCSV_WithEmptyFile()
        {
            // Arrange
            var examImporter = new ExamCSVImporter(testFilePath);

            // Act
            List<Exam> exams = examImporter.ReadFromCSV();

            // Assert
            Assert.AreEqual(0, exams.Count, "There should be no exams read from an empty file.");
        }
         [TestMethod]
        public void Test_ReadFromCSV_WithValidData()
        {
            // Arrange
            var examImporter = new ExamCSVImporter(testFilePath);
            var examsToWrite = new List<Exam>
            {
                new Exam(101, "Math Exam", "Math Exam for Fall", DateTime.Now, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3)),
                new Exam(102, "History Exam", "History Exam for Fall", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), DateTime.Now.AddDays(1).AddHours(3))
            };

            examImporter.WriteToCSV(examsToWrite);

            // Act
            List<Exam> examsRead = examImporter.ReadFromCSV();

            // Assert
            Assert.AreEqual(2, examsRead.Count, "The number of exams read should be equal to the number written.");
            Assert.AreEqual(examsToWrite[0].ExamID, examsRead[0].ExamID, "Exam IDs should match.");
            Assert.AreEqual(examsToWrite[1].ExamID, examsRead[1].ExamID, "Exam IDs should match.");
        }

        [TestMethod]
        public void Test_ReadFromCSV_WithMalformedData()
        {
            // Arrange
            File.WriteAllLines(testFilePath, new[] { "101, Math Exam, Math Exam for Fall, , , " });

            var examImporter = new ExamCSVImporter(testFilePath);

            // Act
            List<Exam> exams = examImporter.ReadFromCSV();

            // Assert
            Assert.AreEqual(0, exams.Count, "Malformed data should result in no valid exams being read.");
        }

    }
}