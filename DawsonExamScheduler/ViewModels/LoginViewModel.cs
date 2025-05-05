namespace DawsonExamScheduler.ViewModels;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;

public partial class LoginViewModel : ViewModelBase
{

    private string _username = "";
    private string _password = "";
    private string _statusMsg = "";


    public string Username
    {
        get => _username;
        set => this.RaiseAndSetIfChanged(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => this.RaiseAndSetIfChanged(ref _password, value);
    }
    public string StatusMsg
    {
        get => _statusMsg;
        set => this.RaiseAndSetIfChanged(ref _statusMsg, value);
    }

    private readonly UserManager _userManager;

    public ReactiveCommand<Unit, Unit> Login { get; }

    public LoginViewModel(UserManager userManager)
    {
        _userManager = userManager;

        //Enable the register button only when the user has entered a valid username
        var loginEnabled = this.WhenAnyValue(
            x => x.Username,
            x => !string.IsNullOrWhiteSpace(x));

        //Create the command to bind to the login and register buttons. Enable it only when loginEnabled is set to true.
        Login = ReactiveCommand.Create(() =>
        {
            try
            {
                var user = LoginUser();
                if (user != null)
                {
                    Console.WriteLine($"Logged in as {user.Username}");
                    // TODO: Navigate to next screen
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login error: {ex.Message}");
                StatusMsg = $"Error: {ex.Message}";
            }
        }, loginEnabled);

    }

    public User? LoginUser()
    {
        var user = _userManager.Login(Username, Password);
        if (user != null)
        {
            StatusMsg = $"Login successful! Welcome, {user.Name} ({user.GetType().Name})";
            return user;
        }
        else
        {
            StatusMsg = "Login failed. Check your username or password.";
            return null;
        }
    }
}
