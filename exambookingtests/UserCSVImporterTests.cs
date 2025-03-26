using ExamBooking.DataAccess;
using ExamBooking.BusinessLogic;

namespace ExamBooking.Tests
{
    /// <summary>
    /// Unit tests for the UserDatabaseManager class, ensuring database operations work correctly
    /// </summary>
    [TestClass]
    public class UserCSVImporterTests 
    {

        [TestMethod]
        public void ReadFromFile_TestUserList() {
            // arrange
            string filePath = "test-path-read";
            UserCSVImporter importer = new UserCSVImporter(filePath);
            List<User> records = [new Student(1, "", "", 17, "", "", ""), new Teacher(2, "", "", 19, "", [], "")];
            importer.WriteToCSV(records);

            // act
            List<User> users = importer.ReadCSVFile();

            // assert
            Assert.AreEqual(2, users.Count); 
        }


        [TestMethod]
        public void WriteToFile_TestStudentAdded() {
            //arrange
            string filePath = "test-path-write";
            UserCSVImporter importer = new UserCSVImporter(filePath);
            User newStudent = new Student(1, "username3", "name", 0, "pronouns", "program", "");
            List<User> records = [newStudent];
            //act
            importer.WriteToCSV(records);
            //assert
            List<User> users = importer.ReadCSVFile();
            Assert.AreEqual("username3",users[0].Username);
        }
        

    }
}
