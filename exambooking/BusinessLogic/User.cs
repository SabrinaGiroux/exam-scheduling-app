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

        public string HashedPassword {get; private set;}

        public List<Exam> ParticipatingExam { get; set; } = new List<Exam>();

        /// <summary>
        /// Constructor to initialize user attributes
        /// </summary>
        public User(int userID, string username, string name, int age, string pronouns, string description, string password)
        {
            this.UserID = userID;
            this.Username = username;
            this.Name = name;
            this.Age = age;
            this.Pronouns = pronouns;
            this.Description = description;
            this.HashedPassword = password;

            // GetType() gets the name of the base class, while Name gets the name of the subclass
            this.Role = this.GetType().Name;
        }

        /// <summary>
        /// Method for user authentication 
        /// </summary>
        public bool Authenticate(string password){

            bool isAuthenticated = false;

            // Check if password is correct and set authentication status
            isAuthenticated = PasswordAuthenticator.VerifyPassword(password, this.HashedPassword);

            return isAuthenticated;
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
            if (newPassword != null) { 
                this.HashedPassword = PasswordAuthenticator.HashPassword(newPassword);
            }
            if (newDescription != null) { this.Description = newDescription; }
        }

        public void DeleteAccount(){
            foreach(User user in UserManager.users){
                if (user.Username == this.Username){
                    UserManager.users.Remove(user);
                }
            }
        }

        public void AddExam(Exam examToAdd){
            ParticipatingExam.Add(examToAdd);
        }
        public void RemoveExam(Exam examToAdd){
            ParticipatingExam.Remove(examToAdd);
        }
    }
}
