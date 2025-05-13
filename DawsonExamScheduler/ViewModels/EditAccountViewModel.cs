using ExamBooking.BusinessLogic.Users;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;

public class EditAccountViewModel : ViewModelBase
{
    private string _name = "";
    private string _username = "";
    private string _pronouns = "";
    private string _description = "";
    private string _newPassword = "";
    private int _age;

    private readonly User _user;

    public ReactiveCommand<Unit, Unit> SaveChangesCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelCommand { get; }

    public IObservable<Unit> SaveRequested => _saveRequested;
    private readonly Subject<Unit> _saveRequested = new();

    public IObservable<Unit> CancelRequested => _cancelRequested;
    private readonly Subject<Unit> _cancelRequested = new();

    public string Name
    {
        get => _name;
        set => this.RaiseAndSetIfChanged(ref _name, value);
    }
    public string Username
    {
        get => _username;
        set => this.RaiseAndSetIfChanged(ref _username, value);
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
    public string NewPassword
    {
        get => _newPassword;
        set => this.RaiseAndSetIfChanged(ref _newPassword, value);
    }
    public int Age
    {
        get => _age;
        set => this.RaiseAndSetIfChanged(ref _age, value);
    }

    public EditAccountViewModel(User user)
    {
        _user = user;

        // prefill fields wit current user info
        _name = user.Name;
        _username = user.Username;
        _pronouns = user.Pronouns;
        _description = user.Description;
        _age = user.Age;

        SaveChangesCommand = ReactiveCommand.Create(() =>
        {
            string? pw = string.IsNullOrWhiteSpace(_newPassword) ? null : _newPassword;
            _user.UpdateProfile(
                newName: _name,
                newPronouns: _pronouns,
                newAge: _age,
                newUsername: _username,
                newPassword: pw,
                newDescription: _description
            );

            _saveRequested.OnNext(Unit.Default);
        });

        CancelCommand = ReactiveCommand.Create(() =>
        {
            _cancelRequested.OnNext(Unit.Default);
        });
    }
}