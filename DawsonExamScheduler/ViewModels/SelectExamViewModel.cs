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
    public ObservableCollection<Exam> FilteredExams { get; set; }
    public ReactiveCommand<Exam, Unit> SelectExamCommand { get; }
    public ReactiveCommand<Unit, Unit> BackCommand { get; }
    public ReactiveCommand<Unit, Unit> ShowAll { get; }
    public ReactiveCommand<Unit, Unit> FilterByUser { get; }

    private string _filterUser = "";
    public string FilterUser
    {
        get => _filterUser;
        set => this.RaiseAndSetIfChanged(ref _filterUser, value);
    }

    private readonly Subject<Exam> _examSelected = new();
    public IObservable<Exam> ExamSelected => _examSelected;

    private readonly Subject<Unit> _backRequested = new();
    public IObservable<Unit> BackRequested => _backRequested;

    public SelectExamViewModel(List<Exam> exams)
    {
        Exams = new ObservableCollection<Exam>(exams);
        FilteredExams = new ObservableCollection<Exam>(exams);
        SelectExamCommand = ReactiveCommand.Create<Exam>(exam => _examSelected.OnNext(exam));
        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));

        // only allow filter when a username is input
        var canFilter = this.WhenAnyValue(
            x => x.FilterUser,
            x => !string.IsNullOrWhiteSpace(x));

        FilterByUser = ReactiveCommand.Create(() => { }, canFilter);
        ShowAll = ReactiveCommand.Create(() => { ShowAllExams(); });
    }

    internal void SetList(ObservableCollection<Exam> list)
    {
        FilteredExams.Clear();
        foreach (var r in list)
            FilteredExams.Add(r);
    }

    private void ShowAllExams()
    {
        SetList(Exams);
    }
}
