using FindField.Services;
using System.Net.Mail;
using System.Windows.Input;

namespace FindField.ViewModels;

public sealed class RegisterViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    private string _displayName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _message = string.Empty;

    public RegisterViewModel(IDatabaseService databaseService) : base("הרשמה")
    {
        _databaseService = databaseService;
        RegisterCommand = new Command(async () => await RegisterAsync());
    }

    public string Heading => "הרשמה";

    public string DisplayName
    {
        get => _displayName;
        set => SetProperty(ref _displayName, value);
    }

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

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => SetProperty(ref _confirmPassword, value);
    }

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public ICommand RegisterCommand { get; }

    private async Task RegisterAsync()
    {
        if (IsLoading)
            return;

        Message = string.Empty;
        if (string.IsNullOrWhiteSpace(DisplayName) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password))
        {
            Message = "יש למלא את כל שדות החובה.";
            return;
        }

        if (!MailAddress.TryCreate(Email.Trim(), out var address) ||
            !string.Equals(address.Address, Email.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            Message = "כתובת הדוא״ל אינה תקינה.";
            return;
        }

        if (Password != ConfirmPassword)
        {
            Message = "הסיסמאות אינן תואמות.";
            return;
        }

        IsLoading = true;
        try
        {
            if (await _databaseService.DoesUserExistAsync(Email))
            {
                Message = "כתובת הדוא״ל כבר רשומה.";
                return;
            }

            bool registered = await _databaseService.RegisterUserAsync(
                DisplayName, Email, Password);

            if (!registered)
            {
                Message = "לא ניתן להשלים את ההרשמה. ייתכן שהדוא״ל כבר רשום.";
                return;
            }

            Password = string.Empty;
            ConfirmPassword = string.Empty;
            await Shell.Current.DisplayAlertAsync("הרשמה", "ההרשמה הצליחה.", "אישור");
            await Shell.Current.GoToAsync("//Login");
        }
        catch (Exception)
        {
            Message = "לא ניתן להשלים את ההרשמה. נסו שוב.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
