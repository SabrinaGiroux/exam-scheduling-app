using ExamBooking.Data;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Security.Cryptography;

namespace ExamBooking.Tests
{
    /// <summary>
    /// Unit tests for the UserManager class, ensuring database operations work correctly
    /// </summary>
    [TestClass]
    public class UserManagerTest
    {
        // !!NOTE: These tests require mocking!

        //Tests that a new user can be successfully registered in the database
        [TestMethod]
        public void RegisterUser_Succeed()
        {
            // Arrange
            var mockSet = new Mock<DbSet<User>>();
            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(m => m.Users).Returns(mockSet.Object);
            var service = new UserManager(mockContext.Object);
            
            // Act 
            service.RegisterUser(2093482132, "testUSER231212154606543", "testName", 43, "they/them", "Student", "pasdasdowf");

            // Assert
            mockSet.Verify(m => m.Add(It.IsAny<User>()), Times.Once());
            mockContext.Verify(m => m.SaveChanges(), Times.Once());
        }

         //Tests that a new user can be successfully logged on 
        [TestMethod]
        public void RegisterLogin_Succeed()
        {
            // !!TODO:Implement test case for successful user login!
        }

        ///Tests that retrieving an existing user by username works correctly
        [TestMethod]
        public void GetUserByUsername_ReturnCorrectUser()
        {
            // Arrange
            var listData = new List<User>();

            listData.Add(new Student(1032495, "user1439584", "name", 23, "prinouns", "descriptin", "Student", "password"));

            var data = listData.AsQueryable();

            var mockSet = new Mock<DbSet<User>>();
            mockSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(data.Provider);
            mockSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(m => m.Users).Returns(mockSet.Object);
            var service = new UserManager(mockContext.Object);
            
            // Act 
            var user = service.GetUserByUsername("user1439584");

            // Assert
            Assert.AreEqual(1032495, user.UserID);
            Assert.AreEqual("user1439584", user.Username);

        }
    }
}
