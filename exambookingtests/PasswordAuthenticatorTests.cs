// using System.ComponentModel;
// using ExamBooking.BusinessLogic;

// namespace ExamBooking.Tests
// {
//     /// <summary>
//     /// Unit tests for the PasswordAuthenticator class and ensures password hashing and verification work correctly
//     /// </summary>
//     [TestClass]
//     public class TestPasswordAuthenticator
//     {
//         // Tests that hashed passwords dont match plain text passwords
//         [TestMethod]
//         public void PasswordHashing_Secure()
//         {
//             // arrange
//             string passwordText = "test12345";

//             // act
//             string hashedPassword = PasswordAuthenticator.HashPassword(passwordText);

//             // assert
//             Assert.AreNotEqual(passwordText, hashedPassword);
//         }

//         //Tests that password verification succeeds for the correct password
//         [TestMethod]
//         public void PasswordVerification_MatchCorrectPassword()
//         {
//             string passwordText = "test12345";
//             string hashedPassword = PasswordAuthenticator.HashPassword(passwordText);

//             bool matchingPassword = PasswordAuthenticator.VerifyPassword(passwordText, hashedPassword);

//             Assert.AreEqual(true, matchingPassword);
//         }


//         //Tests that password verification does not succeed for the incorrect password
//         [TestMethod]
//         public void PasswordVerification_ReturnFalse()
//         {
//             string passwordText = "test12345";
//             string hashedPassword = PasswordAuthenticator.HashPassword(passwordText);
//             string incorrectPassword = "dogb43234";

//             bool matchingPassword = PasswordAuthenticator.VerifyPassword(incorrectPassword, hashedPassword);

//             Assert.AreEqual(false, matchingPassword);
//         }
//     }
// }
