namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;

public class ExamListViewModel : ViewModelBase
{

    private ReactiveList<Exam> _exams;

    public string Exams
    {
        get => _exams;
        set => this.RaiseAndSetIfChanged(ref _exams, value);
    }

    public string ExamMsg;
    public ReactiveCommand<Unit, Unit> ViewExam { get; }

    public ExamListViewModel(List<Exam> exams, string examMsg)
    {
        Exams = new ReactiveList<Exam>(exams);
        ExamMsg = examMsg;

        ViewExam = ReactiveCommand.Create(()=> {})
    }
}
