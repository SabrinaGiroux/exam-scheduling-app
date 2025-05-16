using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;

public class BookResourceForExamViewModel : ViewModelBase
{
    private readonly Exam _exam;
    private readonly Student _student;
    private readonly ResourceManager _resourceManager;
    private readonly ExamManager _examManager;

    public ObservableCollection<Resource> AvailableResources { get; } = new();
    public string ResourceNameInput { get; set; } = "";
    private string _quantityInput = "";
    public string QuantityInput
    {
        get => _quantityInput;
        set => this.RaiseAndSetIfChanged(ref _quantityInput, value);
    }

    public ReactiveCommand<Unit, Unit> BookCommand { get; }
    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    private readonly Subject<Unit> _backRequested = new();
    public IObservable<Unit> BackRequested => _backRequested;

    public string StatusMsg { get; set; } = "";

    public BookResourceForExamViewModel(Exam exam, Student student, ResourceManager rm, ExamManager em)
    {
        _exam = exam;
        _student = student;
        _resourceManager = rm;
        _examManager = em;

        LoadResources();

        BookCommand = ReactiveCommand.Create(BookResource);
        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
    }

    private void LoadResources()
    {
        try
        {
            var resources = _resourceManager.GetResourcesForExam(_exam.ExamID)
                .Where(r => r.ResourceType != "ExaminationRoom" && r.IsAvailable && r.Quantity > 0);


            AvailableResources.Clear();
            foreach (var r in resources)
                AvailableResources.Add(r);
        }
        catch (Exception ex)
        {
            StatusMsg = $"Error loading resources: {ex.Message}";
            Console.WriteLine($"[ERROR] LoadResources: {ex}");
        }
    }


    private void BookResource()
    {
        var selected = AvailableResources.FirstOrDefault(r =>
            r.Name.Equals(ResourceNameInput.Trim(), StringComparison.OrdinalIgnoreCase));

        if (selected == null)
        {
            StatusMsg = "No such resource or unavailable.";
            return;
        }

        if (!int.TryParse(QuantityInput, out int quantity) || quantity <= 0 || quantity > selected.Quantity)
        {
            StatusMsg = "Invalid quantity.";
            return;
        }

        selected.Quantity -= quantity;
        selected.IsAvailable = selected.Quantity > 0;

        _resourceManager.UpdateResource(selected);
        _examManager.UpdateExam(_exam);

        LoadResources();
        StatusMsg = $"Successfully booked {quantity} x {selected.Name}.";
    }

}
