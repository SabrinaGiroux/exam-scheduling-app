namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Collections.ObjectModel;
public class ExamListViewModel : ViewModelBase
{

    public ObservableCollection<Exam> Exams { get; set; }
    private string _examMsg;

    private Exam _selectedExam;

    public Exam SelectedExam
    {
        get => _selectedExam;
        set => this.RaiseAndSetIfChanged(ref _selectedExam, value);
    }
    public string ExamMsg
    {
        get => _examMsg;
        set => this.RaiseAndSetIfChanged(ref _examMsg, value);
    }

    public ReactiveCommand<Unit, Unit> ViewExamAttendees { get; }


    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

    private readonly User _loggedInUser;
    private readonly Action<Exam> _onEditExam;
    public ReactiveCommand<Exam, Unit> EditExamCommand { get; }


    public ExamListViewModel(List<Exam> exams, string examMsg, User loggedInUser, Action<Exam> onEditExam)
    {
        Exams = new ObservableCollection<Exam>(exams);
        ExamMsg = examMsg;
        _loggedInUser = loggedInUser;
        _onEditExam = onEditExam;

        EditExamCommand = ReactiveCommand.Create<Exam>(exam =>
        {
            if (loggedInUser.Role == "Teacher" && loggedInUser.UserID == exam.TeacherId)
            {
                // navigate to edit screen
                onEditExam(exam);
            }
            else
            {
                ExamMsg = "You can only edit exams you created";
            }
        });

        ViewExamAttendees = ReactiveCommand.Create(() => { });

        GoBackCommand = ReactiveCommand.Create(() => { });
    }
}
