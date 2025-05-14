namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;

public class ExamViewModel : ViewModelBase
{
    private Exam _exam;

    private ExamManager _examManager;

    internal int _examId;
    private string _title;
    private string _description;
    private DateTimeOffset _date;
    private TimeSpan _startTime;
    private TimeSpan _endTime;

    private int _teacherId;
    private int? _roomId;

    private string _statusMsg;

    public int ExamId
    {
        get => _examId;
        set => this.RaiseAndSetIfChanged(ref _examId, value);
    }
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
    public DateTimeOffset Date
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
    public string StatusMsg
    {
        get => _statusMsg;
        set => this.RaiseAndSetIfChanged(ref _statusMsg, value);
    }
    public int TeacherId
    {
        get => _teacherId;
        set => this.RaiseAndSetIfChanged(ref _teacherId, value);
    }
    public int? RoomId
    {
        get => _roomId;
        set => this.RaiseAndSetIfChanged(ref _roomId, value);
    }

    public ReactiveCommand<Unit, Unit> SaveChanges { get; }
    public ReactiveCommand<Unit, Unit> Delete { get; }

    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }


    public ExamViewModel(Exam exam, ExamManager examManager)
    {
        _exam = exam;
        _examManager = examManager;
        _examId = _exam.ExamID;
        _title = _exam.EventTitle;
        _description = _exam.EventDescription;
        _date = _exam.Date;

        _startTime = _exam.StartTime - _date;
        _endTime = _exam.EndTime - _date;

        _teacherId = _exam.TeacherId;
        _roomId = _exam.RoomId;
        
        SaveChanges = ReactiveCommand.Create(()=>{SaveChangesToExam();});
        Delete = ReactiveCommand.Create(()=>{});
        GoBackCommand = ReactiveCommand.Create(()=> {});

    }

    public void SaveChangesToExam(){
        // Get datetime for startTime and endTime
        DateTime selectedDate = _date.UtcDateTime;

        DateTime startDateTime = selectedDate + _startTime;
        DateTime endDateTime = selectedDate + _endTime;

        // Create and exam and update thethe database
        Exam updatedExam = new Exam(_title, _description, selectedDate, startDateTime, endDateTime, _teacherId, _roomId);

        bool updated = _examManager.EditExam(_examId, updatedExam);
        
        if (!updated){
            StatusMsg = $"Could not update exam with id {_examId}";
            return;
        }
        StatusMsg =$"Succesfully updated exam with id {_examId}";
    }
}
