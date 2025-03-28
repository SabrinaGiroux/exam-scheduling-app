using ExamBooking.Data;
namespace ExamBooking.BusinessLogic
{


    /// Author: Sungeun Kim and Sabrina Giroux
    // <summary>
    /// This class manages operations related to user accounts
    /// </summary>
    public static class UserManager
    {

        private static UserCSVImporter userImporter = new UserCSVImporter("./../Data/user.csv");
        
        private static List<User> users = new List<User>();

        /// <summary>
        ///Registers a new user as a Student or Teacher or Admin
        /// </summary>
        public static bool RegisterUser(int userID, string username, string name, int age, string pronouns, string role, string password,
                                        string program = null, string[] workingHours = null, ResourceManager resourceManager = null)
        {

            //This checks if any user in the users list has a matching UserID or Username
            if (users.Any(u => u.UserID == userID || u.Username == username))
            {
                return false;
            }

            //This uses switch with ternary operators to create the appropriate user type, returning null if required parameters are missing
            User? newUser = role switch
            {
                "Student" => program != null ? new Student(userID, username, name, age, pronouns, program, PasswordAuthenticator.HashPassword(password)) : null,
                "Teacher" => workingHours != null ? new Teacher(userID, username, name, age, pronouns, workingHours, PasswordAuthenticator.HashPassword(password)) : null,
                "Admin" => resourceManager != null ? new Admin(userID, username, name, age, pronouns, workingHours, PasswordAuthenticator.HashPassword(password), resourceManager) : null,
                _ => null
            };

            if (newUser == null) return false;
            users.Add(newUser);
            userImporter.WriteToCSV(users);
            return true;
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
        /// Retrieves a user from the csv file by username
        /// </summary>
        public static User? GetUserByUsername(string username)
        {
            // Get a list of all users 
            List<User> users = userImporter.ReadFromCSV();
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
        /// Stores a new user in the csv file
        /// </summary>
        internal static User? CreateUser(int userID, string username, string name, int age, string pronouns, string role, string password)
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
                    return null; // throw exception later
                }

                string[] workingHours = workingHoursInput.Split(",");

                newUser = new Teacher(userID, username, name, age, pronouns, workingHours, hashedPassword);
            }
            else if (role == "Admin")
            {
                Console.Write("Please enter your working hours (seperated by commas): ");
                string? workingHoursInput = Console.ReadLine();

                if (workingHoursInput == null || !workingHoursInput.Contains(","))
                {
                    return null; // throw exception later
                }

                string[] workingHours = workingHoursInput.Split(",");

                // Temporarily set the admin's resource manager to an empty list since not sure how we'll store that, maybe resourceManager id?
                newUser = new Admin(userID, username, name, age, pronouns, workingHours, hashedPassword, new ResourceManager([]));
            }

            return newUser;
        }

        /// <summary>
        /// Updates a user's profile info in the csv by replacing the existing record
        /// </summary>
        /// <param> updatedUser: The user to update </param>
        /// <returns> True if update succeeds, false if user not found</returns>
        public static bool UpdateUser(User updatedUser)
        {
            if (updatedUser == null) return false;

            //Find the user to update by userid
            int index = users.FindIndex(u => u.UserID == updatedUser.UserID);

            // Retun false when user not found
            if (index == -1)
            {
                return false;
            }

            //Replace the old user with the updated user
            users[index] = updatedUser;

            //Write the updated list back to CSV
            userImporter.WriteToCSV(users);
            return true;
        }

        /// <summary>
        /// Delete a user account from csv
        /// </summary>
        /// <param> delUser: The user to delete</param>
        /// <returns> True if deletion succeeds, false if user not found</returns>
        public static bool DeleteUser(User delUser)
        {
            if (delUser == null) return false;

            //Find the user to delete using Find
            User? userToDelete = users.Find(u => u.UserID == delUser.UserID);
            // Retun false when user not found
            if (userToDelete == null)
            {
                return false;
            }

            // Remove the user from the list
            users.Remove(userToDelete);

            //Write the updated list back to CSV
            userImporter.WriteToCSV(users);
            return true;
        }
    }
}
