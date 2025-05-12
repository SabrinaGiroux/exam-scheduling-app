using ExamBooking.BusinessLogic.Users;
using ExamBooking.BusinessLogic;
using System;
using System.Reactive.Linq;
using ExamBooking.Data;
using System.Reactive;
using ReactiveUI;

namespace DawsonExamScheduler.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private ViewModelBase _content = null!;
        private readonly UserManager _userManager;
        private readonly ExamBookingContext _context;

        User? LoggedInUser;

        public ViewModelBase Content
        {
            get => _content;
            set => this.RaiseAndSetIfChanged(ref _content, value);
        }

        public MainWindowViewModel()
        {
            _context = new ExamBookingContext();
            _userManager = new UserManager(_context);
            ShowWelcome();
        }

        private void ShowWelcome()
        {
            var vm = new WelcomeViewModel();
            vm.LoginRequested.Subscribe(_ =>
            {
                Console.WriteLine("LoginRequested fired.");
                ShowLogin();
            });
            vm.RegisterRequested.Subscribe(_ =>
            {
                Console.WriteLine("RegisterRequested fired.");
                ShowRegister();
            });

            Content = vm;
        }

        private void ShowLogin()
        {
            Console.WriteLine("Switching to LoginViewModel");
            var vm = new LoginViewModel(_userManager);
            vm.Login.Subscribe(_ =>
            {
                try
                {
                    var user = vm.LoginUser();
                    if (user != null)
                    {
                        Console.WriteLine($"Login succeeded, user: {user.Username}");
                        PrepareMainPage(user);
                    }
                    else
                    {
                        Console.WriteLine("Login failed: wrong username or password.");
                        vm.StatusMsg = "Login failed: wrong username or password.";
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception during login: {ex.Message}");
                    vm.StatusMsg = $"Error: {ex.Message}";
                }
            });
            vm.BackRequested.Subscribe(_ => ShowWelcome());
            Content = vm;
        }

        private void ShowRegister()
        {
            var vm = new RegisterViewModel(_userManager);
            vm.RegisterSucceeded.Subscribe(_ => ShowWelcome());
            vm.BackRequested.Subscribe(_ => ShowWelcome());
            Content = vm;
        }

        public void PrepareMainPage(User? u)
        {
            if (u == null)
            {
                Console.WriteLine("PrepareMainPage called with null user");
                return;
            }

            LoggedInUser = u;
            Console.WriteLine($"Navigating to Dashboard for user {u.Username}");

            var dashboardVM = new DashboardViewModel();
            dashboardVM.BackRequested.Subscribe(_ =>
            {
                Console.WriteLine("BackRequested from Dashboard");
                ShowWelcome();
            });

            Content = dashboardVM;
        }
    }
}