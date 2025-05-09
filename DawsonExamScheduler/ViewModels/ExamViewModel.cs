namespace DawsonExamScheduler.ViewModels;

using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;

public class ExamViewModel : ViewModelBase
{
    private Exam _exam;

    public ExamViewModel(Exam exam)
    {
        _exam = exam;
    }
}
