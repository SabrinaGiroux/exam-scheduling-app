using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using ExamBooking.Data;
using SQLitePCL;
namespace ExamBooking.BusinessLogic
{


    /// Author: Sungeun Kim and Sabrina Giroux
    // <summary>
    /// This class manages operations related to user accounts
    /// </summary>
    public class UserManager
    {
        private static UserCSVImporter userImporter = new UserCSVImporter("./Data/user.csv");
        
        private readonly ExamBookingContext _context;

        public UserManager(ExamBookingContext context)
        {
            _context = context;
        }
        

        /// <summary>
        ///Registers a new user as a Student or Teacher
        /// </summary>
        public bool RegisterUser(int userID, string username, string name, int age, string pronouns, string role, string password,
                                        string program = null, string[] workingHours = null, ResourceManager resourceManager = null)
        {
            List<User> users = GetAllUsers();
            //This checks if any user in the users list has a matching UserID or Username
            if (users.Any(u => u.UserID == userID || u.Username == username))
            {
                return false;
            }

            //This uses switch with ternary operators to create the appropriate user type, returning null if required parameters are missing
            User? newUser = role switch
            {
                "Student" => CreateUser(userID, username, name, age, pronouns, role, password),
                "Teacher" => CreateUser(userID, username, name, age, pronouns, role, password),
                _ => null
            };

            if (newUser == null) return false;


            // Add to database 
            _context.Users.Add(newUser);
            _context.SaveChanges();

            return true;
        }

        /// <summary>
        /// Checks username and password to existing data to login a user
        /// </summary>
        public User? Login(string username, string password)
        {
            bool validLogin = false;
            // 1. Check if user exists
            User? currentUser = this.GetUserByUsername(username);

            // Check password using Authenticate method
            if (currentUser != null)
            {
                validLogin = currentUser.Authenticate(password);
            }

            // If password is wrong, set currentUser to null
            if (validLogin == false)
            {
                currentUser = null;
            }

            // Note: currently returns null if there is an error, should be changed
            return currentUser;
        }

        /// <summary>
        /// Retrieves a user from the database by username
        /// </summary>
        public User? GetUserByUsername(string username)
        {
            User? userToFind = _context.Users.Single(u => u.Username == username);

            return userToFind;
        }

        public List<User> GetAllUsers()
        {
           List<User> listUsers = _context.Users.ToList();
           return listUsers;
        }

        /// <summary>
        /// Returns a created user depending on if they are a teacher or student
        /// </summary>
        internal User? CreateUser(int userID, string username, string name, int age, string pronouns, string role, string password)
        {
            // Hash the user's input password
            string hashedPassword = PasswordAuthenticator.HashPassword(password);

            User? newUser = null;

            // Create a new user based on if they are a student, teacher, or admin
            if (role == "Student")
            {
                Console.Write("Please enter your program: ");
                string? program = Console.ReadLine();

                if (program != null)
                {
                    newUser = new Student(userID, username, name, age, pronouns, program, hashedPassword);
                }
            }
            else if (role == "Teacher")
            {
                Console.Write("Please enter your working hours (seperated by commas): ");
                string? workingHoursInput = Console.ReadLine();

                if (workingHoursInput == null || !workingHoursInput.Contains(","))
                {
                    return null; 
                }

                string[] workingHours = workingHoursInput.Split(",");

                newUser = new Teacher(userID, username, name, age, pronouns, workingHours, hashedPassword, new ResourceManager());
            }

            return newUser;
        }

        /// <summary>
        /// Updates a user's profile info in the database
        /// </summary>
        /// <returns> True if update succeeds, false if error saving changes</returns>
        public bool UpdateUser()
        {
            // Since the DbSet sees the user has been changed, we only need to save changes
            _context.SaveChanges();
            return true;
        }

        /// <summary>
        /// Delete a user account from the database
        /// </summary>
        /// <param> delUser: The user to delete</param>
        /// <returns> True if deletion succeeds, false if user not found</returns>
        public bool DeleteUser(User delUser)
        {
            if (delUser == null) return false;
            
            _context.Remove(delUser);
            _context.SaveChanges();

            return true;
        }
    }
}
