using ExamBooking.BusinessLogic;

namespace ExamBooking.Tests
{
    [TestClass]
    public class ExamTest {

        [TestMethod]
        public void Test_Exam_Constructor(){   
            // Arrange
            int examId = 101;
            string eventTitle = "Math Final Exam";
            string eventDescription = "Final exam for the Mathematics course.";
            DateTime date = new DateTime(2025, 05, 15);
            DateTime startTime = new DateTime(2025, 05, 15, 09, 00, 00);
            DateTime endTime = new DateTime(2025, 05, 15, 12, 00, 00);

            // Act
            var exam = new Exam(examId, eventTitle, eventDescription, date, startTime, endTime);

            // Assert
            Assert.AreEqual(exam.ExamID, examId);
            Assert.AreEqual(exam.EventTitle, eventTitle);
            Assert.AreEqual(exam.EventDescription, eventDescription);
            Assert.AreEqual(exam.Date, date);
            Assert.AreEqual(exam.StartTime, startTime);
            Assert.AreEqual(exam.EndTime, endTime);
        }
        [TestMethod]
        public void Test_Exam_Overlaps_True(){
            // Arrange
            var exam1 = new Exam(101, "Math Final", "Final Exam for Math", new DateTime(2025, 05, 15), 
                         new DateTime(2025, 05, 15, 09, 00, 00), new DateTime(2025, 05, 15, 12, 00, 00));
            var exam2 = new Exam(102, "Physics Final", "Final Exam for Physics", new DateTime(2025, 05, 15), 
                         new DateTime(2025, 05, 15, 11, 00, 00), new DateTime(2025, 05, 15, 14, 00, 00));

            // Act
            bool result = exam1.Overlaps(exam2);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_Exam_Overlaps_False(){
            // Arrange
            var exam1 = new Exam(101, "Math Final", "Final Exam for Math", new DateTime(2025, 05, 15), 
                         new DateTime(2025, 05, 15, 09, 00, 00), new DateTime(2025, 05, 15, 12, 00, 00));
            var exam2 = new Exam(102, "Physics Final", "Final Exam for Physics", new DateTime(2025, 05, 15), 
                         new DateTime(2025, 05, 15, 13, 00, 00), new DateTime(2025, 05, 15, 16, 00, 00));

            // Act
            bool result = exam1.Overlaps(exam2);

            // Assert
            Assert.IsFalse(result);
        }

    }
}