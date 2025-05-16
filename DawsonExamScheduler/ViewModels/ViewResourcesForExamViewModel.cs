using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;

public class ViewResourcesForExamViewModel : ViewModelBase
{
    private readonly Exam _exam;
    private readonly ResourceManager _resourceManager;

    public ObservableCollection<Resource> ExamResources { get; } = new();
    private readonly Subject<Unit> _backRequested = new();
    public IObservable<Unit> BackRequested => _backRequested;

    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    public ViewResourcesForExamViewModel(Exam exam, ResourceManager resourceManager)
    {
        _exam = exam;
        _resourceManager = resourceManager;

        LoadResources();
        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
    }

    private void LoadResources()
    {
        var resources = _resourceManager.GetResourcesForExam(_exam.ExamID);
        ExamResources.Clear();
        foreach (var r in resources)
        {
            ExamResources.Add(r);
        }
    }
}
