using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels
{
    public class WelcomeViewModel : ViewModelBase
    {
        private readonly Subject<Unit> _loginRequested = new Subject<Unit>();
        private readonly Subject<Unit> _registerRequested = new Subject<Unit>();

        public IObservable<Unit> LoginRequested => _loginRequested;
        public IObservable<Unit> RegisterRequested => _registerRequested;

        public ReactiveCommand<Unit, Unit> LoginCommand { get; }
        public ReactiveCommand<Unit, Unit> RegisterCommand { get; }

        public WelcomeViewModel()
        {
            LoginCommand = ReactiveCommand.Create(() => _loginRequested.OnNext(Unit.Default));
            RegisterCommand = ReactiveCommand.Create(() => _registerRequested.OnNext(Unit.Default));
        }
    }
}
