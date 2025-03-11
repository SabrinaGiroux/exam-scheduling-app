namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim 
    // <summary>
    /// Abstract base class for system users (both Students & Teachers)
    /// This provides shared properties and an authentication method
    /// </summary>
    public abstract class User
    {
        // Unique user ID
        public string UserID { get; set; }

        // Full name of user
        public string Name { get; set; }

        // Student OR Teacher
        public string Role { get; protected set; }

        // User description
        public string Description { get; set; }

        /// <summary>
        /// Constructor to initialize user attributes
        /// </summary>
        public User(string userID, string name, string description)
        {
            UserID = userID;
            Name = name;
            Description = description;
        }

        /// <summary>
        /// Abstract method to be implemented by derived classes for authentication
        /// </summary>
        public abstract bool Authenticate(string password);
    }
}
