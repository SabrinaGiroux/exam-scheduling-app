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
        [TestMethod]
        public void Test_WriteToCSV_ValidData()
        {
            // Arrange
            var examImporter = new ExamCSVImporter(testFilePath);
            var examsToWrite = new List<Exam>
            {
                new Exam(101, "Math Exam", "Math Exam for Fall", DateTime.Now, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3))
            };

            // Act
            examImporter.WriteToCSV(examsToWrite);

            // Assert
            var writtenExams = File.ReadAllLines(testFilePath);
            Assert.AreEqual(1, writtenExams.Length, "There should be one exam written to the file.");
            Assert.IsTrue(writtenExams[0].Contains("Math Exam"), "The exam data should be correctly written to the CSV.");
        }

         [TestMethod]
        public void Test_WriteToCSV_EmptyExamList()
        {
            // Arrange
            var examImporter = new ExamCSVImporter(testFilePath);
            var emptyExamList = new List<Exam>();

            // Act
            examImporter.WriteToCSV(emptyExamList);

            // Assert
            var writtenExams = File.ReadAllLines(testFilePath);
            Assert.AreEqual(0, writtenExams.Length, "No exams should be written if the list is empty.");
        }
        [TestMethod]
        public void Test_ReadFromCSV_WithExtraCommas()
        {
            // Arrange
            File.WriteAllLines(testFilePath, new[] { "101, Math Exam, Math Exam for Fall, , , , , " });

            var examImporter = new ExamCSVImporter(testFilePath);

            // Act
            List<Exam> exams = examImporter.ReadFromCSV();

            // Assert
            Assert.AreEqual(0, exams.Count, "Exams with extra commas should not be parsed successfully.");
        }
        [TestMethod]
        public void Test_ReadFromCSV_WithIncorrectDateFormat()
        {
            // Arrange
            File.WriteAllLines(testFilePath, new[] { "101, Math Exam, Math Exam for Fall, invalidDate, , " });

            var examImporter = new ExamCSVImporter(testFilePath);

            // Act
            List<Exam> exams = examImporter.ReadFromCSV();

            // Assert
            Assert.AreEqual(0, exams.Count, "The exam with an invalid date should not be parsed.");
        }
        [TestMethod]
        public void Test_WriteToCSV_AppendsData()
        {
            // Arrange
            var examImporter = new ExamCSVImporter(testFilePath);
            var initialExams = new List<Exam>
            {
                new Exam(101, "Math Exam", "Math Exam for Fall", DateTime.Now, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3))
            };
            examImporter.WriteToCSV(initialExams);

            // Act
            var additionalExams = new List<Exam>
            {
                new Exam(102, "History Exam", "History Exam for Fall", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), DateTime.Now.AddDays(1).AddHours(3))
            };
            examImporter.WriteToCSV(additionalExams);

            // Assert
            var writtenExams = File.ReadAllLines(testFilePath);
            Assert.AreEqual(2, writtenExams.Length, "Both exams should be in the file after appending.");
        }
    }
}