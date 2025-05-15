using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;

public class TeacherDashboardViewModel : ViewModelBase
{
    public ReactiveCommand<Unit, Unit> ManageExamsCommand { get; }
    public ReactiveCommand<Unit, Unit> ManageResourcesCommand { get; }
    public ReactiveCommand<Unit, Unit> SeeAllExamsCommand { get; }
    public ReactiveCommand<Unit, Unit> SeeYourExamsCommand { get; }
    public ReactiveCommand<Unit, Unit> ViewAttendeesCommand { get; }
    public ReactiveCommand<Unit, Unit> BackToMainDashboardCommand { get; }

    public IObservable<Unit> ManageExamsRequested => _manageExamsRequested;
    private readonly Subject<Unit> _manageExamsRequested = new();

    public IObservable<Unit> ManageResourcesRequested => _manageResourcesRequested;
    private readonly Subject<Unit> _manageResourcesRequested = new();

    public IObservable<Unit> SeeAllExamsRequested => _seeAllExamsRequested;
    private readonly Subject<Unit> _seeAllExamsRequested = new();

    public IObservable<Unit> SeeYourExamsRequested => _seeYourExamsRequested;
    private readonly Subject<Unit> _seeYourExamsRequested = new();

    //view exam attendees
    public IObservable<Unit> ViewAttendeesRequested => _viewAttendeesRequested;
    private readonly Subject<Unit> _viewAttendeesRequested = new();

    public IObservable<Unit> BackRequested => _backRequested;
    private readonly Subject<Unit> _backRequested = new();

    public TeacherDashboardViewModel()
    {
        ManageExamsCommand = ReactiveCommand.Create(() => _manageExamsRequested.OnNext(Unit.Default));
        ManageResourcesCommand = ReactiveCommand.Create(() => _manageResourcesRequested.OnNext(Unit.Default));
        SeeAllExamsCommand = ReactiveCommand.Create(() => _seeAllExamsRequested.OnNext(Unit.Default));
        SeeYourExamsCommand = ReactiveCommand.Create(() => _seeYourExamsRequested.OnNext(Unit.Default));
        ViewAttendeesCommand = ReactiveCommand.Create(() => _viewAttendeesRequested.OnNext(Unit.Default));
        BackToMainDashboardCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
    }
}
