namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Collections.ObjectModel;
public class CalendarViewModel : ViewModelBase
{

    
    public ObservableCollection<Exam> Exams { get; set; }
    public ObservableCollection<Exam> SelectedDateExams { get; } = new();

    private DateTime? _selectedDate;
    private string _examMsg;
    public DateTime? SelectedDate
    {
        get => _selectedDate;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedDate, value);
            UpdateSelectedDateExams(); // update list of exams
        }
    }
    public string ExamMsg
    {
        get => _examMsg;
        set => this.RaiseAndSetIfChanged(ref _examMsg, value);
    }


    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }
    public ReactiveCommand<Unit, Unit> ShowAll { get; }
    public ReactiveCommand<Unit, Unit> ShowYourExams { get; }

    public CalendarViewModel(List<Exam> exams)
    {
        Exams = new ObservableCollection<Exam>(exams);
        ExamMsg = "All Exams:";
        
        SelectedDate = DateTime.Now;

        GoBackCommand = ReactiveCommand.Create(() => { });
        ShowAll = ReactiveCommand.Create(() => { });
        ShowYourExams = ReactiveCommand.Create(() => { });

    }

    private void UpdateSelectedDateExams()
    {
        SelectedDateExams.Clear();
        if (SelectedDate == null) return;

        foreach (var exam in Exams)
        {
            if (exam.Date.Date == SelectedDate.Value.Date)
            {
                SelectedDateExams.Add(exam);
            }
        }
    }
    
    internal void SetList(ObservableCollection<Exam> list)
    {
        Exams.Clear();
        foreach (var r in list)
            Exams.Add(r);
    }
}
