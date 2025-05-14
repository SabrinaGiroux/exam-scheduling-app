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
    public ReactiveCommand<Unit, Unit> ViewExamDetails { get; }

    public ReactiveCommand<Unit, Unit> ViewExamAttendees { get; }

    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

    public ExamListViewModel(List<Exam> exams, string examMsg)
    {
        Exams = new ObservableCollection<Exam>(exams);
        ExamMsg = examMsg;

        ViewExamAttendees = ReactiveCommand.Create(() => { });
        ViewExamDetails = ReactiveCommand.Create(() => { });
        GoBackCommand = ReactiveCommand.Create(() => { });
    }
}
