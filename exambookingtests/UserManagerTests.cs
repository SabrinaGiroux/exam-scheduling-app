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
            //!! TODO: Implement test case for retrieving user!!
        }
    }
}
