namespace ExamBooking
{
    using ExamBooking.BusinessLogic;
    using ExamBooking.BusinessLogic.Users;
    using ExamBooking.Data;

    // Main app for the Dawson Exam Scheduler application
    public class DawsonExamScheduler
    {
        private static ExamBookingContext context = new ExamBookingContext();
        private static UserManager userManager = new UserManager(context);
        private static ExamManager examManager = new ExamManager(context);
        private static ResourceManager resourceManager = new ResourceManager(context);
        private static User? currentUser;
        // Author: Sungeun Kim 
        // Main method to run the exam scheduling application
        // 1) Login: Prompts for username and password, and checks against csv data
        // 2) Register: Prompts for user details, and then registers a new account
        public static void Main(string[] args)
        {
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
                    User? user = userManager.Login(username, password);
                    if (user != null)
                    {
                        Console.WriteLine($"Login successful. Welcome, {user.Name} | ({user.Role}).");
                        // exit loop 
                        success = true;
                        currentUser = user;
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
                    Console.Write("Enter role (Student/Teacher): ");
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
                    bool registered = userManager.RegisterUser(userID, username, name, age, pronouns, role, password);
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

            ShowUserMenu();
        }


        public static void ShowUserMenu()
        {
            bool loggedOn = true;

            while (loggedOn)
            {
                Console.WriteLine("(1) See all exams");
                Console.WriteLine("(2) See your exams");
                Console.WriteLine("(3) Book an exam");
                Console.WriteLine("(4) Update password");
                Console.WriteLine("(5) Delete my account");
                Console.WriteLine("(6) Logout");

                if (currentUser.Role == "Teacher")
                {
                    Console.WriteLine("(7) Create a new exam");
                    Console.WriteLine("(8) View all resources");
                    Console.WriteLine("(9) Add resource");
                }

                string? choice = Console.ReadLine();
                if (choice == "1")
                {
                    // See a list of all the exams
                    Console.WriteLine(examManager.ViewAllExams());
                }
                else if (choice == "2")
                {
                    // See a list of the current user's exams
                    Console.WriteLine(examManager.GetUserExams(currentUser, DateTime.Now, DateTime.Now.AddDays(32)));
                }
                else if (choice == "3" && currentUser.Role == "Student")
                {
                    // Book an exam
                    StudentActions studentActions = new StudentActions((Student)currentUser, examManager);

                    // haven't added validation for int, so it must be an int
                    Console.WriteLine("Enter the exam id you would like to register for: ");
                    int examId = Convert.ToInt32(Console.ReadLine());

                    studentActions.RegisterForExam(examId);

                }
                else if (choice == "4")
                {
                    // Update the user's password
                    Console.WriteLine("Please enter your new password: ");
                    string? newPassword = Console.ReadLine();

                    currentUser.UpdateProfile(null, null, 0, null, newPassword, null);
                }
                else if (choice == "5")
                {
                    // Confirm deletion and delete user's account if they accept
                    Console.WriteLine("Are you sure you'd like to delete your account? (y/n)");
                    string? confirm = Console.ReadLine();
                    if (confirm == "y")
                    {
                        currentUser.DeleteAccount();
                        Console.WriteLine("Your account has been deleted.");
                        loggedOn = false;
                    }

                }
                else if (choice == "6")
                {
                    // Log out user
                    Console.WriteLine("Logging out... ");
                    loggedOn = false;

                }
                else if (choice == "7" && currentUser.Role == "Teacher")
                {
                    // Create a new exam
                    Console.Write("Enter exam id: ");
                    int examId = Int32.Parse(Console.ReadLine());
                    Console.Write("Enter exam title: ");
                    string? examTitle = Console.ReadLine();
                    Console.Write("Enter exam description: ");
                    string? description = Console.ReadLine();
                    // There is no validation yet for if the user enters an incorrect date format
                    // I'll fix the time parsing in a second since it currently won't work
                    Console.Write("Enter exam date: (Enter in format: 'Jan 1, 1999' )");
                    DateTime date = DateTime.Parse(Console.ReadLine());
                    Console.Write("Enter exam start time: ");
                    DateTime startTime = DateTime.Parse(Console.ReadLine());
                    Console.Write("Enter exam end time:");
                    DateTime endTime = DateTime.Parse(Console.ReadLine());


                    Exam newExam = new Exam(examId, examTitle, description, date, startTime, endTime);
                    examManager.CreateExam(newExam);
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter a valid number.");
                }
            }
        }
    }
}