namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Collections.ObjectModel;
public class ExamListViewModel : ViewModelBase
{

    public ObservableCollection<Exam> _exams;

    // public string Exams
    // {
    //     get => _exams;
    //     set => this.RaiseAndSetIfChanged(ref _exams, value);
    // }

    public string ExamMsg;
    public ReactiveCommand<Unit, Unit> ViewCreateExam { get; }

    public ExamListViewModel(List<Exam> exams, string examMsg)
    {
        _exams = new ObservableCollection<Exam>(exams);
        ExamMsg = examMsg;

        ViewCreateExam = ReactiveCommand.Create(()=> {});
    }
}
