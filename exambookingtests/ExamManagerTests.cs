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
        [TestMethod]
        public void Test_ViewExam(){
            // Arrange
            var examManager = new ExamManager();
            var newExam = new Exam(101, "Math Exam", "Math Exam for Fall", DateTime.Now, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3));
            examManager.CreateExam(newExam);

            // Act
            var exam = examManager.ViewExam(101);

            // Assert
            Assert.AreEqual(newExam.ExamID, exam.ExamID);
        }
        [TestMethod]
        public void Test_GetUserExams(){
            // Arrange
            var examManager = new ExamManager();
            var student = new Student(1,"john", "John Doe", 20, "he/him", "Computer Science", "password123");
            var exam1 = new Exam(101, "Math Exam", "Math Exam for Fall", DateTime.Now, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3));
            var exam2 = new Exam(102, "History Exam", "History Exam for Fall", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), DateTime.Now.AddDays(1).AddHours(3));
            examManager.CreateExam(exam1);
            examManager.CreateExam(exam2);

            // Act
            examManager.AttendExam(0, student);
            var userExams = examManager.GetUserExams(student, DateTime.Now, DateTime.Now.AddDays(1));

            // Assert
            Assert.AreEqual(1, userExams.Count);
            Assert.AreEqual(exam1.ExamID, userExams[0].ExamID);
        }
        [TestMethod]
        public void Test_AttendExam(){
            // Arrange
            var examManager = new ExamManager();
            var student = new Student(1,"john", "John Doe", 20, "he/him", "Computer Science", "password123");
            var exam = new Exam(101, "Math Exam", "Math Exam for Fall", DateTime.Now, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3));
            examManager.CreateExam(exam);

            // Act
            examManager.AttendExam(0, student);

            // Assert
            Assert.IsTrue(exam.Attendees.Contains(student));
        }
        [TestMethod]
        public void Test_RemoveAttendee(){
            // Arrange
            var examManager = new ExamManager();
            var student = new Student(1,"john", "John Doe", 20, "he/him", "Computer Science", "password123");
            var exam = new Exam(101, "Math Exam", "Math Exam for Fall", DateTime.Now, DateTime.Now.AddHours(2), DateTime.Now.AddHours(3));
            examManager.CreateExam(exam);
            examManager.AttendExam(0, student);

            // Act
            examManager.RemoveAttendee(0, student);

            // Assert
            Assert.IsFalse(exam.Attendees.Contains(student));
        }



    }
}