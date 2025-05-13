namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Collections.ObjectModel;
public class ExamAttendeeViewModel : ViewModelBase
{

    public ObservableCollection<User> ExamAttendees {get; set;}
    private Exam _selectedExam;

    public ReactiveCommand<Unit, Unit> GoBackCommand;

    public Exam SelectedExam
    {
        get => _selectedExam;
        set => this.RaiseAndSetIfChanged(ref _selectedExam, value);
    }

    public ExamAttendeeViewModel(Exam exam)
    {
        SelectedExam = exam;
        ExamAttendees = new ObservableCollection<User>(exam.Attendees);

        GoBackCommand = ReactiveCommand.Create(()=> {});
    }
}
