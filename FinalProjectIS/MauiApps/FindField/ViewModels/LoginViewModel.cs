namespace FindField.ViewModels;

public sealed class LoginViewModel : BaseViewModel
{
    public LoginViewModel() : base("התחברות")
    {
    }

    public string Heading => "התחברות";

    private string _email = string.Empty;

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    private string _password = string.Empty;

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }
}
