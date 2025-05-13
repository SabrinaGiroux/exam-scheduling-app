using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        private readonly UserManager _userManager;

        private string _username = "";
        private string _name = "";
        private int _age;
        private string _pronouns = "";
        private string _description = "";
        private string _role = "";
        private string _password = "";
        private string _programOrHours = "";
        private string _statusMsg = "";

        public string Username
        {
            get => _username;
            set => this.RaiseAndSetIfChanged(ref _username, value);
        }

        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }

        public int Age
        {
            get => _age;
            set => this.RaiseAndSetIfChanged(ref _age, value);
        }

        public string Pronouns
        {
            get => _pronouns;
            set => this.RaiseAndSetIfChanged(ref _pronouns, value);
        }
        public string Description
        {
            get => _description;
            set => this.RaiseAndSetIfChanged(ref _description, value);
        }
        public string Role
        {
            get => _role;
            set => this.RaiseAndSetIfChanged(ref _role, value);
        }

        public string Password
        {
            get => _password;
            set => this.RaiseAndSetIfChanged(ref _password, value);
        }

        public string ProgramOrHours
        {
            get => _programOrHours;
            set => this.RaiseAndSetIfChanged(ref _programOrHours, value);
        }

        public string StatusMsg
        {
            get => _statusMsg;
            set => this.RaiseAndSetIfChanged(ref _statusMsg, value);
        }

        //let the MainWindowViewModel listen for events
        private readonly Subject<Unit> _registerSucceeded = new Subject<Unit>();
        public IObservable<Unit> RegisterSucceeded => _registerSucceeded;

        private readonly Subject<Unit> _backRequested = new Subject<Unit>();
        public IObservable<Unit> BackRequested => _backRequested;


        public ReactiveCommand<Unit, Unit> Register { get; }
        public ReactiveCommand<Unit, Unit> Back { get; }


        public RegisterViewModel(UserManager userManager)
        {
            _userManager = userManager;

            var canRegister = this.WhenAnyValue(
                x => x.Username,
                x => !string.IsNullOrWhiteSpace(x));

            Register = ReactiveCommand.Create(RegisterUser, canRegister);
            Back = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));

        }

        private void RegisterUser()
        {
            bool success = _userManager.RegisterUser(
                Username, Name, Age, Pronouns, Description, Role, Password, ProgramOrHours);

            if (success)
            {
                StatusMsg = "Registration successful! You can now log in.";
                _registerSucceeded.OnNext(Unit.Default);
            }
            else
            {
                StatusMsg = "Registration failed. Username/ID might already exist/input is invalid";
            }
        }
    }
}
