namespace DawsonExamScheduler.ViewModels;
using ExamBooking.BusinessLogic.Users;
using ExamBooking.BusinessLogic;
using ExamBooking.Data;
using ReactiveUI;
public partial class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _content;

    private UserManager _userManager;
    private ExamBookingContext _context;

    User? LoggedInUser;

    public ViewModelBase Content
    {
       get => _content;
       private set => this.RaiseAndSetIfChanged(ref _content, value);
    }

       public MainWindowViewModel()
        {   
            _context = new ExamBookingContext();
            _userManager = new UserManager(_context);
            ShowLogin();
        }  
        
        private void ShowLogin(){
            LoginViewModel vm = new LoginViewModel(_userManager);
            vm.Login.Subscribe(x => {PrepareMainPage(vm.LoginUser());});
            vm.Register.Subscribe(x => {ShowLogin();});
            Content = vm;
        }

        public void PrepareMainPage(User u){
            LoggedInUser = u;
            // to do: add dashboard / profile_page
        }





}
