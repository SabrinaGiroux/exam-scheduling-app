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
            var listData = new List<Exam>();
            listData.Add(new Exam(1, "Math", "Final", 
                      DateTime.Now, DateTime.Now, DateTime.Now.AddHours(2), 
                      1));

            var data = listData.AsQueryable();

            var mockSet = new Mock<DbSet<Exam>>();
            mockSet.As<IQueryable<Exam>>().Setup(m => m.Provider).Returns(listData.AsQueryable().Provider);
            mockSet.As<IQueryable<Exam>>().Setup(m => m.Expression).Returns(listData.AsQueryable().Expression);
            mockSet.As<IQueryable<Exam>>().Setup(m => m.ElementType).Returns(listData.AsQueryable().ElementType);
            mockSet.As<IQueryable<Exam>>().Setup(m => m.GetEnumerator()).Returns(listData.AsQueryable().GetEnumerator());

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(m => m.Exams).Returns(mockSet.Object);
    
            var manager = new ExamManager(mockContext.Object);
            var exam = new Exam(1, "Math", "Final", 
                      DateTime.Now, DateTime.Now, DateTime.Now.AddHours(2), 
                      1);
            var student = new Student(1, "student1", "John", 20, "he/him", "my name is john", "123", "Compsci");

            mockSet.Setup(m => m.Find(1)).Returns(exam);

            // Act
            manager.AddAttendee(1, student);

            // Assert
            mockContext.Verify(m => m.SaveChanges(), Times.Once());
        }
        [TestMethod]
        public void UpdateExam_ShouldSaveChanges(){
            // Arrange
            var mockSet = new Mock<DbSet<Exam>>();
            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(m => m.Exams).Returns(mockSet.Object);
    
            var manager = new ExamManager(mockContext.Object);
            var exam = new Exam(1, "Old Title", "Old Desc", 
                      DateTime.Now, DateTime.Now, DateTime.Now.AddHours(2), 
                      1);

            // Act
            manager.UpdateExam(exam);

            // Assert
            mockSet.Verify(m => m.Update(It.IsAny<Exam>()), Times.Once());
            mockContext.Verify(m => m.SaveChanges(), Times.Once());
        }
        [TestMethod]
        public void ExamToString_ReturnsCorrectFormat()
        {
            // Arrange
            var exam = new Exam(
                examID: 3,
                eventTitle: "Algorithms Final",
                eventDescription: "Sorting and searching algorithms",
                date: new DateTime(2023, 12, 20),
                startTime: new DateTime(2023, 12, 20, 13, 0, 0),                endTime: new DateTime(2023, 12, 20, 16, 0, 0),
                teacherId: 103,
                roomId: 12
            );

            // Act
            var result = exam.ToString();

            // Assert
            StringAssert.Contains(result, "Exam ID: 3");
            StringAssert.Contains(result, "Event Title: Algorithms Final");
            StringAssert.Contains(result, "Date: 2023-12-20");
            StringAssert.Contains(result, "Start Time: 18:00");
            StringAssert.Contains(result, "Room ID: 12");
        }
        [TestMethod]
        public void ViewAllExams_NoExams_ReturnsEmptyMessage()
        {
            // Arrange
            var listData = new List<Exam>();
            var mockSet = new Mock<DbSet<Exam>>();
            mockSet.As<IQueryable<Exam>>().Setup(m => m.Provider).Returns(listData.AsQueryable().Provider);
            mockSet.As<IQueryable<Exam>>().Setup(m => m.Expression).Returns(listData.AsQueryable().Expression);
            mockSet.As<IQueryable<Exam>>().Setup(m => m.ElementType).Returns(listData.AsQueryable().ElementType);
            mockSet.As<IQueryable<Exam>>().Setup(m => m.GetEnumerator()).Returns(listData.AsQueryable().GetEnumerator());

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(m => m.Exams).Returns(mockSet.Object);
            var service = new ExamManager(mockContext.Object);

            // Act
            var result = service.ViewAllExams();

            // Assert
            Assert.AreEqual("There are no exams.", result);
        }
         [TestMethod]
        public void GetTeacherExams_FiltersCorrectly()
        {
            // Arrange
            var teacherId = 105;
            var startDate = new DateTime(2023, 12, 1);
            var endDate = new DateTime(2023, 12, 31);

            var listData = new List<Exam>
            {
                new Exam(5, "Exam A", "Desc A", new DateTime(2023, 12, 10), 
                    new DateTime(2023, 12, 10, 9, 0, 0), new DateTime(2023, 12, 10, 11, 0, 0), teacherId),
                new Exam(6, "Exam B", "Desc B", new DateTime(2023, 12, 15), 
                    new DateTime(2023, 12, 15, 13, 0, 0), new DateTime(2023, 12, 15, 15, 0, 0), 999), // Different teacher
                new Exam(7, "Exam C", "Desc C", new DateTime(2024, 1, 10),  // Outside date range
                    new DateTime(2024, 1, 10, 9, 0, 0), new DateTime(2024, 1, 10, 11, 0, 0), teacherId)
            };

            var mockSet = new Mock<DbSet<Exam>>();
            mockSet.As<IQueryable<Exam>>().Setup(m => m.Provider).Returns(listData.AsQueryable().Provider);
            mockSet.As<IQueryable<Exam>>().Setup(m => m.Expression).Returns(listData.AsQueryable().Expression);
            mockSet.As<IQueryable<Exam>>().Setup(m => m.ElementType).Returns(listData.AsQueryable().ElementType);
            mockSet.As<IQueryable<Exam>>().Setup(m => m.GetEnumerator()).Returns(listData.AsQueryable().GetEnumerator());

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(m => m.Exams).Returns(mockSet.Object);
            var service = new ExamManager(mockContext.Object);

            // Act
            var results = service.GetTeacherExams(teacherId, startDate, endDate);

            // Assert
            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("Exam A", results[0].EventTitle);
        }

    }
}
       