namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Collections.ObjectModel;

public class CreateExamViewModel : ViewModelBase
{

    // Exam attributes
    private string _title;
    private string _description;
    private DateTimeOffset _date;
    private TimeSpan _startTime;
    private TimeSpan _endTime;
    private int _teacherId;
    private Resource _selectedRoom;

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
    public Resource SelectedRoom
    {
        get => _selectedRoom;
        set => this.RaiseAndSetIfChanged(ref _selectedRoom, value);
    }
    public string ErrorMsg
    {
        get => _errorMsg;
        set => this.RaiseAndSetIfChanged(ref _errorMsg, value);
    }

    // List of rooms the teacher can pick
    public ObservableCollection<Resource> ExamRooms { get; set; }

    // Command to create exam
    public ReactiveCommand<Unit, Unit> CreateExam { get; }
    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

    private ExamManager _examManager;
    private ResourceManager _resourceManager;

    public CreateExamViewModel(ExamManager examManager, ResourceManager resourceManager, User teacher)
    {
        // Set teacherid, exam manager, and resource manager
        _teacherId = teacher.UserID;
        _examManager = examManager;
        _resourceManager = resourceManager;

        // Get list of rooms available -- TODO!! this should be a seperate page after choosing exam details!!
        // For now, start time and end time are manually entered from today to five years
        ExamRooms = new ObservableCollection<Resource>(_resourceManager.GetAvailableRooms(DateTime.Today, DateTime.Today.AddYears(5)));

        // Set a default date and time (today, 9:30am, and 10:30am)
        Date = DateTime.Today;
        StartTime = new TimeSpan(9, 30, 0);
        EndTime = StartTime.Add(TimeSpan.FromHours(1));

        // Setup create exam command
        var addExamEnabled = this.WhenAnyValue(
            x => x.Title,
            x => x.Description,
            x => x.Date,
            x => x.StartTime,
            x => x.EndTime,
            x => x.SelectedRoom,
            (title, description, date, start, end, room) =>
                !string.IsNullOrWhiteSpace(title) &&
                !string.IsNullOrWhiteSpace(description) &&
                date != null &&
                start != null &&
                end != null &&
                room != null);

        CreateExam = ReactiveCommand.Create(() => { }, addExamEnabled);
        GoBackCommand = ReactiveCommand.Create(() => { });
    }
    
        public bool AddNewExam(List<Exam> currentExams){
        // Get datetime for startTime and endTime
        DateTime selectedDate = _date.UtcDateTime;

        DateTime startDateTime = selectedDate + _startTime;
        DateTime endDateTime = selectedDate + _endTime;

        // Create and exam and add it to the database
        Exam newExam = new Exam(_title, _description, selectedDate, startDateTime, endDateTime, _teacherId, _selectedRoom.ResourceID);
        // Add room and exam to database
        newExam.ProvidedResources.Add(SelectedRoom);
        string addedExam = _examManager.CreateExam(newExam, currentExams);
        
        if (addedExam != null){
            ErrorMsg = addedExam;
            return false;
        }
        return true;

    }
}
