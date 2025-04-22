using ExamBooking.BusinessLogic;

namespace ExamBooking.Tests
{
    /// <summary>
    /// Unit tests for the User class, ensuring authentication and profile updates work correctly
    /// </summary>
    [TestClass]
    public class UserTests
    {
        /// Tests that updating a user's name correctly updates the value
        [TestMethod]
        public void UpdateProfile_UpdateName()
        {


        }

        /// Tests that authentication fails when the wrong password is provided
        [TestMethod]
        public void Authenticate_WrongPassword_ReturnFalse()
        {
            //!! TODO: Implement test case for incorrect password authentication
        }
    }
}
