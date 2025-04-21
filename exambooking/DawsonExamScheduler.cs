namespace ExamBooking
{
    using ExamBooking.BusinessLogic;
    using ExamBooking.BusinessLogic.Users;
    using ExamBooking.Data;

    // Main app for the Dawson Exam Scheduler application
    public class DawsonExamScheduler
    {
        private static readonly ExamBookingContext context = new ExamBookingContext();
        private static readonly UserManager userManager = new UserManager(context);
        private static readonly ExamManager examManager = new ExamManager(context);
        private static readonly ResourceManager resourceManager = new ResourceManager(context);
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
                Console.WriteLine("(3) View exam attendees");
                Console.WriteLine("(4) Update password");
                Console.WriteLine("(5) Delete my account");
                Console.WriteLine("(6) Logout");

                if (currentUser.Role == "Student")
                {
                    Console.WriteLine("(7) Book an exam");
                    Console.WriteLine("(8) View resources for your exam");
                    Console.WriteLine("(9) Book a resource for your exam");
                }

                if (currentUser.Role == "Teacher")
                {
                    Console.WriteLine("(10) Create a new exam");
                    Console.WriteLine("(11) Modify an existing exam");
                    Console.WriteLine("(12) View all resources");
                    Console.WriteLine("(13) Add resource");
                }

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine(examManager.ViewAllExams());
                        break;

                    case "2":

                        var involvedExams = new List<Exam>();

                        if (currentUser.Role == "Student")
                        {
                            involvedExams = examManager.GetStudentExams(currentUser, DateTime.Now, DateTime.Now.AddDays(72));
                        }
                        else if (currentUser.Role == "Teacher")
                        {
                            involvedExams = examManager.GetTeacherExams(currentUser.UserID, DateTime.Now, DateTime.Now.AddDays(72));
                        }
                        else
                        {
                            break;
                        }

                        if (involvedExams.Count == 0)
                        {
                            Console.WriteLine("You have no upcoming exams.");
                        }

                        else
                        {
                            foreach (var exam in involvedExams)
                            {
                                // use List<Exam> instead of individual Exam.ToString() 
                                Console.WriteLine(exam);
                                Console.WriteLine("------------------------------------");
                            }
                        }
                        break;

                    case "3":
                        Console.Write("Enter Exam ID to view attendees:  ");
                        int examIdToView = Convert.ToInt32(Console.ReadLine());
                        var attendees = examManager.ViewAttendees(examIdToView);
                        if (attendees.Count == 0)
                        {
                            // check if the exam doesn't exist at all
                            var exam = examManager.ViewExam(examIdToView);
                            if (exam == null)
                            {
                                Console.WriteLine($"Exam with ID {examIdToView} not found. Cannot show attendees.");
                            }
                            else
                            {
                                Console.WriteLine("Total Attendees: 0");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Total Attendees: {attendees.Count}");
                            foreach (var attendee in attendees)
                            {
                                Console.WriteLine(attendee.Name);
                            }
                        }
                        break;

                    case "4":
                        Console.Write("Enter new password: ");
                        string? newPassword = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(newPassword))
                        {
                            currentUser.UpdateProfile(newPassword: newPassword);

                            context.Users.Update(currentUser);
                            context.SaveChanges();

                            Console.WriteLine("Password updated.");
                        }
                        else
                        {
                            Console.WriteLine("Password cannot be empty.");
                        }
                        break;

                    case "5":
                        Console.Write("Are you sure you want to delete your account? (y/n): ");
                        if (Console.ReadLine()?.ToLower() == "y")
                        {
                            currentUser.DeleteAccount(context);
                            Console.WriteLine("Account is deleted successfully.");
                            loggedOn = false;
                        }
                        break;

                    case "6":
                        Console.WriteLine("Logging out...");
                        loggedOn = false;
                        break;

                    case "7" when currentUser.Role == "Student":
                        try
                        {
                            Console.Write("Enter Exam ID to book: ");
                            int examToBook = Convert.ToInt32(Console.ReadLine());
                            new StudentActions((Student)currentUser, examManager).RegisterForExam(examToBook);
                            Console.WriteLine("Successfully registered for the exam.");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case "8" when currentUser.Role == "Student":
                        var studentExams = examManager.GetStudentExams(currentUser, DateTime.Now, DateTime.Now.AddDays(72));
                        if (studentExams.Count == 0)
                        {
                            Console.WriteLine("You are not registered for any upcoming exams.");
                            break;
                        }

                        foreach (var exam in studentExams)
                        {
                            Console.WriteLine($"\nExam ID: {exam.ExamID}");
                            Console.WriteLine($"Event Title: {exam.EventTitle}");
                            Console.WriteLine("Provided Resources:");

                            var resources = resourceManager.GetResourcesForExam(exam.ExamID);
                            if (resources.Count == 0)
                            {
                                Console.WriteLine("Not assigned yet.\n");
                            }
                            else
                            {
                                foreach (var res in resources)
                                    Console.WriteLine($"  - {res.Name} | Category: {res.Category} | Type: {res.Type} | Quantity: {res.Quantity}");
                            }
                        }
                        break;

                    case "9" when currentUser.Role == "Student":
                        Console.WriteLine("Feature coming soon: Book resources for your exam");
                        break;

                    case "10" when currentUser.Role == "Teacher":
                        Console.Write("Enter exam id: ");
                        int eid = Int32.Parse(Console.ReadLine());
                        Console.Write("Enter title: ");
                        string title = Console.ReadLine();
                        Console.Write("Enter description: ");
                        string desc = Console.ReadLine();

                        Console.Write("Enter date: yyyy-MM-dd: ");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
                        {
                            Console.WriteLine("The entered date was incorrectly formatted");
                            break;
                        }

                        // Get the specific start and end time
                        Console.Write("Enter start time: (HH:mm)");
                        if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan startTime))
                        {
                            Console.WriteLine("The entered time format was incorrect");
                        }

                        Console.Write("Enter end time: (HH:mm)");
                        if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan endTime))
                        {
                            Console.WriteLine("The entered time format was incorrect");
                        }

                        // Add the date to the timespan to get correct date for start and end
                        DateTime start = date + startTime;
                        DateTime end = date + endTime;
                        examManager.CreateExam(new Exam(eid, title, desc, date, start, end, currentUser.UserID));
                        Console.WriteLine("Exam created successfully");
                        break;

                    case "11" when currentUser.Role == "Teacher":
                        bool modifying = true;

                        Console.WriteLine("Enter the id of the exam you'd like to modify: ");
                        int modExamId = Int32.Parse(Console.ReadLine());
                        Exam? modExam = examManager.ViewExam(modExamId);

                        if (modExam != null)
                        {
                            while (modifying)
                            {
                                Console.WriteLine("What would you like to modify?");

                                Console.WriteLine("[1] Exam Title");
                                Console.WriteLine("[2] Exam Description");
                                Console.WriteLine("[3] Date");
                                Console.WriteLine("[4] Start Time");
                                Console.WriteLine("[5] End Time");
                                Console.WriteLine("[6] Save and Exit");
                                Console.WriteLine("[7] Exit ");

                                string? modChoice = Console.ReadLine();

                                switch (modChoice)
                                {
                                    case "1":
                                        Console.WriteLine("New exam title:");
                                        string? newTitle = Console.ReadLine();

                                        modExam.EventTitle = newTitle;
                                        break;
                                    case "2":
                                        Console.WriteLine("New exam description:");
                                        string? newDesc = Console.ReadLine();

                                        modExam.EventDescription = newDesc;
                                        break;
                                    case "3":
                                        Console.WriteLine("New exam date:");
                                        DateTime newDate = DateTime.Parse(Console.ReadLine());

                                        modExam.Date = newDate;
                                        break;

                                    case "4":
                                        Console.WriteLine("New exam start time:");
                                        TimeSpan newStartTime = TimeSpan.Parse(Console.ReadLine());

                                        modExam.StartTime = modExam.Date + newStartTime;
                                        break;
                                    case "5":
                                        Console.WriteLine("New exam end time:");
                                        TimeSpan newEndTime = TimeSpan.Parse(Console.ReadLine());

                                        modExam.EndTime = modExam.Date + newEndTime;
                                        break;
                                    case "6":
                                        examManager.EditExam(modExamId, modExam);
                                        modifying = false;
                                        break;
                                    case "7":
                                        modifying = false;
                                        break;

                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Could not find an exam with id: {modExamId}");
                        }

                        break;

                    case "12" when currentUser.Role == "Teacher":
                        Console.WriteLine("Enter start (yyyy-MM-dd HH:mm): ");
                        String? rsString = Console.ReadLine();
                        Console.WriteLine("Enter end: (yyyy-MM-dd HH:mm) ");
                        String? reString = Console.ReadLine();

                        if (DateTime.TryParse(rsString, out DateTime rs) &&
                        DateTime.TryParse(reString, out DateTime re))
                        {
                            var resources = resourceManager.GetAvailableRooms(rs, re);
                            foreach (var r in resources)
                                Console.WriteLine($"{r.Name} - Capacity: {r.Capacity}");
                        }
                        else
                        {
                            Console.WriteLine("Please use the provided format");
                        }

                        break;

                    case "13" when currentUser.Role == "Teacher":
                        Console.Write("Enter room name: ");
                        string? rn = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(rn))
                        {
                            Console.WriteLine("Room name cannot be empty.");
                            break;
                        }

                        Console.Write("Enter quantity: ");
                        if (!int.TryParse(Console.ReadLine(), out int q) || q <= 0)
                        {
                            Console.WriteLine("Quantity must be a number above 0");
                            break;
                        }

                        Console.Write("Enter capacity: ");
                        if (!int.TryParse(Console.ReadLine(), out int cap) || cap <= 0)
                        {
                            Console.WriteLine("Capacity must be a number above 0");
                            break;
                        }

                        var room = new ExaminationRoom(rn, "Reusable", q, true, "Classroom", cap, DateTime.Now.AddYears(1));

                        resourceManager.AddResource(room, (Teacher)currentUser);
                        Console.WriteLine("Room added.");


                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}