namespace DawsonExamScheduler.ViewModels
{
    using ExamBooking.BusinessLogic;
    using ExamBooking.BusinessLogic.Users;
    using ReactiveUI;
    using System.Collections.ObjectModel;
    using System.Reactive;
    using System.Reactive.Subjects;

    public class AddResourceViewModel : ViewModelBase
    {
        public ObservableCollection<Exam> TeacherExams { get; }

        public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value); }
        public string Type { get => _type; set => this.RaiseAndSetIfChanged(ref _type, value); }
        public string Category { get => _category; set => this.RaiseAndSetIfChanged(ref _category, value); }
        public int Quantity { get => _quantity; set => this.RaiseAndSetIfChanged(ref _quantity, value); }
        public int? Capacity { get => _capacity; set => this.RaiseAndSetIfChanged(ref _capacity, value); }
        public DateTimeOffset? ExpiryDate { get => _expiryDate; set => this.RaiseAndSetIfChanged(ref _expiryDate, value); }
        public Exam? SelectedExam { get => _selectedExam; set => this.RaiseAndSetIfChanged(ref _selectedExam, value); }

        private string _name = "";
        private string _type = "Consumable";
        private string _category = "";
        private int _quantity = 1;
        private int? _capacity;
        private DateTimeOffset? _expiryDate = DateTimeOffset.Now.AddYears(1);
        private Exam? _selectedExam;

        public ReactiveCommand<Unit, Unit> AddResourceCommand { get; }
        public ReactiveCommand<Unit, Unit> BackCommand { get; }

        private readonly Subject<Unit> _resourceAdded = new();
        public IObservable<Unit> ResourceAdded => _resourceAdded;

        private readonly Subject<Unit> _backRequested = new();
        public IObservable<Unit> BackRequested => _backRequested;

        private readonly ExamManager _examManager;
        private readonly ResourceManager _resourceManager;
        private readonly Teacher _teacher;

        public AddResourceViewModel(ExamManager examManager, ResourceManager resourceManager, Teacher teacher)
        {
            _examManager = examManager;
            _resourceManager = resourceManager;
            _teacher = teacher;

            TeacherExams = new ObservableCollection<Exam>(
                _examManager.GetTeacherExams(teacher.UserID, DateTime.Now, DateTime.Now.AddMonths(6))
            );

            AddResourceCommand = ReactiveCommand.Create(AddResourceToExam);
            BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
        }

        private void AddResourceToExam()
        {
            try
            {
                if (SelectedExam == null || string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Type))
                    return;

                Resource resource;

                string normalizedType = Type.Trim().ToLower();

                if (normalizedType == "consumable")
                {
                    resource = new GenericResource(Name, "Consumable", Quantity, true, Category, null, ExpiryDate?.DateTime ?? DateTime.UtcNow);
                }
                else if (normalizedType == "reusable")
                {
                    resource = new GenericResource(Name, "Reusable", Quantity, true, Category, Capacity, ExpiryDate?.DateTime ?? DateTime.UtcNow);
                }
                else if (normalizedType == "room" || normalizedType.Contains("room"))
                {
                    // Fall back to room logic if needed
                    resource = new ExaminationRoom(Name, "Reusable", Quantity, true, Category, Capacity ?? 1, ExpiryDate?.DateTime ?? DateTime.UtcNow);
                }
                else
                {
                    // fallback default to consumable
                    resource = new GenericResource(Name, "Consumable", Quantity, true, Category, null, ExpiryDate?.DateTime ?? DateTime.UtcNow);
                }

                _resourceManager.AddResource(resource, _teacher);
                _examManager.AddResourceToExam(SelectedExam.ExamID, resource);
                _resourceAdded.OnNext(Unit.Default);
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR in AddResourceToExam: " + ex.Message);
                Console.WriteLine("Stack Trace:\n" + ex.StackTrace);
            }
        }


    }
}
