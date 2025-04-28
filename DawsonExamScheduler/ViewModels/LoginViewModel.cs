namespace DawsonExamScheduler.ViewModels;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _username;
    
    [ObservableProperty]
    private string _password;

    [ObservableProperty]
    public string _statusMsg;

    private readonly UserManager _userManager;

    public LoginViewModel(UserManager userManager){
        _userManager = userManager;
    }



    // Checks to make sure username and password are both filled in before executing
    private bool CanExecuteLogin()
    {
        return !string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Password);
    }


    [RelayCommand (CanExecute= nameof(CanExecuteLogin))]
    private void LoginUser(){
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
    [RelayCommand (CanExecute= nameof(CanExecuteLogin))]
    private void RegisterUser(){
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
