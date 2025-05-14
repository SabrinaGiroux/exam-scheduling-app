namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Collections.ObjectModel;
public class CancelExamViewModel : ViewModelBase
{
    public ObservableCollection<Exam> Exams {get; set;}
    private string _errorMsg;

    private Exam _selectedExam;

    public Exam SelectedExam
    {
        get => _selectedExam;
        set => this.RaiseAndSetIfChanged(ref _selectedExam, value);
    }
    public string ErrorMsg
    {
        get => _errorMsg;
        set => this.RaiseAndSetIfChanged(ref _errorMsg, value);
    }
    public ReactiveCommand<Unit, Unit> CancelExam { get; }
    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

    public CancelExamViewModel(List<Exam> exams)
    {
        Exams = new ObservableCollection<Exam>(exams);
        ErrorMsg = "";

        CancelExam = ReactiveCommand.Create(()=> {});
        GoBackCommand = ReactiveCommand.Create(()=> {});
    }
}
