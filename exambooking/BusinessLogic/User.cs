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
            this.UserID = userID;
            this.Username = username;
            this.Name = name;
            this.Age = age;
            this.Pronouns = pronouns;
            this.Description = description;

            // GetType() gets the name of the base class, while Name gets the name of the subclass
            this.Role = this.GetType().Name;
        }

        /// <summary>
        ///Abstract method for user authentication and this must be implemented by Student and Teacher classes
        /// </summary>
        public abstract bool Authenticate(string password);

        /// <summary>
        /// Updates user profile attributes
        /// </summary>
        public void UpdateProfile(string newName = null, string newPronouns = null, int newAge = 0,
                                  string newUsername = null, string newPassword = null, string newDescription = null)
        {
            // Note: validation may be added later
            if (newName != null) { this.Name = newName; }
            if (newPronouns != null) { this.Pronouns = newPronouns; }
            if (newAge != 0) { this.Age = newAge; }
            if (newUsername != null) { this.Username = newUsername; }
            if (newPassword != null) { 
                // replace hashed password here user id is equal to this user
            }
            if (newDescription != null) { this.Description = newDescription; }
        }
    }
}
