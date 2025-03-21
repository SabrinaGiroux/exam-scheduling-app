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
            //!!ODO: Implement logic to register a user as a Student or Teacher!!
            return false;
        }

        public bool Login(string username, string name, int age, string pronouns, string role, string password)
        {
            //!!ODO: Implement logic to login a user as a Student or Teacher!!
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
