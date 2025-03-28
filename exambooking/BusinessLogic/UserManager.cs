using ExamBooking.BusinessLogic;
using ExamBooking.Data;
using System.Runtime.CompilerServices;

namespace ExamBooking.BusinessLogic
{

    /// Author: Sungeun Kim and Sabrina Giroux
    // <summary>
    /// This class manages operations related to user accounts
    /// </summary>
    public static class UserManager
    {

        private static UserCSVImporter userImporter = new UserCSVImporter("./../Data/user.csv");

        /// <summary>
        ///Registers a new user as a Student or Teacher
        /// </summary>
        public static bool RegisterUser(int userID, string username, string name, int age, string pronouns, string role, string password)
        {
            // ** Todo!: need to add validation to return false if userid / username is not unique **

            User? newUser = CreateUser(userID, username, name, age, pronouns, role, password);

            // Add to csv / database
            userImporter.WriteToCSV([newUser]);

            return true;
        }

        /// <summary>
        /// Checks username and password to existing data to login a user
        /// </summary>
        public static User? Login(string username, string password)
        {
            bool validLogin = false;
            // 1. Check if user exists
            User? currentUser = UserDatabaseManager.GetUserByUsername(username);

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
        public static User? GetUserByUsername(string username)
        {
            // Get a list of all users 
            List<User> users = userImporter.ReadCSVFile();
            User? userToFind = null;

            // Check list to find a match by username
            foreach (User u in users)
            {
                if (u.Username == username)
                {
                    userToFind = u;
                }
            }

            return userToFind;
        }

        /// <summary>
        /// Stores a new user in the database
        /// </summary>
        internal static User? CreateUser(int userID, string username, string name, int age, string pronouns, string role, string password)
        {
            // Hash the user's input password
            string hashedPassword = PasswordAuthenticator.HashPassword(password);

            User? newUser = null;

            // Create a new user based on if they are a student or teacher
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
                    return null; // throw exception later
                }

                string[] workingHours = workingHoursInput.Split(",");

                newUser = new Teacher(userID, username, name, age, pronouns, workingHours, hashedPassword);
            }

            return newUser;
        }

        /// <summary>
        /// Updates a user's profile info in the database
        /// </summary>
        public static bool UpdateUser(User updatedUser)
        {
            // !!TODO: Implement database update logic!!
            return false;
        }

        /// <summary>
        /// Delete a user account in the database
        /// </summary>
        public static bool DeleteUser(User delUser)
        {
            // !!TODO: Implement database delete logic!!
            return false;
        }
    }
}
