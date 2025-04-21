using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;
namespace ExamBooking.BusinessLogic
{


    /// Author: Sungeun Kim and Sabrina Giroux
    // <summary>
    /// This class manages operations related to user accounts
    /// </summary>
    public class UserManager
    {
        //private static UserCSVImporter userImporter = new UserCSVImporter("./Data/user.csv");

        private readonly ExamBookingContext _context;

        public UserManager(ExamBookingContext context)
        {
            _context = context;
        }


        /// <summary>
        ///Registers a new user as a Student or Teacher
        /// </summary>
        public bool RegisterUser(int userID, string username, string name, int age, string pronouns, string role, string password)
        {
            if (_context.Users.Any(u => u.UserID == userID || u.Username == username))
                return false;

            User? newUser = CreateUser(userID, username, name, age, pronouns, role, password);

            if (newUser == null)
            {
                return false;
            }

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
        public async Task<User?> LoginAsync(string username, string password){
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            return user != null && user.Authenticate(password) ? user : null;
        }

        public async Task<User?> GetUserByIdAsync(int userId){
            return await _context.Users.FindAsync(userId);
        }

        public async Task<List<User>> GetAllUsersAsync(){
            return await _context.Users.ToListAsync();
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
        /* !!!! COMMENTED !!!!! */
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
                    newUser = new Student(userID, username, name, age, pronouns, "", hashedPassword, program);
                }
            }
            else if (role == "Teacher")
            {
                Console.Write("Please enter your working hours (seperated by commas): ");
                string? workingHoursInput = Console.ReadLine();

                if (workingHoursInput == null || !workingHoursInput.Contains("-"))
                {
                    return null;
                }

                string[] workingHours = workingHoursInput.Split(",");

                newUser = new Teacher(userID, username, name, age, pronouns, workingHours, hashedPassword);
            }

            return newUser;
        }

        /// <summary>
        /// Updates a user's profile info in the database
        /// </summary>
        /// <returns> True if update succeeds, false if error saving changes</returns>
        public bool UpdateUser(User updatedUser)
        {
            // Since the DbSet sees the user has been changed, we only need to save changes
            var user = _context.Users.Find(updatedUser.UserID);
            if (user == null) return false;

            user.UpdateProfile(updatedUser.Name, updatedUser.Pronouns, updatedUser.Age, updatedUser.Username, null, updatedUser.Description);
            _context.SaveChanges();
            return true;
        }
        public async Task<bool> UpdateUserAsync(User updatedUser){
            var user = await _context.Users.FindAsync(updatedUser.UserID);
            if (user == null) return false;

            user.UpdateProfile(
                updatedUser.Name, 
                updatedUser.Pronouns, 
                updatedUser.Age, 
                updatedUser.Username,
                null,
                updatedUser.Description
            );

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// Delete a user account from the database
        /// </summary>
        /// <param> delUser: The user to delete</param>
        /// <returns> True if deletion succeeds, false if user not found</returns>
        public bool DeleteUser(int userId)
        {
            var user = _context.Users.Find(userId);

            if (user == null) return false;

            _context.Users.Remove(user);
            _context.SaveChanges();

            return true;
        }
    }
}
