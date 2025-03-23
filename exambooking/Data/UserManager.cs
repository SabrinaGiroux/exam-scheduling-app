namespace ExamBooking.DataAccess

{
    using ExamBooking.BusinessLogic;
    
    /// Author: Sungeun Kim 
    // <summary>
    /// This class manages database operations related to user accounts
    /// </summary>
    public class UserDatabaseManager
    {
        /// <summary>
        ///Registers a new user as a Student or Teacher
        /// </summary>
        public bool RegisterUser(string userID, string username, string name, int age, string pronouns, string role, string password)
        {
            // 1. check to ensure that userID does not already exist in database
            // 2. add to database
            // 3. return true, or false if there is an exception thrown
            return false;
            
        }

        public bool Login(string username, string password)
        {
            // 1. Get stored hash for the user from the database
            // 2. Use VerifyPassword method and return its output
            return false;
        }

        /// <summary>
        /// Retrieves a user from the database by username
        /// </summary>
        public User GetUserByUsername(string username)
        {
            // !!TODO: Implement database query to fetch user!!
            return null;
        }

        /// <summary>
        /// Stores a new user in the database
        /// </summary>
        public bool CreateUser(User newUser)
        {
            // !!TODO: Implement database insertion logic!!
            return false;
        }

        /// <summary>
        /// Updates a user's profile info in the database
        /// </summary>
        public bool UpdateUser(User updatedUser)
        {
            // !!TODO: Implement database update logic!!
            return false;
        }

        /// <summary>
        /// Delete a user account in the database
        /// </summary>
        public bool DeleteUser(User delUser)
        {
            // !!TODO: Implement database delete logic!!
            return false;
        }
    }
}
