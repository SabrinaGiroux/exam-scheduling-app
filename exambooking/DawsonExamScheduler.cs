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
                Console.WriteLine("\n(1) See all exams");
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
                    Console.WriteLine("(10) Manage Exam");
                    Console.WriteLine("(11) Manage Resource");
                }

                string? choice = Console.ReadLine();

                Teacher? teacher = null;
                TeacherActions? teacherActions = null;
                if (currentUser.Role == "Teacher")
                {
                    teacher = (Teacher)currentUser;
                    teacherActions = new TeacherActions(teacher, examManager, userManager, resourceManager);
                }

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
                            var nonRoomResources = resources
                                .Where(r => r.GetType().Name != "ExaminationRoom")
                                .ToList();

                            if (nonRoomResources.Count == 0)
                            {
                                Console.WriteLine("Not assigned yet.");
                            }
                            else
                            {
                                foreach (var res in nonRoomResources)
                                {
                                    Console.WriteLine($"  - {res.Name} | Category: {res.Category} | Type: {res.Type} | Quantity: {res.Quantity}");
                                }
                            }
                        }

                        break;

                    case "9" when currentUser.Role == "Student":
                        var studentActions = new StudentActions((Student)currentUser, examManager);
                        studentActions.BookResourceForExam(resourceManager);
                        break;

                    case "10" when currentUser.Role == "Teacher":
                        ExamMenu();
                        break;
                    case "11" when currentUser.Role == "Teacher":
                        ResourceMenu();
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        private static void ExamMenu()
        {
            var teacher = (Teacher)currentUser;
            var teacherActions = new TeacherActions(teacher, examManager, userManager, resourceManager);

            Console.WriteLine("\n==== Exam Management ===");
            Console.WriteLine("1) Create a new exam");
            Console.WriteLine("2) Modify an existing exam");
            Console.WriteLine("3) Remove an existing exam");
            Console.Write("Choose an option: ");
            string? examChoice = Console.ReadLine();

            switch (examChoice)
            {
                case "1":
                    var examInfo = examManager.PromptExamInfo();
                    if (examInfo == null) return;
                    var (examId, title, desc, start, end) = examInfo.Value;
                    var examRoom = resourceManager.PromptSelectAvailableExamRoom(teacher);
                    if (examRoom == null) return;
                    var newExam = new Exam(examId, title, desc, start.Date, start, end, teacher.UserID)
                    {
                        RoomId = examRoom.ResourceID
                    };
                    newExam.ProvidedResources.Add(examRoom);
                    examManager.CreateExam(newExam);
                    Console.WriteLine("Exam created successfully.");
                    break;

                case "2":
                    bool modifying = true;

                    Console.WriteLine("Enter the id of the exam you'd like to modify: ");
                    int modExamId = Int32.Parse(Console.ReadLine());
                    Exam? modExam = examManager.ViewExam(modExamId);

                    if (modExam == null)
                    {
                        Console.WriteLine($"Could not find an exam with id: {modExamId}");
                        break;
                    }

                    bool modifyingE = true;
                    while (modifyingE)
                    {
                        Console.WriteLine("What would you like to modify?");
                        Console.WriteLine("[1] Exam Title");
                        Console.WriteLine("[2] Exam Description");
                        Console.WriteLine("[3] Date");
                        Console.WriteLine("[4] Start Time");
                        Console.WriteLine("[5] End Time");
                        Console.WriteLine("[6] Save and Exit");
                        Console.WriteLine("[7] Exit");

                        string? modChoice = Console.ReadLine();

                        switch (modChoice)
                        {
                            case "1":
                                Console.Write("New exam title: ");
                                modExam.EventTitle = Console.ReadLine();
                                break;
                            case "2":
                                Console.Write("New exam description: ");
                                modExam.EventDescription = Console.ReadLine();
                                break;
                            case "3":
                                Console.Write("New exam date (yyyy-MM-dd): ");
                                if (DateTime.TryParse(Console.ReadLine(), out DateTime newDate))
                                    modExam.Date = newDate;
                                else
                                    Console.WriteLine("Invalid date.");
                                break;
                            case "4":
                                Console.Write("New start time (HH:mm): ");
                                if (TimeSpan.TryParse(Console.ReadLine(), out TimeSpan newStartTime))
                                    modExam.StartTime = modExam.Date + newStartTime;
                                else
                                    Console.WriteLine("Invalid time.");
                                break;
                            case "5":
                                Console.Write("New end time (HH:mm): ");
                                if (TimeSpan.TryParse(Console.ReadLine(), out TimeSpan newEndTime))
                                    modExam.EndTime = modExam.Date + newEndTime;
                                else
                                    Console.WriteLine("Invalid time.");
                                break;
                            case "6":
                                examManager.EditExam(modExamId, modExam);
                                Console.WriteLine("Exam updated successfully.");
                                modifyingE = false;
                                break;
                            case "7":
                                modifyingE = false;
                                break;
                            default:
                                Console.WriteLine("Invalid option.");
                                break;
                        }
                    }
                    break;
                case "3":
                    Console.Write("Enter the ID of the exam you want to remove: ");
                    if (int.TryParse(Console.ReadLine(), out int removeId))
                    {
                        var exam = examManager.ViewExam(removeId);
                        if (exam == null)
                        {
                            Console.WriteLine("Exam not found.");
                            break;
                        }

                        context.Exams.Remove(exam);
                        context.SaveChanges();
                        Console.WriteLine($"Exam ID {removeId} removed successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid exam ID.");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid sub-option.");
                    break;
            }
        }

        private static void ResourceMenu()
        {
            var teacher = (Teacher)currentUser;
            var teacherActions = new TeacherActions(teacher, examManager, userManager, resourceManager);
            bool managing = true;

            while (managing)
            {
                Console.WriteLine("\n==== Manage Resources ====");
                Console.WriteLine("1) View all resources of a specific exam");
                Console.WriteLine("2) Add resource(s)");
                Console.WriteLine("3) Update a resource");
                Console.WriteLine("4) Remove resource(s)");
                Console.WriteLine("5) Back");
                Console.Write("Choose an option: ");

                string? manageChoice = Console.ReadLine();
                switch (manageChoice)
                {
                    case "1":
                        teacherActions.ViewResourcesForExam();
                        break;
                    case "2":
                        teacherActions.AddMultipleResourcesToExam();
                        break;
                    case "3":
                        teacherActions.UpdateResourceForExam();
                        break;
                    case "4":
                        teacherActions.RemoveResourceFromExam();
                        break;
                    case "5":
                        managing = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
