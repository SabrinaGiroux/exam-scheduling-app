namespace DawsonExamScheduler.ViewModels;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;

public partial class LoginViewModel : ViewModelBase
{

    private string _username;
    private string _password;
    private string _statusMsg;

    public string Username
    {
        get => _username;
        private set => this.RaiseAndSetIfChanged(ref _username, value);
    }

    public string Password 
    {
        get => _password;
        private set => this.RaiseAndSetIfChanged(ref _password, value);
    }
    public string StatusMsg 
    {
        get => _statusMsg;
        private set => this.RaiseAndSetIfChanged(ref _statusMsg, value);
    }

    private readonly UserManager _userManager;

    public ReactiveCommand<Unit, Unit> LoginCmd { get; }

    public ReactiveCommand<Unit, Unit> RegisterCmd { get; }

    public LoginViewModel(UserManager userManager){
        _userManager = userManager;

        //Enable the register button only when the user has entered a valid username
        var loginEnabled = this.WhenAnyValue(
            x => x.Username,
            x => !string.IsNullOrWhiteSpace(x));

        //Create the command to bind to the login and register buttons. Enable it only when loginEnabled is set to true.
            LoginCmd = ReactiveCommand.Create(() => {Login();}, loginEnabled);
            RegisterCmd = ReactiveCommand.Create(() => {Register();}, loginEnabled); 
    }

    public void Login(){
        User currentUser = _userManager.Login(Username, Password);
        if (currentUser != null){
            // Go to user dashboard and pass in user
            StatusMsg = $"{Username} succesfully logged in";
        }
        else {
            StatusMsg = $"Error: Could not login {Username}";
        }
    } 

    // In future, add CanExecuteRegister that checks for all parameters
    public void Register(){
        // for now, only can register as student and uses set user id. user id should be automatically genereated
        bool success = _userManager.RegisterUser(50, Username, null, 0, null, "Student", Password);

        if (success){
            // change message on login view
            StatusMsg = $"{Username} has been registered";
        }
        else {
            StatusMsg = $"Error: Could not register";
        }
    } 
}
