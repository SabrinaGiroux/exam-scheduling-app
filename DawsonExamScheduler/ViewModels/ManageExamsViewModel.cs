using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;


public class ManageExamMenuViewModel : ViewModelBase
{
    public ReactiveCommand<Unit, Unit> CreateCommand { get; }
    public ReactiveCommand<Unit, Unit> EditCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; }
    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    public IObservable<Unit> CreateRequested => _createRequested;
    public IObservable<Unit> EditRequested => _editRequested;
    public IObservable<Unit> DeleteRequested => _deleteRequested;
    public IObservable<Unit> BackRequested => _backRequested;

    private Subject<Unit> _createRequested = new();
    private Subject<Unit> _editRequested = new();
    private Subject<Unit> _deleteRequested = new();
    private Subject<Unit> _backRequested = new();

    public ManageExamMenuViewModel()
    {
        CreateCommand = ReactiveCommand.Create(() => _createRequested.OnNext(Unit.Default));
        EditCommand = ReactiveCommand.Create(() => _editRequested.OnNext(Unit.Default));
        DeleteCommand = ReactiveCommand.Create(() => _deleteRequested.OnNext(Unit.Default));
        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
    }
}
