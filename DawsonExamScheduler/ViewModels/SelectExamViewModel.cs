using ExamBooking.BusinessLogic;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Subjects;
using DawsonExamScheduler.ViewModels;

namespace DawsonExamScheduler.ViewModels;

public class SelectExamViewModel : ViewModelBase
{
    public ObservableCollection<Exam> Exams { get; }
    public ReactiveCommand<Exam, Unit> SelectExamCommand { get; }
    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    private readonly Subject<Exam> _examSelected = new();
    public IObservable<Exam> ExamSelected => _examSelected;

    private readonly Subject<Unit> _backRequested = new();
    public IObservable<Unit> BackRequested => _backRequested;

    public SelectExamViewModel(List<Exam> exams)
    {
        Exams = new ObservableCollection<Exam>(exams);
        SelectExamCommand = ReactiveCommand.Create<Exam>(exam => _examSelected.OnNext(exam));
        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
    }
}
