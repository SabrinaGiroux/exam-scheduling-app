using System.Security.Cryptography;

namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim 
    // <summary>
    /// Handles password authentication and encryption for the user (both Student&Teacher)
    /// </summary>
    public class PasswordAuthenticator
    {
        /// <summary>
        /// Hashes a plaintext password for secure storage
        /// </summary>
        public string HashPassword(string password)
        {
            // Generate the salt 
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            // Get a hashed password using the salt, hash algorithm sha256, and a length of 32 characters
            byte[] hashedPassword = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100, HashAlgorithmName.SHA256, 32);

            return Convert.ToBase64String(hashedPassword);
        }

        /// <summary>
        /// Verifies if a given password from the user matches the stored hashed password
        /// </summary>
        public bool VerifyPassword(string password, string hashedPassword)
        {
            
        }
    }
}
