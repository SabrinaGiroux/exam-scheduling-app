namespace ExamBooking
{
    using ExamBooking.BusinessLogic;
    using ExamBooking.Data;

    // Main app for the Dawson Exam Scheduler application
    public class DawsonExamScheduler
    {
        // Author: Sungeun Kim 
        // Main method to run the exam scheduling application
        // 1) Login: Prompts for username and password, and checks against csv data
        // 2) Register: Prompts for user details, and then registers a new account
        public static void Main(string[] args)
        {
            UserCSVImporter userImporter = new UserCSVImporter("./Data/user.csv");
            UserManager.userImporter = userImporter;

            bool success = false;
            while (!success)
            {
                // display menu options
                Console.WriteLine("\nWelcome to Dawson Exam Scheduler\n");
                Console.WriteLine("1) Login");
                Console.WriteLine("2) Register");
                Console.Write("Choose an option (1 or 2): ");
                string? choice = Console.ReadLine();

                if (choice == "1")
                {
                    //login option
                    Console.Write("Enter username: ");
                    string? username = Console.ReadLine();
                    Console.Write("Enter password: ");
                    string? password = Console.ReadLine();

                    // Input validation
                    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("ERROR: Username and password must not be empty");
                        continue;
                    }

                    //Attempt login using UserManager
                    User? user = UserManager.Login(username, password);
                    if (user != null)
                    {
                        Console.WriteLine($"Login successful. Welcome, {user.Name} | ({user.Role}).");
                        // exit loop 
                        success = true;
                    }
                    else
                    {
                        Console.WriteLine("E:Invalid username or password");
                    }
                }
                else if (choice == "2")
                {
                    //egister option
                    Console.Write("Enter user ID (integer): ");
                    string? idInput = Console.ReadLine();
                    if (!int.TryParse(idInput, out int userID))
                    {
                        Console.WriteLine("ERROR: Invalid user ID. Must be an integer");
                        continue;
                    }

                    Console.Write("Enter username: ");
                    string? username = Console.ReadLine();
                    Console.Write("Enter full name: ");
                    string? name = Console.ReadLine();
                    Console.Write("Enter age (integer): ");
                    string? ageInput = Console.ReadLine();
                    if (!int.TryParse(ageInput, out int age))
                    {
                        Console.WriteLine("ERRO: Invalid age. Must be an integer");
                        continue;
                    }
                    Console.Write("Enter pronouns: ");
                    string? pronouns = Console.ReadLine();
                    Console.Write("Enter role (Student/Teacher/Admin): ");
                    string? role = Console.ReadLine();
                    Console.Write("Enter password: ");
                    string? password = Console.ReadLine();

                    // input validation
                    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(name) ||
                        string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("E: All fields are required");
                        continue;
                    }

                    // Attempt registration using UserManager
                    bool registered = UserManager.RegisterUser(userID, username, name, age, pronouns, role, password);
                    if (registered)
                    {
                        Console.WriteLine("Registration successful");
                        // DO NOT close the loop, so user can login next time
                    }
                    else
                    {
                        Console.WriteLine("E:Registration failed");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter 1 or 2");
                }
            }

            Console.WriteLine("\nExiting Dawson Exam Scheduler.");
        }
    }
}