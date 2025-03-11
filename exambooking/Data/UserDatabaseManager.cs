namespace ExamBooking.DataAccess
{
    /// Author: Sungeun Kim 
    // <summary>
    /// This class manages database operations related to user accounts
    /// </summary>
    public class UserDatabaseManager
    {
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
    }
}
