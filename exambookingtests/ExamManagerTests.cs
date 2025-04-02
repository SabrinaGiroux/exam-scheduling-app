using ExamBooking.BusinessLogic;

namespace ExamBooking.Tests{
    [TestClass]
    public class ExamManagerTests{
        [TestMethod]
        public void Test_CreateExam(){
            // Arrange
            var examManager = new ExamManager();
            var newExam = new Exam(101, "Math Exam", "Math Exam for Fall", DateTime.Now, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3));

            // Act
            examManager.CreateExam(newExam);
    
            // Assert
            var exam = examManager.ViewExam(101);
            Assert.AreEqual(newExam.ExamID, exam.ExamID);
            Assert.AreEqual(newExam.EventTitle, exam.EventTitle);
        }
        [TestMethod]
        public void Test_EditExam(){
            // Arrange
            var examManager = new ExamManager();
            var newExam = new Exam(101, "Math Exam", "Math Exam for Fall", DateTime.Now, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3));
            examManager.CreateExam(newExam);
    
            // Act
            var updatedExam = new Exam(101, "Updated Math Exam", "Updated Description", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), DateTime.Now.AddDays(1).AddHours(3));
            examManager.EditExam(101, updatedExam);

            // Assert
            var exam = examManager.ViewExam(101);
            Assert.AreEqual(updatedExam.EventTitle, exam.EventTitle);
            Assert.AreEqual(updatedExam.EventDescription, exam.EventDescription);
        }


    }
}