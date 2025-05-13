namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;


public class DashboardViewModel : ViewModelBase
{
    public string WelcomeMessage { get; } = "----- Main Menu -----";
    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

    public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
    public ReactiveCommand<Unit, Unit> EditCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; }

    public IObservable<Unit> LogoutRequested => _logoutRequested;
    private readonly Subject<Unit> _logoutRequested = new();

    public IObservable<Unit> EditRequested => _editRequested;
    private readonly Subject<Unit> _editRequested = new();

    public IObservable<Unit> DeleteRequested => _deleteRequested;
    private readonly Subject<Unit> _deleteRequested = new();

    //Event for "Back to main"
    public IObservable<Unit> BackRequested => _backRequested;
    private readonly Subject<Unit> _backRequested = new();

    public bool IsTeacher { get; }

    // dashboard of teacher
    public ReactiveCommand<Unit, Unit> TeacherDashboardCommand { get; }
    public IObservable<Unit> TeacherDashboardRequested => _teacherDashboardRequested;
    private readonly Subject<Unit> _teacherDashboardRequested = new();
    //Dashboard of student
    public ReactiveCommand<Unit, Unit> StudentDashboardCommand { get; }
    public IObservable<Unit> StudentDashboardRequested => _studentDashboardRequested;
    private readonly Subject<Unit> _studentDashboardRequested = new();


    public DashboardViewModel(User user)
    {
        IsTeacher = user.Role == "Teacher";

        // user Log out
        LogoutCommand = ReactiveCommand.Create(() =>
        {
            Console.WriteLine("Log Out");
            _logoutRequested.OnNext(Unit.Default);
        });

        // Modify user's account info
        EditCommand = ReactiveCommand.Create(() =>
        {
            Console.WriteLine("Edit My Account");
            _editRequested.OnNext(Unit.Default);
        });

        // Delete login user's account
        DeleteCommand = ReactiveCommand.Create(() =>
        {
            Console.WriteLine("Delete My Account");
            _deleteRequested.OnNext(Unit.Default);
        });

        if (IsTeacher)
        {
            TeacherDashboardCommand = ReactiveCommand.Create(() =>
            {
                Console.WriteLine("Teacher dashboard");
                _teacherDashboardRequested.OnNext(Unit.Default);
            });
        }
        else
        {
            StudentDashboardCommand = ReactiveCommand.Create(() =>
            {
                Console.WriteLine("Student dashboard");
                _studentDashboardRequested.OnNext(Unit.Default);
            });
        }

    }
}
