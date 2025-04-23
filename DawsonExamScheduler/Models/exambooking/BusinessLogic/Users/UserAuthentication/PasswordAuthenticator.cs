using System.Security.Cryptography;

namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim and Sabrina Giroux
    // <summary>
    /// Handles password authentication and encryption for the user (both Student&Teacher)
    /// </summary>
    public static class PasswordAuthenticator
    {
        private static int saltSize = 16;
        private static int hashLength = 32;

        private static int iterations = 100;
        /// <summary>
        /// Hashes a plaintext password for secure storage
        /// </summary>
        public static string HashPassword(string password)
        {
            // Generate the salt 
            byte[] salt = new byte[saltSize];
            using (RNGCryptoServiceProvider rngCsp = new RNGCryptoServiceProvider()){
                rngCsp.GetBytes(salt);
            }

            // Get a hashed password using the salt, hash algorithm sha256, and a length of 32 characters
            byte[] hashedPassword = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, hashLength);
  
            /* Store salt and hashed password together to return them together
            Had to research Array.copy, which is useful for copying one array to another*/
            byte[] hashBytes = new byte[saltSize + hashLength];
            Array.Copy(salt, 0, hashBytes, 0, saltSize);
            Array.Copy(hashedPassword, 0, hashBytes, saltSize, hashLength);

            return Convert.ToBase64String(hashBytes);
        }

        /// <summary>
        /// Verifies if a given password from the user matches the stored hashed password
        /// </summary>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            byte[] storedHash = Convert.FromBase64String(hashedPassword);

            // Extract the salt from the storedHash
            byte[] salt = new byte[saltSize];
            Array.Copy(storedHash, salt, saltSize);

            // Hash the input password with the same salt to compare
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, hashLength);

            // Check to ensure each byte in the array is the same
            for (int i = 0; i < hashLength; i++){
                if (hash[i] != storedHash[i + saltSize]) {
                    return false;
                }
            }

            return true;
        }
    }
}
