using ExamBooking.Data;

namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun & Sabrina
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

        //List of exams the user is participating in
        public List<Exam> ParticipatingExam { get; set; }

<<<<<<< HEAD
        public List<Exam> ParticipatingExam { get; set; } = new List<Exam>();
=======
        private List<User> users;
>>>>>>> e72e45a4a53b1d3659cb97846c12360aaf26bb96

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
            // this HashedPassword is already hashed by UserManager
            this.HashedPassword = password;
<<<<<<< HEAD
=======
            ParticipatingExams = new List<Exam>();
            users = new List<User>();
>>>>>>> e72e45a4a53b1d3659cb97846c12360aaf26bb96

            // GetType() gets the name of the base class, while Name gets the name of the subclass
            this.Role = this.GetType().Name;
        }

        /// <summary>
        /// Authenticates the user by verifying the provided password
        /// </summary>
        public bool Authenticate(string password)
        {

            bool isAuthenticated = false;

            // Check if password is correct and set authentication status
            isAuthenticated = PasswordAuthenticator.VerifyPassword(password, this.HashedPassword);

            return isAuthenticated;
        }

<<<<<<< HEAD
=======

>>>>>>> e72e45a4a53b1d3659cb97846c12360aaf26bb96
        /// <summary>
        /// Updates user profile attributes
        /// </summary>
        public void UpdateProfile(string? newName = null, string? newPronouns = null, int newAge = 0,
                                  string? newUsername = null, string? newPassword = null, string? newDescription = null)
        {
            // Note: validation may be added later
            if (newName != null && !string.IsNullOrWhiteSpace(newName)) { this.Name = newName; }
            if (newPronouns != null) { this.Pronouns = newPronouns; }
            if (newAge != 0) { this.Age = newAge; }
            if (newUsername != null && !string.IsNullOrWhiteSpace(newUsername)) { this.Username = newUsername; }
            if (newPassword != null)
            {
                this.HashedPassword = PasswordAuthenticator.HashPassword(newPassword);
            }
            if (newDescription != null) { this.Description = newDescription; }

            //Persists changes to csv
            UserManager.UpdateUser(this);
        }

<<<<<<< HEAD
        public void DeleteAccount(){
            foreach(User user in UserManager.users){
                if (user.Username == this.Username){
                    UserManager.users.Remove(user);
=======
        //Deletes the user acc by clearing participation and removing from storage
        public void DeleteAccount()
        {
            ParticipatingExams.Clear();


            // ----!!We can call DeleteUser method here!!---- //
            /*
            foreach (User user in users)
            {
                if (user.Username == userName)
                {
                    users.Remove(user);
>>>>>>> e72e45a4a53b1d3659cb97846c12360aaf26bb96
                }
            }
            */
            UserManager.DeleteUser(this);
        }

        // Adds an exam to the user's participation list
        public void AddExam(Exam examToAdd)
        {
            if (!ParticipatingExams.Contains(examToAdd))
            {
                ParticipatingExams.Add(examToAdd);
            }
        }

        // Removes an exam from the user's participation list
        public void RemoveExam(Exam examToRemove)
        {
            ParticipatingExam.Remove(examToRemove);
        }

        // Returns a string representation of the user
        public override string ToString()
        {
            return $"[{Role}] ID: {UserID}, Username: {Username}, Name: {Name}, Age: {Age}, Pronouns: {Pronouns}, Description: {Description}";
        }
    }
}
