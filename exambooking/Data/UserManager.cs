
using System.Runtime.CompilerServices;

namespace ExamBooking.DataAccess

{
    using ExamBooking.BusinessLogic;
    
    /// Author: Sungeun Kim and Sabrina Giroux
    // <summary>
    /// This class manages database operations related to user accounts
    /// </summary>
    public static class UserManager
    {

        internal static List<User> users = new List<User>();

        private static UserCSVImporter userImporter = new UserCSVImporter("Data/user.csv");

        /// <summary>
        ///Registers a new user as a Student or Teacher
        /// </summary>
        public static bool RegisterUser(int userID, string username, string name, int age, string pronouns, string role, string password)
        {
            // ** Todo!: need to add validation to return false if userid / username is not unique **

            User? newUser = CreateUser(userID, username, name, age, pronouns, role, password);

            // If user is not null, add to our users list and write to the csv/database
            if (newUser != null) {
                users.Add(newUser);

                userImporter.WriteToCSV(users);

                return true;
            }

            return false;
   
        }

        /// <summary>
        /// Checks username and password to existing data to login a user
        /// </summary>
        public static User? Login(string username, string password)
        {
            bool validLogin = false;
            // 1. Check if user exists
            User? currentUser = UserManager.GetUserByUsername(username);

            // Check password using Authenticate method
            if (currentUser != null) {
                validLogin = currentUser.Authenticate(password);
            }

            // If password is wrong, set currentUser to null
            if (validLogin == false) {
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
            User? userToFind = null;
            
            // Check list to find a match by username in our users list
            foreach (User u in users){
                if (u.Username == username) {
                    userToFind = u;
                }
            }

            return userToFind;
        }

        /// <summary>
        /// Creates a user and returns it
        /// </summary>
        internal static User? CreateUser(int userID, string username, string name, int age, string pronouns, string role, string password)
        {
            // Hash the user's input password
            string hashedPassword = PasswordAuthenticator.HashPassword(password);

            User? newUser = null;

            // Create a new user based on if they are a student or teacher
            if (role == "Student") {
                Console.Write("Please enter your program: ");
                string? program = Console.ReadLine();

                if (program != null){
                     newUser = new Student(userID, username, name, age, pronouns, program, hashedPassword);
                }        
            }
            else if (role == "Teacher"){
                Console.Write("Please enter your working hours (seperated by commas): ");
                string? workingHoursInput = Console.ReadLine();

                if (workingHoursInput == null || !workingHoursInput.Contains(",")){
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
            // Update the csv file / database
            userImporter.WriteToCSV(users);

            return true;
        }

        /// <summary>
        /// Delete a user account in the database
        /// </summary>
        public static bool DeleteUser(User delUser)
        {
            // Delete their account from our list
            delUser.DeleteAccount();

            // Update the list of users to the csv file / database
            userImporter.WriteToCSV(users);

            return true;
        }



    }
}
