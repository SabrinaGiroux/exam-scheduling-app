namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Collections.ObjectModel;
public class ExamBookingViewModel : ViewModelBase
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
    public ReactiveCommand<Unit, Unit> BookExam { get; }
    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

    public ExamBookingViewModel(List<Exam> exams)
    {
        Exams = new ObservableCollection<Exam>(exams);
        ErrorMsg = "";

        BookExam = ReactiveCommand.Create(()=> {});
        GoBackCommand = ReactiveCommand.Create(()=> {});
    }
}
