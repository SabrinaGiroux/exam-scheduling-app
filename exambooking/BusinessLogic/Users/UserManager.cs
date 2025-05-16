using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;
namespace ExamBooking.BusinessLogic
{


    /// Author: Sungeun Kim and Sabrina Giroux
    // <summary>
    /// Manages operations related to user accounts such as registration, login, update, and deletion.
    /// </summary>
    public class UserManager
    {
        private readonly ExamBookingContext _context;

        // Initializes the UserManager with the db context.
        public UserManager(ExamBookingContext context)
        {
            _context = context;
        }

        // Registers a new user as a Student or Teacher if the username or ID is not already taken
        public bool RegisterUser(string username, string name, int age, string pronouns, string description, string role, string password, string programOrHours)
        {
            if (_context.Users.Any(u => u.Username == username))
                return false;

            User? newUser = CreateUser(username, name, age, pronouns, description, role, password, programOrHours);

            if (newUser == null)
                return false;

            _context.Users.Add(newUser);
            _context.SaveChanges();
            return true;
        }

        /// <summary>
        /// Checks username and password to existing data to login a user
        /// </summary>
        public User? Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null || !user.Authenticate(password)) return null;
            return user;
        }

        /// <summary>
        /// Retrieves a user from the database by username
        /// </summary>
        public User? GetUserByUsername(string username)
        {
            User? userToFind = _context.Users.FirstOrDefault(u => u.Username == username);

            return userToFind;
        }

        /// <summary>
        /// Creates a user instance (Student or Teacher) based on the provided role
        /// </summary>
        internal User? CreateUser(string username, string name, int age, string pronouns, string description, string role, string password, string programOrHours)
        {
            // Hash the user's input password
            string hashedPassword = PasswordAuthenticator.HashPassword(password);

            User? newUser = null;

            // Create a new user based on if they are a student, teacher, or admin
            if (role == "Student")
            {
                if (!string.IsNullOrWhiteSpace(programOrHours))
                {
                    newUser = new Student(username, name, age, pronouns, description, hashedPassword, programOrHours);
                }
            }
            else if (role == "Teacher")
            {
                if (!string.IsNullOrWhiteSpace(programOrHours) && programOrHours.Contains("-"))
                {
                    string[] workingHours = programOrHours.Split(",");
                    newUser = new Teacher(username, name, age, pronouns, description, workingHours, hashedPassword);
                }
            }

            return newUser;
        }



        // / <summary>
        // / Updates a user's profile info in the database
        // / </summary>
        // / <returns> True if update succeeds, false if error saving changes</returns>
        public bool UpdateUser(User updatedUser)
        {
            // Since the DbSet sees the user has been changed, we only need to save changes
            var user = _context.Users.FirstOrDefault(u => u.UserID == updatedUser.UserID);
            if (user == null) return false;

            _context.Users.Update(updatedUser);
            _context.SaveChanges();
            return true;
        }

        // Delete a user account from the database
        // True if deletion succeeds, false if user not found
        public bool DeleteUser(int userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserID == userId);

            if (user == null) return false;

            _context.Users.Remove(user);
            _context.SaveChanges();

            return true;
        }
    }
}
