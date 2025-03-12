namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim 
    // <summary>
    /// Abstract base class for system users (both Students & Teachers)
    /// This provides shared properties and an authentication method
    /// </summary>
    public abstract class User : IUserOperations
    {
        // Unique user ID
        public string UserID { get; set; }

        //User's login username
        public string Username { get; set; }

        // Full name of user
        public string Name { get; set; }

        // User's age
        public int Age { get; set; }

        // User's pronouns
        public string Pronouns { get; set; }

        // User description
        public string Description { get; set; }

        // Student OR Teacher
        public string Role { get; protected set; }

        /// <summary>
        /// Constructor to initialize user attributes
        /// </summary>
        public User(string userID, string username, string name, int age, string pronouns, string description)
        {
            // !!tODO: Initialize user properties!!
        }

        /// <summary>
        ///Abstract method for user authentication and this must be implemented by Student and Teacher classes
        /// </summary>
        public abstract bool Authenticate(string password);

        /// <summary>
        /// Updates user profile attributes
        /// </summary>
        public void UpdateProfile(string newName = null, string newPronouns = null, int newAge = null,
                                  string newUsername = null, string newPassword = null, string newDescription = null)
        {
            //!!TODO: Implement logic to update user profile attributes!!
        }
    }
}
