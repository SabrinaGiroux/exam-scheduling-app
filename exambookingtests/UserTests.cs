using ExamBooking.BusinessLogic;

namespace ExamBooking.Tests
{
    /// <summary>
    /// Unit tests for the User class, ensuring authentication and profile updates work correctly
    /// </summary>
    [TestClass]
    public class UserTests
    {
        private User testUser;

        /// Tests that updating a user's name correctly updates the value
        [TestMethod]
        public void UpdateProfile_UpdateName()
        {
            // arrange
            testUser = new Student(1, "", "name", 0, "", "", "");

            // act
            testUser.UpdateProfile("new name");

            // assert
            Assert.AreEqual("new name", testUser.Name);

        }

        /// Tests that authentication fails when the wrong password is provided
        /// Will need mocking to work correctly (mockUser)
        [TestMethod]
        public void Authenticate_WrongPassword_ReturnFalse()
        {
            //!! TODO: Implement test case for incorrect password authentication
        }
    }
}
