using Moq;
using ExamBooking.BusinessLogic;
using ExamBooking.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using ExamBooking.BusinessLogic.Users;


namespace ExamBooking.Tests{
    [TestClass]
    public class ExamManagerTests{
        [TestMethod]
        public void CreateExam_ShouldAddExamAndSaveChanges(){
            // Arrange
            var mockSet = new Mock<DbSet<Exam>>();
            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(m => m.Exams).Returns(mockSet.Object);
        
            var manager = new ExamManager(mockContext.Object);
            var exam = new Exam(
                examID: 1,
                eventTitle: "Math Final",
                eventDescription: "Algebra Exam",
                date: new DateTime(2023, 12, 15),
                startTime: new DateTime(2023, 12, 15, 9, 0, 0),
                endTime: new DateTime(2023, 12, 15, 11, 0, 0),
                teacherId: 1,
                roomId: 101
            );

            // Act
            manager.CreateExam(exam);

            // Assert
            mockSet.Verify(m => m.Add(It.IsAny<Exam>()), Times.Once());
            mockContext.Verify(m => m.SaveChanges(), Times.Once());
        }
        [TestMethod]
        public void AddAttendee_ShouldAddStudentAndSaveChanges(){
            // Arrange
            var mockSet = new Mock<DbSet<Exam>>();
            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(m => m.Exams).Returns(mockSet.Object);
    
            var manager = new ExamManager(mockContext.Object);
            var exam = new Exam(1, "Math", "Final", 
                      DateTime.Now, DateTime.Now, DateTime.Now.AddHours(2), 
                      1);
            var student = new Student(1, "student1", "John", 20, "he/him", "my name is john", "123", "Compsci");

            // Mock Find to return our exam
            mockSet.Setup(m => m.Find(1)).Returns(exam);

            // Act
            manager.AddAttendee(1, student);

            // Assert
            mockContext.Verify(m => m.SaveChanges(), Times.Once());
        }
    }
}
       