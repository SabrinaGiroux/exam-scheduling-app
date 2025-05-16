using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Subjects;
using ExamBooking.BusinessLogic;

namespace DawsonExamScheduler.ViewModels;

public class RemoveResourceViewModel : ViewModelBase
{
    public ObservableCollection<Resource> Resources { get; }

    public ReactiveCommand<Unit, Unit> BackCommand { get; }
    public ReactiveCommand<Resource, Unit> RemoveCommand { get; }

    public IObservable<Unit> BackRequested => _backRequested;
    public IObservable<int> RemoveResourceRequested => _removeRequested;

    private readonly Subject<Unit> _backRequested = new();
    private readonly Subject<int> _removeRequested = new();

    private string _errorMsg;

    public string ErrorMsg
    {
        get => _errorMsg;
        set => this.RaiseAndSetIfChanged(ref _errorMsg, value);
    }

    public RemoveResourceViewModel(List<Resource> resources)
    {
        Resources = new ObservableCollection<Resource>(resources);

        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
        RemoveCommand = ReactiveCommand.Create<Resource>(res =>
        {
            if (res != null)
            {
                Console.WriteLine($"Emitting resource ID: {res.ResourceID}");
                _removeRequested.OnNext(res.ResourceID);
            }
        });
    }
}
