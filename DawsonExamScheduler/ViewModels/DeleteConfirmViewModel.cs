using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;

public class DeleteConfirmViewModel : ViewModelBase
{
    public ReactiveCommand<Unit, Unit> ConfirmCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelCommand { get; }

    public IObservable<Unit> Confirmed => _confirmed;
    private readonly Subject<Unit> _confirmed = new();

    public IObservable<Unit> Cancelled => _cancelled;
    private readonly Subject<Unit> _cancelled = new();

    public string Message => "Are you sure you want to delete your account?";

    public DeleteConfirmViewModel()
    {
        ConfirmCommand = ReactiveCommand.Create(() => _confirmed.OnNext(Unit.Default));
        CancelCommand = ReactiveCommand.Create(() => _cancelled.OnNext(Unit.Default));
    }

}
