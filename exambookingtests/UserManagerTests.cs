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

         //Tests that a new user can be successfully logged on 
        [TestMethod]
        public void UserLogin_Succeed()
        {
            // Arrange
            var listData = new List<User>();

            string HashedPassword = PasswordAuthenticator.HashPassword("password59654");
            listData.Add(new Student(1032495, "user1439584", "name test 12935", 23, "prinouns", "descriptin", HashedPassword, "cs"));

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
            var user = service.Login("user1439584", "password59654");

            // Assert
            Assert.AreEqual(1032495, user.UserID);
            Assert.AreEqual("name test 12935", user.Name);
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

         [TestMethod]
         public void UpdateUser_SuccessfullyUpdate()
        {
            // Arrange
            var listData = new List<User>();

            string HashedPassword = PasswordAuthenticator.HashPassword("password");
            listData.Add(new Student(1032495, "blahtest213923", "blah test", 23, "she/her", "description", HashedPassword, "electrical engineering"));

            var data = listData.AsQueryable();

            var mockSet = new Mock<DbSet<User>>();
            mockSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(data.Provider);
            mockSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(m => m.Users).Returns(mockSet.Object);
            var service = new UserManager(mockContext.Object);
            
            User updatedUser = new Student(1032495, "blahtest213923","blah test", 23, "she/her", "this is a new description!", HashedPassword, "electrical engineering");
            
            // Act 
            bool success =  service.UpdateUser(updatedUser);

            // Assert
            Assert.AreEqual(true, success);
            Assert.AreEqual("this is a new description!", updatedUser.Description);

        }

        [TestMethod]        
        public void DeleteUser_Success()
        {
            // Arrange
            var listData = new List<User>();

            string HashedPassword = PasswordAuthenticator.HashPassword("delete");
            listData.Add(new Student(4325945, "todelete", "user to delete", 56, "he/him", "delete", HashedPassword, "program"));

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
            bool success =  service.DeleteUser(4325945);

            // Assert
            Assert.AreEqual(true, success);
            mockSet.Verify(m => m.Remove(It.IsAny<User>()), Times.Once());
            mockContext.Verify(m => m.SaveChanges(), Times.Once());
        }

        //Tests that a new user can be successfully registered in the database
        // Currently this test gets stuck on CreateUser because it requires user input
        // This will be changed so that it can tested
        // [TestMethod]
        // public void RegisterUser_Succeed()
        // {
        //     // Arrange

        //     var data = new List<User>().AsQueryable();

        //     var mockSet = new Mock<DbSet<User>>();
        //     mockSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(data.Provider);
        //     mockSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(data.Expression);
        //     mockSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(data.ElementType);
        //     mockSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
            
        //     var mockContext = new Mock<ExamBookingContext>();
        //     mockContext.Setup(m => m.Users).Returns(mockSet.Object);
        //     var service = new UserManager(mockContext.Object);
            
        //     // Act 
        //     service.RegisterUser(2093482132, "testUSER231212154606543", "testName", 43, "they/them", "Student", "pasdasdowf");

        //     // Assert
        //     mockSet.Verify(m => m.Add(It.IsAny<User>()), Times.Once());
        //     mockContext.Verify(m => m.SaveChanges(), Times.Once());
        // }


    }
}
