using FindField.Models;
using FindField.Services;
using System.Windows.Input;

namespace FindField.ViewModels;

public sealed class LoginViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _message = string.Empty;

    public LoginViewModel(IDatabaseService databaseService) : base("התחברות")
    {
        _databaseService = databaseService;
        LoginCommand = new Command(async () => await LoginAsync());
    }

    public string Heading => "התחברות";

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public ICommand LoginCommand { get; }

    private async Task LoginAsync()
    {
        if (IsLoading)
            return;

        Message = string.Empty;
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "יש למלא דוא״ל וסיסמה.";
            return;
        }

        IsLoading = true;
        try
        {
            var user = await _databaseService.ValidateUserAsync(Email, Password);
            if (user is null)
            {
                Message = "פרטי ההתחברות שגויים או שהחשבון חסום.";
                return;
            }

            AppSession.SignIn(user);
            Password = string.Empty;
            await Shell.Current.GoToAsync("//Fields");
        }
        catch (Exception)
        {
            Message = "לא ניתן להשלים את ההתחברות. נסו שוב.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
