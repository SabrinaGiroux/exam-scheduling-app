using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;

public class FilteredExamListViewModel : ViewModelBase
{
    public ObservableCollection<Exam> FilteredExams { get; set; }
    private List<Exam> _originalExams;
    private string _filterTitle = "";
    private string _examMsg;

    public string FilterTitle
    {
        get => _filterTitle;
        // Sets the new value to a backing field & Notifies the UI that the property has changed
        set => this.RaiseAndSetIfChanged(ref _filterTitle, value);
    }

    public string ExamMsg
    {
        get => _examMsg;
        set => this.RaiseAndSetIfChanged(ref _examMsg, value);
    }

    public ReactiveCommand<Unit, Unit> FilterByTitle { get; }
    public ReactiveCommand<Unit, Unit> SortByTitle { get; }
    public ReactiveCommand<Unit, Unit> SortByDate { get; }
    public ReactiveCommand<Unit, Unit> ShowAll { get; }
    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

    public IObservable<Unit> BackRequested => _backRequested;
    private readonly Subject<Unit> _backRequested = new();

    public FilteredExamListViewModel(List<Exam> exams, string examMsg)
    {
        _originalExams = exams;
        //use ObservableCollection instead of List<>: creates a new ObservableCollection<Exam> using the list exams as the initial content
        // - Notifies the UI when items are added, removed, or refreshed
        // - Works w data binding in avaloinix 
        FilteredExams = new ObservableCollection<Exam>(exams);
        ExamMsg = examMsg;

        FilterByTitle = ReactiveCommand.Create(() =>
        {
            if (!string.IsNullOrWhiteSpace(FilterTitle))
            {
                var filtered = _originalExams.Where(e => e.EventTitle.Contains(FilterTitle, StringComparison.OrdinalIgnoreCase)).ToList();
                FilteredExams.Clear();
                foreach (var e in filtered)
                    FilteredExams.Add(e);
            }
        });

        SortByTitle = ReactiveCommand.Create(() =>
        {
            var sorted = FilteredExams.OrderBy(e => e.EventTitle).ToList();
            FilteredExams.Clear();
            foreach (var e in sorted)
                FilteredExams.Add(e);
        });

        SortByDate = ReactiveCommand.Create(() =>
        {
            var sorted = FilteredExams.OrderBy(e => e.Date).ToList();
            FilteredExams.Clear();
            foreach (var e in sorted)
                FilteredExams.Add(e);
        });

        ShowAll = ReactiveCommand.Create(() =>
        {
            FilteredExams.Clear();
            foreach (var e in _originalExams)
                FilteredExams.Add(e);
        });

        GoBackCommand = ReactiveCommand.Create(() =>
        {
            _backRequested.OnNext(Unit.Default);
        });
    }
}
