using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using DawsonExamScheduler.ViewModels;
using ExamBooking.BusinessLogic;
using ExamBooking.Data;

namespace DawsonExamScheduler.Views;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
        DataContext = new LoginViewModel(new UserManager(new ExamBookingContext()));
    }
}