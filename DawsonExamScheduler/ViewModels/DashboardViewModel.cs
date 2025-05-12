namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;


public class DashboardViewModel : ViewModelBase
{
    public string WelcomeMessage { get; } = "Welcome to your Dashboard!";
    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

    //Event for "Back to main"
    public IObservable<Unit> BackRequested => _backRequested;
    private readonly Subject<Unit> _backRequested = new();

    public DashboardViewModel()
    {
        GoBackCommand = ReactiveCommand.Create(() =>
        {
            Console.WriteLine("Back button pressed.");
            _backRequested.OnNext(Unit.Default);
        });
    }
}
