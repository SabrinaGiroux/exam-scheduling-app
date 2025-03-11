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
            // !!TODO: Implement password hashing!!
            return "";
        }

        /// <summary>
        /// Verifies if a given password from the user matches the stored hashed password
        /// </summary>
        public bool VerifyPassword(string password, string hashedPassword)
        {
            // !!TODO: Implement password verification!!
            return false;
        }
    }
}
