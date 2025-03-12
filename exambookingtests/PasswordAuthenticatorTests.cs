using ExamBooking.BusinessLogic;

namespace ExamBooking.Tests
{
    /// <summary>
    /// Unit tests for the PasswordAuthenticator class and ensures password hashing and verification work correctly
    /// </summary>
    [TestClass]
    public class TestPasswordAuthenticator
    {
        // Tests that hashed passwords dont match plain text passwords
        [TestMethod]
        public void PasswordHashing_Secure()
        {
            //!!TODO:Implement test case for password hashing!!
        }

        //Tests that password verification succeeds for the correct password
        [TestMethod]
        public void PasswordVerification_MatchCorrectPassword()
        {
            //!!TODO:implement test case for password verification
        }
    }
}
