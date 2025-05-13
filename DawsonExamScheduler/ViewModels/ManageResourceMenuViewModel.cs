using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;

public class ManageResourceMenuViewModel : ViewModelBase
{
    public ReactiveCommand<Unit, Unit> ViewCommand { get; }
    public ReactiveCommand<Unit, Unit> AddCommand { get; }
    public ReactiveCommand<Unit, Unit> UpdateCommand { get; }
    public ReactiveCommand<Unit, Unit> RemoveCommand { get; }
    public ReactiveCommand<Unit, Unit> SortCommand { get; }
    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    public IObservable<Unit> ViewRequested => _viewRequested;
    public IObservable<Unit> AddRequested => _addRequested;
    public IObservable<Unit> UpdateRequested => _updateRequested;
    public IObservable<Unit> RemoveRequested => _removeRequested;
    public IObservable<Unit> SortRequested => _sortRequested;
    public IObservable<Unit> BackRequested => _backRequested;

    private Subject<Unit> _viewRequested = new();
    private Subject<Unit> _addRequested = new();
    private Subject<Unit> _updateRequested = new();
    private Subject<Unit> _removeRequested = new();
    private Subject<Unit> _sortRequested = new();
    private Subject<Unit> _backRequested = new();

    public ManageResourceMenuViewModel()
    {
        ViewCommand = ReactiveCommand.Create(() => _viewRequested.OnNext(Unit.Default));
        AddCommand = ReactiveCommand.Create(() => _addRequested.OnNext(Unit.Default));
        UpdateCommand = ReactiveCommand.Create(() => _updateRequested.OnNext(Unit.Default));
        RemoveCommand = ReactiveCommand.Create(() => _removeRequested.OnNext(Unit.Default));
        SortCommand = ReactiveCommand.Create(() => _sortRequested.OnNext(Unit.Default));
        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
    }
}
