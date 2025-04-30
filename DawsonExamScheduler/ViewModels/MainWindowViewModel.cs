namespace DawsonExamScheduler.ViewModels;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
public partial class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _content;

    User? loggedInUser;

    public ViewModelBase Content
    {
       get => _content;
       private set => this.RaiseAndSetIfChanged(ref _content, value);
    }

}
