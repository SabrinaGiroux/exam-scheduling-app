using ExamBooking.BusinessLogic.Users;

namespace ExamBooking.BusinessLogic;

/// <summary>
/// Abstract base class that defines common actions for all users: Student, Teacher
/// Contains functionality: viewing exams, attendees, updating passwords, and deleting accounts.
/// </summary>
public abstract class UserActions
{
    internal readonly User _user;
    internal readonly ExamManager _examManager;
    internal readonly UserManager _userManager;


    /// <summary>
    /// Initializes UserActions with required managers and the logged in user
    /// </summary>
    public UserActions(User user, ExamManager examManager, UserManager userManager)
    {
        _user = user;
        _examManager = examManager ?? throw new ArgumentNullException(nameof(examManager));
        _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
    }

    // Show all exams
    public void ViewAllExams()
    {
        Console.WriteLine(_examManager.ViewAllExams());
    }

    // Show exams a user is attending by default
    // This is overriden in TeacherActions
    public virtual void ViewUserExams()
    {
        var involvedExams = _examManager.GetStudentExams(_user, DateTime.Now, DateTime.Now.AddDays(32));

        if (involvedExams.Count == 0)
        {
            Console.WriteLine("You have no upcoming exams to attend.");
            return;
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
    }

    // Displays the list of attendees for a specific exam id
    public void ViewAttendees()
    {
        Console.Write("Enter Exam ID to view attendees:  ");
        int examIdToView = Convert.ToInt32(Console.ReadLine());
        var attendees = _examManager.ViewAttendees(examIdToView);
        if (attendees.Count == 0)
        {
            // check if the exam doesn't exist at all
            var exam = _examManager.ViewExam(examIdToView);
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
    }

    // Allows the user to change their password and saves the update to the db
    public void ChangePassword()
    {
        Console.Write("Enter new password: ");
        string? newPassword = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            _user.UpdateProfile(newPassword: newPassword);

            _userManager.UpdateUser(_user);

            Console.WriteLine("Password updated.");
        }
        else
        {
            Console.WriteLine("Password cannot be empty.");
        }
    }

    // Deletes the currently logged in user's account from the system.
    public void DeleteAccount()
    {
        Console.Write("Are you sure you want to delete your account? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            _userManager.DeleteUser(_user.UserID);
            Console.WriteLine("Account is deleted successfully.");
        }
    }
}