using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;

public class StudentDashboardViewModel : ViewModelBase
{
    public ReactiveCommand<Unit, Unit> SeeAllExamsCommand { get; }
    public ReactiveCommand<Unit, Unit> BookExamCommand { get; }
    public ReactiveCommand<Unit, Unit> ViewExamsCommand { get; }
    public ReactiveCommand<Unit, Unit> ViewResourcesCommand { get; }
    public ReactiveCommand<Unit, Unit> BookResourceCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelExamCommand { get; }
    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    public IObservable<Unit> BookExamRequested => _bookExamRequested;
    private readonly Subject<Unit> _bookExamRequested = new();

    public IObservable<Unit> ViewExamsRequested => _viewExamsRequested;
    private readonly Subject<Unit> _viewExamsRequested = new();
    public IObservable<Unit> ViewResourcesRequested => _viewResourcesRequested;
    private readonly Subject<Unit> _viewResourcesRequested = new();

    public IObservable<Unit> BookResourceRequested => _bookResourceRequested;
    private readonly Subject<Unit> _bookResourceRequested = new();

    public IObservable<Unit> CancelExamRequested => _cancelExamRequested;
    private readonly Subject<Unit> _cancelExamRequested = new();

    public IObservable<Unit> BackRequested => _backRequested;
    private readonly Subject<Unit> _backRequested = new();

    //view attendees
    public ReactiveCommand<Unit, Unit> ViewAttendeesRequested { get; }
    private readonly Subject<Unit> _viewAttendeesRequested = new();
    public IObservable<Unit> ViewAttendees => _viewAttendeesRequested;


    //see all exams
    public IObservable<Unit> SeeAllExamsRequested => _seeAllExamsRequested;
    private readonly Subject<Unit> _seeAllExamsRequested = new();


    // see calendar view
    public ReactiveCommand<Unit, Unit> ViewCalendarRequested { get; }
    private readonly Subject<Unit> _viewCalendarRequested = new();
    public IObservable<Unit> ViewCalendar => _viewCalendarRequested;


    public StudentDashboardViewModel()
    {
        SeeAllExamsCommand = ReactiveCommand.Create(() => _seeAllExamsRequested.OnNext(Unit.Default));
        BookExamCommand = ReactiveCommand.Create(() => _bookExamRequested.OnNext(Unit.Default));
        ViewResourcesCommand = ReactiveCommand.Create(() => _viewResourcesRequested.OnNext(Unit.Default));
        BookResourceCommand = ReactiveCommand.Create(() => _bookResourceRequested.OnNext(Unit.Default));
        CancelExamCommand = ReactiveCommand.Create(() => _cancelExamRequested.OnNext(Unit.Default));
        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
        ViewAttendeesRequested = ReactiveCommand.Create(() => _viewAttendeesRequested.OnNext(Unit.Default));
        ViewExamsCommand = ReactiveCommand.Create(() => _viewExamsRequested.OnNext(Unit.Default));
        ViewCalendarRequested = ReactiveCommand.Create(() => _viewCalendarRequested.OnNext(Unit.Default));
    }
}
