using ExamBooking.DataAccess;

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
        public int UserID { get; set; }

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

        public string HashedPassword { get; private set; }

        private List<User> users;

        public List<Exam> ParticipatingExam { get; set; } = new List<Exam>();

        /// <summary>
        /// Constructor to initialize user attributes
        /// </summary>
        public User(int userID, string username, string name, int age, string pronouns, string description, string password)
        {
            // Validation for properties to throw ArgumentException, not returning error
            if (userID < 0)
            {
                throw new ArgumentException("User ID cannot be negative");
            }
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty");
            }
            if (age < 0)
            {
                throw new ArgumentException("Age cannot be negative");
            }

            this.UserID = userID;
            this.Username = username;
            this.Name = name;
            this.Age = age;
            this.Pronouns = pronouns;
            this.Description = description;
            this.HashedPassword = password;
            users = new List<User>();

            // GetType() gets the name of the base class, while Name gets the name of the subclass
            this.Role = this.GetType().Name;
        }

        /// <summary>
        /// Method for user authentication 
        /// </summary>
        public bool Authenticate(string password)
        {

            bool isAuthenticated = false;

            // Check if password is correct and set authentication status
            isAuthenticated = PasswordAuthenticator.VerifyPassword(password, this.HashedPassword);

            return isAuthenticated;
        }

        public void AddUser(User user)
        {
            users.Add(user);
        }

        /// <summary>
        /// Updates user profile attributes
        /// </summary>
        public void UpdateProfile(string? newName = null, string? newPronouns = null, int newAge = 0,
                                  string? newUsername = null, string? newPassword = null, string? newDescription = null)
        {
            // Note: validation may be added later
            if (newName != null) { this.Name = newName; }
            if (newPronouns != null) { this.Pronouns = newPronouns; }
            if (newAge != 0) { this.Age = newAge; }
            if (newUsername != null) { this.Username = newUsername; }
            if (newPassword != null)
            {
                this.HashedPassword = PasswordAuthenticator.HashPassword(newPassword);
            }
            if (newDescription != null) { this.Description = newDescription; }
        }

        public void DeleteAccount(string userName)
        {
            foreach (User user in users)
            {
                if (user.Username == userName)
                {
                    users.Remove(user);
                }
            }
        }

        public void AddExam(Exam examToAdd)
        {
            ParticipatingExam.Add(examToAdd);
        }
        public void RemoveExam(Exam examToAdd)
        {
            ParticipatingExam.Remove(examToAdd);
        }
    }
}
