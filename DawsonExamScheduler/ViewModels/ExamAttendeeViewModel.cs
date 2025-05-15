namespace DawsonExamScheduler.ViewModels;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Subjects;
using ReactiveUI;
using ExamBooking.BusinessLogic;
using ExamBooking.BusinessLogic.Users;

public class ExamAttendeeViewModel : ViewModelBase
{

    public ObservableCollection<User> ExamAttendees { get; set; }
    private Exam _selectedExam;

    private readonly Subject<Unit> _goBack = new();
    public IObservable<Unit> GoBackRequested => _goBack;
    public ReactiveCommand<Unit, Unit> GoBackCommand { get; }

    public Exam SelectedExam
    {
        get => _selectedExam;
        set => this.RaiseAndSetIfChanged(ref _selectedExam, value);
    }

    public ExamAttendeeViewModel(Exam exam)
    {
        SelectedExam = exam;
        ExamAttendees = new ObservableCollection<User>(exam.Attendees);

        GoBackCommand = ReactiveCommand.Create(() => _goBack.OnNext(Unit.Default));
    }
}
