using exambooking;
namespace exambookingtests{
    [TestClass]
    public class ExamManagerTests{
        [TestMethod]
        public void TestAdd(){
            //Arrange
            ExamManager examManager = new ExamManager();
            Exam exam1 = new Exam(101, "CS101", 1, "Computer Science", "Dr. John Smith", 50, "Room 101", new DateTime(2025, 6, 15), new DateTime(2025, 6, 15, 9, 0, 0), new DateTime(2025, 6, 15, 12, 0, 0));
            //Act
            examManager.AddExam(exam1);
            List<Exam> exams = examManager.GetExams();
            //assert
            Assert.AreEqual(exam1, exams[0]);
        }
        [TestMethod]
        public void TestUpdateExam(){
            //Arrange
            ExamManager examManager = new ExamManager();
            Exam exam1 = new Exam(101, "CS101", 1, "Computer Science", "Dr. John Smith", 50, "Room 101", new DateTime(2025, 6, 15), new DateTime(2025, 6, 15, 9, 0, 0), new DateTime(2025, 6, 15, 12, 0, 0));
            Exam exam2 = new Exam(102, "MATH101", 1, "Mathematics", "Dr. Jane Doe", 40, "Room 102", new DateTime(2025, 6, 16), new DateTime(2025, 6, 16, 10, 0, 0), new DateTime(2025, 6, 16, 13, 0, 0));
            Exam updatedExam = new Exam(102, "MATH101", 1, "Advanced Mathematics", "Dr. Jane Doe", 45, "Room 103", new DateTime(2025, 6, 16), new DateTime(2025, 6, 16, 11, 0, 0), new DateTime(2025, 6, 16, 14, 0, 0));
            //Act
            examManager.AddExam(exam1);
            examManager.AddExam(exam2);
            examManager.UpdateExam(102, updatedExam);
            List<Exam> exams = examManager.GetExams();
            //Assert
            Assert.AreEqual(updatedExam, exams[1]);
        }
        [TestMethod]
        public void TestDeleteExam(){
            //Arrange
            ExamManager examManager = new ExamManager();
            Exam exam1 = new Exam(101, "CS101", 1, "Computer Science", "Dr. John Smith", 50, "Room 101", new DateTime(2025, 6, 15), new DateTime(2025, 6, 15, 9, 0, 0), new DateTime(2025, 6, 15, 12, 0, 0));
            Exam exam2 = new Exam(102, "MATH101", 1, "Mathematics", "Dr. Jane Doe", 40, "Room 102", new DateTime(2025, 6, 16), new DateTime(2025, 6, 16, 10, 0, 0), new DateTime(2025, 6, 16, 13, 0, 0));
            //Act
            examManager.AddExam(exam1);
            examManager.AddExam(exam2);
            examManager.DeleteExam(101);
            List<Exam> exams = examManager.GetExams();
            //Assert
            Assert.AreEqual(examManager.Length(),1);
        }
    }
}

