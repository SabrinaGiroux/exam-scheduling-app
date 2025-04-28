using ExamBooking.Data;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using Microsoft.EntityFrameworkCore;
using Moq;
// using System.Collections.Generic;
// using ExamBooking.BusinessLogic;

namespace ExamBooking.Tests
{
    [TestClass]
    public class ResourceManagerTest
    {
        private Teacher GetMockTeacher()
        {
            return new Teacher(
                userID: 1234,
                username: "teacher1",
                name: "Teacher One",
                age: 40,
                pronouns: "she/her",
                workingHours: new[] { "08:00-12:00", "13:00-17:00" },
                hashedPassword: "hashed_pw"
            );
        }

        [TestMethod]
        public void AddResource_ValidTeacher_AddsSuccessfully()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Resource>>();
            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(c => c.Resources).Returns(mockSet.Object);

            var manager = new ResourceManager(mockContext.Object);
            var teacher = GetMockTeacher();
            var resource = new GenericResource("Pen", "Consumable", 50, true, "general", null, DateTime.UtcNow.AddDays(30));

            // Act
            manager.AddResource(resource, teacher);

            // Assert
            mockSet.Verify(m => m.Add(It.IsAny<Resource>()), Times.Once);
            mockContext.Verify(m => m.SaveChanges(), Times.Once);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddResource_NullTeacher_ThrowsException()
        {
            // Arrange
            var manager = new ResourceManager(new Mock<ExamBookingContext>().Object);
            var resource = new GenericResource("Pen", "Consumable", 50, true, "Stationery", null, DateTime.UtcNow);

            // Act
            manager.AddResource(resource, null);
        }

        [TestMethod]
        public void GetResourcesByType_ReturnsResources()
        {
            // Arrange
            var resources = new List<Resource>
            {
                new GenericResource("Pen", "Consumable", 10, true, "Stationery", null, DateTime.UtcNow),
                new GenericResource("Desk", "Reusable", 3, true, "Furniture", 1, DateTime.UtcNow)
            }.AsQueryable();
            // *AsQueryable method converts a normal List<T> into an IQueryable<T>, so this makes working with my DbSet<Resource>, and used to mock a queryable data source using in memory data, not the simple in memory list
            
            var mockSet = new Mock<DbSet<Resource>>();
            mockSet.As<IQueryable<Resource>>().Setup(m => m.Provider).Returns(resources.Provider);
            mockSet.As<IQueryable<Resource>>().Setup(m => m.Expression).Returns(resources.Expression);
            mockSet.As<IQueryable<Resource>>().Setup(m => m.ElementType).Returns(resources.ElementType);
            mockSet.As<IQueryable<Resource>>().Setup(m => m.GetEnumerator()).Returns(resources.GetEnumerator());

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(c => c.Resources).Returns(mockSet.Object);

            var manager = new ResourceManager(mockContext.Object);

            // Act
            var result = manager.GetResourcesByType("Reusable");

            // Assert
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Desk", result[0].Name);
        }

        [TestMethod]
        public void GetResourceById_ValidId_ReturnsResource()
        {
            // Arrange
            var resource = new GenericResource("Marker", "Consumable", 30, true, "Office", null, DateTime.UtcNow);
            var mockSet = new Mock<DbSet<Resource>>();
            mockSet.Setup(m => m.Find(1)).Returns(resource);

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(c => c.Resources).Returns(mockSet.Object);

            var manager = new ResourceManager(mockContext.Object);

            // Act
            var result = manager.GetResourceById(1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Marker", result.Name);
        }

        [TestMethod]
        public void GetResourceById_InvalidId_ReturnsNull()
        {
            var mockSet = new Mock<DbSet<Resource>>();
            mockSet.Setup(m => m.Find(It.IsAny<int>())).Returns((Resource)null);

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(c => c.Resources).Returns(mockSet.Object);

            var manager = new ResourceManager(mockContext.Object);

            // Act
            var result = manager.GetResourceById(99);

            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void RemoveResource_ExistingResource_ReturnsTrue()
        {
            var resource = new GenericResource("Whiteboard", "Reusable", 1, true, "Classroom", 1, DateTime.UtcNow);
            var mockSet = new Mock<DbSet<Resource>>();
            mockSet.Setup(m => m.Find(1)).Returns(resource);

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(c => c.Resources).Returns(mockSet.Object);

            var manager = new ResourceManager(mockContext.Object);

            // Act
            var result = manager.RemoveResource(1);

            // Assert
            Assert.IsTrue(result);
            mockSet.Verify(m => m.Remove(It.IsAny<Resource>()), Times.Once);
            mockContext.Verify(m => m.SaveChanges(), Times.Once);
        }

        [TestMethod]
        public void RemoveResource_NonExisting_ReturnsFalse()
        {
            var mockSet = new Mock<DbSet<Resource>>();
            mockSet.Setup(m => m.Find(It.IsAny<int>())).Returns((Resource)null);

            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(c => c.Resources).Returns(mockSet.Object);

            var manager = new ResourceManager(mockContext.Object);

            // Act
            var result = manager.RemoveResource(500);

            // Assert
            Assert.IsFalse(result);
            mockSet.Verify(m => m.Remove(It.IsAny<Resource>()), Times.Never);
            mockContext.Verify(m => m.SaveChanges(), Times.Never);
        }

        [TestMethod]
        public void UpdateResource_ModifiesAndSaves()
        {
            var resource = new GenericResource("Laptop", "Reusable", 5, true, "Electronics", 1, DateTime.UtcNow);

            var mockSet = new Mock<DbSet<Resource>>();
            var mockContext = new Mock<ExamBookingContext>();
            mockContext.Setup(c => c.Resources).Returns(mockSet.Object);

            var manager = new ResourceManager(mockContext.Object);

            // Act
            manager.UpdateResource(resource);

            // Assert
            mockSet.Verify(m => m.Update(resource), Times.Once);
            mockContext.Verify(m => m.SaveChanges(), Times.Once);
        }
    }
}
