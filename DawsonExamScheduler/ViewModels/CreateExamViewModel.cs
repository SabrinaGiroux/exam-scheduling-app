namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;

public class CreateExamViewModel : ViewModelBase
{

    // Exam attributes
    private string _title;
    private string _description;
    private DateTime _date;
    private TimeSpan _startTime;
    private TimeSpan _endTime;
    private int _teacherId;
    private int _roomId;

    private string _errorMsg;

    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }
     public string Description
    {
        get => _description;
        set => this.RaiseAndSetIfChanged(ref _description, value);
    }
     public DateTime Date
    {
        get => _date;
        set => this.RaiseAndSetIfChanged(ref _date, value);
    }
     public TimeSpan StartTime
    {
        get => _startTime;
        set => this.RaiseAndSetIfChanged(ref _startTime, value);
    }
    public TimeSpan EndTime
    {
        get => _endTime;
        set => this.RaiseAndSetIfChanged(ref _endTime, value);
    }
    public int RoomID
    {
        get => _roomId;
        set => this.RaiseAndSetIfChanged(ref _roomId, value);
    }
    public string ErrorMsg
    {
        get => _errorMsg;
        set => this.RaiseAndSetIfChanged(ref _errorMsg, value);
    }

    // Command to create exam
    public ReactiveCommand<Unit, Unit> CreateExam { get; }

    private ExamManager _examManager; 

    public CreateExamViewModel(ExamManager examManager, User teacher)
    {
        _teacherId = teacher.UserID;
        _examManager = examManager;
        ErrorMsg = "Error:";

        // For testing, setting to one room created manually
        _roomId = 1;

        var addExamEnabled = this.WhenAnyValue(
            x => x.Title,
            x => !string.IsNullOrWhiteSpace(x));

        CreateExam = ReactiveCommand.Create(() => {}, addExamEnabled);
    }



    public bool AddNewExam(){

        // Get datetime for startTime and endTime
        DateTime startDateTime = _date + _startTime;
        DateTime endDateTime = _date + _endTime;

        // Create and exam and add it to the database
        Exam newExam = new Exam(_title, _description, _date, startDateTime, endDateTime, _teacherId, _roomId);
        string addedExam = _examManager.CreateExam(newExam);

        if (addedExam != null){
            ErrorMsg = addedExam;
            return false;
        }
        return true;

    }
}
